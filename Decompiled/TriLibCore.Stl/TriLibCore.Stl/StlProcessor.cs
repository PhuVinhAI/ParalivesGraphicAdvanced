using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TriLibCore.Geometries;
using TriLibCore.Interfaces;
using TriLibCore.Stl.Reader;
using UnityEngine;

namespace TriLibCore.Stl;

public class StlProcessor
{
	private const int GeometriesCapacity = 32;

	private const int VerticesCapacity = 3;

	private const string DefaultElementName = "default";

	private readonly Dictionary<string, StlGeometryGroup> _geometryGroups = new Dictionary<string, StlGeometryGroup>();

	private readonly Dictionary<string, IModel> _models = new Dictionary<string, IModel>();

	private StlReader _reader;

	private string _groupName = "default";

	private string _lastGeometryGroupName;

	private int _lastLoopNumber = -1;

	private StlGeometryGroup _activeGeometryGroup;

	private StlGeometry _activeGeometry;

	private int _loopNumber;

	private Vector3 _facetNormal;

	private const long vertex_token = -1367968407301361207L;

	private const long solid_token = 7096547112165690854L;

	private const long facet_token = 7096547112153259250L;

	private const long normal_token = -1367968407521166068L;

	private const long outer_token = 7096547112162183094L;

	private const long loop_token = 6774539739450461193L;

	private const long endloop_token = -5513532493766152582L;

	private const long endsolid_token = -4898810643358303851L;

	private Color _partColor = Color.white;

	private Color _facetColor = Color.white;

	private StlGeometryGroup GetActiveGeometryGroup()
	{
		string groupName = _groupName;
		if (groupName != _lastGeometryGroupName)
		{
			if (!_geometryGroups.TryGetValue(groupName, out var value))
			{
				value = new StlGeometryGroup
				{
					Name = groupName
				};
				value.Setup(_reader.AssetLoaderContext, 3, 3, 32, 0);
				_geometryGroups.Add(groupName, value);
			}
			_activeGeometryGroup = value;
			_lastGeometryGroupName = groupName;
		}
		return _activeGeometryGroup;
	}

	private StlGeometry GetActiveGeometry(StlGeometryGroup geometryGroup, bool isQuad)
	{
		if (_loopNumber != _lastLoopNumber)
		{
			_activeGeometry = geometryGroup.GetGeometry<StlGeometry>(_reader.AssetLoaderContext, _loopNumber, isQuad);
			_lastLoopNumber = _loopNumber;
		}
		return _activeGeometry;
	}

	public IRootModel Process(StlReader stlReader, Stream stream)
	{
		_reader = stlReader;
		if (IsBinary(stream))
		{
			return ParseBinary(stream);
		}
		return ParseASCII(stream);
	}

	private static Vector3 GetNormal(Vector3 a, Vector3 b, Vector3 c)
	{
		Vector3 lhs = b - a;
		Vector3 rhs = c - a;
		return Vector3.Cross(lhs, rhs).normalized;
	}

