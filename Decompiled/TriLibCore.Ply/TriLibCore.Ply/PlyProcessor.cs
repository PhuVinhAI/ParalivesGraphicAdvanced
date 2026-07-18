using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LibTessDotNet;
using TriLibCore.General;
using TriLibCore.Geometries;
using TriLibCore.Interfaces;
using TriLibCore.Ply.Reader;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Ply;

public class PlyProcessor
{
	private const int VerticesCapacity = 8;

	private const int GeometriesCapacity = 8;

	private PlyReader _reader;

	private SinglyLinkedList<Vector3> _allVertices;

	private SinglyLinkedList<Vector3> _allNormals;

	private SinglyLinkedList<Color> _allColors;

	private SinglyLinkedList<Vector2> _allUVs;

	public IRootModel Process(PlyReader plyReader, Stream stream)
	{
		_allVertices = new SinglyLinkedList<Vector3>();
		_allNormals = new SinglyLinkedList<Vector3>();
		_allColors = new SinglyLinkedList<Color>();
		_allUVs = new SinglyLinkedList<Vector2>();
		_reader = plyReader;
		Dictionary<string, PlyElement> dictionary = new Dictionary<string, PlyElement>();
		List<List<PlyValue>> lists = new List<List<PlyValue>>();
		PlyElement plyElement = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		PlyTexture plyTexture = null;
		List<ITexture> list = new List<ITexture>();
		bool flag4 = false;
		bool flag5 = false;
		PlyStreamReader plyStreamReader = new PlyStreamReader(stream);
		while (!plyStreamReader.EndOfStream && !flag2)
		{
			string text = plyStreamReader.ReadToken(required: false);
			switch (text)
			{
			case "ply":
				flag = true;
				continue;
			case "end_header":
				if (!flag)
				{
					throw new Exception("Expected: ply.");
				}
				plyStreamReader.ReadToken(required: false);
				flag2 = true;
				continue;
			case "format":
			{
				string text2 = plyStreamReader.ReadToken();
				flag4 = text2 == "binary_little_endian";
				flag5 = text2 == "binary_big_endian";
				plyStreamReader.ReadToken();
				continue;
			}
			case "element":
			{
				string key3 = plyStreamReader.ReadToken();
				int count = Convert.ToInt32(plyStreamReader.ReadToken());
				plyElement = new PlyElement
				{
					Count = count
				};
				dictionary.Add(key3, plyElement);
				continue;
			}
			case "property":
			{
				if (plyElement == null)
				{
					throw new Exception("Expected: element.");
				}
				PlyPropertyType propertyType = GetPropertyType(plyStreamReader);
				if (propertyType == PlyPropertyType.List)
				{
					PlyPropertyType propertyType2 = GetPropertyType(plyStreamReader);
					PlyPropertyType propertyType3 = GetPropertyType(plyStreamReader);
					string key = plyStreamReader.ReadToken();
					PlyListProperty value = new PlyListProperty
					{
						Type = propertyType,
						CounterType = propertyType2,
						ItemType = propertyType3,
						Offset = plyElement.Properties.Count
					};
					plyElement.Properties.Add(key, value);
				}
				else
				{
					string key2 = plyStreamReader.ReadToken();
					PlyProperty value2 = new PlyProperty
					{
						Type = propertyType,
						Offset = plyElement.Properties.Count
					};
					plyElement.Properties.Add(key2, value2);
				}
				continue;
			}
			case "comment":
				while (text != null)
				{
					text = plyStreamReader.ReadToken(required: false);
					if (flag3)
					{
						plyTexture = new PlyTexture();
						plyTexture.Filename = text;
						flag3 = false;
						list.Add(plyTexture);
					}
					else if (text == "TextureFile")
					{
						flag3 = true;
					}
				}
				continue;
			}
			while (text != null)
			{
				text = plyStreamReader.ReadToken(required: false);
			}
		}
		plyReader.UpdateLoadingPercentage(1f);
		BinaryReader binaryReader;
		if (flag4)
		{
			binaryReader = new BinaryReader(plyStreamReader.BaseStream);
			binaryReader.BaseStream.Position = plyStreamReader.Position;
		}
		else
		{
			binaryReader = null;
		}
		BigEndianBinaryReader bigEndianBinaryReader;
		if (flag5)
		{
			bigEndianBinaryReader = new BigEndianBinaryReader(plyStreamReader.BaseStream);
			bigEndianBinaryReader.BaseStream.Position = plyStreamReader.Position;
		}
		else
		{
			bigEndianBinaryReader = null;
		}
		foreach (PlyElement value8 in dictionary.Values)
		{
			List<List<PlyValue>> list2 = new List<List<PlyValue>>(value8.Count);
			for (int i = 0; i < value8.Count; i++)
			{
				List<PlyValue> list3 = new List<PlyValue>(value8.Properties.Count);
				foreach (PlyProperty value9 in value8.Properties.Values)
				{
					PlyValue item = ReadElementData(value9, value9.Type, flag4, binaryReader, flag5, plyStreamReader, bigEndianBinaryReader, lists);
					list3.Add(item);
				}
				list2.Add(list3);
			}
			value8.Data = list2;
		}
		IList<IMaterial> list4 = null;
		if (plyReader.AssetLoaderContext.Options.ImportMaterials)
		{
			if (dictionary.TryGetValue("material", out var value3))
			{
				list4 = new IMaterial[value3.Count];
				for (int j = 0; j < value3.Count; j++)
				{
					PlyMaterial plyMaterial = new PlyMaterial();
					float r = 255f / value3.GetPropertyFloatValue("diffuse_red", j);
					float g = 255f / value3.GetPropertyFloatValue("diffuse_green", j);
					float b = 255f / value3.GetPropertyFloatValue("diffuse_blue", j);
					plyMaterial.AddProperty("diffuse", new Color(r, g, b), isTexture: false);
					float r2 = 255f / value3.GetPropertyFloatValue("specular_red", j);
					float g2 = 255f / value3.GetPropertyFloatValue("specular_green", j);
					float b2 = 255f / value3.GetPropertyFloatValue("specular_blue", j);
					plyMaterial.AddProperty("specular", new Color(r2, g2, b2), isTexture: false);
					plyMaterial.Index = j;
					foreach (KeyValuePair<string, PlyProperty> property8 in value3.Properties)
					{
						plyMaterial.AddProperty(property8.Key, value3.GetPropertyValue(property8.Key, j), isTexture: false);
					}
					if (plyTexture != null)
					{
						plyMaterial.AddProperty("diffuseTex", plyTexture, isTexture: true);
					}
					list4[j] = plyMaterial;
				}
			}
			if (list4 == null && plyTexture != null)
			{
				PlyMaterial plyMaterial2 = new PlyMaterial();
				plyMaterial2.AddProperty("diffuseTex", plyTexture, isTexture: true);
				list4 = new IMaterial[1] { plyMaterial2 };
			}
			plyReader.UpdateLoadingPercentage(1f, 1);
		}
		PlyGeometryGroup plyGeometryGroup = new PlyGeometryGroup();
		plyGeometryGroup.Setup(_reader.AssetLoaderContext, 8, 8, 8, 0);
		if (plyReader.AssetLoaderContext.Options.ImportMeshes && dictionary.TryGetValue("vertex", out var value4))
		{
			for (int k = 0; k < value4.Count; k++)
			{
				float propertyFloatValue = value4.GetPropertyFloatValue("x", k);
				float propertyFloatValue2 = value4.GetPropertyFloatValue("y", k);
				float propertyFloatValue3 = value4.GetPropertyFloatValue("z", k);
				Vector3 item2 = new Vector3(0f - propertyFloatValue, propertyFloatValue2, propertyFloatValue3) * _reader.AssetLoaderContext.Options.ScaleFactor;
				_allVertices.Add(item2);
				PlyProperty property = value4.GetProperty("nx");
				PlyProperty property2 = value4.GetProperty("ny");
				PlyProperty property3 = value4.GetProperty("nz");
				if (property != null && property2 != null && property3 != null)
				{
					float propertyFloatValue4 = value4.GetPropertyFloatValue(property, k);
					float propertyFloatValue5 = value4.GetPropertyFloatValue(property2, k);
					float propertyFloatValue6 = value4.GetPropertyFloatValue(property3, k);
					Vector3 item3 = new Vector3(propertyFloatValue4, propertyFloatValue5, propertyFloatValue6);
					_allNormals.Add(item3);
				}
				PlyProperty plyProperty = value4.GetProperty("u") ?? value4.GetProperty("s") ?? value4.GetProperty("texture_u");
				PlyProperty plyProperty2 = value4.GetProperty("v") ?? value4.GetProperty("t") ?? value4.GetProperty("texture_v");
				if (plyProperty != null && plyProperty2 != null)
				{
					float propertyFloatValue7 = value4.GetPropertyFloatValue(plyProperty, k);
					float propertyFloatValue8 = value4.GetPropertyFloatValue(plyProperty2, k);
					Vector2 item4 = new Vector2(propertyFloatValue7, propertyFloatValue8);
					_allUVs.Add(item4);
				}
				PlyProperty property4 = value4.GetProperty("red");
				PlyProperty property5 = value4.GetProperty("green");
				PlyProperty property6 = value4.GetProperty("blue");
				PlyProperty property7 = value4.GetProperty("alpha");
				if (property4 != null || property5 != null || property6 != null || property7 != null)
				{
					float num = ((property4 == null) ? 1f : value4.GetPropertyFloatValue(property4, k));
					float num2 = ((property5 == null) ? 1f : value4.GetPropertyFloatValue(property5, k));
					float num3 = ((property6 == null) ? 1f : value4.GetPropertyFloatValue(property6, k));
					float num4 = ((property7 == null) ? 1f : value4.GetPropertyFloatValue(property7, k));
					Color item5 = new Color(num / 255f, num2 / 255f, num3 / 255f, num4 / 255f);
					_allColors.Add(item5);
				}
			}
			plyReader.UpdateLoadingPercentage(1f, 2);
		}
		_allVertices.SetupFastAccess();
		_allNormals.SetupFastAccess();
		_allColors.SetupFastAccess();
		_allUVs.SetupFastAccess();
		if (plyReader.AssetLoaderContext.Options.ImportMeshes && dictionary.TryGetValue("face", out var value5))
		{
			PlyGeometry geometry = plyGeometryGroup.GetGeometry<PlyGeometry>(_reader.AssetLoaderContext, 0, isQuad: false);
			PlyGeometry plyGeometry = (_reader.AssetLoaderContext.Options.KeepQuads ? plyGeometryGroup.GetGeometry<PlyGeometry>(_reader.AssetLoaderContext, 0, isQuad: true) : null);
			for (int l = 0; l < value5.Count; l++)
			{
				PlyListProperty plyListProperty = value5.GetProperty("texcoord") as PlyListProperty;
				List<PlyValue> texCoord = ((plyListProperty == null) ? null : PlyValue.GetListValue(value5.GetListIndex(plyListProperty, l), lists));
				PlyListProperty plyListProperty2 = (value5.GetProperty("vertex_indices") ?? value5.GetProperty("vertex_index")) as PlyListProperty;
				List<PlyValue> listValue = PlyValue.GetListValue(value5.GetListIndex(plyListProperty2, l), lists);
				if (listValue.Count == 3)
				{
					for (int num5 = listValue.Count - 1; num5 >= 0; num5--)
					{
						PlyValue value6 = listValue[num5];
						AddVertex(PlyValue.GetIntValue(value6, plyListProperty2.ItemType), geometry, texCoord, num5, plyListProperty);
					}
					continue;
				}
				if (listValue.Count == 4)
				{
					if (plyGeometry != null)
					{
						AddVertex(PlyValue.GetIntValue(listValue[3], plyListProperty2.ItemType), plyGeometry, texCoord, 3, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[2], plyListProperty2.ItemType), plyGeometry, texCoord, 2, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[1], plyListProperty2.ItemType), plyGeometry, texCoord, 1, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[0], plyListProperty2.ItemType), plyGeometry, texCoord, 0, plyListProperty);
					}
					else
					{
						AddVertex(PlyValue.GetIntValue(listValue[0], plyListProperty2.ItemType), geometry, texCoord, 0, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[3], plyListProperty2.ItemType), geometry, texCoord, 3, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[2], plyListProperty2.ItemType), geometry, texCoord, 2, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[2], plyListProperty2.ItemType), geometry, texCoord, 2, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[1], plyListProperty2.ItemType), geometry, texCoord, 1, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[0], plyListProperty2.ItemType), geometry, texCoord, 0, plyListProperty);
					}
					continue;
				}
				try
				{
					ContourVertex[] array = new ContourVertex[listValue.Count];
					for (int m = 0; m < listValue.Count; m++)
					{
						PlyValue value7 = listValue[m];
						Vector3 vector = _allVertices[PlyValue.GetIntValue(value7, plyListProperty2.ItemType)];
						array[m] = new ContourVertex(new Vec3(vector.x, vector.y, vector.z), m);
					}
					Tess tess = new Tess();
					tess.AddContour(array);
					tess.Tessellate();
					for (int n = 0; n < tess.ElementCount; n++)
					{
						int num6 = n * 3;
						int data = tess.Vertices[tess.Elements[num6]].Data;
						int data2 = tess.Vertices[tess.Elements[num6 + 1]].Data;
						int data3 = tess.Vertices[tess.Elements[num6 + 2]].Data;
						AddVertex(PlyValue.GetIntValue(listValue[data3], plyListProperty2.ItemType), geometry, texCoord, data3, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[data2], plyListProperty2.ItemType), geometry, texCoord, data2, plyListProperty);
						AddVertex(PlyValue.GetIntValue(listValue[data], plyListProperty2.ItemType), geometry, texCoord, data, plyListProperty);
					}
				}
				catch (Exception arg)
				{
					if (_reader.AssetLoaderContext.Options.ShowLoadingWarnings)
					{
						Debug.Log($"Error while tesselating geometry at row {plyStreamReader.Line} and col {plyStreamReader.Column}. {arg}.");
					}
				}
			}
			plyReader.UpdateLoadingPercentage(1f, 3);
		}
		plyStreamReader.Close();
		PlyRootModel plyRootModel = new PlyRootModel();
		plyRootModel.Visibility = true;
		plyRootModel.LocalScale = Vector3.one;
		plyRootModel.LocalRotation = Quaternion.identity;
		plyRootModel.GeometryGroup = plyGeometryGroup;
		plyRootModel.AllMaterials = list4;
		plyRootModel.AllTextures = list;
		plyRootModel.AllGeometryGroups = new IGeometryGroup[1] { plyGeometryGroup };
		PlyRootModel plyRootModel2 = plyRootModel;
		if (list4 != null)
		{
			int[] array2 = new int[list4.Count];
			for (int num7 = 0; num7 < array2.Length; num7++)
			{
				array2[num7] = num7;
			}
			plyRootModel2.MaterialIndices = array2;
		}
		return plyRootModel2;
	}

	private void AddVertex(int vertexIndex, PlyGeometry geometry, List<PlyValue> texCoord, int texCoordIndex = -1, PlyProperty property = null)
	{
		Vector2 uv;
		if (texCoord != null)
		{
			float floatValue = PlyValue.GetFloatValue(texCoord[texCoordIndex * 2], property);
			float floatValue2 = PlyValue.GetFloatValue(texCoord[texCoordIndex * 2 + 1], property);
			uv = new Vector2(floatValue, floatValue2);
		}
		else
		{
			uv = ListUtils.FixIndex(vertexIndex, _allUVs);
		}
		geometry.AddVertex(_reader.AssetLoaderContext, vertexIndex, new PositionNormalColorUV1VertexData(ListUtils.FixIndex(vertexIndex, _allVertices), ListUtils.FixIndex(vertexIndex, _allNormals), default(Vector4), ListUtils.FixIndex(vertexIndex, _allColors), uv));
	}

	private static PlyValue ReadElementData(PlyProperty property, PlyPropertyType propertyType, bool littleEndian, BinaryReader binaryReader, bool bigEndian, PlyStreamReader plyStreamReader, BigEndianBinaryReader bigEndianBinaryReader, List<List<PlyValue>> lists)
	{
		PlyValue result;
		switch (propertyType)
		{
		case PlyPropertyType.Char:
			result = (littleEndian ? binaryReader.ReadSByte() : (bigEndian ? bigEndianBinaryReader.ReadSByte() : Convert.ToSByte(plyStreamReader.ReadValidToken())));
			break;
		case PlyPropertyType.UChar:
			result = (littleEndian ? binaryReader.ReadByte() : (bigEndian ? bigEndianBinaryReader.ReadByte() : Convert.ToByte(plyStreamReader.ReadValidToken())));
			break;
		case PlyPropertyType.Short:
			result = (littleEndian ? binaryReader.ReadInt16() : (bigEndian ? bigEndianBinaryReader.ReadInt16() : Convert.ToInt16(plyStreamReader.ReadValidToken())));
			break;
		case PlyPropertyType.UShort:
			result = (littleEndian ? binaryReader.ReadUInt16() : (bigEndian ? bigEndianBinaryReader.ReadUInt16() : Convert.ToUInt16(plyStreamReader.ReadValidToken())));
			break;
		case PlyPropertyType.Int:
			result = (littleEndian ? binaryReader.ReadInt32() : (bigEndian ? bigEndianBinaryReader.ReadInt32() : Convert.ToInt32(plyStreamReader.ReadValidToken())));
			break;
		case PlyPropertyType.UInt:
			result = (littleEndian ? binaryReader.ReadUInt32() : (bigEndian ? bigEndianBinaryReader.ReadUInt32() : Convert.ToUInt32(plyStreamReader.ReadValidToken())));
			break;
		case PlyPropertyType.Float:
			result = (littleEndian ? binaryReader.ReadSingle() : (bigEndian ? bigEndianBinaryReader.ReadSingle() : Convert.ToSingle(plyStreamReader.ReadValidToken(), CultureInfo.InvariantCulture)));
			break;
		case PlyPropertyType.Double:
			result = (littleEndian ? binaryReader.ReadDouble() : (bigEndian ? bigEndianBinaryReader.ReadDouble() : Convert.ToDouble(plyStreamReader.ReadValidToken(), CultureInfo.InvariantCulture)));
			break;
		case PlyPropertyType.List:
		{
			PlyListProperty plyListProperty = (PlyListProperty)property;
			int intValue = PlyValue.GetIntValue(ReadElementData(property, plyListProperty.CounterType, littleEndian, binaryReader, bigEndian, plyStreamReader, bigEndianBinaryReader, lists), plyListProperty.CounterType);
			List<PlyValue> list = new List<PlyValue>(intValue);
			for (int i = 0; i < intValue; i++)
			{
				PlyValue item = ReadElementData(property, plyListProperty.ItemType, littleEndian, binaryReader, bigEndian, plyStreamReader, bigEndianBinaryReader, lists);
				list.Add(item);
			}
			result = lists.Count;
			lists.Add(list);
			break;
		}
		default:
			result = PlyValue.Unknown;
			break;
		}
		return result;
	}

	private static long DataSize(PlyPropertyType valueType)
	{
		switch (valueType)
		{
		case PlyPropertyType.Char:
		case PlyPropertyType.UChar:
			return 1L;
		case PlyPropertyType.Short:
		case PlyPropertyType.UShort:
			return 2L;
		case PlyPropertyType.Int:
		case PlyPropertyType.UInt:
		case PlyPropertyType.Float:
			return 4L;
		case PlyPropertyType.Double:
			return 8L;
		case PlyPropertyType.List:
			return 4L;
		default:
			return 0L;
		}
	}

	private static PlyPropertyType GetPropertyType(PlyStreamReader plyStreamReader)
	{
		switch (plyStreamReader.ReadToken())
		{
		case "int8":
		case "char":
			return PlyPropertyType.Char;
		case "uint8":
		case "uchar":
			return PlyPropertyType.UChar;
		case "int16":
		case "short":
			return PlyPropertyType.Short;
		case "uint16":
		case "ushort":
			return PlyPropertyType.UShort;
		case "int32":
		case "int":
			return PlyPropertyType.Int;
		case "uint32":
		case "uint":
			return PlyPropertyType.UInt;
		case "float":
		case "float32":
			return PlyPropertyType.Float;
		case "double":
		case "float64":
			return PlyPropertyType.Double;
		case "list":
			return PlyPropertyType.List;
		default:
			return PlyPropertyType.Custom;
		}
	}
}
