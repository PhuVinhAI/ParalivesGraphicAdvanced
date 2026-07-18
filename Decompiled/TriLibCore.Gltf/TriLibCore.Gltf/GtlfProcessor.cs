using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using TriLibCore.Extensions;
using TriLibCore.General;
using TriLibCore.Geometries;
using TriLibCore.Gltf.Reader;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Gltf;

public class GtlfProcessor
{
	private const int VerticesCapacity = 8;

	private const int GeometriesCapacity = 8;

	private const int BonesCapacity = 32;

	private readonly GltfReader _reader;

	private byte[][] _buffersData;

	private IAnimation[] _animations;

	private IMaterial[] _materials;

	private IList<ITexture> _textures;

	private IGeometryGroup[] _geometryGroups;

	private Dictionary<int, GltfModel> _models;

	private Dictionary<int, Matrix4x4>[] _skins;

	private IList<ICamera> _cameras;

	private IList<ILight> _lights;

	private Stream _stream;

	private JArray buffers;

	private JArray textures;

	private JArray images;

	private JArray samplers;

	private JArray materials;

	private JArray accessors;

	private JArray bufferViews;

	private JArray scenes;

	private JArray nodes;

	private JArray skins;

	private JArray animations;

	private JArray meshes;

	private JArray cameras;

	private JArray lights;

	private bool _quantitized;

	private bool _usesDraco;

	private bool _usesLights;

	private const uint GLTFHEADER = 1179937895u;

	private const uint GLTFVERSION2 = 2u;

	private const uint CHUNKJSON = 1313821514u;

	private const uint CHUNKBIN = 5130562u;

	private const string EMBEDDEDOCTETSTREAM = "data:application/octet-stream;base64,";

	private const string EMBEDDEDGLTFBUFFER = "data:application/gltf-buffer;base64,";

	private const string EMBEDDEDPNG = "data:image/png;base64,";

	private const string EMBEDDEDJPEG = "data:image/jpeg;base64,";

	private const int POINTS = 0;

	private const int LINES = 1;

	private const int LINE_LOOP = 2;

	private const int LINE_STRIP = 3;

	private const int TRIANGLES = 4;

	private const int TRIANGLE_STRIP = 5;

	private const int TRIANGLE_FAN = 6;

	private const int BYTE = 5120;

	private const int UNSIGNED_BYTE = 5121;

	private const int SHORT = 5122;

	private const int UNSIGNED_SHORT = 5123;

	private const int UNSIGNED_INT = 5125;

	private const int FLOAT = 5126;

	private const int CLAMP_TO_EDGE = 33071;

	private const int MIRRORED_REPEAT = 33648;

	private const int REPEAT = 10497;

	private const int SCALAR = 1;

	private const int VEC2 = 2;

	private const int VEC3 = 3;

	private const int VEC4 = 4;

	private const int MAT2 = 5;

	private const int MAT3 = 6;

	private const int MAT4 = 7;

	private const int LINEAR = 1;

	private const int STEP = 2;

	private const int CUBICSPLINE = 3;

	private const int TRANSLATION = 1;

	private const int ROTATION = 2;

	private const int SCALE = 3;

	private const int WEIGHTS = 4;

	public GtlfProcessor(GltfReader reader)
	{
		_reader = reader;
	}

	public IRootModel ParseModel(Stream stream)
	{
		_stream = stream;
		JObject token = LoadModel(stream);
		_reader.UpdateLoadingPercentage(1f);
		if (token.TryGetToken<JArray>("buffers", out buffers))
		{
			_buffersData = new byte[buffers.Count][];
			for (int i = 0; i < buffers.Count; i++)
			{
				_buffersData[i] = LoadBinaryBuffer(buffers, i, ExternalReferenceSolver);
			}
			_reader.UpdateLoadingPercentage(1f, 1);
		}
		if (token.TryGetToken<JArray>("extensionsRequired", out var value))
		{
			foreach (JToken item2 in value)
			{
				switch (item2.Value<string>())
				{
				case "KHR_mesh_quantization":
					_quantitized = true;
					break;
				case "KHR_draco_mesh_compression":
					_usesDraco = true;
					break;
				case "KHR_lights_punctual":
					_usesLights = true;
					break;
				}
			}
		}
		nodes = token.GetToken<JArray>("nodes");
		accessors = token.GetToken<JArray>("accessors");
		bufferViews = token.GetToken<JArray>("bufferViews");
		textures = token.GetToken<JArray>("textures");
		images = token.GetToken<JArray>("images");
		samplers = token.GetToken<JArray>("samplers");
		if (_reader.AssetLoaderContext.Options.ImportTextures && textures != null && images != null)
		{
			_textures = new List<ITexture>(textures.Count);
			for (int j = 0; j < textures.Count; j++)
			{
				GltfTexture item = ConvertTexture(j);
				_textures.Add(item);
			}
			_reader.UpdateLoadingPercentage(1f, 2);
		}
		if (_reader.AssetLoaderContext.Options.ImportMaterials && token.TryGetToken<JArray>("materials", out materials))
		{
			_materials = new IMaterial[materials.Count];
			for (int k = 0; k < materials.Count; k++)
			{
				GltfMaterial gltfMaterial = ConvertMaterial(k);
				_materials[k] = gltfMaterial;
			}
			_reader.UpdateLoadingPercentage(1f, 3);
		}
		if (_reader.AssetLoaderContext.Options.ImportMeshes && token.TryGetToken<JArray>("meshes", out meshes))
		{
			_geometryGroups = new IGeometryGroup[meshes.Count];
			for (int l = 0; l < meshes.Count; l++)
			{
				IGeometryGroup geometryGroup = ConvertGeometryGroup(l);
				_geometryGroups[l] = geometryGroup;
			}
			_reader.UpdateLoadingPercentage(1f, 4);
		}
		if (_reader.AssetLoaderContext.Options.ImportCameras && token.TryGetToken<JArray>("cameras", out cameras))
		{
			_cameras = new List<ICamera>(cameras.Count);
		}
		if (_reader.AssetLoaderContext.Options.ImportLights && token.TryGetToken<JObject>("extensions", out var value2) && value2.TryGetToken<JObject>("KHR_lights_punctual", out var value3) && value3.TryGetToken<JArray>("lights", out lights))
		{
			_lights = new List<ILight>(lights.Count);
		}
		GltfRootModel gltfRootModel = new GltfRootModel
		{
			Visibility = true
		};
		if (token.TryGetToken<JArray>("scenes", out scenes))
		{
			_models = new Dictionary<int, GltfModel>();
			gltfRootModel.Children = new IModel[scenes.Count];
			for (int m = 0; m < scenes.Count; m++)
			{
				GltfModel value4 = ConvertScene(m);
				gltfRootModel.Children[m] = value4;
			}
			_reader.UpdateLoadingPercentage(1f, 5);
		}
		if (_reader.AssetLoaderContext.Options.AnimationType != AnimationType.None && token.TryGetToken<JArray>("skins", out skins))
		{
			_skins = new Dictionary<int, Matrix4x4>[skins.Count];
			for (int n = 0; n < skins.Count; n++)
			{
				Dictionary<int, Matrix4x4> dictionary = ConvertBindPoses(n);
				_skins[n] = dictionary;
			}
			_reader.UpdateLoadingPercentage(1f, 6);
		}
		if (scenes != null && nodes != null)
		{
			for (int num = 0; num < nodes.Count; num++)
			{
				PostProcessGltfModel(num);
			}
			_reader.UpdateLoadingPercentage(1f, 7);
		}
		if (_reader.AssetLoaderContext.Options.AnimationType != AnimationType.None && token.TryGetToken<JArray>("animations", out animations))
		{
			_animations = new IAnimation[animations.Count];
			for (int num2 = 0; num2 < animations.Count; num2++)
			{
				GltfAnimation gltfAnimation = ConvertAnimation(num2);
				_animations[num2] = gltfAnimation;
			}
			_reader.UpdateLoadingPercentage(1f, 8);
		}
		_stream.Close();
		gltfRootModel.AllAnimations = _animations;
		gltfRootModel.AllMaterials = _materials;
		gltfRootModel.AllTextures = _textures;
		gltfRootModel.AllGeometryGroups = _geometryGroups;
		gltfRootModel.AllModels = _models.Values.ToArray();
		gltfRootModel.AllCameras = _cameras;
		gltfRootModel.AllLights = _lights;
		if (_quantitized)
		{
			gltfRootModel.LocalScale = new Vector3(100f, 100f, 100f);
		}
		return gltfRootModel;
	}

	private Dictionary<int, Matrix4x4> ConvertBindPoses(int skinIndex)
	{
		JToken token = skins[skinIndex];
		if (token.TryGetToken<JArray>("joints", out var value))
		{
			Dictionary<int, Matrix4x4> dictionary = new Dictionary<int, Matrix4x4>();
			IList<Matrix4x4> list;
			if (token.TryGetValue<int>("inverseBindMatrices", out var value2))
			{
				JObject accessor = (JObject)accessors[value2];
				list = ConvertAccessorDataMatrix4x4(accessor, convertHand: true);
			}
			else
			{
				list = new Matrix4x4[value.Count];
				for (int i = 0; i < list.Count; i++)
				{
					list[i] = RightHandToLeftHandConverter.ConvertMatrix(Matrix4x4.identity);
				}
			}
			for (int j = 0; j < value.Count; j++)
			{
				Matrix4x4 value3 = list[j];
				int key = value[j].Value<int>();
				dictionary[key] = value3;
			}
			return dictionary;
		}
		return null;
	}

	private void PostProcessGltfModel(int index)
	{
		JToken token = nodes[index];
		GltfModel gltfModel = _models[index];
		if (!token.TryGetValue<int>("skin", out var value) || _skins == null)
		{
			return;
		}
		Dictionary<int, Matrix4x4> obj = _skins[value];
		IModel[] array = new IModel[obj.Count];
		Matrix4x4[] array2 = new Matrix4x4[obj.Count];
		int num = 0;
		foreach (KeyValuePair<int, Matrix4x4> item in obj)
		{
			GltfModel gltfModel2 = _models[item.Key];
			gltfModel2.IsBone = true;
			array[num] = gltfModel2;
			array2[num] = item.Value;
			num++;
		}
		gltfModel.Bones = array;
		gltfModel.BindPoses = array2;
	}

	private GltfModel ConvertScene(int i)
	{
		JToken token = scenes[i];
		GltfModel gltfModel = new GltfModel();
		gltfModel.Name = token.GetStringValue("name");
		if (string.IsNullOrWhiteSpace(gltfModel.Name))
		{
			gltfModel.Name = "Scene";
		}
		gltfModel.LocalScale = Vector3.one;
		gltfModel.Visibility = true;
		if (token.TryGetToken<JArray>("nodes", out var value))
		{
			gltfModel.Children = new IModel[value.Count];
			for (int j = 0; j < value.Count; j++)
			{
				int nodeIndex = value[j].Value<int>();
				gltfModel.Children[j] = ConvertModel(null, nodeIndex);
			}
		}
		return gltfModel;
	}