	private IRootModel ParseBinary(Stream stream)
	{
		bool flag = false;
		BinaryReader binaryReader = new BinaryReader(stream);
		string text = new string(binaryReader.ReadChars(6));
		if (_reader.AssetLoaderContext.Options.ImportColors && text == "COLOR=")
		{
			byte b = binaryReader.ReadByte();
			byte b2 = binaryReader.ReadByte();
			byte b3 = binaryReader.ReadByte();
			byte b4 = binaryReader.ReadByte();
			_partColor = new Color((float)(int)b / 255f, (float)(int)b2 / 255f, (float)(int)b3 / 255f, (float)(int)b4 / 255f);
			_facetColor = _partColor;
			flag = true;
		}
		stream.Seek(80L, SeekOrigin.Begin);
		int num = binaryReader.ReadInt32();
		float scaleFactor = _reader.AssetLoaderContext.Options.ScaleFactor;
		StlGeometryGroup activeGeometryGroup = GetActiveGeometryGroup();
		StlRootModel stlRootModel = new StlRootModel();
		StlModel stlModel = new StlModel
		{
			LocalScale = Vector3.one,
			LocalRotation = Quaternion.identity,
			GeometryGroup = activeGeometryGroup,
			Name = activeGeometryGroup.Name,
			Visibility = true,
			Parent = stlRootModel
		};
		_models.Add(stlModel.Name, stlModel);
		for (int i = 0; i < num; i++)
		{
			if (_reader.AssetLoaderContext.Options.ImportNormals)
			{
				_facetNormal = ReadVector3(binaryReader);
			}
			else
			{
				ReadVector3(binaryReader);
				_facetNormal = Vector3.zero;
			}
			Vector3 vector = ReadVector3(binaryReader) * scaleFactor;
			Vector3 vector2 = ReadVector3(binaryReader) * scaleFactor;
			Vector3 vector3 = ReadVector3(binaryReader) * scaleFactor;
			short num2 = binaryReader.ReadInt16();
			if (num2 != 0)
			{
				int num3;
				int num4;
				int num5;
				bool flag2;
				if (flag)
				{
					num3 = num2 & 0x1F;
					num4 = (num2 & 0x3E0) >> 5;
					num5 = (num2 & 0x7C00) >> 10;
					flag2 = (num2 & 0x8000) >> 15 == 0;
				}
				else
				{
					num5 = (num2 & 0x7C00) >> 10;
					num4 = (num2 & 0x3E0) >> 5;
					num3 = num2 & 0x1F;
					flag2 = (num2 & 0x8000) >> 15 == 1;
				}
				_facetColor = (flag2 ? new Color((float)num3 / 32f, (float)num4 / 32f, (float)num5 / 32f, 1f) : _partColor);
			}
			if (_reader.AssetLoaderContext.Options.ImportMeshes)
			{
				int num6 = i * 3;
				Vector3 normal = GetNormal(vector, vector2, vector3);
				if (!StlReader.FixInfacingNormals || Vector3.Dot(_facetNormal, normal) > 0f)
				{
					AddOutputVertex(activeGeometryGroup, num6, vector3);
					AddOutputVertex(activeGeometryGroup, num6 + 1, vector2);
					AddOutputVertex(activeGeometryGroup, num6 + 2, vector);
				}
				else
				{
					AddOutputVertex(activeGeometryGroup, num6 + 2, vector);
					AddOutputVertex(activeGeometryGroup, num6 + 1, vector2);
					AddOutputVertex(activeGeometryGroup, num6, vector3);
				}
			}
		}
		_reader.UpdateLoadingPercentage(1f, 1, num);
		binaryReader.Close();
		stlRootModel.LocalScale = Vector3.one;
		stlRootModel.LocalRotation = Quaternion.identity;
		stlRootModel.Visibility = true;
		if (_models.Count == 1)
		{
			stlRootModel.GeometryGroup = _models[_lastGeometryGroupName].GeometryGroup;
		}
		else
		{
			stlRootModel.Children = _models.Values.ToArray();
			stlRootModel.AllGeometryGroups = _geometryGroups.Values.ToArray();
			stlRootModel.AllModels = stlRootModel.Children;
		}
		return stlRootModel;
	}

	private void AddOutputVertex(StlGeometryGroup geometryGroup, int vertexIndex, Vector3 vertex)
	{
		GetActiveGeometry(geometryGroup, isQuad: false).AddVertex(_reader.AssetLoaderContext, vertexIndex, new PositionNormalColorVertexData(vertex, _facetNormal, default(Vector4), _facetColor, vertexIndex / 3));
	}

	private static Vector3 ReadVector3(BinaryReader binaryReader)
	{
		float x = binaryReader.ReadSingle();
		float z = binaryReader.ReadSingle();
		float y = binaryReader.ReadSingle();
		return new Vector3(x, y, z);
	}

	private static Vector3 ReadVector3(StlStreamReader stlStreamReader)
	{
		float x = stlStreamReader.ReadTokenAsFloat();
		float z = stlStreamReader.ReadTokenAsFloat();
		float y = stlStreamReader.ReadTokenAsFloat();
		return new Vector3(x, y, z);
	}

