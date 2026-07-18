using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibTessDotNet;
using TriLibCore.Geometries;
using TriLibCore.Interfaces;
using TriLibCore.Obj.Reader;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Obj;

public class ObjProcessor
{
	private const int VerticesCapacity = 8;

	private const int GeometriesCapacity = 32;

	private const string DefaultElementName = "default";

	private readonly List<string> _processedMaterials = new List<string>();

	private readonly Dictionary<string, IMaterial> _materialLibraries = new Dictionary<string, IMaterial>();

	private readonly Dictionary<string, ObjGeometryGroup> _geometryGroups = new Dictionary<string, ObjGeometryGroup>();

	private readonly Dictionary<string, IModel> _models = new Dictionary<string, IModel>();

	private readonly Dictionary<string, ITexture> _textures = new Dictionary<string, ITexture>();

	private string _geometryAndMaterialName = "default.default.default";

	private string _geometryGroupName = "default.default";

	private string _materialName = "default";

	private string _objectName = "default";

	private ObjGeometryGroup _activeGeometryGroup;

	private ObjGeometry _activeGeometry;

	private ObjMaterial _activeMaterial;

	private ObjModel _activeModel;

	private int _unnamedTextureCount;

	private ObjReader _reader;

	private static Matrix4x4 _conversionMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 180f, 0f), new Vector3(1f, 1f, -1f));

	private IList<Vector3> _allVertices;

	private IList<Vector3> _allNormals;

	private IList<Vector2> _allUVs;

	private IList<Color> _allColors;

	private const long mtllib_token = -1367968407545357083L;

	private const long usemtl_token = -1367968407317454621L;

	private const long g_token = 34902897112120610L;

	private const long v_token = 34902897112120625L;

	private const long vt_token = 1081989810475739491L;

	private const long vn_token = 1081989810475739485L;

	private const long f_token = 34902897112120609L;

	private const long newmtl_token = -1367968407530251734L;

	private const long Ka_token = 1081989810475738139L;

	private const long Kd_token = 1081989810475738142L;

	private const long Ks_token = 1081989810475738157L;

	private const long Ke_token = 1081989810475738143L;

	private const long illum_token = 7096547112156366652L;

	private const long d_token = 34902897112120607L;

	private const long Ns_token = 1081989810475738250L;

	private const long Ni_token = 1081989810475738240L;

	private const long Pr_token = 1081989810475738311L;

	private const long Pm_token = 1081989810475738306L;

	private const long Ps_token = 1081989810475738312L;

	private const long Pc_token = 1081989810475738296L;

	private const long Pcr_token = -3351804022671215942L;

	private const long norm_token = 6774539739450520865L;

	private const long _blenu_token = -1367968409394252678L;

	private const long _blenv_token = -1367968409394252677L;

	private const long _bm_token = -3351804022671249613L;

	private const long _boost_token = -1367968409394153541L;

	private const long _cc_token = -3351804022671249592L;

	private const long _clamp_token = -1367968409393333037L;

	private const long on_token = 1081989810475739268L;

	private const long off_token = -3351804022671186070L;

	private const long _imfchan_token = -4898812188256917460L;

	private const long _mm_token = -3351804022671249272L;

	private const long _o_token = 1081989810475737223L;

	private const long _s_token = 1081989810475737227L;

	private const long _t_token = 1081989810475737228L;

	private const long _texres_token = -5513532543293300223L;

	private const long o_token = 34902897112120618L;

	private ObjGeometryGroup GetActiveGeometryGroup(int vertexCount)
	{
		if (!_geometryGroups.TryGetValue(_geometryGroupName, out var value))
		{
			value = new ObjGeometryGroup
			{
				Name = _geometryGroupName
			};
			value.Setup(_reader.AssetLoaderContext, vertexCount, vertexCount, 32, 0);
			_geometryGroups.Add(_geometryGroupName, value);
		}
		_activeGeometryGroup = value;
		return _activeGeometryGroup;
	}

	private ObjGeometry GetActiveGeometry(ObjGeometryGroup geometryGroup, bool isQuad)
	{
		int hashCode = _materialName.GetHashCode();
		ObjGeometry geometry = geometryGroup.GetGeometry<ObjGeometry>(_reader.AssetLoaderContext, hashCode, isQuad);
		geometry.MaterialName = _materialName;
		_activeGeometry = geometry;
		return _activeGeometry;
	}

	private ObjMaterial GetActiveMaterial()
	{
		if (!_materialLibraries.TryGetValue(_materialName, out var value))
		{
			value = new ObjMaterial
			{
				Name = _materialName,
				Index = _materialLibraries.Count
			};
			_materialLibraries.Add(_materialName, value);
		}
		_activeMaterial = (ObjMaterial)value;
		return _activeMaterial;
	}

	private ObjModel GetActiveModel(IModel parent, int vertexCount)
	{
		if (!_models.TryGetValue(_geometryGroupName, out var value))
		{
			value = new ObjModel
			{
				Name = _geometryGroupName,
				LocalScale = Vector3.one,
				LocalRotation = Quaternion.identity,
				GeometryGroup = GetActiveGeometryGroup(vertexCount),
				Visibility = true,
				Parent = parent
			};
			_models.Add(_geometryGroupName, value);
		}
		_activeModel = (ObjModel)value;
		return _activeModel;
	}

	private static int GetElementIndex(int elementCount, int value)
	{
		if (value < 0)
		{
			return elementCount + value;
		}
		return value - 1;
	}

	public IRootModel Process(ObjReader reader, Stream stream)
	{
		_allVertices = new List<Vector3>(8);
		_allNormals = new List<Vector3>(8);
		_allUVs = new List<Vector2>(8);
		_allColors = new List<Color>(8);
		_reader = reader;
		ObjStreamReader objStreamReader = new ObjStreamReader(stream);
		while (!objStreamReader.EndOfStream)
		{
			long num = objStreamReader.ReadToken(required: false);
			switch (num)
			{
			case -1367968407545357083L:
				if (!_reader.AssetLoaderContext.Options.ImportMaterials)
				{
					continue;
				}
				while (objStreamReader.ReadToken(required: false, ignoreLineWrapChar: true, ignoreElementSeparatorChar: true, ignoreSpaces: true) != 0L)
				{
					string tokenAsString = objStreamReader.GetTokenAsString();
					if (!_processedMaterials.Contains(tokenAsString))
					{
						ProcessMaterialLibrary(tokenAsString);
					}
				}
				continue;
			case -1367968407317454621L:
				if (_reader.AssetLoaderContext.Options.ImportMaterials)
				{
					long num6 = objStreamReader.ReadToken(required: false, ignoreLineWrapChar: true, ignoreElementSeparatorChar: true, ignoreSpaces: true);
					_materialName = ((num6 == 0L) ? "default" : objStreamReader.GetTokenAsString());
					_geometryAndMaterialName = _geometryGroupName + "." + _materialName;
				}
				continue;
			case 34902897112120618L:
			{
				long num5 = objStreamReader.ReadToken(required: false, ignoreLineWrapChar: true, ignoreElementSeparatorChar: true, ignoreSpaces: true);
				_objectName = ((num5 == 0L) ? "default" : objStreamReader.GetTokenAsString());
				_geometryGroupName = _objectName + ".default";
				_geometryAndMaterialName = _geometryGroupName + "." + _materialName;
				_activeGeometryGroup = GetActiveGeometryGroup(8);
				continue;
			}
			case 34902897112120610L:
			{
				string text = ((objStreamReader.ReadToken(required: false, ignoreLineWrapChar: true, ignoreElementSeparatorChar: true, ignoreSpaces: true) == 0L) ? "default" : objStreamReader.GetTokenAsString());
				_geometryGroupName = _objectName + "." + text;
				_geometryAndMaterialName = _geometryGroupName + "." + _materialName;
				_activeGeometryGroup = GetActiveGeometryGroup(8);
				continue;
			}
			case 34902897112120625L:
				if (_reader.AssetLoaderContext.Options.ImportMeshes)
				{
					float scaleFactor = _reader.AssetLoaderContext.Options.ScaleFactor;
					float x2 = objStreamReader.ReadTokenAsFloat() * scaleFactor;
					float y2 = objStreamReader.ReadTokenAsFloat() * scaleFactor;
					float z = objStreamReader.ReadTokenAsFloat() * scaleFactor;
					_allVertices.Add(_conversionMatrix.MultiplyPoint(new Vector3(x2, y2, z)));
					if (objStreamReader.ReadToken(required: false) != 0L && objStreamReader.GetTokenAsFloat(out var value2))
					{
						float g = objStreamReader.ReadTokenAsFloat();
						float b = objStreamReader.ReadTokenAsFloat();
						_allColors.Add(new Color(value2, g, b, 1f));
					}
				}
				continue;
			case 1081989810475739491L:
				if (_reader.AssetLoaderContext.Options.ImportMeshes)
				{
					float x = objStreamReader.ReadTokenAsFloat();
					float y = objStreamReader.ReadTokenAsFloat();
					_allUVs.Add(new Vector2(x, y));
				}
				continue;
			case 1081989810475739485L:
				if (_reader.AssetLoaderContext.Options.ImportMeshes && _reader.AssetLoaderContext.Options.ImportNormals)
				{
					float x3 = objStreamReader.ReadTokenAsFloat();
					float y3 = objStreamReader.ReadTokenAsFloat();
					float z2 = objStreamReader.ReadTokenAsFloat();
					_allNormals.Add(_conversionMatrix.MultiplyVector(new Vector3(x3, y3, z2)));
				}
				continue;
			case 34902897112120609L:
			{
				if (!_reader.AssetLoaderContext.Options.ImportMeshes)
				{
					continue;
				}
				List<VertexDataIndices> list = new List<VertexDataIndices>(8);
				int num2 = -1;
				int uvIndex = -1;
				int normalIndex = -1;
				int colorIndex = -1;
				bool flag = false;
				int num3 = 0;
				while (objStreamReader.ReadToken(required: false, ignoreLineWrapChar: false, ignoreElementSeparatorChar: false) != 0L)
				{
					if (objStreamReader.GetCharAt(0) == 47)
					{
						num3++;
						flag = false;
						continue;
					}
					if (objStreamReader.GetTokenAsInt(out var value))
					{
						if (flag)
						{
							VertexDataIndices item = new VertexDataIndices(num2, normalIndex, -1, uvIndex, -1, -1, -1, colorIndex);
							list.Add(item);
							num3 = 0;
							num2 = -1;
							uvIndex = -1;
							normalIndex = -1;
							colorIndex = -1;
						}
						switch (num3)
						{
						case 0:
							num2 = GetElementIndex(_allVertices.Count, value);
							colorIndex = num2;
							break;
						case 1:
							uvIndex = GetElementIndex(_allUVs.Count, value);
							break;
						case 2:
							normalIndex = GetElementIndex(_allNormals.Count, value);
							break;
						}
						flag = true;
						continue;
					}
					throw new Exception();
				}
				if (num2 > -1)
				{
					VertexDataIndices item2 = new VertexDataIndices(num2, normalIndex, -1, uvIndex, -1, -1, -1, colorIndex);
					list.Add(item2);
				}
				ObjGeometryGroup activeGeometryGroup = GetActiveGeometryGroup(8);
				ObjGeometry activeGeometry = GetActiveGeometry(activeGeometryGroup, list.Count == 4);
				list.Reverse();
				switch (list.Count)
				{
				case 3:
					AddVertex(activeGeometry, list, 0);
					AddVertex(activeGeometry, list, 1);
					AddVertex(activeGeometry, list, 2);
					continue;
				case 4:
					if (activeGeometry.IsQuad)
					{
						AddVertex(activeGeometry, list, 0);
						AddVertex(activeGeometry, list, 1);
						AddVertex(activeGeometry, list, 2);
						AddVertex(activeGeometry, list, 3);
					}
					else
					{
						AddVertex(activeGeometry, list, 0);
						AddVertex(activeGeometry, list, 1);
						AddVertex(activeGeometry, list, 2);
						AddVertex(activeGeometry, list, 2);
						AddVertex(activeGeometry, list, 3);
						AddVertex(activeGeometry, list, 0);
					}
					continue;
				case 0:
					continue;
				}
				try
				{
					ContourVertex[] array = new ContourVertex[list.Count];
					for (int i = 0; i < list.Count; i++)
					{
						Vector3 vector = _allVertices[list[i].VertexIndex];
						array[i] = new ContourVertex(new Vec3(vector.x, vector.y, vector.z), i);
					}
					Tess tess = new Tess();
					tess.AddContour(array);
					tess.Tessellate();
					for (int j = 0; j < tess.ElementCount; j++)
					{
						int num4 = j * 3;
						int data = tess.Vertices[tess.Elements[num4]].Data;
						int data2 = tess.Vertices[tess.Elements[num4 + 1]].Data;
						int data3 = tess.Vertices[tess.Elements[num4 + 2]].Data;
						AddVertex(activeGeometry, list, data);
						AddVertex(activeGeometry, list, data2);
						AddVertex(activeGeometry, list, data3);
					}
				}
				catch (Exception arg)
				{
					if (list.Count % 3 != 0)
					{
						list.Clear();
					}
					if (_reader.AssetLoaderContext.Options.ShowLoadingWarnings)
					{
						Debug.Log($"Error while tesselating geometry at row {objStreamReader.Line} and col {objStreamReader.Column}. {arg}.");
					}
				}
				continue;
			}
			}
			while (num != 0L)
			{
				num = objStreamReader.ReadToken(required: false, ignoreLineWrapChar: false, ignoreElementSeparatorChar: false);
			}
		}
		_reader.UpdateLoadingPercentage(1f);
		stream.Close();
		ObjRootModel objRootModel = new ObjRootModel();
		List<IModel> list2;
		if (_reader.AssetLoaderContext.Options.ImportMeshes)
		{
			int num7 = 0;
			foreach (ObjGeometryGroup value3 in _geometryGroups.Values)
			{
				Dictionary<int, IGeometry> geometriesData = value3.GeometriesData;
				if (geometriesData.Count == 0)
				{
					continue;
				}
				_geometryGroupName = value3.Name;
				ObjModel activeModel = GetActiveModel(objRootModel, 8);
				activeModel.MaterialIndices = new int[geometriesData.Count];
				foreach (ObjGeometry value4 in geometriesData.Values)
				{
					_materialName = value4.MaterialName;
					ObjMaterial activeMaterial = GetActiveMaterial();
					activeModel.MaterialIndices[value4.Index] = activeMaterial.Index;
				}
				_reader.UpdateLoadingPercentage(num7++, 1, _geometryGroups.Count);
			}
			list2 = new List<IModel>(_models.Count);
			foreach (IModel value5 in _models.Values)
			{
				if (!(value5.Name == "default") || value5.GeometryGroup.GeometriesData.Count != 0)
				{
					list2.Add(value5);
				}
			}
		}
		else
		{
			list2 = null;
		}
		objRootModel.LocalScale = Vector3.one;
		objRootModel.LocalRotation = Quaternion.identity;
		objRootModel.Children = list2;
		objRootModel.Visibility = true;
		objRootModel.AllModels = list2;
		objRootModel.AllMaterials = _materialLibraries.Values.ToArray();
		objRootModel.AllGeometryGroups = _geometryGroups.Values.ToArray();
		objRootModel.AllTextures = _textures.Values.ToArray();
		return objRootModel;
	}

	private void AddVertex(ObjGeometry geometry, IList<VertexDataIndices> vertexDataIndices, int vertexDataIndex)
	{
		VertexDataIndices vertexDataIndices2 = vertexDataIndices[vertexDataIndex];
		geometry.AddVertex(_reader.AssetLoaderContext, vertexDataIndices2.VertexIndex, new PositionNormalColorUV1VertexData(ListUtils.FixIndex(vertexDataIndices2.VertexIndex, _allVertices), ListUtils.FixIndex(vertexDataIndices2.NormalIndex, _allNormals), default(Vector4), ListUtils.FixIndex(vertexDataIndices2.ColorIndex, _allColors), ListUtils.FixIndex(vertexDataIndices2.UvIndex, _allUVs)));
	}

	private void ProcessMaterialLibrary(string mtLibName)
	{
		ObjMaterial objMaterial = null;
		Stream stream = _reader.ReadExternalFile(mtLibName);
		if (stream != null)
		{
			ObjStreamReader objStreamReader = new ObjStreamReader(stream);
			while (!objStreamReader.EndOfStream)
			{
				long num = objStreamReader.ReadToken(required: false);
				switch (num)
				{
				case -1367968407530251734L:
				{
					string text = objStreamReader.ReadTokenAsString(required: false, ignoreLineWrapChar: true, ignoreElementSeparatorChar: true, ignoreSpaces: true);
					text = text ?? "default";
					if (!_materialLibraries.TryGetValue(text, out var value))
					{
						objMaterial = new ObjMaterial
						{
							Name = text,
							Index = _materialLibraries.Count
						};
						_materialLibraries.Add(text, objMaterial);
					}
					else
					{
						objMaterial = (ObjMaterial)value;
					}
					continue;
				}
				case 1081989810475738139L:
				case 1081989810475738142L:
				case 1081989810475738143L:
				case 1081989810475738157L:
				{
					string tokenAsString2 = objStreamReader.GetTokenAsString();
					float value2 = 0f;
					float value3 = 0f;
					float value4 = 0f;
					if (objStreamReader.ReadToken(required: false) != 0L)
					{
						objStreamReader.GetTokenAsFloat(out value2);
						value3 = value2;
						value4 = value2;
						if (objStreamReader.ReadToken(required: false) != 0L)
						{
							objStreamReader.GetTokenAsFloat(out value3);
							if (objStreamReader.ReadToken(required: false) != 0L)
							{
								objStreamReader.GetTokenAsFloat(out value4);
							}
						}
					}
					objMaterial?.AddProperty(tokenAsString2, new Color(value2, value3, value4, 1f), isTexture: false);
					continue;
				}
				case -3351804022671215942L:
				case 34902897112120607L:
				case 1081989810475738240L:
				case 1081989810475738250L:
				case 1081989810475738296L:
				case 1081989810475738306L:
				case 1081989810475738311L:
				case 1081989810475738312L:
				case 7096547112156366652L:
				{
					string tokenAsString3 = objStreamReader.GetTokenAsString();
					float num2 = objStreamReader.ReadTokenAsFloat();
					objMaterial?.AddProperty(tokenAsString3, num2, isTexture: false);
					continue;
				}
				case 6774539739450520865L:
					if (_reader.AssetLoaderContext.Options.ImportTextures)
					{
						string tokenAsString = objStreamReader.GetTokenAsString();
						objMaterial?.AddProperty(tokenAsString, ProcessMap(objStreamReader, out var _), isTexture: true);
					}
					continue;
				}
				if (num != 0L && objStreamReader.TokenStartsWith("map_"))
				{
					if (_reader.AssetLoaderContext.Options.ImportTextures)
					{
						string tokenAsString4 = objStreamReader.GetTokenAsString();
						objMaterial?.AddProperty(tokenAsString4, ProcessMap(objStreamReader, out var _), isTexture: true);
					}
				}
				else
				{
					while (num != 0L)
					{
						num = objStreamReader.ReadToken(required: false, ignoreLineWrapChar: false, ignoreElementSeparatorChar: false);
					}
				}
			}
			stream.Close();
		}
		_processedMaterials.Add(mtLibName);
	}

	private ObjTexture ProcessMap(ObjStreamReader objStreamReader, out float multiplier)
	{
		bool flag = false;
		ObjTexture objTexture = new ObjTexture();
		multiplier = 1f;
		while (true)
		{
			switch (objStreamReader.ReadToken(required: false, ignoreLineWrapChar: true, ignoreElementSeparatorChar: true, ignoreSpaces: false, !flag))
			{
			case -1367968409394252678L:
				objStreamReader.ReadToken();
				continue;
			case -1367968409394252677L:
				objStreamReader.ReadToken();
				continue;
			case -3351804022671249613L:
				multiplier = objStreamReader.ReadTokenAsFloat();
				continue;
			case -1367968409394153541L:
				objStreamReader.ReadToken();
				continue;
			case -3351804022671249592L:
				objStreamReader.ReadToken();
				continue;
			case -1367968409393333037L:
				switch (objStreamReader.ReadToken())
				{
				case 1081989810475739268L:
					objTexture.WrapModeU = TextureWrapMode.Clamp;
					objTexture.WrapModeV = TextureWrapMode.Clamp;
					break;
				case -3351804022671186070L:
					objTexture.WrapModeU = TextureWrapMode.Repeat;
					objTexture.WrapModeV = TextureWrapMode.Repeat;
					break;
				}
				continue;
			case -4898812188256917460L:
				objStreamReader.ReadToken();
				continue;
			case -3351804022671249272L:
				objStreamReader.ReadToken();
				objStreamReader.ReadToken();
				continue;
			case 1081989810475737223L:
			{
				float x2 = objStreamReader.ReadTokenAsFloat();
				float y2 = objStreamReader.ReadTokenAsFloat();
				objStreamReader.ReadTokenAsFloat();
				objTexture.Offset = new Vector2(x2, y2);
				continue;
			}
			case 1081989810475737227L:
			{
				float x = objStreamReader.ReadTokenAsFloat();
				float y = objStreamReader.ReadTokenAsFloat();
				objStreamReader.ReadTokenAsFloat();
				objTexture.Tiling = new Vector2(x, y);
				continue;
			}
			case 1081989810475737228L:
				objStreamReader.ReadTokenAsFloat();
				objStreamReader.ReadTokenAsFloat();
				objStreamReader.ReadTokenAsFloat();
				continue;
			case -5513532543293300223L:
				objStreamReader.ReadToken();
				continue;
			case 0L:
			{
				if (string.IsNullOrWhiteSpace(objTexture.Filename))
				{
					objTexture.Filename = string.Format("{0}{1}", "default", ++_unnamedTextureCount);
				}
				if (_textures.TryGetValue(objTexture.Filename, out var value))
				{
					return (ObjTexture)value;
				}
				_textures.Add(objTexture.Filename, objTexture);
				return objTexture;
			}
			}
			if (flag && objStreamReader.TokenStartsWith("-"))
			{
				objStreamReader.ReadToken();
				if (_reader.AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.Log($"Unknown map argument at row {objStreamReader.Line} and col {objStreamReader.Column}");
				}
			}
			else
			{
				objTexture.Filename = objStreamReader.GetTokenAsString();
				flag = true;
			}
		}
	}
}