	private IModel ConvertModel(IModel parent, int nodeIndex)
	{
		JToken token = nodes[nodeIndex];
		int value = 0;
		int value2 = 0;
		bool flag = _reader.AssetLoaderContext.Options.ImportCameras && token.TryGetValue<int>("camera", out value);
		JToken value3;
		JToken value4;
		bool flag2 = _reader.AssetLoaderContext.Options.ImportLights && token.TryGetToken<JToken>("extensions", out value3) && value3.TryGetToken<JToken>("KHR_lights_punctual", out value4) && value4.TryGetValue<int>("light", out value2);
		Matrix4x4 value5 = ((!token.TryGetToken<JArray>("matrix", out var value6)) ? Matrix4x4.TRS(token.TryGetToken<JArray>("translation", out var value7) ? ConvertVector3(value7) : Vector3.zero, token.TryGetToken<JArray>("rotation", out var value8) ? ConvertRotation(value8) : Quaternion.identity, token.TryGetToken<JArray>("scale", out var value9) ? ConvertVector3(value9) : Vector3.one) : ConvertMatrix(value6));
		value5 = RightHandToLeftHandConverter.ConvertMatrix(value5);
		Vector3 localPosition = TransformVector(value5.GetMatrixPosition());
		Quaternion matrixRotation = value5.GetMatrixRotation();
		if (flag || flag2)
		{
			matrixRotation *= Quaternion.Euler(0f, 180f, 0f);
		}
		Vector3 matrixScale = value5.GetMatrixScale();
		GltfModel gltfModel = (flag ? new GltfCamera() : (flag2 ? new GltfLight() : new GltfModel()));
		gltfModel.Name = token.GetStringValue("name");
		if (string.IsNullOrWhiteSpace(gltfModel.Name))
		{
			gltfModel.Name = (flag ? $"Camera{value}" : (flag2 ? $"Light{value2}" : "Model"));
		}
		gltfModel.LocalPosition = localPosition;
		gltfModel.LocalRotation = matrixRotation;
		gltfModel.LocalScale = matrixScale;
		gltfModel.Visibility = true;
		gltfModel.Parent = parent;
		if (_reader.AssetLoaderContext.Options.UserPropertiesMapper != null && token.TryGetToken<JObject>("extras", out var value10))
		{
			if (gltfModel.UserProperties == null)
			{
				gltfModel.UserProperties = new Dictionary<string, object>(value10.Count);
			}
			foreach (KeyValuePair<string, JToken> item in value10)
			{
				gltfModel.UserProperties.Add(item.Key, item.Value.ToString());
			}
		}
		if (token.TryGetValue<int>("mesh", out var value11) && _geometryGroups != null)
		{
			gltfModel.GeometryGroup = _geometryGroups[value11];
			Dictionary<int, IGeometry>.ValueCollection values = gltfModel.GeometryGroup.GeometriesData.Values;
			if (_materials != null && values.Count > 0)
			{
				int[] array = new int[values.Count];
				foreach (IGeometry item2 in values)
				{
					int index = item2.Index;
					int materialIndex = item2.MaterialIndex;
					if (materialIndex >= 0 && materialIndex < _materials.Length)
					{
						array[index] = materialIndex;
					}
					else
					{
						array[index] = -1;
					}
				}
				gltfModel.MaterialIndices = array;
			}
		}
		if (flag && flag2)
		{
			if (_reader.AssetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.LogWarning("TriLib can't load gLTF2 objects containing both lights and cameras.");
			}
		}
		else if (flag)
		{
			GltfCamera gltfCamera = (GltfCamera)gltfModel;
			JToken token2 = cameras[value];
			string stringValue = token2.GetStringValue("type");
			if (stringValue == "perspective")
			{
				gltfCamera.Ortographic = false;
				if (token2.TryGetToken<JObject>("perspective", out var value12))
				{
					if (value12.TryGetValue<float>("aspectRatio", out var value13))
					{
						gltfCamera.AspectRatio = value13;
					}
					if (value12.TryGetValue<float>("yfov", out var value14))
					{
						gltfCamera.FieldOfView = value14 * 57.29578f;
					}
					if (value12.TryGetValue<float>("znear", out var value15))
					{
						gltfCamera.NearClipPlane = value15 / 100f;
					}
					if (value12.TryGetValue<float>("zfar", out var value16))
					{
						gltfCamera.FarClipPlane = value16 / 100f;
					}
				}
			}
			else if (stringValue == "orthographic")
			{
				gltfCamera.Ortographic = true;
				if (token2.TryGetToken<JObject>("orthographic", out var value17))
				{
					if (value17.TryGetValue<float>("xmag", out var value18))
					{
						gltfCamera.XMag = value18;
					}
					if (value17.TryGetValue<float>("ymag", out var value19))
					{
						gltfCamera.YMag = value19;
					}
					if (value17.TryGetValue<float>("znear", out var value20))
					{
						gltfCamera.NearClipPlane = value20 / 100f;
					}
					if (value17.TryGetValue<float>("zfar", out var value21))
					{
						gltfCamera.FarClipPlane = value21 / 100f;
					}
				}
				gltfCamera.OrtographicSize = gltfCamera.XMag / gltfCamera.YMag;
			}
			_cameras.Add(gltfCamera);
		}
		else if (flag2)
		{
			GltfLight gltfLight = (GltfLight)gltfModel;
			JToken token3 = lights[value2];
			if (token3.TryGetToken<JArray>("color", out var value22))
			{
				gltfLight.Color = ConvertColor(value22);
			}
			if (token3.TryGetValue<float>("intensity", out var value23))
			{
				gltfLight.Intensity = value23;
			}
			if (token3.TryGetValue<float>("range", out var value24))
			{
				gltfLight.Range = value24;
			}
			if (token3.TryGetToken<JToken>("spot", out var value25))
			{
				if (value25.TryGetValue<float>("innerConeAngle", out var value26))
				{
					gltfLight.InnerSpotAngle = value26 * 57.29578f * 2f;
				}
				if (value25.TryGetValue<float>("outerConeAngle", out var value27))
				{
					gltfLight.OuterSpotAngle = value27 * 57.29578f * 2f;
				}
			}
			if (token3.TryGetStringValue("type", out var value28))
			{
				switch (value28)
				{
				case "directional":
					gltfLight.LightType = LightType.Directional;
					break;
				case "spot":
					gltfLight.LightType = LightType.Spot;
					break;
				case "point":
					gltfLight.LightType = LightType.Point;
					break;
				}
			}
			_lights.Add(gltfLight);
		}
		if (token.TryGetToken<JArray>("children", out var value29))
		{
			gltfModel.Children = new IModel[value29.Count];
			for (int i = 0; i < value29.Count; i++)
			{
				int nodeIndex2 = value29[i].Value<int>();
				gltfModel.Children[i] = ConvertModel(gltfModel, nodeIndex2);
			}
		}
		_models.Add(nodeIndex, gltfModel);
		return gltfModel;
	}

	private bool GetAccessorData(JObject accessor, bool rawData, int? typeOverride, int? countOverride, out int accessorType, out int accessorComponentType, out int accessorByteOffset, out int accessorCount, out int subDataCount, out int dataCount, out JArray min, out JArray max, out int calculatedStride, out bool accessorNormalized)
	{
		accessorType = typeOverride ?? ConvertAccessorType(accessor.GetStringValue("type"));
		accessorComponentType = accessor.GetValue("componentType", 5126);
		accessorByteOffset = GltfInterface.GetValue(accessor, "byteOffset", 0);
		accessorCount = countOverride ?? GltfInterface.GetValue(accessor, "count", 0);
		subDataCount = GetAccessorSubDataCount(accessorType);
		dataCount = (rawData ? (accessorCount * subDataCount) : accessorCount);
		accessor.TryGetToken<JArray>("min", out min);
		accessor.TryGetToken<JArray>("max", out max);
		calculatedStride = CalculateStride(accessorComponentType, accessorType);
		accessorNormalized = accessor.GetValue("normalized", defaultValue: false);
		if (dataCount == 0)
		{
			return false;
		}
		return true;
	}

	private void GetBufferViewData(int bufferViewIndex, int accessorByteOffset, out byte[] bufferData, out int index, out int bufferViewByteStride, out int bufferViewByteOffset)
	{
		JToken token = bufferViews[bufferViewIndex];
		token.TryGetValue<int>("byteStride", out bufferViewByteStride);
		token.TryGetValue<int>("byteOffset", out bufferViewByteOffset);
		bufferData = _buffersData[token.GetValue("buffer", 0)];
		index = accessorByteOffset + bufferViewByteOffset;
	}