	private IRootModel ParseASCII(Stream stream)
	{
		_loopNumber = 0;
		StlStreamReader stlStreamReader = new StlStreamReader(stream);
		int num = 0;
		Vector3[] array = new Vector3[3];
		bool flag = false;
		StlRootModel stlRootModel = new StlRootModel();
		while (!stlStreamReader.EndOfStream)
		{
			long num2 = stlStreamReader.ReadToken(required: false);
			switch (num2)
			{
			case 7096547112165690854L:
				_groupName = stlStreamReader.ReadTokenAsString(required: false, ignoreSpaces: true) ?? "default";
				flag = false;
				continue;
			case 7096547112153259250L:
				if (stlStreamReader.ReadToken() != -1367968407521166068L)
				{
					throw new Exception("Expected: 'normal'");
				}
				if (_reader.AssetLoaderContext.Options.ImportNormals)
				{
					_facetNormal = ReadVector3(stlStreamReader);
					continue;
				}
				ReadVector3(stlStreamReader);
				_facetNormal = Vector3.zero;
				continue;
			case 7096547112162183094L:
				if (stlStreamReader.ReadToken() != 6774539739450461193L)
				{
					throw new Exception("Expected: 'loop'");
				}
				_loopNumber++;
				continue;
			case -5513532493766152582L:
				_loopNumber--;
				continue;
			case -4898810643358303851L:
				stlStreamReader.ReadToken(required: false);
				if (!flag)
				{
					AddModel(stlRootModel);
					flag = true;
				}
				continue;
			case -1367968407301361207L:
			{
				if (!_reader.AssetLoaderContext.Options.ImportMeshes)
				{
					continue;
				}
				Vector3 vector = ReadVector3(stlStreamReader);
				float scaleFactor = _reader.AssetLoaderContext.Options.ScaleFactor;
				StlGeometryGroup activeGeometryGroup = GetActiveGeometryGroup();
				int num3 = num++ % 3;
				array[num3] = vector * scaleFactor;
				if (num3 == 2)
				{
					Vector3 normal = GetNormal(array[0], array[1], array[2]);
					if (!StlReader.FixInfacingNormals || Vector3.Dot(normal, _facetNormal) > 0f)
					{
						AddOutputVertex(activeGeometryGroup, activeGeometryGroup.VerticesData.Count, array[2]);
						AddOutputVertex(activeGeometryGroup, activeGeometryGroup.VerticesData.Count, array[1]);
						AddOutputVertex(activeGeometryGroup, activeGeometryGroup.VerticesData.Count, array[0]);
					}
					else
					{
						AddOutputVertex(activeGeometryGroup, activeGeometryGroup.VerticesData.Count, array[0]);
						AddOutputVertex(activeGeometryGroup, activeGeometryGroup.VerticesData.Count, array[1]);
						AddOutputVertex(activeGeometryGroup, activeGeometryGroup.VerticesData.Count, array[2]);
					}
				}
				continue;
			}
			}
			while (num2 != 0L)
			{
				num2 = stlStreamReader.ReadToken(required: false);
			}
		}
		_reader.UpdateLoadingPercentage(1f);
		stlStreamReader.Close();
		if (!flag)
		{
			AddModel(stlRootModel);
		}
		stlRootModel.LocalScale = Vector3.one;
		stlRootModel.LocalRotation = Quaternion.identity;
		stlRootModel.Visibility = true;
		if (_models.Count == 1)
		{
			stlRootModel.GeometryGroup = _models[_lastGeometryGroupName].GeometryGroup;
		}
		else
		{
			stlRootModel.Children = _models.Values.ToArray();
			stlRootModel.AllGeometryGroups = _geometryGroups.Values.ToArray();
			stlRootModel.AllModels = stlRootModel.Children;
		}
		return stlRootModel;
	}

	private void AddModel(IModel parent)
	{
		StlGeometryGroup activeGeometryGroup = GetActiveGeometryGroup();
		StlModel value = new StlModel
		{
			LocalScale = Vector3.one,
			LocalRotation = Quaternion.identity,
			GeometryGroup = activeGeometryGroup,
			Name = activeGeometryGroup.Name,
			Visibility = true,
			Parent = parent
		};
		_models.Add(_groupName, value);
	}

	private static bool IsBinary(Stream stream)
	{
		bool result = false;
		while (true)
		{
			int num = stream.ReadByte();
			if (num == -1)
			{
				break;
			}
			if (num < 32 && num != 13 && num != 10 && num != 9)
			{
				result = true;
				break;
			}
		}
		stream.Seek(0L, SeekOrigin.Begin);
		return result;
	}
}