	private IList<float> ConvertAccessorDataFloat(JObject accessor, bool rawData = false, int? typeOverride = null, int? countOverride = null)
	{
		if (!GetAccessorData(accessor, rawData, typeOverride, countOverride, out var accessorType, out var accessorComponentType, out var accessorByteOffset, out var accessorCount, out var subDataCount, out var dataCount, out var min, out var max, out var calculatedStride, out var accessorNormalized))
		{
			return null;
		}
		List<float> list = new List<float>(dataCount);
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		if (accessor.TryGetValue<int>("bufferView", out var value))
		{
			if (accessor.TryGetToken<JObject>("sparse", out var value2))
			{
				int value3 = GltfInterface.GetValue(value2, "count", 0);
				IList<int> list2 = ConvertAccessorDataInt(value2.GetToken<JObject>("indices"), 1, value3);
				IList<float> list3 = ConvertAccessorDataFloat(value2.GetToken<JObject>("values"), rawData: false, accessorType, value3);
				for (int i = 0; i < list2.Count; i++)
				{
					dictionary[list2[i]] = list3[i];
				}
			}
			GetBufferViewData(value, accessorByteOffset, out var bufferData, out var index, out var bufferViewByteStride, out var _);
			if (rawData)
			{
				for (int j = 0; j < accessorCount; j++)
				{
					int num = index;
					for (int k = 0; k < subDataCount; k++)
					{
						float value4;
						float item = (dictionary.TryGetValue(j, out value4) ? value4 : ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, k));
						list.Add(item);
					}
					int num2 = ((bufferViewByteStride != 0) ? bufferViewByteStride : calculatedStride);
					index += num2 - (index - num);
				}
			}
			else
			{
				for (int l = 0; l < accessorCount; l++)
				{
					int num3 = index;
					if (accessorType == 1)
					{
						float value5;
						float num4 = (dictionary.TryGetValue(l, out value5) ? value5 : ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0));
						if (min != null || max != null)
						{
							num4 = ClampValueFloat(num4, min, max, 0, accessorComponentType, accessorNormalized);
						}
						list.Add(num4);
					}
					int num5 = ((bufferViewByteStride != 0) ? bufferViewByteStride : calculatedStride);
					index += num5 - (index - num3);
				}
			}
		}
		return list;
	}

	private IList<int> ConvertAccessorDataInt(JObject accessor, int? typeOverride = null, int? countOverride = null)
	{
		if (!GetAccessorData(accessor, rawData: false, typeOverride, countOverride, out var accessorType, out var accessorComponentType, out var accessorByteOffset, out var accessorCount, out var _, out var dataCount, out var min, out var max, out var _, out var _))
		{
			return null;
		}
		List<int> list = new List<int>(dataCount);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (accessor.TryGetValue<int>("bufferView", out var value))
		{
			if (accessor.TryGetToken<JObject>("sparse", out var value2))
			{
				int value3 = GltfInterface.GetValue(value2, "count", 0);
				IList<int> list2 = ConvertAccessorDataInt(value2.GetToken<JObject>("indices"), 1, value3);
				IList<int> list3 = ConvertAccessorDataInt(value2.GetToken<JObject>("values"), accessorType, value3);
				for (int i = 0; i < list2.Count; i++)
				{
					dictionary[list2[i]] = list3[i];
				}
			}
			GetBufferViewData(value, accessorByteOffset, out var bufferData, out var index, out var bufferViewByteStride, out var _);
			for (int j = 0; j < accessorCount; j++)
			{
				int num = index;
				int value4;
				int num2 = (dictionary.TryGetValue(j, out value4) ? value4 : ReadAccessorElementInt(bufferData, accessorComponentType, ref index, 0));
				if (min != null || max != null)
				{
					num2 = ClampValueInt(num2, min, max, 0);
				}
				list.Add(num2);
				if (bufferViewByteStride != 0)
				{
					index += bufferViewByteStride - (index - num);
				}
			}
		}
		return list;
	}

	private IList<Color> ConvertAccessorDataColor(JObject accessor, int? typeOverride = null, int? countOverride = null)
	{
		if (!GetAccessorData(accessor, rawData: false, typeOverride, countOverride, out var accessorType, out var accessorComponentType, out var accessorByteOffset, out var accessorCount, out var _, out var dataCount, out var min, out var max, out var calculatedStride, out var accessorNormalized))
		{
			return null;
		}
		List<Color> list = new List<Color>(dataCount);
		Dictionary<int, Color> dictionary = new Dictionary<int, Color>();
		if (accessor.TryGetValue<int>("bufferView", out var value))
		{
			if (accessor.TryGetToken<JObject>("sparse", out var value2))
			{
				int value3 = GltfInterface.GetValue(value2, "count", 0);
				IList<int> list2 = ConvertAccessorDataInt(value2.GetToken<JObject>("indices"), 1, value3);
				IList<Color> list3 = ConvertAccessorDataColor(value2.GetToken<JObject>("values"), accessorType, value3);
				for (int i = 0; i < list2.Count; i++)
				{
					dictionary[list2[i]] = list3[i];
				}
			}
			GetBufferViewData(value, accessorByteOffset, out var bufferData, out var index, out var bufferViewByteStride, out var _);
			for (int j = 0; j < accessorCount; j++)
			{
				int num = index;
				switch (accessorType)
				{
				case 2:
				{
					Vector2 vector2;
					if (dictionary.TryGetValue(j, out var value5))
					{
						vector2 = new Vector2(value5.r, value5.g);
					}
					else
					{
						float x2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						vector2 = new Vector2(x2, y2);
					}
					if (min != null || max != null)
					{
						vector2.x = ClampValueFloat(vector2.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector2.y = ClampValueFloat(vector2.y, min, max, 1, accessorComponentType, accessorNormalized);
					}
					list.Add(new Color(vector2.x, vector2.y, 0f));
					break;
				}
				case 3:
				{
					Vector3 vector3;
					if (dictionary.TryGetValue(j, out var value6))
					{
						vector3 = new Vector3(value6.r, value6.g, value6.b);
					}
					else
					{
						float x3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float z2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						vector3 = new Vector3(x3, y3, z2);
					}
					if (min != null || max != null)
					{
						vector3.x = ClampValueFloat(vector3.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector3.y = ClampValueFloat(vector3.y, min, max, 1, accessorComponentType, accessorNormalized);
						vector3.z = ClampValueFloat(vector3.z, min, max, 2, accessorComponentType, accessorNormalized);
					}
					list.Add(new Color(vector3.x, vector3.y, vector3.z));
					break;
				}
				case 4:
				{
					Vector4 vector;
					if (dictionary.TryGetValue(j, out var value4))
					{
						vector = value4;
					}
					else
					{
						float x = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float z = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						float w = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 3);
						vector = new Vector4(x, y, z, w);
					}
					if (min != null || max != null)
					{
						vector.x = ClampValueFloat(vector.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector.y = ClampValueFloat(vector.y, min, max, 1, accessorComponentType, accessorNormalized);
						vector.z = ClampValueFloat(vector.z, min, max, 2, accessorComponentType, accessorNormalized);
						vector.w = ClampValueFloat(vector.w, min, max, 3, accessorComponentType, accessorNormalized);
					}
					list.Add(vector);
					break;
				}
				}
				int num2 = ((bufferViewByteStride != 0) ? bufferViewByteStride : calculatedStride);
				index += num2 - (index - num);
			}
		}
		return list;
	}

	private IList<Vector2> ConvertAccessorDataVector2(JObject accessor, bool isUV = false, int? typeOverride = null, int? countOverride = null)
	{
		if (!GetAccessorData(accessor, rawData: false, typeOverride, countOverride, out var accessorType, out var accessorComponentType, out var accessorByteOffset, out var accessorCount, out var _, out var dataCount, out var min, out var max, out var calculatedStride, out var accessorNormalized))
		{
			return null;
		}
		List<Vector2> list = new List<Vector2>(dataCount);
		Dictionary<int, Vector2> dictionary = new Dictionary<int, Vector2>();
		if (accessor.TryGetValue<int>("bufferView", out var value))
		{
			if (accessor.TryGetToken<JObject>("sparse", out var value2))
			{
				int value3 = GltfInterface.GetValue(value2, "count", 0);
				IList<int> list2 = ConvertAccessorDataInt(value2.GetToken<JObject>("indices"), 1, value3);
				IList<Vector2> list3 = ConvertAccessorDataVector2(value2.GetToken<JObject>("values"), isUV: false, accessorType, value3);
				for (int i = 0; i < list2.Count; i++)
				{
					dictionary[list2[i]] = list3[i];
				}
			}
			GetBufferViewData(value, accessorByteOffset, out var bufferData, out var index, out var bufferViewByteStride, out var _);
			for (int j = 0; j < accessorCount; j++)
			{
				int num = index;
				switch (accessorType)
				{
				case 2:
				{
					Vector2 item;
					if (dictionary.TryGetValue(j, out var value5))
					{
						item = value5;
					}
					else
					{
						float x2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						item = new Vector2(x2, y2);
					}
					if (min != null || max != null)
					{
						item.x = ClampValueFloat(item.x, min, max, 0, accessorComponentType, accessorNormalized);
						item.y = ClampValueFloat(item.y, min, max, 1, accessorComponentType, accessorNormalized);
					}
					if (isUV)
					{
						item.y = 1f - item.y;
					}
					list.Add(item);
					break;
				}
				case 3:
				{
					Vector3 vector2;
					if (dictionary.TryGetValue(j, out var value6))
					{
						vector2 = value6;
					}
					else
					{
						float x3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float z2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						vector2 = new Vector3(x3, y3, z2);
					}
					if (min != null || max != null)
					{
						vector2.x = ClampValueFloat(vector2.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector2.y = ClampValueFloat(vector2.y, min, max, 1, accessorComponentType, accessorNormalized);
						vector2.z = ClampValueFloat(vector2.z, min, max, 2, accessorComponentType, accessorNormalized);
					}
					list.Add(vector2);
					break;
				}
				case 4:
				{
					Vector4 vector;
					if (dictionary.TryGetValue(j, out var value4))
					{
						vector = value4;
					}
					else
					{
						float x = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float z = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						float w = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 3);
						vector = new Vector4(x, y, z, w);
					}
					if (min != null || max != null)
					{
						vector.x = ClampValueFloat(vector.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector.y = ClampValueFloat(vector.y, min, max, 1, accessorComponentType, accessorNormalized);
						vector.z = ClampValueFloat(vector.z, min, max, 2, accessorComponentType, accessorNormalized);
						vector.w = ClampValueFloat(vector.w, min, max, 3, accessorComponentType, accessorNormalized);
					}
					list.Add(vector);
					break;
				}
				}
				int num2 = ((bufferViewByteStride != 0) ? bufferViewByteStride : calculatedStride);
				index += num2 - (index - num);
			}
		}
		return list;
	}

	private IList<Vector3> ConvertAccessorDataVector3(JObject accessor, bool convertHand = false, bool scale = false, int? typeOverride = null, int? countOverride = null)
	{
		if (!GetAccessorData(accessor, rawData: false, typeOverride, countOverride, out var accessorType, out var accessorComponentType, out var accessorByteOffset, out var accessorCount, out var _, out var dataCount, out var min, out var max, out var calculatedStride, out var accessorNormalized))
		{
			return null;
		}
		List<Vector3> list = new List<Vector3>(dataCount);
		Dictionary<int, Vector3> dictionary = new Dictionary<int, Vector3>();
		if (accessor.TryGetValue<int>("bufferView", out var value))
		{
			if (accessor.TryGetToken<JObject>("sparse", out var value2))
			{
				int value3 = GltfInterface.GetValue(value2, "count", 0);
				IList<int> list2 = ConvertAccessorDataInt(value2.GetToken<JObject>("indices"), 1, value3);
				IList<Vector3> list3 = ConvertAccessorDataVector3(value2.GetToken<JObject>("values"), convertHand: false, scale: false, accessorType, value3);
				for (int i = 0; i < list2.Count; i++)
				{
					dictionary[list2[i]] = list3[i];
				}
			}
			GetBufferViewData(value, accessorByteOffset, out var bufferData, out var index, out var bufferViewByteStride, out var _);
			for (int j = 0; j < accessorCount; j++)
			{
				int num = index;
				switch (accessorType)
				{
				case 2:
				{
					Vector2 vector3;
					if (dictionary.TryGetValue(j, out var value6))
					{
						vector3 = value6;
					}
					else
					{
						float x3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						vector3 = new Vector2(x3, y3);
					}
					if (min != null || max != null)
					{
						vector3.x = ClampValueFloat(vector3.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector3.y = ClampValueFloat(vector3.y, min, max, 1, accessorComponentType, accessorNormalized);
					}
					list.Add(vector3);
					break;
				}
				case 3:
				{
					Vector3 vector2;
					if (dictionary.TryGetValue(j, out var value5))
					{
						vector2 = value5;
					}
					else
					{
						float x2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float z2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						vector2 = new Vector3(x2, y2, z2);
					}
					if (min != null || max != null)
					{
						vector2.x = ClampValueFloat(vector2.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector2.y = ClampValueFloat(vector2.y, min, max, 1, accessorComponentType, accessorNormalized);
						vector2.z = ClampValueFloat(vector2.z, min, max, 2, accessorComponentType, accessorNormalized);
					}
					if (convertHand)
					{
						vector2 = RightHandToLeftHandConverter.ConvertVector(vector2);
					}
					if (scale)
					{
						float scaleFactor = _reader.AssetLoaderContext.Options.ScaleFactor;
						vector2 *= scaleFactor;
					}
					list.Add(vector2);
					break;
				}
				case 4:
				{
					Vector4 vector;
					if (dictionary.TryGetValue(j, out var value4))
					{
						vector = value4;
					}
					else
					{
						float x = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float z = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						float w = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 3);
						vector = new Vector4(x, y, z, w);
					}
					if (min != null || max != null)
					{
						vector.x = ClampValueFloat(vector.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector.y = ClampValueFloat(vector.y, min, max, 1, accessorComponentType, accessorNormalized);
						vector.z = ClampValueFloat(vector.z, min, max, 2, accessorComponentType, accessorNormalized);
						vector.w = ClampValueFloat(vector.w, min, max, 3, accessorComponentType, accessorNormalized);
					}
					if (convertHand)
					{
						vector = RightHandToLeftHandConverter.ConvertRotation(vector);
					}
					list.Add(vector);
					break;
				}
				}
				int num2 = ((bufferViewByteStride != 0) ? bufferViewByteStride : calculatedStride);
				index += num2 - (index - num);
			}
		}
		return list;
	}

	private IList<Vector4> ConvertAccessorDataVector4(JObject accessor, bool convertHand = false, int? typeOverride = null, int? countOverride = null)
	{
		if (!GetAccessorData(accessor, rawData: false, typeOverride, countOverride, out var accessorType, out var accessorComponentType, out var accessorByteOffset, out var accessorCount, out var _, out var dataCount, out var min, out var max, out var calculatedStride, out var accessorNormalized))
		{
			return null;
		}
		List<Vector4> list = new List<Vector4>(dataCount);
		Dictionary<int, Vector4> dictionary = new Dictionary<int, Vector4>();
		if (accessor.TryGetValue<int>("bufferView", out var value))
		{
			if (accessor.TryGetToken<JObject>("sparse", out var value2))
			{
				int value3 = GltfInterface.GetValue(value2, "count", 0);
				IList<int> list2 = ConvertAccessorDataInt(value2.GetToken<JObject>("indices"), 1, value3);
				IList<Vector4> list3 = ConvertAccessorDataVector4(value2.GetToken<JObject>("values"), convertHand: false, accessorType, value3);
				for (int i = 0; i < list2.Count; i++)
				{
					dictionary[list2[i]] = list3[i];
				}
			}
			GetBufferViewData(value, accessorByteOffset, out var bufferData, out var index, out var bufferViewByteStride, out var _);
			for (int j = 0; j < accessorCount; j++)
			{
				int num = index;
				switch (accessorType)
				{
				case 2:
				{
					Vector2 vector3;
					if (dictionary.TryGetValue(j, out var value6))
					{
						vector3 = value6;
					}
					else
					{
						float x3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						vector3 = new Vector2(x3, y3);
					}
					if (min != null || max != null)
					{
						vector3.x = ClampValueFloat(vector3.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector3.y = ClampValueFloat(vector3.y, min, max, 1, accessorComponentType, accessorNormalized);
					}
					list.Add(vector3);
					break;
				}
				case 3:
				{
					Vector3 vector2;
					if (dictionary.TryGetValue(j, out var value5))
					{
						vector2 = value5;
					}
					else
					{
						float x2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float z2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						vector2 = new Vector3(x2, y2, z2);
					}
					if (min != null || max != null)
					{
						vector2.x = ClampValueFloat(vector2.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector2.y = ClampValueFloat(vector2.y, min, max, 1, accessorComponentType, accessorNormalized);
						vector2.z = ClampValueFloat(vector2.z, min, max, 2, accessorComponentType, accessorNormalized);
					}
					if (convertHand)
					{
						vector2 = RightHandToLeftHandConverter.ConvertVector(vector2);
					}
					list.Add(vector2);
					break;
				}
				case 4:
				{
					Vector4 vector;
					if (dictionary.TryGetValue(j, out var value4))
					{
						vector = value4;
					}
					else
					{
						float x = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float z = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						float w = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 3);
						vector = new Vector4(x, y, z, w);
					}
					if (min != null || max != null)
					{
						vector.x = ClampValueFloat(vector.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector.y = ClampValueFloat(vector.y, min, max, 1, accessorComponentType, accessorNormalized);
						vector.z = ClampValueFloat(vector.z, min, max, 2, accessorComponentType, accessorNormalized);
						vector.w = ClampValueFloat(vector.w, min, max, 3, accessorComponentType, accessorNormalized);
					}
					if (convertHand)
					{
						vector = RightHandToLeftHandConverter.ConvertRotation(vector);
					}
					list.Add(vector);
					break;
				}
				}
				int num2 = ((bufferViewByteStride != 0) ? bufferViewByteStride : calculatedStride);
				index += num2 - (index - num);
			}
		}
		return list;
	}

	private IList<Vector4Int> ConvertAccessorDataVector4Int(JObject accessor, int? typeOverride = null, int? countOverride = null)
	{
		if (!GetAccessorData(accessor, rawData: false, typeOverride, countOverride, out var accessorType, out var accessorComponentType, out var accessorByteOffset, out var accessorCount, out var _, out var dataCount, out var min, out var max, out var calculatedStride, out var accessorNormalized))
		{
			return null;
		}
		List<Vector4Int> list = new List<Vector4Int>(dataCount);
		Dictionary<int, Vector4Int> dictionary = new Dictionary<int, Vector4Int>();
		if (accessor.TryGetValue<int>("bufferView", out var value))
		{
			if (accessor.TryGetToken<JObject>("sparse", out var value2))
			{
				int value3 = GltfInterface.GetValue(value2, "count", 0);
				IList<int> list2 = ConvertAccessorDataInt(value2.GetToken<JObject>("indices"), 1, value3);
				IList<Vector4Int> list3 = ConvertAccessorDataVector4Int(value2.GetToken<JObject>("values"), accessorType, value3);
				for (int i = 0; i < list2.Count; i++)
				{
					dictionary[list2[i]] = list3[i];
				}
			}
			GetBufferViewData(value, accessorByteOffset, out var bufferData, out var index, out var bufferViewByteStride, out var _);
			for (int j = 0; j < accessorCount; j++)
			{
				int num = index;
				switch (accessorType)
				{
				case 2:
				{
					Vector2 vector;
					if (dictionary.TryGetValue(j, out var value5))
					{
						vector = value5;
					}
					else
					{
						float x2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						vector = new Vector2(x2, y2);
					}
					if (min != null || max != null)
					{
						vector.x = ClampValueFloat(vector.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector.y = ClampValueFloat(vector.y, min, max, 1, accessorComponentType, accessorNormalized);
					}
					list.Add((Vector4Int)vector);
					break;
				}
				case 3:
				{
					Vector3 vector2;
					if (dictionary.TryGetValue(j, out var value6))
					{
						vector2 = value6;
					}
					else
					{
						float x3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float y3 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float z2 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						vector2 = new Vector3(x3, y3, z2);
					}
					if (min != null || max != null)
					{
						vector2.x = ClampValueFloat(vector2.x, min, max, 0, accessorComponentType, accessorNormalized);
						vector2.y = ClampValueFloat(vector2.y, min, max, 1, accessorComponentType, accessorNormalized);
						vector2.z = ClampValueFloat(vector2.z, min, max, 2, accessorComponentType, accessorNormalized);
					}
					list.Add((Vector4Int)vector2);
					break;
				}
				case 4:
				{
					Vector4Int item;
					if (dictionary.TryGetValue(j, out var value4))
					{
						item = value4;
					}
					else
					{
						int x = ReadAccessorElementInt(bufferData, accessorComponentType, ref index, 0);
						int y = ReadAccessorElementInt(bufferData, accessorComponentType, ref index, 1);
						int z = ReadAccessorElementInt(bufferData, accessorComponentType, ref index, 2);
						int w = ReadAccessorElementInt(bufferData, accessorComponentType, ref index, 3);
						item = new Vector4Int(x, y, z, w);
					}
					if (min != null || max != null)
					{
						item.x = ClampValueInt(item.x, min, max, 0);
						item.y = ClampValueInt(item.y, min, max, 1);
						item.z = ClampValueInt(item.z, min, max, 2);
						item.w = ClampValueInt(item.w, min, max, 3);
					}
					list.Add(item);
					break;
				}
				}
				int num2 = ((bufferViewByteStride != 0) ? bufferViewByteStride : calculatedStride);
				index += num2 - (index - num);
			}
		}
		return list;
	}

	private IList<Matrix4x4> ConvertAccessorDataMatrix4x4(JObject accessor, bool convertHand = false, int? typeOverride = null, int? countOverride = null)
	{
		if (!GetAccessorData(accessor, rawData: false, typeOverride, countOverride, out var accessorType, out var accessorComponentType, out var accessorByteOffset, out var accessorCount, out var _, out var dataCount, out var _, out var _, out var calculatedStride, out var accessorNormalized))
		{
			return null;
		}
		List<Matrix4x4> list = new List<Matrix4x4>(dataCount);
		Dictionary<int, Matrix4x4> dictionary = new Dictionary<int, Matrix4x4>();
		if (accessor.TryGetValue<int>("bufferView", out var value))
		{
			if (accessor.TryGetToken<JObject>("sparse", out var value2))
			{
				int value3 = GltfInterface.GetValue(value2, "count", 0);
				IList<int> list2 = ConvertAccessorDataInt(value2.GetToken<JObject>("indices"), 1, value3);
				IList<Matrix4x4> list3 = ConvertAccessorDataMatrix4x4(value2.GetToken<JObject>("values"), convertHand: false, accessorType, value3);
				for (int i = 0; i < list2.Count; i++)
				{
					dictionary[list2[i]] = list3[i];
				}
			}
			GetBufferViewData(value, accessorByteOffset, out var bufferData, out var index, out var bufferViewByteStride, out var _);
			for (int j = 0; j < accessorCount; j++)
			{
				int num = index;
				if (accessorType == 7)
				{
					Matrix4x4 matrix4x;
					if (dictionary.TryGetValue(j, out var value4))
					{
						matrix4x = value4;
					}
					else
					{
						float value5 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 0);
						float value6 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 1);
						float value7 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 2);
						float value8 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 3);
						float value9 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 4);
						float value10 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 5);
						float value11 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 6);
						float value12 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 7);
						float value13 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 8);
						float value14 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 9);
						float value15 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 10);
						float value16 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 11);
						float value17 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 12);
						float value18 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 13);
						float value19 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 14);
						float value20 = ReadAccessorElementFloat(bufferData, accessorComponentType, accessorNormalized, ref index, 15);
						matrix4x = new Matrix4x4
						{
							[0] = value5,
							[1] = value6,
							[2] = value7,
							[3] = value8,
							[4] = value9,
							[5] = value10,
							[6] = value11,
							[7] = value12,
							[8] = value13,
							[9] = value14,
							[10] = value15,
							[11] = value16,
							[12] = value17,
							[13] = value18,
							[14] = value19,
							[15] = value20
						};
					}
					if (convertHand)
					{
						matrix4x = RightHandToLeftHandConverter.ConvertMatrix(matrix4x);
					}
					list.Add(matrix4x);
				}
				int num2 = ((bufferViewByteStride != 0) ? bufferViewByteStride : calculatedStride);
				index += num2 - (index - num);
			}
		}
		return list;
	}

	private static int CalculateStride(int accessorComponentType, int accessorType)
	{
		int num;
		switch (accessorComponentType)
		{
		case 5120:
		case 5121:
			num = 1;
			break;
		case 5122:
		case 5123:
			num = 2;
			break;
		default:
			num = 4;
			break;
		}
		return accessorType switch
		{
			1 => num, 
			2 => 2 * num, 
			3 => 3 * num, 
			4 => 4 * num, 
			5 => 4 * num, 
			6 => 9 * num, 
			_ => 16 * num, 
		};
	}

	private int GetAccessorSubDataCount(int accessorType)
	{
		return accessorType switch
		{
			1 => 1, 
			2 => 2, 
			3 => 3, 
			4 => 4, 
			5 => 4, 
			6 => 9, 
			_ => 16, 
		};
	}

	private static float GetValueAsFloat(JToken token, int accessorComponentType, bool accessorNormalized)
	{
		if (accessorNormalized)
		{
			return accessorComponentType switch
			{
				5120 => Mathf.Max((float)token.Value<sbyte>() / 127f, -1f), 
				5121 => (float)(int)token.Value<byte>() / 255f, 
				5122 => Mathf.Max((float)token.Value<short>() / 32767f, -1f), 
				5123 => (float)(int)token.Value<ushort>() / 65535f, 
				5125 => token.Value<uint>(), 
				_ => token.Value<float>(), 
			};
		}
		return token.Value<float>();
	}

	private static float ClampValueFloat(float data, JArray min, JArray max, int elementIndex, int accessorComponentType, bool accessorNormalized)
	{
		if (min != null)
		{
			data = Mathf.Max(GetValueAsFloat(min[elementIndex], accessorComponentType, accessorNormalized), data);
		}
		if (max != null)
		{
			data = Mathf.Min(GetValueAsFloat(max[elementIndex], accessorComponentType, accessorNormalized), data);
		}
		return data;
	}

	private static int ClampValueInt(int data, JArray min, JArray max, int elementIndex)
	{
		if (min != null)
		{
			data = Mathf.Max(min[elementIndex].Value<int>(), data);
		}
		if (max != null)
		{
			data = Mathf.Min(max[elementIndex].Value<int>(), data);
		}
		return data;
	}

	private int ConvertAccessorType(string type)
	{
		return type switch
		{
			"SCALAR" => 1, 
			"VEC2" => 2, 
			"VEC3" => 3, 
			"VEC4" => 4, 
			"MAT2" => 5, 
			"MAT3" => 6, 
			"MAT4" => 7, 
			_ => 0, 
		};
	}

	private static int ReadAccessorElementInt(byte[] bufferData, int accessorComponentType, ref int index, int elementIndex)
	{
		int result;
		switch (accessorComponentType)
		{
		case 5120:
			result = (sbyte)bufferData[index];
			index++;
			break;
		case 5121:
			result = bufferData[index];
			index++;
			break;
		case 5122:
			result = BitConverter.ToInt16(bufferData, index);
			index += 2;
			break;
		case 5123:
			result = BitConverter.ToUInt16(bufferData, index);
			index += 2;
			break;
		case 5125:
			result = (int)BitConverter.ToUInt32(bufferData, index);
			index += 4;
			break;
		default:
			result = (int)BitConverter.ToSingle(bufferData, index);
			index += 4;
			break;
		}
		return result;
	}

	private static float ReadAccessorElementFloat(byte[] bufferData, int accessorComponentType, bool accessorNormalized, ref int index, int elementIndex)
	{
		float result;
		switch (accessorComponentType)
		{
		case 5120:
			result = (accessorNormalized ? Mathf.Max((float)(sbyte)bufferData[index] / 127f, -1f) : ((float)(sbyte)bufferData[index]));
			index++;
			break;
		case 5121:
			result = (accessorNormalized ? ((float)(int)bufferData[index] / 255f) : ((float)(int)bufferData[index]));
			index++;
			break;
		case 5122:
			result = (accessorNormalized ? Mathf.Max((float)BitConverter.ToInt16(bufferData, index) / 32767f, -1f) : ((float)BitConverter.ToInt16(bufferData, index)));
			index += 2;
			break;
		case 5123:
			result = (accessorNormalized ? ((float)(int)BitConverter.ToUInt16(bufferData, index) / 65535f) : ((float)(int)BitConverter.ToUInt16(bufferData, index)));
			index += 2;
			break;
		case 5125:
			result = BitConverter.ToUInt32(bufferData, index);
			index += 4;
			break;
		default:
			result = BitConverter.ToSingle(bufferData, index);
			index += 4;
			break;
		}
		return result;
	}

	private IList<int> ParseIndices(JObject primitive, int vertexCount)
	{
		IList<int> list;
		if (primitive.TryGetValue<int>("indices", out var value))
		{
			JObject accessor = (JObject)accessors[value];
			list = ConvertAccessorDataInt(accessor);
		}
		else
		{
			list = new int[vertexCount];
			for (int i = 0; i < vertexCount; i++)
			{
				list[i] = i;
			}
		}
		return list;
	}

	private IGeometryGroup ConvertGeometryGroup(int i)
	{
		JToken token = meshes[i];
		JArray token2 = token.GetToken<JArray>("weights");
		JArray token3 = token.GetToken<JArray>("primitives");
		JObject value;
		JArray jArray = (token.TryGetToken<JObject>("extras", out value) ? value.GetToken<JArray>("targetNames") : null);
		bool geometryHasSkin = _usesDraco;
		bool geometryHasUV4 = false;
		bool geometryHasUV5 = false;
		bool geometryHasUV6 = false;
		bool geometryHasUV7 = false;
		bool geometryHasColors = false;
		bool flag = false;
		for (int j = 0; j < token3.Count; j++)
		{
			JObject token4 = token3[j].GetToken<JObject>("attributes");
			geometryHasSkin |= token4.HasValue("JOINTS_0") && token4.HasValue("WEIGHTS_0");
			geometryHasUV4 |= token4.HasValue("TEXCOORD_3");
			geometryHasUV5 |= token4.HasValue("TEXCOORD_2");
			geometryHasUV6 |= token4.HasValue("TEXCOORD_1");
			geometryHasUV7 |= token4.HasValue("TEXCOORD_0");
			geometryHasColors |= token4.HasValue("COLOR_0");
			flag |= token4.HasValue("NORMAL") || token4.HasValue("TANGENT");
		}
		IGeometryGroup geometryGroup = (geometryHasSkin ? new GltfGeometryGroup<FullVertexData>() : (geometryHasUV4 ? new GltfGeometryGroup<PositionNormalColorUV1UV2UV3UV4VertexData>() : (geometryHasUV5 ? new GltfGeometryGroup<PositionNormalColorUV1UV2UV3VertexData>() : (geometryHasUV6 ? new GltfGeometryGroup<PositionNormalColorUV1UV2VertexData>() : (geometryHasUV7 ? new GltfGeometryGroup<PositionNormalColorUV1VertexData>() : ((!geometryHasColors) ? ((IGeometryGroup)new GltfGeometryGroup<PositionNormalVertexData>()) : ((IGeometryGroup)new GltfGeometryGroup<PositionNormalColorVertexData>())))))));
		geometryGroup.Name = token.GetStringValue("name");
		geometryGroup.Setup(_reader.AssetLoaderContext, 8, 8, 8, 32);
		int primitiveVertexIndex = 0;
		for (int k = 0; k < token3.Count; k++)
		{
			JObject token5 = token3[k].GetToken<JObject>("attributes");
			if (!token5.TryGetValue<int>("JOINTS_0", out var value2) || !token5.TryGetValue<int>("WEIGHTS_0", out var value3))
			{
				continue;
			}
			JObject accessor = (JObject)accessors[value2];
			IList<Vector4Int> list = ConvertAccessorDataVector4Int(accessor);
			JObject accessor2 = (JObject)accessors[value3];
			IList<Vector4> list2 = ConvertAccessorDataVector4(accessor2);
			for (int l = 0; l < list.Count; l++)
			{
				for (int m = 0; m < 4; m++)
				{
					BoneWeight1 boneWeight = new BoneWeight1
					{
						boneIndex = list[l][m],
						weight = list2[l][m]
					};
					geometryGroup.AddBoneWeight(primitiveVertexIndex, boneWeight);
				}
				primitiveVertexIndex++;
			}
		}
		geometryGroup.LimitBoneWeights(_reader.AssetLoaderContext);
		primitiveVertexIndex = 0;
		for (int n = 0; n < token3.Count; n++)
		{
			JObject jObject = (JObject)token3[n];
			IList<Vector3> verticesList = null;
			IList<Vector3> normalsList = null;
			IList<Vector4> tangentsList = null;
			IList<Vector2> uvs = null;
			IList<Vector2> uvs2 = null;
			IList<Vector2> uvs3 = null;
			IList<Vector2> uvs4 = null;
			IList<Color> colorsList = null;
			JObject value4 = null;
			JObject value5;
			bool flag2 = jObject.TryGetToken<JObject>("extensions", out value5) && value5.TryGetToken<JObject>("KHR_draco_mesh_compression", out value4);
			IList<int> indices;
			bool flag3;
			if (flag2)
			{
				if (GltfReader.DracoDecompressorCallback == null && _reader.AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					throw new Exception("Mesh contains Draco compression but no DracoCompressionCallback was set for GltfReader.");
				}
				int value6 = GltfInterface.GetValue(value4, "bufferView", 0);
				JToken token6 = bufferViews[value6];
				int value7 = token6.GetValue("byteOffset", 0);
				int value8 = token6.GetValue("byteLength", 0);
				int value9 = token6.GetValue("buffer", 0);
				byte[] array = _buffersData[value9];
				byte[] array2 = new byte[value8];
				for (int num = 0; num < value8; num++)
				{
					array2[num] = array[value7 + num];
				}
				GltfTempGeometryGroup gltfTempGeometryGroup = GltfReader.DracoDecompressorCallback(array2);
				if (gltfTempGeometryGroup == null && _reader.AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					throw new Exception("Unable to decompress Draco mesh.");
				}
				verticesList = gltfTempGeometryGroup.Vertices;
				float scaleFactor = _reader.AssetLoaderContext.Options.ScaleFactor;
				for (int num2 = 0; num2 < verticesList.Count; num2++)
				{
					Vector3 value10 = verticesList[num2];
					value10 *= scaleFactor;
					verticesList[num2] = value10;
				}
				normalsList = gltfTempGeometryGroup.NormalsList;
				uvs = gltfTempGeometryGroup.UVsList;
				colorsList = gltfTempGeometryGroup.ColorsList;
				indices = gltfTempGeometryGroup.IndicesList;
				flag3 = false;
			}
			else
			{
				JObject token7 = jObject.GetToken<JObject>("attributes");
				if (!token7.TryGetValue<int>("POSITION", out var value11))
				{
					if (_reader.AssetLoaderContext.Options.ShowLoadingWarnings)
					{
						Debug.Log("Primitive has no vertices");
					}
					continue;
				}
				JObject accessor3 = (JObject)accessors[value11];
				verticesList = ConvertAccessorDataVector3(accessor3, convertHand: true, scale: true);
				if (_reader.AssetLoaderContext.Options.ImportNormals && token7.TryGetValue<int>("NORMAL", out var value12))
				{
					JObject accessor4 = (JObject)accessors[value12];
					normalsList = ConvertAccessorDataVector3(accessor4, convertHand: true);
					for (int num3 = 0; num3 < normalsList.Count; num3++)
					{
						normalsList[num3] = normalsList[num3].normalized;
					}
				}
				if (_reader.AssetLoaderContext.Options.ImportTangents && token7.TryGetValue<int>("TANGENT", out var value13))
				{
					JObject accessor5 = (JObject)accessors[value13];
					tangentsList = ConvertAccessorDataVector4(accessor5, convertHand: true);
					for (int num4 = 0; num4 < tangentsList.Count; num4++)
					{
						tangentsList[num4] = tangentsList[num4].normalized;
					}
				}
				if (token7.TryGetValue<int>("TEXCOORD_0", out var value14))
				{
					JObject accessor6 = (JObject)accessors[value14];
					uvs = ConvertAccessorDataVector2(accessor6, isUV: true);
				}
				if (token7.TryGetValue<int>("TEXCOORD_1", out var value15))
				{
					JObject accessor7 = (JObject)accessors[value15];
					uvs2 = ConvertAccessorDataVector2(accessor7, isUV: true);
				}
				if (token7.TryGetValue<int>("TEXCOORD_2", out var value16))
				{
					JObject accessor8 = (JObject)accessors[value16];
					uvs3 = ConvertAccessorDataVector2(accessor8, isUV: true);
				}
				if (token7.TryGetValue<int>("TEXCOORD_3", out var value17))
				{
					JObject accessor9 = (JObject)accessors[value17];
					uvs4 = ConvertAccessorDataVector2(accessor9, isUV: true);
				}
				if (_reader.AssetLoaderContext.Options.ImportColors && token7.TryGetValue<int>("COLOR_0", out var value18))
				{
					JObject accessor10 = (JObject)accessors[value18];
					colorsList = ConvertAccessorDataColor(accessor10);
				}
				flag3 = token7.HasValue("JOINTS_0") && token7.HasValue("WEIGHTS_0");
				indices = ParseIndices(jObject, verticesList.Count);
				if (_reader.AssetLoaderContext.Options.ImportBlendShapes && jObject.TryGetToken<JArray>("targets", out var value19))
				{
					for (int num5 = 0; num5 < value19.Count; num5++)
					{
						GltfBlendShapeKey gltfBlendShapeKey = new GltfBlendShapeKey
						{
							Name = ((jArray != null && num5 < jArray.Count) ? jArray[num5].Value<string>() : $"BlendShape{num5}")
						};
						if (geometryGroup.BlendShapeKeys == null)
						{
							geometryGroup.BlendShapeKeys = new List<IBlendShapeKey>(value19.Count);
						}
						geometryGroup.BlendShapeKeys.Add(gltfBlendShapeKey);
						JToken token8 = value19[num5];
						gltfBlendShapeKey.FrameWeight = ((token2 != null && num5 < token2.Count) ? token2[num5].Value<float>() : 1f);
						gltfBlendShapeKey.FrameWeight = ((gltfBlendShapeKey.FrameWeight == 0f) ? 1f : gltfBlendShapeKey.FrameWeight);
						if (token8.TryGetValue<int>("POSITION", out var value20))
						{
							JObject accessor11 = (JObject)accessors[value20];
							gltfBlendShapeKey.Vertices = ConvertAccessorDataVector3(accessor11, convertHand: true, scale: true);
						}
						if (_reader.AssetLoaderContext.Options.ImportNormals && token8.TryGetValue<int>("NORMAL", out var value21))
						{
							JObject accessor12 = (JObject)accessors[value21];
							gltfBlendShapeKey.Normals = ConvertAccessorDataVector3(accessor12, convertHand: true);
						}
						if (_reader.AssetLoaderContext.Options.ImportTangents && token8.TryGetValue<int>("TANGENT", out var value22))
						{
							JObject accessor13 = (JObject)accessors[value22];
							gltfBlendShapeKey.Tangents = ConvertAccessorDataVector3(accessor13, convertHand: false, scale: true);
						}
						int[] array3 = new int[gltfBlendShapeKey.Vertices.Count];
						for (int num6 = 0; num6 < array3.Length; num6++)
						{
							array3[num6] = num6;
						}
						gltfBlendShapeKey.Indices = array3;
						gltfBlendShapeKey.IndexMap = new Dictionary<int, int>(gltfBlendShapeKey.Indices.Count);
						for (int num7 = 0; num7 < gltfBlendShapeKey.Indices.Count; num7++)
						{
							int key = primitiveVertexIndex + gltfBlendShapeKey.Indices[num7];
							gltfBlendShapeKey.IndexMap.Add(key, num7);
						}
					}
				}
			}
			GltfGeometry geometry = GetGeometry(geometryGroup, GltfInterface.GetValue(jObject, "material", 0));
			int num8 = (flag2 ? 4 : jObject.GetValue("mode", 4));
			switch (num8)
			{
			case 6:
				if (indices.Count >= 3)
				{
					if (flag2)
					{
						for (int num9 = 1; num9 < indices.Count - 1; num9++)
						{
							AddVertex(0);
							AddVertex(num9);
							AddVertex(num9 + 1);
						}
					}
					else
					{
						for (int num10 = 1; num10 < indices.Count - 1; num10++)
						{
							AddVertex(num10 + 1);
							AddVertex(num10);
							AddVertex(0);
						}
					}
					break;
				}
				goto default;
			case 5:
			{
				if (flag2)
				{
					for (int num11 = 0; num11 < indices.Count - 2; num11++)
					{
						if (num11 % 2 > 0)
						{
							AddVertex(num11 + 1);
							AddVertex(num11);
							AddVertex(num11 + 2);
						}
						else
						{
							AddVertex(num11);
							AddVertex(num11 + 1);
							AddVertex(num11 + 2);
						}
					}
					break;
				}
				for (int num12 = 0; num12 < indices.Count - 2; num12++)
				{
					if (num12 % 2 > 0)
					{
						AddVertex(num12 + 2);
						AddVertex(num12);
						AddVertex(num12 + 1);
					}
					else
					{
						AddVertex(num12 + 2);
						AddVertex(num12 + 1);
						AddVertex(num12);
					}
				}
				break;
			}
			case 0:
			case 1:
			case 2:
			case 3:
				if (_reader.AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.Log($"Unsupported primitive mode:{num8}");
				}
				continue;
			default:
			{
				if (flag2)
				{
					for (int num13 = 0; num13 < indices.Count; num13++)
					{
						AddVertex(num13);
					}
					break;
				}
				for (int num14 = indices.Count - 1; num14 >= 0; num14--)
				{
					AddVertex(num14);
				}
				break;
			}
			}
			if (flag3)
			{
				primitiveVertexIndex += verticesList.Count;
			}
			void AddVertex(int index)
			{
				int num15 = indices[index];
				int vertexIndex = primitiveVertexIndex + num15;
				if (geometryHasSkin)
				{
					geometry.AddVertex(_reader.AssetLoaderContext, vertexIndex, new FullVertexData(ListUtils.FixIndex(num15, verticesList), ListUtils.FixIndex(num15, normalsList), ListUtils.FixIndex(num15, tangentsList), ListUtils.FixIndex(num15, colorsList), ListUtils.FixIndex(num15, uvs), ListUtils.FixIndex(num15, uvs2), ListUtils.FixIndex(num15, uvs3), ListUtils.FixIndex(num15, uvs4)));
				}
				else if (geometryHasUV4)
				{
					geometry.AddVertex(_reader.AssetLoaderContext, vertexIndex, new PositionNormalColorUV1UV2UV3UV4VertexData(ListUtils.FixIndex(num15, verticesList), ListUtils.FixIndex(num15, normalsList), ListUtils.FixIndex(num15, tangentsList), ListUtils.FixIndex(num15, colorsList), ListUtils.FixIndex(num15, uvs), ListUtils.FixIndex(num15, uvs2), ListUtils.FixIndex(num15, uvs3), ListUtils.FixIndex(num15, uvs4)));
				}
				else if (geometryHasUV5)
				{
					geometry.AddVertex(_reader.AssetLoaderContext, vertexIndex, new PositionNormalColorUV1UV2UV3VertexData(ListUtils.FixIndex(num15, verticesList), ListUtils.FixIndex(num15, normalsList), ListUtils.FixIndex(num15, tangentsList), ListUtils.FixIndex(num15, colorsList), ListUtils.FixIndex(num15, uvs), ListUtils.FixIndex(num15, uvs2), ListUtils.FixIndex(num15, uvs3)));
				}
				else if (geometryHasUV6)
				{
					geometry.AddVertex(_reader.AssetLoaderContext, vertexIndex, new PositionNormalColorUV1UV2VertexData(ListUtils.FixIndex(num15, verticesList), ListUtils.FixIndex(num15, normalsList), ListUtils.FixIndex(num15, tangentsList), ListUtils.FixIndex(num15, colorsList), ListUtils.FixIndex(num15, uvs), ListUtils.FixIndex(num15, uvs2)));
				}
				else if (geometryHasUV7)
				{
					geometry.AddVertex(_reader.AssetLoaderContext, vertexIndex, new PositionNormalColorUV1VertexData(ListUtils.FixIndex(num15, verticesList), ListUtils.FixIndex(num15, normalsList), ListUtils.FixIndex(num15, tangentsList), ListUtils.FixIndex(num15, colorsList), ListUtils.FixIndex(num15, uvs)));
				}
				else if (geometryHasColors)
				{
					geometry.AddVertex(_reader.AssetLoaderContext, vertexIndex, new PositionNormalColorVertexData(ListUtils.FixIndex(num15, verticesList), ListUtils.FixIndex(num15, normalsList), ListUtils.FixIndex(num15, tangentsList), ListUtils.FixIndex(num15, colorsList)));
				}
				else
				{
					geometry.AddVertex(_reader.AssetLoaderContext, vertexIndex, new PositionNormalVertexData(ListUtils.FixIndex(num15, verticesList), ListUtils.FixIndex(num15, normalsList), ListUtils.FixIndex(num15, tangentsList)));
				}
			}
		}
		return geometryGroup;
	}

	private GltfAnimation ConvertAnimation(int a)
	{
		JToken token = animations[a];
		JArray token2 = token.GetToken<JArray>("channels");
		JArray token3 = token.GetToken<JArray>("samplers");
		GltfAnimation gltfAnimation = new GltfAnimation
		{
			Name = token.GetStringValue("name"),
			AnimationCurveBindings = new List<IAnimationCurveBinding>(token2.Count),
			FrameRate = 60f
		};
		for (int i = 0; i < token2.Count; i++)
		{
			JToken token4 = token2[i];
			if (!token4.TryGetToken<JObject>("target", out var value))
			{
				continue;
			}
			GltfAnimationCurveBinding gltfAnimationCurveBinding = new GltfAnimationCurveBinding
			{
				Model = _models[GltfInterface.GetValue(value, "node", 0)]
			};
			int num = ConvertTargetPath(value.GetStringValue("path"));
			JToken token5 = token3[token4.GetValue("sampler", 0)];
			int num2 = ConvertSamplerInterpolation(token5.GetStringValue("interpolation"));
			TangentMode tangentMode = num2 switch
			{
				1 => TangentMode.Linear, 
				2 => TangentMode.Stepped, 
				_ => TangentMode.Smooth, 
			};
			JObject accessor = (JObject)accessors[token5.GetValue("input", 0)];
			JObject accessor2 = (JObject)accessors[token5.GetValue("output", 0)];
			IList<float> list = ConvertAccessorDataFloat(accessor);
			switch (num)
			{
			case 1:
			case 3:
			{
				IList<float> list5 = ConvertAccessorDataFloat(accessor2, rawData: true);
				AnimationCurve animationCurve6 = new AnimationCurve();
				AnimationCurve animationCurve7 = new AnimationCurve();
				AnimationCurve animationCurve8 = new AnimationCurve();
				for (int n = 0; n < list.Count; n++)
				{
					float num15;
					float num17;
					float inTangent4;
					float num18;
					float outTangent4;
					float inTangent5;
					float num19;
					float outTangent5;
					float num16;
					if (num2 == 3)
					{
						int num14 = n * 9;
						num15 = list5[num14];
						num16 = list5[num14 + 3];
						num17 = list5[num14 + 6];
						inTangent4 = list5[num14 + 1];
						num18 = list5[num14 + 3 + 1];
						outTangent4 = list5[num14 + 6 + 1];
						inTangent5 = list5[num14 + 2];
						num19 = list5[num14 + 3 + 2];
						outTangent5 = list5[num14 + 6 + 2];
					}
					else
					{
						int num20 = n * 3;
						num15 = 0f;
						num16 = list5[num20];
						num17 = 0f;
						inTangent4 = 0f;
						num18 = list5[num20 + 1];
						outTangent4 = 0f;
						inTangent5 = 0f;
						num19 = list5[num20 + 2];
						outTangent5 = 0f;
					}
					if (num == 1)
					{
						num16 *= _reader.AssetLoaderContext.Options.ScaleFactor;
						num18 *= _reader.AssetLoaderContext.Options.ScaleFactor;
						num19 *= _reader.AssetLoaderContext.Options.ScaleFactor;
						num16 = 0f - num16;
						num15 = 0f - num15;
						num17 = 0f - num17;
					}
					float time3 = list[n];
					Keyframe key5 = new Keyframe
					{
						value = num16,
						inTangent = num15,
						outTangent = num17,
						time = time3
					};
					Keyframe key6 = new Keyframe
					{
						value = num18,
						inTangent = inTangent4,
						outTangent = outTangent4,
						time = time3
					};
					Keyframe key7 = new Keyframe
					{
						value = num19,
						inTangent = inTangent5,
						outTangent = outTangent5,
						time = time3
					};
					animationCurve6.AddKey(key5);
					animationCurve7.AddKey(key6);
					animationCurve8.AddKey(key7);
				}
				GltfAnimationCurve gltfAnimationCurve6;
				GltfAnimationCurve gltfAnimationCurve7;
				GltfAnimationCurve gltfAnimationCurve8;
				if (num == 1)
				{
					gltfAnimationCurve6 = new GltfAnimationCurve
					{
						Property = "localPosition.x",
						AnimationCurve = animationCurve6,
						TangentMode = tangentMode
					};
					gltfAnimationCurve7 = new GltfAnimationCurve
					{
						Property = "localPosition.y",
						AnimationCurve = animationCurve7,
						TangentMode = tangentMode
					};
					gltfAnimationCurve8 = new GltfAnimationCurve
					{
						Property = "localPosition.z",
						AnimationCurve = animationCurve8,
						TangentMode = tangentMode
					};
				}
				else
				{
					gltfAnimationCurve6 = new GltfAnimationCurve
					{
						Property = "localScale.x",
						AnimationCurve = animationCurve6,
						TangentMode = tangentMode
					};
					gltfAnimationCurve7 = new GltfAnimationCurve
					{
						Property = "localScale.y",
						AnimationCurve = animationCurve7,
						TangentMode = tangentMode
					};
					gltfAnimationCurve8 = new GltfAnimationCurve
					{
						Property = "localScale.z",
						AnimationCurve = animationCurve8,
						TangentMode = tangentMode
					};
				}
				AddCurve(gltfAnimationCurveBinding, gltfAnimationCurve6.Property, gltfAnimationCurve6);
				AddCurve(gltfAnimationCurveBinding, gltfAnimationCurve7.Property, gltfAnimationCurve7);
				AddCurve(gltfAnimationCurveBinding, gltfAnimationCurve8.Property, gltfAnimationCurve8);
				break;
			}
			case 2:
			{
				IList<float> list2 = ConvertAccessorDataFloat(accessor2, rawData: true);
				AnimationCurve animationCurve = new AnimationCurve();
				AnimationCurve animationCurve2 = new AnimationCurve();
				AnimationCurve animationCurve3 = new AnimationCurve();
				AnimationCurve animationCurve4 = new AnimationCurve();
				for (int j = 0; j < list.Count; j++)
				{
					float inTangent;
					float num4;
					float outTangent;
					float inTangent2;
					float num11;
					float outTangent2;
					float num6;
					float num5;
					float num7;
					float num9;
					float num8;
					float num10;
					if (num2 == 3)
					{
						int num3 = j * 12;
						inTangent = list2[num3];
						num4 = list2[num3 + 4];
						outTangent = list2[num3 + 8];
						num5 = list2[num3 + 1];
						num6 = list2[num3 + 4 + 1];
						num7 = list2[num3 + 8 + 1];
						num8 = list2[num3 + 2];
						num9 = list2[num3 + 4 + 2];
						num10 = list2[num3 + 8 + 2];
						inTangent2 = list2[num3 + 3];
						num11 = list2[num3 + 4 + 3];
						outTangent2 = list2[num3 + 8 + 3];
					}
					else
					{
						int num12 = j * 4;
						inTangent = 0f;
						num4 = list2[num12];
						outTangent = 0f;
						num5 = 0f;
						num6 = list2[num12 + 1];
						num7 = 0f;
						num8 = 0f;
						num9 = list2[num12 + 2];
						num10 = 0f;
						inTangent2 = 0f;
						num11 = list2[num12 + 3];
						outTangent2 = 0f;
					}
					num6 = 0f - num6;
					num5 = 0f - num5;
					num7 = 0f - num7;
					num9 = 0f - num9;
					num8 = 0f - num8;
					num10 = 0f - num10;
					float time = list[j];
					if (gltfAnimationCurveBinding.Model is ICamera || gltfAnimationCurveBinding.Model is ILight)
					{
						Quaternion quaternion = new Quaternion(num4, num6, num9, num11) * Quaternion.Euler(0f, 180f, 0f);
						num4 = quaternion.x;
						num6 = quaternion.y;
						num9 = quaternion.z;
						num11 = quaternion.w;
					}
					Keyframe key = new Keyframe
					{
						value = num4,
						inTangent = inTangent,
						outTangent = outTangent,
						time = time
					};
					Keyframe key2 = new Keyframe
					{
						value = num6,
						inTangent = num5,
						outTangent = num7,
						time = time
					};
					Keyframe key3 = new Keyframe
					{
						value = num9,
						inTangent = num8,
						outTangent = num10,
						time = time
					};
					Keyframe key4 = new Keyframe
					{
						value = num11,
						inTangent = inTangent2,
						outTangent = outTangent2,
						time = time
					};
					animationCurve.AddKey(key);
					animationCurve2.AddKey(key2);
					animationCurve3.AddKey(key3);
					animationCurve4.AddKey(key4);
				}
				GltfAnimationCurve gltfAnimationCurve = new GltfAnimationCurve
				{
					Property = "localRotation.x",
					AnimationCurve = animationCurve,
					TangentMode = tangentMode
				};
				GltfAnimationCurve gltfAnimationCurve2 = new GltfAnimationCurve
				{
					Property = "localRotation.y",
					AnimationCurve = animationCurve2,
					TangentMode = tangentMode
				};
				GltfAnimationCurve gltfAnimationCurve3 = new GltfAnimationCurve
				{
					Property = "localRotation.z",
					AnimationCurve = animationCurve3,
					TangentMode = tangentMode
				};
				GltfAnimationCurve gltfAnimationCurve4 = new GltfAnimationCurve
				{
					Property = "localRotation.w",
					AnimationCurve = animationCurve4,
					TangentMode = tangentMode
				};
				AddCurve(gltfAnimationCurveBinding, gltfAnimationCurve.Property, gltfAnimationCurve);
				AddCurve(gltfAnimationCurveBinding, gltfAnimationCurve2.Property, gltfAnimationCurve2);
				AddCurve(gltfAnimationCurveBinding, gltfAnimationCurve3.Property, gltfAnimationCurve3);
				AddCurve(gltfAnimationCurveBinding, gltfAnimationCurve4.Property, gltfAnimationCurve4);
				break;
			}
			case 4:
			{
				IList<IBlendShapeKey> blendShapeKeys = gltfAnimationCurveBinding.Model.GeometryGroup.BlendShapeKeys;
				IList<float> list3 = ConvertAccessorDataFloat(accessor2, rawData: true);
				List<GltfAnimationCurve> list4 = new List<GltfAnimationCurve>();
				for (int k = 0; k < list.Count; k++)
				{
					for (int l = 0; l < blendShapeKeys.Count; l++)
					{
						float inTangent3;
						float value2;
						float outTangent3;
						if (num2 == 3)
						{
							int num13 = k * blendShapeKeys.Count * 3 + l;
							inTangent3 = list3[num13];
							value2 = list3[num13 + 1];
							outTangent3 = list3[num13 + 2];
						}
						else
						{
							int index = k * blendShapeKeys.Count + l;
							inTangent3 = 0f;
							value2 = list3[index];
							outTangent3 = 0f;
						}
						float time2 = list[k];
						AnimationCurve animationCurve5;
						if (list4.Count <= l)
						{
							animationCurve5 = new AnimationCurve();
							IBlendShapeKey blendShapeKey = blendShapeKeys[l];
							string property = $"blendShape.{blendShapeKey.Name}";
							GltfAnimationCurve item = new GltfAnimationCurve
							{
								TangentMode = tangentMode,
								AnimationCurve = animationCurve5,
								Property = property,
								AnimatedType = typeof(SkinnedMeshRenderer)
							};
							list4.Add(item);
						}
						else
						{
							animationCurve5 = list4[l].AnimationCurve;
						}
						animationCurve5.AddKey(new Keyframe
						{
							value = value2,
							inTangent = inTangent3,
							outTangent = outTangent3,
							time = time2
						});
					}
				}
				for (int m = 0; m < list4.Count; m++)
				{
					GltfAnimationCurve gltfAnimationCurve5 = list4[m];
					AddCurve(gltfAnimationCurveBinding, gltfAnimationCurve5.Property, gltfAnimationCurve5);
				}
				break;
			}
			default:
				ConvertAccessorDataFloat(accessor2);
				if (_reader.AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.Log("Found unknown animation channel.");
				}
				break;
			}
			gltfAnimation.AnimationCurveBindings.Add(gltfAnimationCurveBinding);
		}
		return gltfAnimation;
	}

	private int ConvertTargetPath(string targetPath)
	{
		return targetPath switch
		{
			"translation" => 1, 
			"rotation" => 2, 
			"scale" => 3, 
			"weights" => 4, 
			_ => 0, 
		};
	}

	private int ConvertSamplerInterpolation(string samplerInterpolation)
	{
		return samplerInterpolation switch
		{
			"LINEAR" => 1, 
			"STEP" => 2, 
			"CUBICSPLINE" => 3, 
			_ => 0, 
		};
	}

	private static void AddCurve(GltfAnimationCurveBinding animationCurveBinding, string property, GltfAnimationCurve animationCurve)
	{
		animationCurve.AnimationCurve.SetTangents(animationCurve.TangentMode);
		animationCurveBinding.AnimationCurvesDictionary.Add(property, animationCurve);
	}

	private GltfTexture ConvertTexture(int i)
	{
		JObject token = (JObject)textures[i];
		if (token.TryGetValue<int>("source", out var value))
		{
			JToken token2 = images[value];
			string stringValue = token2.GetStringValue("uri");
			return new GltfTexture
			{
				Name = (token.GetStringValue("name") ?? token2.GetStringValue("name") ?? FileUtils.GetFilenameWithoutExtension(stringValue)),
				Filename = stringValue,
				ExternalReferenceSolver = ExternalReferenceSolver,
				OpenImageFile = OpenImageFileBytes,
				Index = value,
				TextureId = 0
			};
		}
		return null;
	}

	private byte[] OpenImageFileBytes(int imageIndex, Func<string, byte[]> externalReferenceSolver)
	{
		return OpenImageFileBytes(images, buffers, bufferViews, imageIndex, externalReferenceSolver);
	}

	private static TextureWrapMode ConvertWrapMode(int wrapMode)
	{
		return wrapMode switch
		{
			33071 => TextureWrapMode.Clamp, 
			33648 => TextureWrapMode.Mirror, 
			_ => TextureWrapMode.Repeat, 
		};
	}

	private GltfMaterial ConvertMaterial(int i)
	{
		JToken token = materials[i];
		GltfMaterial gltfMaterial = new GltfMaterial
		{
			Name = token.GetStringValue("name")
		};
		if (token.TryGetToken<JArray>("emissiveFactor", out var value))
		{
			gltfMaterial.AddProperty("EmissiveFactor", ConvertColor(value), isTexture: false);
		}
		if (token.TryGetToken<JObject>("emissiveTexture", out var value2))
		{
			AddTextureProperty(value2, gltfMaterial, "EmissiveTexture");
		}
		if (token.TryGetToken<JObject>("normalTexture", out var value3))
		{
			AddTextureProperty(value3, gltfMaterial, "NormalTexture");
		}
		if (token.TryGetToken<JObject>("occlusionTexture", out var value4))
		{
			AddTextureProperty(value4, gltfMaterial, "OcclusionTexture");
		}
		if (token.TryGetToken<JObject>("pbrMetallicRoughness", out var value5))
		{
			if (value5.TryGetToken<JArray>("baseColorFactor", out var value6))
			{
				gltfMaterial.AddProperty("PbrMetallicRoughness.BaseColorFactor", ConvertColor(value6), isTexture: false);
			}
			if (value5.TryGetValue<float>("metallicFactor", out var value7))
			{
				gltfMaterial.AddProperty("PbrMetallicRoughness.MetallicFactor", value7, isTexture: false);
			}
			if (value5.TryGetValue<float>("roughnessFactor", out var value8))
			{
				gltfMaterial.AddProperty("PbrMetallicRoughness.RoughnessFactor", value8, isTexture: false);
			}
			if (value5.TryGetToken<JObject>("baseColorTexture", out var value9))
			{
				AddTextureProperty(value9, gltfMaterial, "PbrMetallicRoughness.BaseColorTexture");
			}
			if (value5.TryGetToken<JObject>("metallicRoughnessTexture", out var value10))
			{
				AddTextureProperty(value10, gltfMaterial, "PbrMetallicRoughness.MetallicRoughnessTexture");
			}
		}
		if (token.TryGetToken<JObject>("extensions", out var value11) && value11.TryGetToken<JObject>("KHR_materials_pbrSpecularGlossiness", out var value12))
		{
			if (value12.TryGetToken<JArray>("diffuseFactor", out var value13))
			{
				gltfMaterial.AddProperty("PbrSpecularGlossiness.DiffuseFactor", ConvertColor(value13), isTexture: false);
			}
			if (value12.TryGetValue<float>("glossinessFactor", out var value14))
			{
				gltfMaterial.AddProperty("PbrSpecularGlossiness.GlossinessFactor", value14, isTexture: false);
			}
			if (value12.TryGetToken<JArray>("specularFactor", out var value15))
			{
				gltfMaterial.AddProperty("PbrSpecularGlossiness.SpecularFactor", ConvertColor(value15), isTexture: false);
			}
			if (value12.TryGetToken<JObject>("diffuseTexture", out var value16))
			{
				AddTextureProperty(value16, gltfMaterial, "PbrSpecularGlossiness.DiffuseTexture");
			}
			if (value12.TryGetToken<JObject>("specularGlossinessTexture", out var value17))
			{
				AddTextureProperty(value17, gltfMaterial, "PbrSpecularGlossiness.SpecularGlossinessTexture");
			}
		}
		if (token.GetStringValue("alphaMode") == "BLEND")
		{
			gltfMaterial.AddProperty("Alpha", 0.9999f, isTexture: false);
		}
		return gltfMaterial;
	}

	private void AddTextureProperty(JObject rawTexture, GltfMaterial gltfMaterial, string propertyName)
	{
		int value = GltfInterface.GetValue(rawTexture, "index", 0);
		GltfTexture gltfTexture = ((_textures != null && value >= 0 && value <= _textures.Count - 1) ? ((GltfTexture)_textures[value]) : null);
		if (gltfTexture == null)
		{
			if (_reader.AssetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.Log($"Invalid texture index: {value}");
			}
			return;
		}
		Vector2 textureOffset = Vector2.zero;
		Vector2 textureTiling = Vector2.one;
		if (rawTexture.TryGetToken<JObject>("extensions", out var value2) && value2.TryGetValue("KHR_texture_transform", out JToken value3))
		{
			JArray token = value3.GetToken<JArray>("offset");
			float value4 = value3.GetValue("rotation", 0f);
			JArray token2 = value3.GetToken<JArray>("scale");
			if (_textures != null && value >= 0 && value <= _textures.Count - 1)
			{
				textureOffset = ((token != null) ? ConvertVector2(token) : Vector2.zero);
				if (token != null)
				{
					textureOffset.y = 0f - textureOffset.y;
				}
				if (value4 != 0f && _reader.AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.LogWarning($"Texture with id {value} uses UV rotation, which is not supported by TriLib yet.");
				}
				textureTiling = ((token2 != null) ? ConvertVector2(token2) : Vector2.one);
				if (token2 != null)
				{
					textureOffset.y -= textureTiling.y - 1f;
				}
			}
		}
		TextureWrapMode wrapU;
		TextureWrapMode wrapV;
		if (((JObject)textures[value]).TryGetValue<int>("sampler", out var value5))
		{
			JToken token3 = samplers[value5];
			wrapU = ConvertWrapMode(token3.GetValue("wrapS", 10497));
			wrapV = ConvertWrapMode(token3.GetValue("wrapT", 10497));
		}
		else
		{
			wrapU = TextureWrapMode.Repeat;
			wrapV = TextureWrapMode.Repeat;
		}
		gltfTexture = gltfTexture.GetTextureWithTilingAndOffset(_textures, textureTiling, textureOffset, wrapU, wrapV);
		gltfMaterial.AddProperty(propertyName, gltfTexture, isTexture: true);
	}

	private byte[] ExternalReferenceSolver(string filename)
	{
		if (filename == null)
		{
			if (_buffersData[0] == null)
			{
				_stream.Seek(0L, SeekOrigin.Begin);
				return LoadBinaryBuffer(_stream);
			}
			return _buffersData[0];
		}
		using Stream stream = _reader.ReadExternalFile(filename);
		return stream?.ReadBytes();
	}

	private Matrix4x4 ConvertMatrix(JArray nodeMatrix)
	{
		return new Matrix4x4
		{
			[0] = nodeMatrix[0].Value<float>(),
			[1] = nodeMatrix[1].Value<float>(),
			[2] = nodeMatrix[2].Value<float>(),
			[3] = nodeMatrix[3].Value<float>(),
			[4] = nodeMatrix[4].Value<float>(),
			[5] = nodeMatrix[5].Value<float>(),
			[6] = nodeMatrix[6].Value<float>(),
			[7] = nodeMatrix[7].Value<float>(),
			[8] = nodeMatrix[8].Value<float>(),
			[9] = nodeMatrix[9].Value<float>(),
			[10] = nodeMatrix[10].Value<float>(),
			[11] = nodeMatrix[11].Value<float>(),
			[12] = nodeMatrix[12].Value<float>(),
			[13] = nodeMatrix[13].Value<float>(),
			[14] = nodeMatrix[14].Value<float>(),
			[15] = nodeMatrix[15].Value<float>()
		};
	}

	private GltfGeometry GetGeometry(IGeometryGroup geometryGroup, int materialIndex)
	{
		return geometryGroup.GetGeometry<GltfGeometry>(_reader.AssetLoaderContext, materialIndex, isQuad: false);
	}

	private static Quaternion ConvertRotation(JArray nodeRotation)
	{
		return new Quaternion(nodeRotation[0].Value<float>(), nodeRotation[1].Value<float>(), nodeRotation[2].Value<float>(), nodeRotation[3].Value<float>());
	}

	private Vector2 ConvertVector2(JArray value)
	{
		return new Vector2(value[0].Value<float>(), value[1].Value<float>());
	}

	private Vector3 ConvertVector3(JArray value)
	{
		return new Vector3(value[0].Value<float>(), value[1].Value<float>(), value[2].Value<float>());
	}

	private static Color ConvertColor(JArray value)
	{
		if (value.Count == 3)
		{
			return new Color(value[0].Value<float>(), value[1].Value<float>(), value[2].Value<float>(), 1f);
		}
		return new Color(value[0].Value<float>(), value[1].Value<float>(), value[2].Value<float>(), value[3].Value<float>());
	}

	private Vector3 TransformVector(Vector3 vertex)
	{
		return vertex * _reader.AssetLoaderContext.Options.ScaleFactor;
	}

	private static JObject LoadModel(Stream stream)
	{
		bool flag = false;
		if ((0 | stream.ReadByte() | (stream.ReadByte() << 8) | (stream.ReadByte() << 16) | (stream.ReadByte() << 24)) == 1179937895)
		{
			flag = true;
		}
		stream.Position = 0L;
		return JObject.Parse(flag ? ParseBinary(stream) : ParseText(stream));
	}

	private static string ParseBinary(Stream stream)
	{
		BinaryReader binaryReader = new BinaryReader(stream);
		ReadBinaryHeader(binaryReader);
		byte[] bytes = ReadBinaryChunk(binaryReader, 1313821514u);
		return Encoding.UTF8.GetString(bytes);
	}

	private static string ParseText(Stream stream)
	{
		return Encoding.UTF8.GetString(stream.ReadBytes());
	}

	private static void ReadBinaryHeader(BinaryReader binaryReader)
	{
		uint num = binaryReader.ReadUInt32();
		if (num != 1179937895)
		{
			throw new InvalidDataException($"Unexpected magic number: {num}");
		}
		uint num2 = binaryReader.ReadUInt32();
		if (num2 != 2)
		{
			throw new InvalidDataException($"Unknown version number: {num2}");
		}
		uint num3 = binaryReader.ReadUInt32();
		long length = binaryReader.BaseStream.Length;
		if (num3 != length)
		{
			throw new InvalidDataException($"The specified length of the file ({num3}) is not equal to the actual length of the file ({length}).");
		}
	}

	private static byte[] ReadBinaryChunk(BinaryReader binaryReader, uint format)
	{
		uint num2;
		byte[] result;
		do
		{
			uint num = binaryReader.ReadUInt32();
			if ((num & 3) != 0)
			{
				throw new InvalidDataException($"The chunk must be padded to 4 bytes: {num}");
			}
			num2 = binaryReader.ReadUInt32();
			result = binaryReader.ReadBytes((int)num);
		}
		while (num2 != format);
		return result;
	}

	private static byte[] LoadBinaryBuffer(Stream stream)
	{
		BinaryReader binaryReader = new BinaryReader(stream);
		ReadBinaryHeader(binaryReader);
		return ReadBinaryChunk(binaryReader, 5130562u);
	}

	private static byte[] LoadBinaryBuffer(JArray buffers, int bufferIndex, Func<string, byte[]> externalReferenceSolver, int bufferViewByteOffset = 0)
	{
		JObject obj = (JObject)buffers[bufferIndex];
		byte[] array = LoadBinaryBufferUnchecked(obj, externalReferenceSolver);
		if (array == null)
		{
			throw new Exception("The gLTF parser could not find a dependency binary file.");
		}
		int value = GltfInterface.GetValue(obj, "byteLength", 0);
		if (array.Length < value || array.Length - value > 3)
		{
			throw new InvalidDataException($"The buffer length is {array.Length}, expected {value}");
		}
		if (bufferViewByteOffset > 0)
		{
			byte[] array2 = new byte[array.Length - bufferViewByteOffset];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = array[bufferViewByteOffset + i];
			}
			array = array2;
		}
		return array;
	}

	private static byte[] LoadBinaryBufferUnchecked(JObject buffer, Func<string, byte[]> externalReferenceSolver)
	{
		string stringValue = buffer.GetStringValue("uri");
		return TryLoadBase64BinaryBufferUnchecked(stringValue, "data:application/gltf-buffer;base64,") ?? TryLoadBase64BinaryBufferUnchecked(stringValue, "data:application/octet-stream;base64,") ?? externalReferenceSolver(stringValue);
	}

	private static byte[] TryLoadBase64BinaryBufferUnchecked(string uri, string prefix)
	{
		if (uri == null || !uri.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return Convert.FromBase64String(uri.Substring(prefix.Length));
	}

	private static byte[] OpenImageFileBytes(JArray images, JArray buffers, JArray bufferViews, int imageIndex, Func<string, byte[]> externalReferenceSolver)
	{
		JToken token = images[imageIndex];
		string stringValue = token.GetStringValue("uri");
		if (token.TryGetValue<int>("bufferView", out var value))
		{
			JToken token2 = bufferViews[value];
			return LoadBinaryBuffer(buffers, token2.GetValue("buffer", 0), externalReferenceSolver, token2.GetValue("byteOffset", 0));
		}
		if (stringValue.StartsWith("data:image/"))
		{
			return OpenEmbeddedImageBytes(stringValue);
		}
		return externalReferenceSolver(stringValue);
	}

	private static byte[] OpenEmbeddedImageBytes(string uri)
	{
		string text = null;
		if (uri.StartsWith("data:image/png;base64,"))
		{
			text = uri.Substring("data:image/png;base64,".Length);
		}
		if (uri.StartsWith("data:image/jpeg;base64,"))
		{
			text = uri.Substring("data:image/jpeg;base64,".Length);
		}
		if (text == null)
		{
			return null;
		}
		return Convert.FromBase64String(text);
	}
}
