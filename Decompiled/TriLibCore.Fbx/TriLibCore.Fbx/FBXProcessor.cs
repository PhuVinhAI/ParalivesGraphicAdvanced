using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LibTessDotNet;
using TriLibCore.Extensions;
using TriLibCore.Fbx.ASCII;
using TriLibCore.Fbx.Binary;
using TriLibCore.Fbx.Reader;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Pooling;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXProcessor
{
	public const int StringCapacity = 5000;

	public const int GeometriesCapacity = 32;

	public const int BonesCapacity = 32;

	private const string PropertiesTemplateName = "PropertyTemplate";

	private FBXDocument _document;

	public FBXNode[] Nodes;

	public FBXProperty[] Properties;

	public readonly FbxReader Reader;

	public int ActiveBasePropertyIndex = -1;

	public int ActiveDataSize;

	public int ActiveSubDataSize;

	public BinaryReader ActiveBinaryReader;

	public FBXASCIIReader ActiveASCIIReader;

	private int _nodeIndex;

	public readonly Dictionary<long, string> Strings = new Dictionary<long, string>(5000);

	public FBXBinaryReader FBXBinaryReader;

	private const int VerticesCapacity = 8;

	private const int MaximumVerticesPerHull = 2048;

	private readonly int[] _vertexIndicesBuffer = new int[2048];

	public string PropertiesName
	{
		get
		{
			if (_document.Version < 7000)
			{
				return "Properties60";
			}
			return "Properties70";
		}
	}

	public int PropertiesCount { get; private set; }

	private static void VerticesByVertexBlendShape(PropertyAccessorFloat values, int count, FBXBlendShapeGeometryGroup geometryGroup)
	{
		Vector3[] array = new Vector3[count / 3];
		for (int i = 0; i < array.Length; i++)
		{
			float x = values[i * 3];
			float y = values[i * 3 + 1];
			float z = values[i * 3 + 2];
			Vector3 vector = new Vector3(x, y, z);
			array[i] = vector;
		}
		geometryGroup.Vertices = array;
	}

	private static void NormalsByVertexBlendShape(PropertyAccessorFloat values, int count, FBXBlendShapeGeometryGroup geometryGroup)
	{
		Vector3[] array = new Vector3[count / 3];
		for (int i = 0; i < array.Length; i++)
		{
			float x = values[i * 3];
			float y = values[i * 3 + 1];
			float z = values[i * 3 + 2];
			Vector3 vector = new Vector3(x, y, z);
			array[i] = vector;
		}
		geometryGroup.Normals = array;
	}

	private FBXImplementation ProcessImplementation(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXImplementation fBXImplementation = new FBXImplementation(_document, name, objectId, objectClass);
		if (node.Valid)
		{
			FBXNode nodeByName = node.GetNodeByName(PropertiesName);
			if (nodeByName.NodesCount > 0)
			{
				foreach (FBXNode item in nodeByName)
				{
					FBXProperties properties = item.Properties;
					switch (properties.GetStringValue(0))
					{
					case "ShaderLanguage":
						properties = item.Properties;
						fBXImplementation.ShaderLanguage = properties.GetStringValue(4);
						break;
					case "ShaderLanguageVersion":
						properties = item.Properties;
						fBXImplementation.ShaderLanguageVersion = properties.GetIntValue(4);
						break;
					case "RenderAPI":
						properties = item.Properties;
						fBXImplementation.RenderAPI = properties.GetStringValue(4);
						break;
					case "RootBindingName":
						properties = item.Properties;
						fBXImplementation.RootBindingName = properties.GetStringValue(4);
						break;
					}
				}
			}
		}
		return fBXImplementation;
	}

	private FBXBindingTable ProcessBindingTable(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXBindingTable fBXBindingTable = new FBXBindingTable(_document, name, objectId, objectClass);
		if (node.Valid)
		{
			FBXNode nodeByName = node.GetNodeByName(PropertiesName);
			if (nodeByName.NodesCount > 0)
			{
				foreach (FBXNode item in nodeByName)
				{
					FBXProperties properties = item.Properties;
					string stringValue = properties.GetStringValue(0);
					if (!(stringValue == "TargetName"))
					{
						if (stringValue == "TargetType")
						{
							properties = item.Properties;
							fBXBindingTable.TargetType = properties.GetStringValue(4);
						}
					}
					else
					{
						properties = item.Properties;
						fBXBindingTable.TargetName = properties.GetStringValue(4);
					}
				}
			}
			foreach (FBXNode item2 in node.GetNodesByName("Entry"))
			{
				FBXProperties properties = item2.Properties;
				string text = properties.GetStringValue(0);
				int num = text.LastIndexOf("|", StringComparison.Ordinal);
				if (num > -1)
				{
					text = text.Substring(num + 1);
				}
				properties = item2.Properties;
				string stringValue2 = properties.GetStringValue(2);
				properties = item2.Properties;
				string stringValue3 = properties.GetStringValue(1);
				properties = item2.Properties;
				string stringValue4 = properties.GetStringValue(3);
				string key = ((stringValue3 == "FbxPropertyEntry") ? text : stringValue2);
				string value = ((stringValue4 == "FbxSemanticEntry") ? stringValue2 : text);
				fBXBindingTable.Entries.Add(key, value);
			}
		}
		return fBXBindingTable;
	}

	public FBXProcessor(FbxReader reader)
	{
		Reader = reader;
	}

	public static long GetHash(IList<byte> bytes, int count)
	{
		return HashUtils.GetHash(bytes, count);
	}

	public FBXRootModel Process(FBXNode rootNode, bool isBinary)
	{
		_document = new FBXDocument(isBinary, rootNode);
		ProcessHeaderExtension(rootNode);
		Reader.UpdateLoadingPercentage(1f, 1);
		ProcessGlobalSettings(rootNode);
		Reader.UpdateLoadingPercentage(1f, 2);
		ProcessDefinitions(rootNode);
		Reader.UpdateLoadingPercentage(1f, 3);
		ProcessObjects(rootNode);
		Reader.UpdateLoadingPercentage(1f, 4);
		ProcessConnections(rootNode);
		Reader.UpdateLoadingPercentage(1f, 5);
		if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None || Reader.AssetLoaderContext.Options.ImportBlendShapes)
		{
			PostProcessDeformers();
			Reader.UpdateLoadingPercentage(1f, 6);
		}
		PostProcessModels();
		Reader.UpdateLoadingPercentage(1f, 7);
		if (FbxReader.PivotMode != FBXPivotMode.Legacy)
		{
			ProcessPivots(_document);
			Reader.UpdateLoadingPercentage(1f, 8);
		}
		if (Reader.AssetLoaderContext.Options.ImportMeshes)
		{
			PostProcessGeometries();
			PostProcessModelGeometries();
			Reader.UpdateLoadingPercentage(1f, 9);
		}
		if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None)
		{
			PostProcessAnimations();
			Reader.UpdateLoadingPercentage(1f, 10);
		}
		if (Reader.AssetLoaderContext.Options.ImportTextures)
		{
			PostProcessTextures();
			Reader.UpdateLoadingPercentage(1f, 11);
		}
		if (Reader.AssetLoaderContext.Options.ImportCameras)
		{
			PostProcessCameras();
		}
		return _document;
	}

	private void PostProcessCameras()
	{
		for (int i = 0; i < _document.AllCameras.Count; i++)
		{
			((FBXCamera)_document.AllCameras[i]).Setup();
		}
	}

	private void PostProcessTextures()
	{
		for (int i = 0; i < _document.AllTextures.Count; i++)
		{
			((FBXTexture)_document.AllTextures[i]).ReleaseTemporary();
		}
	}

	private static void SplitObjectNameData(string nameData, out string name, out string type)
	{
		bool flag = false;
		int num = nameData.IndexOf("\0\u0001", StringComparison.Ordinal);
		if (num < 0)
		{
			num = nameData.IndexOf("::", StringComparison.Ordinal);
		}
		else
		{
			flag = true;
		}
		if (num >= 0)
		{
			string text = nameData.Substring(0, num);
			string text2 = nameData.Substring(num + 2);
			type = (flag ? text2 : text);
			name = (flag ? text : text2);
		}
		else
		{
			type = null;
			name = null;
		}
	}

	public void SetupPropertiesBuffer(int totalPropertiesCount)
	{
		Properties = new FBXProperty[totalPropertiesCount];
	}

	public void SetupNodesBuffer(int totalNodesCount)
	{
		Nodes = new FBXNode[totalNodesCount];
	}

	public void SetNodeNext(int nodeIndex, int nextNodeIndex)
	{
		FBXNode fBXNode = Nodes[nodeIndex];
		fBXNode.NextNodeIndex = nextNodeIndex;
		Nodes[nodeIndex] = fBXNode;
	}

	public void SetNodeArrayBasePropertyIndex(int nodeIndex, int baseIndex)
	{
		FBXNode fBXNode = Nodes[nodeIndex];
		fBXNode.Properties.BasePropertyIndex = baseIndex;
		Nodes[nodeIndex] = fBXNode;
	}

	public int AddNode(FBXNode node)
	{
		Nodes[_nodeIndex] = node;
		return _nodeIndex++;
	}

	public FBXNode GetNode(int nodeIndex)
	{
		if (nodeIndex < 0)
		{
			return default(FBXNode);
		}
		return Nodes[nodeIndex];
	}

	public void AddProperty(FBXProperty property)
	{
		Properties[PropertiesCount++] = property;
	}

	public FBXProperty GetProperty(int baseIndex, int index)
	{
		int num = baseIndex + index;
		if (num >= Properties.Length)
		{
			return default(FBXProperty);
		}
		return Properties[num];
	}

	private void UpdateProperty(int baseIndex, int index, FBXProperty property)
	{
		int num = baseIndex + index;
		Properties[num] = property;
	}

	public void ReleaseBinaryProperty(int basePropertyIndex, int index)
	{
		FBXProperty property = GetProperty(basePropertyIndex, index);
		if (property.Encoded)
		{
			property.Dispose();
			UpdateProperty(basePropertyIndex, index, property);
		}
	}

	public FBXProperty LoadProperty(int basePropertyIndex, int index, out BinaryReader binaryReader)
	{
		ActiveBasePropertyIndex = basePropertyIndex;
		FBXProperty property = GetProperty(ActiveBasePropertyIndex, index);
		binaryReader = FBXBinaryReader;
		return property;
	}

	public FBXProperty LoadArrayProperty(int basePropertyIndex)
	{
		FBXProperty property = GetProperty(basePropertyIndex, 0);
		if (basePropertyIndex == ActiveBasePropertyIndex)
		{
			return property;
		}
		ActiveDataSize = property.GetDataSize(out ActiveSubDataSize);
		if (property.CanDecode)
		{
			long position = FBXBinaryReader.BaseStream.Position;
			property.Decoded = new ArrayPool<byte>(ActiveDataSize);
			FBXBinaryReader.BaseStream.Seek(property.OriginalPosition + 2, SeekOrigin.Begin);
			FBXBinaryReader.Inflater.Reset();
			FBXBinaryReader.InflaterInputStream.Read(property.Decoded.Array, 0, ActiveDataSize);
			FBXBinaryReader.BaseStream.Seek(position, SeekOrigin.Begin);
			property.Position = 0L;
			property.DecodedMemoryStream = new MemoryStream(property.Decoded.Array);
			property.DecodedBinaryReader = new BinaryReader(property.DecodedMemoryStream, Encoding.UTF8, leaveOpen: true);
			UpdateProperty(basePropertyIndex, 0, property);
		}
		ActiveBasePropertyIndex = basePropertyIndex;
		return property;
	}

	public void SetActiveBinaryReader(FBXProperty activeProperty)
	{
		ActiveBinaryReader = (FBXBinaryReader.BinaryIsEncoded(activeProperty) ? activeProperty.DecodedBinaryReader : FBXBinaryReader);
	}

	private static string ParseAnimationProperty(string property)
	{
		if (property.SplitNoAlloc('|', out var buffer) <= 1)
		{
			return buffer[0];
		}
		return buffer[1];
	}

	private FBXAnimationCurveNode ProcessAnimationCurveNode(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXAnimationCurveNode fBXAnimationCurveNode = new FBXAnimationCurveNode(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.AnimationCurveNodes.Add(fBXAnimationCurveNode);
		}
		FBXNode nodeByName = node.GetNodeByName(PropertiesName);
		if (nodeByName.Valid && nodeByName.NodesCount > 0)
		{
			foreach (FBXNode item in nodeByName)
			{
				FBXProperties properties = item.Properties;
				if (properties.GetStringValue(0).SplitNoAlloc('|', out var buffer) == 2)
				{
					switch (buffer[1])
					{
					case "X":
						properties = item.Properties;
						fBXAnimationCurveNode.DX = properties.GetFloatValue(4);
						break;
					case "Y":
						properties = item.Properties;
						fBXAnimationCurveNode.DY = properties.GetFloatValue(4);
						break;
					case "Z":
						properties = item.Properties;
						fBXAnimationCurveNode.DZ = properties.GetFloatValue(4);
						break;
					case "DeformPercent":
						properties = item.Properties;
						fBXAnimationCurveNode.DeformPercent = properties.GetFloatValue(4);
						break;
					case "Visibility":
						properties = item.Properties;
						fBXAnimationCurveNode.Visibility = properties.GetFloatValue(4);
						break;
					}
				}
			}
		}
		return fBXAnimationCurveNode;
	}

	private FBXAnimationCurve ProcessAnimationCurve(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXAnimationCurve fBXAnimationCurve = new FBXAnimationCurve(_document, name, objectId, objectClass);
		if (objectId != -1)
		{
			fBXAnimationCurve.Node = node;
			FBXNode nodeByName = node.GetNodeByName("KeyTime");
			FBXNode nodeByName2 = node.GetNodeByName("KeyValueFloat");
			FBXNode nodeByName3 = node.GetNodeByName("KeyAttrDataFloat");
			FBXNode nodeByName4 = node.GetNodeByName("KeyAttrRefCount");
			FBXNode nodeByName5 = node.GetNodeByName("KeyAttrFlags");
			FBXNode nodeByName6 = node.GetNodeByName("Pre-Extrapolation");
			if (nodeByName6.Valid)
			{
				string stringValue = nodeByName6.GetNodeByName("Type").Properties.GetStringValue(0);
				int intValue = nodeByName6.GetNodeByName("Repetition").Properties.GetIntValue(0);
				fBXAnimationCurve.PreExtrapolationType = ParseExtrapolationType(stringValue[0]);
				fBXAnimationCurve.PreExtrapolationRepetition = intValue;
			}
			else
			{
				fBXAnimationCurve.PreExtrapolationType = 1;
				fBXAnimationCurve.PreExtrapolationRepetition = -1;
			}
			FBXNode nodeByName7 = node.GetNodeByName("Post-Extrapolation");
			if (nodeByName7.Valid)
			{
				string stringValue2 = nodeByName7.GetNodeByName("Type").Properties.GetStringValue(0);
				int intValue2 = nodeByName7.GetNodeByName("Repetition").Properties.GetIntValue(0);
				fBXAnimationCurve.PostExtrapolationType = ParseExtrapolationType(stringValue2[0]);
				fBXAnimationCurve.PostExtrapolationRepetition = intValue2;
			}
			else
			{
				fBXAnimationCurve.PostExtrapolationType = 1;
				fBXAnimationCurve.PostExtrapolationRepetition = -1;
			}
			if (!nodeByName.Valid || !nodeByName2.Valid)
			{
				throw new Exception("Invalid animation curve");
			}
			fBXAnimationCurve.KeyTimes = nodeByName.Properties.GetLongValues();
			fBXAnimationCurve.KeyValues = nodeByName2.Properties.GetFloatValues();
			fBXAnimationCurve.KeyAttrRefCounts = nodeByName4.Properties.GetIntValues();
			fBXAnimationCurve.KeyAttrDataValues = nodeByName3.Properties.GetIEE754Values();
			fBXAnimationCurve.KeyFlags = nodeByName5.Properties.GetIntValues();
			_document.AnimationCurves.Add(fBXAnimationCurve);
		}
		return fBXAnimationCurve;
	}

	private static int ParseExtrapolationType(char type)
	{
		return type switch
		{
			'K' => 4, 
			'M' => 3, 
			'R' => 2, 
			_ => 1, 
		};
	}

	private static void UpdateMatrix(FBXAnimatedMatrices matrices, FBXMatrixType matrixType, int fieldIndex, FBXAnimationLayer animationLayer, float newValue, Vector4? tangentsAndWeights = null)
	{
		float num = animationLayer.Weight / 100f;
		float num2 = matrices.GetField(matrixType, fieldIndex, includeModel: false);
		switch (animationLayer.BlendMode)
		{
		case FBXAnimationLayerBlendMode.eBlendAdditive:
			switch (matrixType)
			{
			case FBXMatrixType.LclScaling:
				num2 = ((animationLayer.ScaleAccumulationMode == FBXScaleAccumulationMode.eScaleAdditive) ? (num2 + newValue) : (Mathf.Pow(num2, num) * newValue));
				break;
			case FBXMatrixType.LclRotation:
				if (animationLayer.RotationAccumulationMode == FBXRotationAccumulationOrder.eRotationByChannel)
				{
					throw new Exception("Unsupported FBX matrix accumulation mode");
				}
				num2 += newValue * num;
				break;
			default:
				num2 += newValue * num;
				break;
			}
			break;
		case FBXAnimationLayerBlendMode.eBlendOverride:
			num2 = newValue * num;
			break;
		case FBXAnimationLayerBlendMode.eBlendOverridePassthrough:
			num2 = Mathf.Lerp(num2, newValue, num);
			break;
		}
		matrices.UpdateField(matrixType, fieldIndex, num2, tangentsAndWeights.GetValueOrDefault(), includeModel: false);
	}

	private static void UpdateBlendShapeChannels(FBXBlendShapeChannels matrices, string channelName, FBXAnimationLayer animationLayer, float newValue, Vector4? tangentsAndWeights = null)
	{
		float num = animationLayer.Weight / 100f;
		int channelIndex = matrices.GetChannelIndex(channelName);
		float num2 = matrices.GetMatrix(channelIndex);
		switch (animationLayer.BlendMode)
		{
		case FBXAnimationLayerBlendMode.eBlendAdditive:
			num2 += newValue * num;
			break;
		case FBXAnimationLayerBlendMode.eBlendOverride:
			num2 = newValue * num;
			break;
		case FBXAnimationLayerBlendMode.eBlendOverridePassthrough:
			num2 = Mathf.Lerp(num2, newValue, num);
			break;
		}
		matrices.Update(channelIndex, num2, tangentsAndWeights.GetValueOrDefault());
	}

	private void PostProcessAnimations()
	{
		SortedSet<long> sortedSet = new SortedSet<long>();
		FBXAnimatedMatrices animatedMatrices = new FBXAnimatedMatrices();
		FBXBlendShapeChannels blendShapeChannels = new FBXBlendShapeChannels();
		FBXGenericAnimationCurve[] array = new FBXGenericAnimationCurve[512];
		int[] axis = new int[3];
		for (int i = 0; i < _document.AllAnimations.Count; i++)
		{
			FBXAnimationStack fBXAnimationStack = (FBXAnimationStack)_document.AllAnimations[i];
			if (fBXAnimationStack.AnimatedModels == null)
			{
				continue;
			}
			long localStart = fBXAnimationStack.LocalStart;
			long localStop = fBXAnimationStack.GetLocalStop();
			long num = (long)((float)_document.ConvertToFBXTime(1f / fBXAnimationStack.FrameRate) * Reader.AssetLoaderContext.Options.ResampleFrequency);
			foreach (FBXModel animatedModel in fBXAnimationStack.AnimatedModels)
			{
				FBXGenericAnimationCurve localPositionKeyframesX = null;
				FBXGenericAnimationCurve localPositionKeyframesY = null;
				FBXGenericAnimationCurve localPositionKeyframesZ = null;
				FBXGenericAnimationCurve localRotationKeyframesX = null;
				FBXGenericAnimationCurve localRotationKeyframesY = null;
				FBXGenericAnimationCurve localRotationKeyframesZ = null;
				FBXGenericAnimationCurve localRotationKeyframesW = null;
				FBXGenericAnimationCurve localScaleKeyframesX = null;
				FBXGenericAnimationCurve localScaleKeyframesY = null;
				FBXGenericAnimationCurve localScaleKeyframesZ = null;
				FBXGenericAnimationCurve visibilityKeyframes = null;
				axis[0] = 0;
				axis[1] = 1;
				axis[2] = 2;
				if (animatedModel.Parent == _document)
				{
					_document.ApplyDocumentOrientation(ref axis);
				}
				int curvesCount = 0;
				if (animatedModel.Layers.TryGetValue(fBXAnimationStack, out var value))
				{
					foreach (FBXAnimationLayer item in value)
					{
						if (animatedModel.AnimatedTimes == null || !animatedModel.AnimatedTimes.TryGetValue(item, out var value2))
						{
							continue;
						}
						sortedSet.Clear();
						sortedSet.UnionWith(value2);
						long min = value2.Min;
						long max = value2.Max;
						for (long num2 = min; num2 <= max; num2 += num)
						{
							sortedSet.Add(num2);
						}
						foreach (long item2 in sortedSet)
						{
							if (item2 <= localStop)
							{
								ProcessResampled(animatedMatrices, animatedModel, blendShapeChannels, item, item2, localStart, axis, ref curvesCount, ref localRotationKeyframesX, ref localRotationKeyframesY, ref localRotationKeyframesZ, ref localRotationKeyframesW);
							}
						}
						foreach (long item3 in value2)
						{
							if (item3 <= localStop)
							{
								ProcessCommon(animatedMatrices, animatedModel, blendShapeChannels, item, item3, localStart, axis, ref curvesCount, array, ref visibilityKeyframes, ref localPositionKeyframesX, ref localPositionKeyframesY, ref localPositionKeyframesZ, ref localScaleKeyframesX, ref localScaleKeyframesY, ref localScaleKeyframesZ);
							}
						}
					}
				}
				List<IAnimationCurve> list = new List<IAnimationCurve>(curvesCount + array.Length);
				foreach (FBXGenericAnimationCurve fBXGenericAnimationCurve in array)
				{
					if (fBXGenericAnimationCurve == null)
					{
						break;
					}
					list.Add(fBXGenericAnimationCurve);
				}
				if (localPositionKeyframesX != null)
				{
					list.Add(localPositionKeyframesX);
				}
				if (localPositionKeyframesY != null)
				{
					list.Add(localPositionKeyframesY);
				}
				if (localPositionKeyframesZ != null)
				{
					list.Add(localPositionKeyframesZ);
				}
				if (localRotationKeyframesX != null)
				{
					list.Add(localRotationKeyframesX);
					list.Add(localRotationKeyframesY);
					list.Add(localRotationKeyframesZ);
					list.Add(localRotationKeyframesW);
				}
				if (localScaleKeyframesX != null)
				{
					list.Add(localScaleKeyframesX);
					list.Add(localScaleKeyframesY);
					list.Add(localScaleKeyframesZ);
				}
				if (visibilityKeyframes != null)
				{
					list.Add(visibilityKeyframes);
				}
				if (fBXAnimationStack.AnimationCurveBindings == null)
				{
					fBXAnimationStack.AnimationCurveBindings = new List<IAnimationCurveBinding>();
				}
				fBXAnimationStack.AnimationCurveBindings.Add(new FBXAnimationCurveBinding
				{
					Model = animatedModel,
					AnimationCurves = list
				});
			}
		}
	}

	private void ProcessCommon(FBXAnimatedMatrices animatedMatrices, FBXModel model, FBXBlendShapeChannels blendShapeChannels, FBXAnimationLayer animationLayer, long animationTime, long animationStart, int[] modelAxisOrder, ref int curvesCount, FBXGenericAnimationCurve[] blendShapeAnimationCurves, ref FBXGenericAnimationCurve visibilityKeyframes, ref FBXGenericAnimationCurve localPositionKeyframesX, ref FBXGenericAnimationCurve localPositionKeyframesY, ref FBXGenericAnimationCurve localPositionKeyframesZ, ref FBXGenericAnimationCurve localScaleKeyframesX, ref FBXGenericAnimationCurve localScaleKeyframesY, ref FBXGenericAnimationCurve localScaleKeyframesZ)
	{
		animatedMatrices.Reset(model);
		blendShapeChannels.Reset();
		if (animationLayer.CurveNodesDictionary != null && animationLayer.CurveNodesDictionary.TryGetValue(model, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				FBXAnimationCurveNode fBXAnimationCurveNode = value[i];
				if (fBXAnimationCurveNode.AnimationCurves == null)
				{
					continue;
				}
				for (int j = 0; j < fBXAnimationCurveNode.AnimationCurves.Count; j++)
				{
					FBXAnimationCurve fBXAnimationCurve = fBXAnimationCurveNode.AnimationCurves[j];
					if (fBXAnimationCurve.KeyTimes.Count != 0 && fBXAnimationCurve.AnimationCurveNodeBinding.FieldIndex >= 0 && fBXAnimationCurveNode.AnimationCurveModelBinding.PropertyMatrixType != FBXMatrixType.LclRotation)
					{
						fBXAnimationCurve.GetKeyframe(animationTime, out var _, out var keyValue, out var tangents);
						UpdateMatrix(animatedMatrices, fBXAnimationCurveNode.AnimationCurveModelBinding.PropertyMatrixType, fBXAnimationCurve.AnimationCurveNodeBinding.FieldIndex, animationLayer, keyValue, tangents);
					}
				}
			}
		}
		if (animationLayer.GeometryCurveNodesDictionary != null && animationLayer.GeometryCurveNodesDictionary.TryGetValue(model, out var value2))
		{
			for (int k = 0; k < value2.Count; k++)
			{
				FBXAnimationCurveNode fBXAnimationCurveNode2 = value2[k];
				if (fBXAnimationCurveNode2.AnimationCurves == null)
				{
					continue;
				}
				string channelName = $"blendShape.{fBXAnimationCurveNode2.AnimationCurveBlendShapeBinding.BlendShapeSubDeformer.Geometry.Name}";
				for (int l = 0; l < fBXAnimationCurveNode2.AnimationCurves.Count; l++)
				{
					IList<FBXAnimationCurve> animationCurves = fBXAnimationCurveNode2.AnimationCurves;
					if (animationCurves != null)
					{
						for (int m = 0; m < animationCurves.Count; m++)
						{
							animationCurves[m].GetKeyframe(animationTime, out var _, out var keyValue2, out var tangents2);
							UpdateBlendShapeChannels(blendShapeChannels, channelName, animationLayer, keyValue2, tangents2);
						}
					}
				}
			}
		}
		float num = _document.ConvertFromFBXTime(animationTime - animationStart);
		if (!(num < 0f))
		{
			ProcessMatrices(animatedMatrices, model, out var localPosition, out var _, out var localScale);
			ProcessVisibilityTranslationAndScale(resampled: false, animatedMatrices, model, modelAxisOrder, num, localPosition, localScale, ref curvesCount, ref visibilityKeyframes, ref localPositionKeyframesX, ref localPositionKeyframesY, ref localPositionKeyframesZ, ref localScaleKeyframesX, ref localScaleKeyframesY, ref localScaleKeyframesZ);
			ProcessBlendShapes(resampled: false, blendShapeChannels, blendShapeAnimationCurves, num);
		}
	}

	private void ProcessResampled(FBXAnimatedMatrices animatedMatrices, FBXModel model, FBXBlendShapeChannels blendShapeChannels, FBXAnimationLayer animationLayer, long animationTime, long animationStart, int[] modelAxisOrder, ref int curvesCount, ref FBXGenericAnimationCurve localRotationKeyframesX, ref FBXGenericAnimationCurve localRotationKeyframesY, ref FBXGenericAnimationCurve localRotationKeyframesZ, ref FBXGenericAnimationCurve localRotationKeyframesW)
	{
		animatedMatrices.Reset(model);
		blendShapeChannels.Reset();
		if (animationLayer.CurveNodesDictionary != null && animationLayer.CurveNodesDictionary.TryGetValue(model, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				FBXAnimationCurveNode fBXAnimationCurveNode = value[i];
				if (fBXAnimationCurveNode.AnimationCurves == null)
				{
					continue;
				}
				for (int j = 0; j < fBXAnimationCurveNode.AnimationCurves.Count; j++)
				{
					FBXAnimationCurve fBXAnimationCurve = fBXAnimationCurveNode.AnimationCurves[j];
					if (fBXAnimationCurve.KeyTimes.Count != 0 && fBXAnimationCurve.AnimationCurveNodeBinding.FieldIndex >= 0 && fBXAnimationCurveNode.AnimationCurveModelBinding.PropertyMatrixType == FBXMatrixType.LclRotation)
					{
						float keyTime;
						float newValue = fBXAnimationCurve.Evaluate(animationTime, out keyTime);
						UpdateMatrix(animatedMatrices, fBXAnimationCurveNode.AnimationCurveModelBinding.PropertyMatrixType, fBXAnimationCurve.AnimationCurveNodeBinding.FieldIndex, animationLayer, newValue);
					}
				}
			}
		}
		float num = _document.ConvertFromFBXTime(animationTime - animationStart);
		if (!(num < 0f))
		{
			ProcessMatrices(animatedMatrices, model, out var _, out var localRotation, out var _);
			ProcessRotation(resampled: true, animatedMatrices, modelAxisOrder, num, localRotation, ref curvesCount, ref localRotationKeyframesX, ref localRotationKeyframesY, ref localRotationKeyframesZ, ref localRotationKeyframesW);
		}
	}

	private void ProcessBlendShapes(bool resampled, FBXBlendShapeChannels blendShapeChannels, IList<FBXGenericAnimationCurve> blendShapeAnimationCurves, float finalTime)
	{
		foreach (KeyValuePair<string, int> fieldIndex in blendShapeChannels.FieldIndices)
		{
			if (blendShapeAnimationCurves[fieldIndex.Value] == null)
			{
				blendShapeAnimationCurves[fieldIndex.Value] = new FBXGenericAnimationCurve(fieldIndex.Key, typeof(SkinnedMeshRenderer))
				{
					Name = fieldIndex.Key
				};
			}
			AddKeyToCurve(blendShapeAnimationCurves[fieldIndex.Value], finalTime, blendShapeChannels.GetMatrix(fieldIndex.Value), blendShapeChannels.GetTangentsAndWeights(fieldIndex.Value), resampled);
		}
	}

	private void ProcessMatrices(FBXMatrices matrices, FBXModel model, out Vector3 localPosition, out Quaternion localRotation, out Vector3 localScale)
	{
		matrices.TransformMatrices(Reader.AssetLoaderContext, out localPosition, out localRotation, out localScale);
		if (FbxReader.PivotMode != FBXPivotMode.Legacy && (model.BindPoses == null || model.BindPoses.Length == 0))
		{
			FBXMatrixType matrixType = ((FbxReader.PivotMode != FBXPivotMode.PreserveRotationPivot) ? FBXMatrixType.ScalingPivot : FBXMatrixType.RotationPivot);
			Vector3 matrix = matrices.GetMatrix(matrixType);
			localPosition += matrix;
			if (model.Parent != null && model.Parent != _document)
			{
				Vector3 matrix2 = ((FBXModel)model.Parent).Matrices.GetMatrix((FbxReader.PivotMode == FBXPivotMode.PreserveRotationPivot) ? FBXMatrixType.RotationPivot : FBXMatrixType.ScalingPivot);
				Matrix4x4 matrix4x = Matrix4x4.TRS(localPosition, localRotation, localScale);
				matrix = matrix4x.inverse.MultiplyPoint(-matrix2);
				matrix = matrix4x.MultiplyPoint(matrix);
				localPosition += matrix;
			}
		}
		if (model.Parent == _document)
		{
			_document.ApplyDocumentOrientation(ref localPosition, ref localRotation);
		}
		localPosition = _document.ScaleVector(localPosition, Reader.AssetLoaderContext.Options.UseFileScale, Reader.AssetLoaderContext.Options.ScaleFactor);
		if (_document.IsRightHanded)
		{
			Matrix4x4 value = Matrix4x4.TRS(localPosition, localRotation, localScale);
			value = RightHandToLeftHandConverter.ConvertMatrix(value);
			localPosition = value.GetMatrixPosition();
			localRotation = value.GetMatrixRotation(localScale);
			if ((model.ObjectType == FBXObjectType.Camera && ((FBXCamera)model).LookAtProperty == null) || model.ObjectType == FBXObjectType.Light)
			{
				localRotation *= Quaternion.Euler(0f, 180f, 0f);
			}
		}
	}

	private void ProcessRotation(bool resampled, FBXAnimatedMatrices matrices, int[] axisOrder, float finalTime, Quaternion localRotation, ref int curvesCount, ref FBXGenericAnimationCurve localRotationKeyframesX, ref FBXGenericAnimationCurve localRotationKeyframesY, ref FBXGenericAnimationCurve localRotationKeyframesZ, ref FBXGenericAnimationCurve localRotationKeyframesW)
	{
		if (matrices.HasMatrix(FBXMatrixType.LclRotation))
		{
			if (localRotationKeyframesX == null)
			{
				localRotationKeyframesX = new FBXGenericAnimationCurve("localRotation.x", typeof(Transform));
				localRotationKeyframesY = new FBXGenericAnimationCurve("localRotation.y", typeof(Transform));
				localRotationKeyframesZ = new FBXGenericAnimationCurve("localRotation.z", typeof(Transform));
				localRotationKeyframesW = new FBXGenericAnimationCurve("localRotation.w", typeof(Transform));
				curvesCount += 4;
			}
			if (localRotation.IsInvalid())
			{
				localRotation = Quaternion.identity;
			}
			AddKeyToCurve(localRotationKeyframesX, finalTime, localRotation.x, matrices.GetTangentsAndWeights(FBXMatrixType.LclRotation, axisOrder[0]), resampled);
			AddKeyToCurve(localRotationKeyframesY, finalTime, localRotation.y, matrices.GetTangentsAndWeights(FBXMatrixType.LclRotation, axisOrder[1]), resampled);
			AddKeyToCurve(localRotationKeyframesZ, finalTime, localRotation.z, matrices.GetTangentsAndWeights(FBXMatrixType.LclRotation, axisOrder[2]), resampled);
			AddKeyToCurve(localRotationKeyframesW, finalTime, localRotation.w, matrices.GetTangentsAndWeights(FBXMatrixType.LclRotation, axisOrder[0]), resampled);
		}
	}

	private void ProcessVisibilityTranslationAndScale(bool resampled, FBXAnimatedMatrices matrices, FBXModel model, int[] axisOrder, float finalTime, Vector3 localPosition, Vector3 localScale, ref int curvesCount, ref FBXGenericAnimationCurve visibilityKeyframes, ref FBXGenericAnimationCurve localPositionKeyframesX, ref FBXGenericAnimationCurve localPositionKeyframesY, ref FBXGenericAnimationCurve localPositionKeyframesZ, ref FBXGenericAnimationCurve localScaleKeyframesX, ref FBXGenericAnimationCurve localScaleKeyframesY, ref FBXGenericAnimationCurve localScaleKeyframesZ)
	{
		if (Reader.AssetLoaderContext.Options.ImportVisibility && model.GeometryGroup != null && matrices.HasMatrix(FBXMatrixType.Visibility))
		{
			if (visibilityKeyframes == null)
			{
				visibilityKeyframes = new FBXGenericAnimationCurve("m_Enabled", typeof(Renderer));
				curvesCount++;
			}
			float field = matrices.GetField(FBXMatrixType.Visibility, 0);
			AddKeyToCurve(visibilityKeyframes, finalTime, field, matrices.GetTangentsAndWeights(FBXMatrixType.Visibility, 0), resampled);
		}
		if (matrices.HasMatrix(FBXMatrixType.LclTranslation))
		{
			if (localPositionKeyframesX == null)
			{
				localPositionKeyframesX = new FBXGenericAnimationCurve("localPosition.x", typeof(Transform));
				localPositionKeyframesY = new FBXGenericAnimationCurve("localPosition.y", typeof(Transform));
				localPositionKeyframesZ = new FBXGenericAnimationCurve("localPosition.z", typeof(Transform));
				curvesCount += 3;
			}
			AddKeyToCurve(localPositionKeyframesX, finalTime, localPosition.x, matrices.GetTangentsAndWeights(FBXMatrixType.LclTranslation, axisOrder[0]), resampled);
			AddKeyToCurve(localPositionKeyframesY, finalTime, localPosition.y, matrices.GetTangentsAndWeights(FBXMatrixType.LclTranslation, axisOrder[1]), resampled);
			AddKeyToCurve(localPositionKeyframesZ, finalTime, localPosition.z, matrices.GetTangentsAndWeights(FBXMatrixType.LclTranslation, axisOrder[2]), resampled);
		}
		if (matrices.HasMatrix(FBXMatrixType.LclScaling))
		{
			if (localScaleKeyframesX == null)
			{
				localScaleKeyframesX = new FBXGenericAnimationCurve("localScale.x", typeof(Transform));
				localScaleKeyframesY = new FBXGenericAnimationCurve("localScale.y", typeof(Transform));
				localScaleKeyframesZ = new FBXGenericAnimationCurve("localScale.z", typeof(Transform));
				curvesCount += 3;
			}
			AddKeyToCurve(localScaleKeyframesX, finalTime, localScale.x, matrices.GetTangentsAndWeights(FBXMatrixType.LclScaling, 0), resampled);
			AddKeyToCurve(localScaleKeyframesY, finalTime, localScale.y, matrices.GetTangentsAndWeights(FBXMatrixType.LclScaling, 1), resampled);
			AddKeyToCurve(localScaleKeyframesZ, finalTime, localScale.z, matrices.GetTangentsAndWeights(FBXMatrixType.LclScaling, 2), resampled);
		}
	}

	private void AddKeyToCurve(FBXGenericAnimationCurve animationCurve, float finalTime, float finalValue, Vector4 tangentsAndWeights, bool resampled)
	{
		if (resampled)
		{
			if (animationCurve.AnimationCurve.length > 0)
			{
				Keyframe key = animationCurve.AnimationCurve[animationCurve.AnimationCurve.length - 1];
				float outTangent = (tangentsAndWeights[0] = (finalValue - key.value) / (finalTime - key.time));
				key.outTangent = outTangent;
				animationCurve.AnimationCurve.MoveKey(animationCurve.AnimationCurve.length - 1, key);
			}
			else
			{
				tangentsAndWeights[1] = 0f;
			}
			tangentsAndWeights[2] = 1f / 3f;
			tangentsAndWeights[3] = 1f / 3f;
		}
		else
		{
			tangentsAndWeights[0] = _document.Scale(tangentsAndWeights[0], Reader.AssetLoaderContext.Options.UseFileScale, Reader.AssetLoaderContext.Options.ScaleFactor);
			tangentsAndWeights[1] = _document.Scale(tangentsAndWeights[1], Reader.AssetLoaderContext.Options.UseFileScale, Reader.AssetLoaderContext.Options.ScaleFactor);
		}
		Keyframe key2 = new Keyframe(finalTime, finalValue, tangentsAndWeights[0], tangentsAndWeights[1], tangentsAndWeights[2], tangentsAndWeights[3]);
		animationCurve.AnimationCurve.AddKey(key2);
	}

	private FBXAnimationLayer ProcessAnimationLayer(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXAnimationLayer fBXAnimationLayer = new FBXAnimationLayer(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.AnimationLayers.Add(fBXAnimationLayer);
		}
		FBXNode nodeByName = node.GetNodeByName(PropertiesName);
		if (nodeByName.Valid && nodeByName.NodesCount > 0)
		{
			foreach (FBXNode item in nodeByName)
			{
				FBXProperties properties = item.Properties;
				switch (properties.GetStringValue(0))
				{
				case "BlendMode":
					properties = item.Properties;
					fBXAnimationLayer.BlendMode = (FBXAnimationLayerBlendMode)properties.GetIntValue(4);
					break;
				case "RotationAccumulationMode":
					properties = item.Properties;
					fBXAnimationLayer.RotationAccumulationMode = (FBXRotationAccumulationOrder)properties.GetIntValue(4);
					break;
				case "ScaleAccumulationMode":
					properties = item.Properties;
					fBXAnimationLayer.ScaleAccumulationMode = (FBXScaleAccumulationMode)properties.GetIntValue(4);
					break;
				case "Weight":
					properties = item.Properties;
					fBXAnimationLayer.Weight = properties.GetFloatValue(4);
					break;
				case "Mute":
					properties = item.Properties;
					fBXAnimationLayer.Mute = properties.GetBoolValue(4);
					break;
				case "Solo":
					properties = item.Properties;
					fBXAnimationLayer.Solo = properties.GetBoolValue(4);
					break;
				case "Lock":
					properties = item.Properties;
					fBXAnimationLayer.Lock = properties.GetBoolValue(4);
					break;
				case "mLayerID":
					properties = item.Properties;
					fBXAnimationLayer.LayerId = properties.GetIntValue(4);
					break;
				}
			}
		}
		return fBXAnimationLayer;
	}

	private FBXAnimationStack ProcessAnimationStack(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXAnimationStack fBXAnimationStack = new FBXAnimationStack(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.AllAnimations.Add(fBXAnimationStack);
		}
		FBXNode nodeByName = node.GetNodeByName(PropertiesName);
		if (nodeByName.Valid && nodeByName.NodesCount > 0)
		{
			foreach (FBXNode item in nodeByName)
			{
				FBXProperties properties = item.Properties;
				switch (properties.GetStringValue(0))
				{
				case "Description":
					properties = item.Properties;
					fBXAnimationStack.Description = properties.GetStringValue(4);
					break;
				case "LocalStart":
					properties = item.Properties;
					fBXAnimationStack.LocalStart = properties.GetLongValue(4);
					break;
				case "LocalStop":
					properties = item.Properties;
					fBXAnimationStack.LocalStop = properties.GetLongValue(4);
					break;
				case "ReferenceStart":
					properties = item.Properties;
					fBXAnimationStack.ReferenceStart = properties.GetLongValue(4);
					break;
				case "ReferenceStop":
					properties = item.Properties;
					fBXAnimationStack.ReferenceStop = properties.GetLongValue(4);
					break;
				}
			}
		}
		return fBXAnimationStack;
	}

	private void ProcessConnections(FBXNode node)
	{
		FBXNode nodeByName = node.GetNodeByName("Connections");
		if (nodeByName.NodesCount <= 0)
		{
			return;
		}
		foreach (FBXNode item in nodeByName)
		{
			FBXProperties properties = item.Properties;
			long longValue = properties.GetLongValue(1);
			IFBXObject objectById = _document.GetObjectById(longValue);
			if (objectById == null)
			{
				continue;
			}
			properties = item.Properties;
			long longValue2 = properties.GetLongValue(2);
			if (longValue2 == 0L)
			{
				if (objectById is FBXModel)
				{
					_document.ChildrenCount++;
				}
				continue;
			}
			IFBXObject objectById2 = _document.GetObjectById(longValue2);
			if (objectById2 == null)
			{
				continue;
			}
			properties = item.Properties;
			string stringValue = properties.GetStringValue(0);
			if (!(stringValue == "OO"))
			{
				if (stringValue == "OP" && objectById.ObjectType == FBXObjectType.AnimationCurve && objectById2.ObjectType == FBXObjectType.AnimationCurveNode)
				{
					((FBXAnimationCurveNode)objectById2).AnimationCurvesCount++;
				}
				continue;
			}
			switch (objectById.ObjectType)
			{
			case FBXObjectType.NodeAttribute:
				if (objectById2.ObjectType == FBXObjectType.Camera && Reader.AssetLoaderContext.Options.ImportCameras)
				{
					((FBXNodeAttribute)objectById).ApplyNodeAttributes((FBXCamera)objectById2, this);
				}
				else if (objectById2.ObjectType == FBXObjectType.Light && Reader.AssetLoaderContext.Options.ImportLights)
				{
					((FBXNodeAttribute)objectById).ApplyNodeAttributes((FBXLight)objectById2, this);
				}
				break;
			case FBXObjectType.Model:
				if (objectById2.ObjectType != FBXObjectType.Model && objectById2.ObjectType != FBXObjectType.Camera)
				{
					break;
				}
				goto IL_01cb;
			case FBXObjectType.Camera:
				if (objectById2.ObjectType != FBXObjectType.Model && objectById2.ObjectType != FBXObjectType.Camera)
				{
					break;
				}
				goto IL_01cb;
			case FBXObjectType.AnimationCurveNode:
				if (objectById2.ObjectType == FBXObjectType.AnimationLayer)
				{
					((FBXAnimationLayer)objectById2).CurveNodesCount++;
				}
				break;
			case FBXObjectType.AnimationLayer:
				if (objectById2.ObjectType == FBXObjectType.AnimationStack)
				{
					((FBXAnimationStack)objectById2).LayersCount++;
				}
				break;
			case FBXObjectType.Material:
				if (objectById2.ObjectType == FBXObjectType.Model)
				{
					((FBXModel)objectById2).AllMaterialIndicesCount++;
				}
				break;
			case FBXObjectType.Geometry:
				{
					if (objectById2.ObjectType == FBXObjectType.Model)
					{
						_document.ConnectedGeometriesCount++;
						_document.GeometriesCount = Mathf.Max(_document.GeometriesCount, _document.ConnectedGeometriesCount);
					}
					break;
				}
				IL_01cb:
				((FBXModel)objectById2).ChildrenCount++;
				break;
			}
		}
		foreach (FBXNode item2 in nodeByName)
		{
			FBXProperties properties = item2.Properties;
			long longValue3 = properties.GetLongValue(1);
			IFBXObject objectById3 = _document.GetObjectById(longValue3);
			if (objectById3 == null)
			{
				continue;
			}
			properties = item2.Properties;
			long longValue4 = properties.GetLongValue(2);
			if (longValue4 == 0L)
			{
				if (objectById3 is FBXModel fBXModel)
				{
					fBXModel.Parent = _document;
				}
				continue;
			}
			IFBXObject objectById4 = _document.GetObjectById(longValue4);
			if (objectById4 == null)
			{
				continue;
			}
			properties = item2.Properties;
			string stringValue2 = properties.GetStringValue(0);
			if (!(stringValue2 == "OO"))
			{
				if (!(stringValue2 == "OP"))
				{
					continue;
				}
				properties = item2.Properties;
				string stringValue3 = properties.GetStringValue(3);
				switch (objectById3.ObjectType)
				{
				case FBXObjectType.Camera:
					if (objectById4.ObjectType != FBXObjectType.Model && objectById4.ObjectType != FBXObjectType.Camera && objectById4.ObjectType != FBXObjectType.Light)
					{
						continue;
					}
					goto IL_0a28;
				case FBXObjectType.Light:
					if (objectById4.ObjectType != FBXObjectType.Model && objectById4.ObjectType != FBXObjectType.Camera && objectById4.ObjectType != FBXObjectType.Light)
					{
						continue;
					}
					goto IL_0a28;
				case FBXObjectType.Model:
					if (objectById4.ObjectType != FBXObjectType.Model && objectById4.ObjectType != FBXObjectType.Camera && objectById4.ObjectType != FBXObjectType.Light)
					{
						continue;
					}
					goto IL_0a28;
				case FBXObjectType.AnimationCurve:
					if (objectById4.ObjectType == FBXObjectType.AnimationCurveNode)
					{
						FBXAnimationCurve fBXAnimationCurve = (FBXAnimationCurve)objectById3;
						FBXAnimationCurveNode fBXAnimationCurveNode2 = (FBXAnimationCurveNode)objectById4;
						FBXAnimationCurveNodeBinding fBXAnimationCurveNodeBinding = new FBXAnimationCurveNodeBinding
						{
							AnimationCurveNode = fBXAnimationCurveNode2
						};
						int fieldIndex;
						switch (ParseAnimationProperty(stringValue3))
						{
						case "X":
						case "Visibility":
							fieldIndex = 0;
							break;
						case "Y":
							fieldIndex = 1;
							break;
						case "Z":
							fieldIndex = 2;
							break;
						default:
							fieldIndex = -1;
							break;
						}
						fBXAnimationCurveNodeBinding.FieldIndex = fieldIndex;
						fBXAnimationCurve.AnimationCurveNodeBinding = fBXAnimationCurveNodeBinding;
						if (fBXAnimationCurveNode2.AnimationCurves == null)
						{
							fBXAnimationCurveNode2.AnimationCurves = new List<FBXAnimationCurve>(fBXAnimationCurveNode2.AnimationCurvesCount);
						}
						fBXAnimationCurveNode2.AnimationCurves.Add(fBXAnimationCurve);
					}
					continue;
				case FBXObjectType.AnimationCurveNode:
					if (objectById4.ObjectType == FBXObjectType.Model)
					{
						FBXAnimationCurveNode fBXAnimationCurveNode = (FBXAnimationCurveNode)objectById3;
						FBXModel model = (FBXModel)objectById4;
						FBXAnimationCurveModelBinding fBXAnimationCurveModelBinding = new FBXAnimationCurveModelBinding
						{
							Model = model
						};
						fBXAnimationCurveModelBinding.PropertyMatrixType = stringValue3 switch
						{
							"Lcl Translation" => FBXMatrixType.LclTranslation, 
							"RotationOffset" => FBXMatrixType.RotationOffset, 
							"RotationPivot" => FBXMatrixType.RotationPivot, 
							"PreRotation" => FBXMatrixType.PreRotation, 
							"Lcl Rotation" => FBXMatrixType.LclRotation, 
							"PostRotation" => FBXMatrixType.PostRotation, 
							"ScalingOffset" => FBXMatrixType.ScalingOffset, 
							"ScalingPivot" => FBXMatrixType.ScalingPivot, 
							"Lcl Scaling" => FBXMatrixType.LclScaling, 
							"Visibility" => FBXMatrixType.Visibility, 
							_ => FBXMatrixType.Unknown, 
						};
						fBXAnimationCurveNode.AnimationCurveModelBinding = fBXAnimationCurveModelBinding;
					}
					else if (objectById4.ObjectType == FBXObjectType.Geometry)
					{
						FBXAnimationCurveNode obj = (FBXAnimationCurveNode)objectById3;
						IFBXGeometryGroup geometry = (IFBXGeometryGroup)objectById4;
						FBXAnimationCurveGeometryBinding animationCurveGeometryBinding = new FBXAnimationCurveGeometryBinding
						{
							Geometry = geometry
						};
						obj.AnimationCurveGeometryBinding = animationCurveGeometryBinding;
					}
					else if (objectById4.ObjectType == FBXObjectType.BlendShapeSubDeformer)
					{
						FBXAnimationCurveNode obj2 = (FBXAnimationCurveNode)objectById3;
						FBXBlendShapeSubDeformer blendShapeSubDeformer = (FBXBlendShapeSubDeformer)objectById4;
						FBXAnimationCurveBlendShapeBinding animationCurveBlendShapeBinding = new FBXAnimationCurveBlendShapeBinding
						{
							BlendShapeSubDeformer = blendShapeSubDeformer
						};
						obj2.AnimationCurveBlendShapeBinding = animationCurveBlendShapeBinding;
					}
					continue;
				case FBXObjectType.LayeredTexture:
					if (objectById4.ObjectType != FBXObjectType.Material)
					{
						continue;
					}
					break;
				case FBXObjectType.Texture:
					if (objectById4.ObjectType != FBXObjectType.Material)
					{
						continue;
					}
					break;
				default:
					continue;
					IL_0a28:
					if (ParseAnimationProperty(stringValue3) == "LookAtProperty" && Reader.AssetLoaderContext.Options.ImportCameras)
					{
						((FBXCamera)objectById4).LookAtProperty = (FBXModel)objectById3;
					}
					continue;
				}
				FBXTexture propertyValue = (FBXTexture)objectById3;
				FBXMaterial fBXMaterial = (FBXMaterial)objectById4;
				string text = stringValue3;
				int num = text.LastIndexOf('|');
				if (num >= 0)
				{
					text = text.Substring(num + 1);
				}
				string propertyName = text + "Tex";
				if (!fBXMaterial.HasProperty(propertyName))
				{
					fBXMaterial.AddProperty(propertyName, propertyValue, isTexture: true);
				}
				else if (Reader.AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.LogWarning("Material [" + fBXMaterial.Name + "] already has a " + text + " Texture. A second Texture cannot be set.");
				}
				continue;
			}
			FBXModel obj3;
			FBXModel parent;
			switch (objectById3.ObjectType)
			{
			case FBXObjectType.Model:
				if (objectById4.ObjectType != FBXObjectType.Model && objectById4.ObjectType != FBXObjectType.Camera && objectById4.ObjectType != FBXObjectType.Light)
				{
					if (objectById4.ObjectType == FBXObjectType.BlendShapeSubDeformer)
					{
						FBXModel model2 = (FBXModel)objectById3;
						((FBXSubDeformer)objectById4).Model = model2;
					}
					else if (objectById4.ObjectType == FBXObjectType.SubDeformer)
					{
						FBXModel model3 = (FBXModel)objectById3;
						((FBXSubDeformer)objectById4).Model = model3;
					}
					break;
				}
				goto IL_0469;
			case FBXObjectType.Light:
				if (objectById4.ObjectType != FBXObjectType.Model && objectById4.ObjectType != FBXObjectType.Camera && objectById4.ObjectType != FBXObjectType.Light)
				{
					break;
				}
				goto IL_0469;
			case FBXObjectType.Camera:
				if (objectById4.ObjectType != FBXObjectType.Model && objectById4.ObjectType != FBXObjectType.Camera && objectById4.ObjectType != FBXObjectType.Light)
				{
					break;
				}
				goto IL_0469;
			case FBXObjectType.BlendShapeGeometry:
				if (objectById4.ObjectType == FBXObjectType.BlendShapeSubDeformer)
				{
					FBXBlendShapeGeometryGroup geometry2 = (FBXBlendShapeGeometryGroup)objectById3;
					((FBXBlendShapeSubDeformer)objectById4).Geometry = geometry2;
				}
				break;
			case FBXObjectType.Geometry:
			{
				if (objectById4.ObjectType != FBXObjectType.Model)
				{
					break;
				}
				IFBXGeometryGroup iFBXGeometryGroup = (IFBXGeometryGroup)objectById3;
				FBXModel fBXModel3 = (FBXModel)objectById4;
				if (iFBXGeometryGroup.Model != null)
				{
					if (fBXModel3.IsGeometryCompatible(iFBXGeometryGroup.Model))
					{
						fBXModel3.GeometryGroup = iFBXGeometryGroup;
						break;
					}
					IFBXGeometryGroup iFBXGeometryGroup2 = FBXGeometryGroupFactory.Get(iFBXGeometryGroup.HasNormal, iFBXGeometryGroup.HasMaterial, iFBXGeometryGroup.HasColor, iFBXGeometryGroup.HasUv0, iFBXGeometryGroup.HasUv1, iFBXGeometryGroup.HasUv2, iFBXGeometryGroup.HasUv3, iFBXGeometryGroup.HasSkin, _document, iFBXGeometryGroup.Name, 0L, iFBXGeometryGroup.Class, cloned: true);
					iFBXGeometryGroup2.CopyFrom(Reader.AssetLoaderContext, iFBXGeometryGroup);
					iFBXGeometryGroup2.Model = fBXModel3;
					_document.AllGeometryGroups.Add(iFBXGeometryGroup2);
					fBXModel3.GeometryGroup = iFBXGeometryGroup2;
				}
				else
				{
					iFBXGeometryGroup.Name = fBXModel3.Name;
					fBXModel3.GeometryGroup = iFBXGeometryGroup;
					iFBXGeometryGroup.Model = fBXModel3;
				}
				break;
			}
			case FBXObjectType.AnimationCurveNode:
				if (objectById4.ObjectType == FBXObjectType.AnimationLayer)
				{
					FBXAnimationCurveNode fBXAnimationCurveNode3 = (FBXAnimationCurveNode)objectById3;
					FBXAnimationLayer fBXAnimationLayer = (fBXAnimationCurveNode3.AnimationLayer = (FBXAnimationLayer)objectById4);
					if (fBXAnimationLayer.CurveNodes == null)
					{
						fBXAnimationLayer.CurveNodes = new List<FBXAnimationCurveNode>(fBXAnimationLayer.CurveNodesCount);
					}
					fBXAnimationLayer.CurveNodes.Add(fBXAnimationCurveNode3);
				}
				break;
			case FBXObjectType.AnimationLayer:
				if (objectById4.ObjectType == FBXObjectType.AnimationStack)
				{
					FBXAnimationLayer fBXAnimationLayer2 = (FBXAnimationLayer)objectById3;
					FBXAnimationStack fBXAnimationStack = (FBXAnimationStack)objectById4;
					fBXAnimationLayer2.AnimationStacks.Add(fBXAnimationStack);
					if (fBXAnimationStack.Layers == null)
					{
						fBXAnimationStack.Layers = new List<FBXAnimationLayer>(fBXAnimationStack.LayersCount);
					}
					fBXAnimationStack.Layers.Add(fBXAnimationLayer2);
				}
				break;
			case FBXObjectType.Deformer:
				if (objectById4.ObjectType == FBXObjectType.Geometry)
				{
					FBXDeformer obj7 = (FBXDeformer)objectById3;
					IFBXGeometryGroup geometry3 = (IFBXGeometryGroup)objectById4;
					obj7.Geometry = geometry3;
				}
				break;
			case FBXObjectType.SubDeformer:
				if (objectById4.ObjectType == FBXObjectType.Deformer)
				{
					FBXSubDeformer obj6 = (FBXSubDeformer)objectById3;
					FBXDeformer baseDeformer2 = (FBXDeformer)objectById4;
					obj6.BaseDeformer = baseDeformer2;
				}
				break;
			case FBXObjectType.BlendShapeSubDeformer:
				if (objectById4.ObjectType == FBXObjectType.Deformer)
				{
					FBXSubDeformer obj5 = (FBXSubDeformer)objectById3;
					FBXDeformer baseDeformer = (FBXDeformer)objectById4;
					obj5.BaseDeformer = baseDeformer;
				}
				break;
			case FBXObjectType.Video:
				if (objectById4.ObjectType == FBXObjectType.Texture)
				{
					FBXVideo video = (FBXVideo)objectById3;
					((FBXTexture)objectById4).Video = video;
				}
				break;
			case FBXObjectType.Texture:
				if (objectById4.ObjectType == FBXObjectType.LayeredTexture)
				{
					FBXTexture texture = (FBXTexture)objectById3;
					((FBXLayeredTexture)objectById4).AddTexture(texture);
				}
				else
				{
					if (objectById4.ObjectType != FBXObjectType.Model)
					{
						break;
					}
					FBXTexture fBXTexture = (FBXTexture)objectById3;
					FBXModel fBXModel4 = (FBXModel)objectById4;
					if (fBXModel4.MaterialIndices != null)
					{
						for (int i = 0; i < fBXModel4.MaterialIndices.Count; i++)
						{
							int index = fBXModel4.MaterialIndices[i];
							IMaterial material = _document.AllMaterials[index];
							if (!material.HasProperty("DiffuseColorTex"))
							{
								material.AddProperty("DiffuseColorTex", fBXTexture, isTexture: true);
							}
							else if (Reader.AssetLoaderContext.Options.ShowLoadingWarnings)
							{
								Debug.LogWarning("Model [" + fBXModel4.Name + "] already has a Diffuse Texture. A second Texture cannot be set.");
							}
						}
					}
					else if (fBXModel4.DiffuseTexture == null)
					{
						fBXModel4.DiffuseTexture = fBXTexture;
					}
					else if (Reader.AssetLoaderContext.Options.ShowLoadingWarnings)
					{
						Debug.LogWarning("Model [" + fBXModel4.Name + "] already has a Diffuse Texture. A second Texture cannot be set.");
					}
				}
				break;
			case FBXObjectType.Material:
				if (objectById4.ObjectType == FBXObjectType.Model)
				{
					FBXMaterial fBXMaterial2 = (FBXMaterial)objectById3;
					FBXModel fBXModel2 = (FBXModel)objectById4;
					if (fBXModel2.AllMaterialIndices == null)
					{
						fBXModel2.AllMaterialIndices = new List<int>(fBXModel2.AllMaterialIndicesCount);
					}
					fBXModel2.AllMaterialIndices.Add(fBXMaterial2.Index);
					if (fBXModel2.DiffuseTexture != null)
					{
						fBXMaterial2.AddProperty("DiffuseColorTex", fBXModel2.DiffuseTexture, isTexture: true);
					}
				}
				else if (objectById4.ObjectType == FBXObjectType.Implementation)
				{
					FBXMaterial obj4 = (FBXMaterial)objectById3;
					FBXImplementation implementation = (FBXImplementation)objectById4;
					obj4.Implementation = implementation;
				}
				break;
			case FBXObjectType.BindingTable:
				{
					if (objectById4.ObjectType == FBXObjectType.Implementation)
					{
						FBXBindingTable bindingTable = (FBXBindingTable)objectById3;
						((FBXImplementation)objectById4).BindingTable = bindingTable;
					}
					break;
				}
				IL_0469:
				obj3 = (FBXModel)objectById3;
				parent = (FBXModel)objectById4;
				obj3.Parent = parent;
				break;
			}
		}
		PostProcessAnimationCurveNodes();
	}

	private void PostProcessAnimationCurveNodes()
	{
		for (int i = 0; i < _document.AnimationCurveNodes.Count; i++)
		{
			FBXAnimationCurveNode fBXAnimationCurveNode = _document.AnimationCurveNodes[i];
			FBXAnimationLayer animationLayer = fBXAnimationCurveNode.AnimationLayer;
			if (animationLayer == null)
			{
				continue;
			}
			for (int j = 0; j < animationLayer.AnimationStacks.Count; j++)
			{
				FBXAnimationStack fBXAnimationStack = animationLayer.AnimationStacks[j];
				fBXAnimationStack.AnimationCurveBindingsCount++;
				FBXAnimationCurveModelBinding animationCurveModelBinding = fBXAnimationCurveNode.AnimationCurveModelBinding;
				if (animationCurveModelBinding != null)
				{
					FBXModel model = animationCurveModelBinding.Model;
					if (model != null)
					{
						ModelAnimationSetup(fBXAnimationStack, model, animationLayer, fBXAnimationCurveNode, animationCurveModelBinding, null);
					}
				}
				FBXAnimationCurveBlendShapeBinding animationCurveBlendShapeBinding = fBXAnimationCurveNode.AnimationCurveBlendShapeBinding;
				if (animationCurveBlendShapeBinding != null)
				{
					FBXModel fBXModel = animationCurveBlendShapeBinding.BlendShapeSubDeformer.BaseDeformer?.Geometry?.Model;
					if (fBXModel != null)
					{
						ModelAnimationSetup(fBXAnimationStack, fBXModel, animationLayer, fBXAnimationCurveNode, animationCurveModelBinding, animationCurveBlendShapeBinding);
					}
				}
			}
		}
		if (Reader.AssetLoaderContext.Options.AnimationType == AnimationType.None && !Reader.AssetLoaderContext.Options.ImportBlendShapes)
		{
			return;
		}
		for (int k = 0; k < _document.SubDeformers.Count; k++)
		{
			FBXSubDeformer fBXSubDeformer = _document.SubDeformers[k];
			if (fBXSubDeformer is FBXBlendShapeSubDeformer)
			{
				if (fBXSubDeformer.BaseDeformer.Geometry != null)
				{
					fBXSubDeformer.BaseDeformer.Geometry.BlendShapeGeometryBindingsCount++;
				}
			}
			else if (fBXSubDeformer?.BaseDeformer?.Geometry?.Model != null)
			{
				fBXSubDeformer.BaseDeformer.Geometry.Model.BonesCount++;
			}
		}
	}

	private static void ModelAnimationSetup(FBXAnimationStack animationStack, FBXModel model, FBXAnimationLayer animationLayer, FBXAnimationCurveNode animationCurveNode, FBXAnimationCurveModelBinding animationCurveModelBinding, FBXAnimationCurveBlendShapeBinding animationCurveBlendShapeBinding)
	{
		if (animationStack.AnimatedModels == null)
		{
			animationStack.AnimatedModels = new HashSet<FBXModel>();
		}
		animationStack.AnimatedModels.Add(model);
		if (model.Layers == null)
		{
			model.Layers = new Dictionary<FBXAnimationStack, SortedSet<FBXAnimationLayer>>();
		}
		if (!model.Layers.TryGetValue(animationStack, out var value))
		{
			value = new SortedSet<FBXAnimationLayer>();
			model.Layers.Add(animationStack, value);
		}
		value.Add(animationLayer);
		if (animationCurveNode.AnimationCurves != null)
		{
			for (int i = 0; i < animationCurveNode.AnimationCurves.Count; i++)
			{
				FBXAnimationCurve fBXAnimationCurve = animationCurveNode.AnimationCurves[i];
				fBXAnimationCurve.Initialize();
				if (model.AnimatedTimes == null)
				{
					model.AnimatedTimes = new Dictionary<FBXAnimationLayer, SortedSet<long>>();
				}
				if (!model.AnimatedTimes.TryGetValue(animationLayer, out var value2))
				{
					value2 = new SortedSet<long>(fBXAnimationCurve.KeyTimes);
					model.AnimatedTimes.Add(animationLayer, value2);
				}
				else
				{
					value2.UnionWith(fBXAnimationCurve.KeyTimes);
				}
			}
		}
		if (animationCurveModelBinding != null)
		{
			if (animationLayer.CurveNodesDictionary == null)
			{
				animationLayer.CurveNodesDictionary = new Dictionary<FBXModel, IList<FBXAnimationCurveNode>>(animationLayer.CurveNodesCount);
			}
			if (!animationLayer.CurveNodesDictionary.TryGetValue(model, out var value3))
			{
				value3 = new List<FBXAnimationCurveNode>();
				animationLayer.CurveNodesDictionary.Add(model, value3);
			}
			value3.Add(animationCurveNode);
		}
		else if (animationCurveBlendShapeBinding != null)
		{
			if (animationLayer.GeometryCurveNodesDictionary == null)
			{
				animationLayer.GeometryCurveNodesDictionary = new Dictionary<FBXModel, IList<FBXAnimationCurveNode>>(animationLayer.CurveNodesCount);
			}
			if (!animationLayer.GeometryCurveNodesDictionary.TryGetValue(model, out var value4))
			{
				value4 = new List<FBXAnimationCurveNode>();
				animationLayer.GeometryCurveNodesDictionary.Add(model, value4);
			}
			value4.Add(animationCurveNode);
		}
	}

	private void ProcessDefinitions(FBXNode node)
	{
		FBXNode nodeByName = node.GetNodeByName("Definitions");
		if (!nodeByName.Valid)
		{
			return;
		}
		FBXNode nodeByName2 = nodeByName.GetNodeByName("Count");
		_document.ObjectsCount = ((!nodeByName2.Valid) ? 1 : nodeByName2.Properties.GetIntValue(0));
		foreach (FBXNode item in nodeByName.GetNodesByName("ObjectType"))
		{
			if (!item.GetNodeByName("PropertyTemplate").Valid)
			{
				continue;
			}
			FBXProperties properties = item.Properties;
			string stringValue = properties.GetStringValue(0);
			string name = "Definition";
			switch (stringValue)
			{
			case "NodeAttribute":
			{
				FBXNodeAttribute nodeAttributeDefinition = ProcessNodeAttribute(item, -1L, name, null);
				_document.NodeAttributeDefinition = nodeAttributeDefinition;
				bool flag = false;
				int intValue = item.GetNodeByName("Count").Properties.GetIntValue(0);
				FBXNode nodeByName3 = item.GetNodeByName("PropertyTemplate");
				if (nodeByName3.Valid)
				{
					string stringValue2 = nodeByName3.Properties.GetStringValue(0);
					if (!(stringValue2 == "FbxCamera"))
					{
						if (stringValue2 == "FbxLight")
						{
							_document.LightsCount = intValue;
							flag = true;
						}
					}
					else
					{
						_document.CamerasCount = intValue;
						flag = true;
					}
				}
				if (!flag)
				{
					_document.CamerasCount = intValue;
					_document.LightsCount = intValue;
				}
				break;
			}
			case "Model":
			{
				FBXModel modelDefinition = ProcessModel(item, -1L, name, null);
				_document.ModelDefinition = modelDefinition;
				_document.ModelsCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				break;
			}
			case "Material":
				if (Reader.AssetLoaderContext.Options.ImportMaterials)
				{
					FBXMaterial materialDefinition = ProcessMaterial(item, -1L, name, null);
					_document.MaterialDefinition = materialDefinition;
					_document.MaterialsCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "Video":
				if (Reader.AssetLoaderContext.Options.ImportTextures)
				{
					FBXVideo videoDefinition = ProcessVideo(item, -1L, name, null);
					_document.VideoDefinition = videoDefinition;
					_document.VideosCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "Texture":
				if (Reader.AssetLoaderContext.Options.ImportTextures)
				{
					FBXTexture textureDefinition2 = ProcessTexture(item, -1L, name, null);
					_document.TextureDefinition = textureDefinition2;
					_document.TexturesCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "LayeredTexture":
				if (Reader.AssetLoaderContext.Options.ImportTextures)
				{
					FBXLayeredTexture textureDefinition = ProcessLayeredTexture(item, -1L, name, null);
					_document.TextureDefinition = textureDefinition;
					_document.LayeredTexturesCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "Geometry":
				if (Reader.AssetLoaderContext.Options.ImportMeshes)
				{
					IFBXGeometryGroup geometryGroupDefinition = ProcessGeometryGroup(item, -1L, name, null);
					_document.GeometryGroupDefinition = geometryGroupDefinition;
					_document.GeometriesCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "AnimStack":
			case "AnimationStack":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None)
				{
					FBXAnimationStack animationStackDefinition = ProcessAnimationStack(item, -1L, name, null);
					_document.AnimationStackDefinition = animationStackDefinition;
					_document.AnimationStacksCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "AnimLayer":
			case "AnimationLayer":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None)
				{
					FBXAnimationLayer animationLayerDefinition = ProcessAnimationLayer(item, -1L, name, null);
					_document.AnimationLayerDefinition = animationLayerDefinition;
					_document.AnimationLayersCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "AnimCurve":
			case "AnimationCurve":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None)
				{
					FBXAnimationCurve animationCurveDefinition = ProcessAnimationCurve(item, -1L, name, null);
					_document.AnimationCurveDefinition = animationCurveDefinition;
					_document.AnimationCurvesCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "AnimCurveNode":
			case "AnimationCurveNode":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None)
				{
					FBXAnimationCurveNode animationCurveNodeDefinition = ProcessAnimationCurveNode(item, -1L, name, null);
					_document.AnimationCurveNodeDefinition = animationCurveNodeDefinition;
					_document.AnimationCurveNodesCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "Deformer":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None || Reader.AssetLoaderContext.Options.ImportBlendShapes)
				{
					FBXDeformer deformerDefinition = ProcessDeformer(item, -1L, name, null);
					_document.DeformerDefinition = deformerDefinition;
					_document.DeformersCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			case "SubDeformer":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None || Reader.AssetLoaderContext.Options.ImportBlendShapes)
				{
					FBXSubDeformer subDeformerDefinition = ProcessSubDeformer(item, -1L, name, null);
					_document.SubDeformerDefinition = subDeformerDefinition;
					_document.SubDeformersCount = item.GetNodeByName("Count").Properties.GetIntValue(0);
				}
				break;
			}
		}
		FBXNode nodeByName4 = node.GetNodeByName("Objects");
		if (!nodeByName4.Valid)
		{
			return;
		}
		if (_document.ModelsCount == 0)
		{
			foreach (FBXNode item2 in nodeByName4.GetNodesByName("Model"))
			{
				_ = item2;
				_document.ModelsCount++;
			}
		}
		if (_document.GeometriesCount == 0)
		{
			foreach (FBXNode item3 in nodeByName4.GetNodesByName("Geometry"))
			{
				_ = item3;
				_document.GeometriesCount++;
			}
		}
		if (_document.MaterialsCount == 0)
		{
			foreach (FBXNode item4 in nodeByName4.GetNodesByName("Material"))
			{
				_ = item4;
				_document.MaterialsCount++;
			}
		}
		if (_document.SubDeformersCount == 0)
		{
			foreach (FBXNode item5 in nodeByName4.GetNodesByName("SubDeformer"))
			{
				_ = item5;
				_document.SubDeformersCount++;
			}
		}
		if (_document.DeformersCount == 0)
		{
			foreach (FBXNode item6 in nodeByName4.GetNodesByName("Deformer"))
			{
				_ = item6;
				_document.DeformersCount++;
			}
		}
		if (_document.AnimationCurvesCount == 0)
		{
			foreach (FBXNode item7 in nodeByName4.GetNodesByName("AnimationCurve"))
			{
				_ = item7;
				_document.AnimationCurvesCount++;
			}
		}
		if (_document.AnimationLayersCount == 0)
		{
			foreach (FBXNode item8 in nodeByName4.GetNodesByName("AnimationLayer"))
			{
				_ = item8;
				_document.AnimationLayersCount++;
			}
		}
		if (_document.AnimationStacksCount == 0)
		{
			foreach (FBXNode item9 in nodeByName4.GetNodesByName("AnimationStack"))
			{
				_ = item9;
				_document.AnimationStacksCount++;
			}
		}
		if (_document.TexturesCount != 0)
		{
			return;
		}
		foreach (FBXNode item10 in nodeByName4.GetNodesByName("Texture"))
		{
			_ = item10;
			_document.TexturesCount++;
		}
	}

	private FBXDeformer ProcessDeformer(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXDeformer fBXDeformer = new FBXDeformer(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.Deformers.Add(fBXDeformer);
		}
		if (node.NodesCount > 0)
		{
			foreach (FBXNode item in node)
			{
				if (item.Name == "Link_DeformAcuracy")
				{
					FBXProperties properties = item.Properties;
					fBXDeformer.Link_DeformAcuracy = properties.GetFloatValue(0);
				}
			}
		}
		return fBXDeformer;
	}

	private FBXBlendShapeSubDeformer ProcessBlendShapeSubDeformer(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXBlendShapeSubDeformer fBXBlendShapeSubDeformer = new FBXBlendShapeSubDeformer(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.SubDeformers.Add(fBXBlendShapeSubDeformer);
		}
		FBXNode nodeByName = node.GetNodeByName("DeformPercent");
		if (nodeByName.Valid)
		{
			fBXBlendShapeSubDeformer.DeformPercent = nodeByName.Properties.GetFloatValue(0);
		}
		FBXNode nodeByName2 = node.GetNodeByName("FullWeights");
		if (nodeByName2.Valid)
		{
			fBXBlendShapeSubDeformer.FullWeights = nodeByName2.Properties.GetFloatValues();
		}
		return fBXBlendShapeSubDeformer;
	}

	private FBXSubDeformer ProcessSubDeformer(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXSubDeformer fBXSubDeformer = new FBXSubDeformer(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.SubDeformers.Add(fBXSubDeformer);
		}
		if (node.NodesCount > 0)
		{
			foreach (FBXNode item in node)
			{
				switch (item.Name)
				{
				case "Indexes":
				{
					FBXProperties properties = item.Properties;
					fBXSubDeformer.Indexes = properties.GetIntValues();
					break;
				}
				case "Transform":
				{
					FBXProperties properties = item.Properties;
					fBXSubDeformer.Transform = properties.GetMatrixValue();
					break;
				}
				case "TransformLink":
				{
					FBXProperties properties = item.Properties;
					fBXSubDeformer.TransformLink = properties.GetMatrixValue();
					break;
				}
				case "Weights":
				{
					FBXProperties properties = item.Properties;
					fBXSubDeformer.Weights = properties.GetFloatValues();
					break;
				}
				}
			}
		}
		return fBXSubDeformer;
	}

	private void PostProcessDeformers()
	{
		for (int i = 0; i < _document.SubDeformers.Count; i++)
		{
			FBXSubDeformer fBXSubDeformer = _document.SubDeformers[i];
			FBXDeformer baseDeformer = fBXSubDeformer.BaseDeformer;
			if (baseDeformer.Geometry == null)
			{
				continue;
			}
			FBXModel model = baseDeformer.Geometry.Model;
			if (fBXSubDeformer.Indexes == null || fBXSubDeformer.Weights == null)
			{
				continue;
			}
			if (model.Bones == null)
			{
				model.Bones = new List<IModel>(model.BonesCount);
				model.BindPosesList = new List<Matrix4x4>(model.BonesCount);
			}
			if (model.Bones.Contains(fBXSubDeformer.Model))
			{
				continue;
			}
			int count = model.Bones.Count;
			if (fBXSubDeformer.Model == null)
			{
				if (Reader.AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.LogWarning("Deformer [" + fBXSubDeformer.Name + "] has no model assigned.");
				}
				continue;
			}
			model.Bones.Add(fBXSubDeformer.Model);
			Matrix4x4 transform = fBXSubDeformer.Transform;
			Vector3 matrixPosition = transform.GetMatrixPosition();
			Quaternion normalized = transform.GetMatrixRotation().normalized;
			Vector3 matrixScale = transform.GetMatrixScale();
			matrixPosition = _document.ScaleVector(matrixPosition, Reader.AssetLoaderContext.Options.UseFileScale, Reader.AssetLoaderContext.Options.ScaleFactor);
			transform = Matrix4x4.TRS(matrixPosition, normalized, matrixScale);
			if (_document.IsRightHanded)
			{
				transform = RightHandToLeftHandConverter.ConvertMatrix(transform);
			}
			model.BindPosesList.Add(transform);
			int count2 = fBXSubDeformer.Indexes.Count;
			for (int j = 0; j < count2; j++)
			{
				int vertexIndex = fBXSubDeformer.Indexes[j];
				float weight = fBXSubDeformer.Weights[j];
				baseDeformer.Geometry.AddBoneWeight(vertexIndex, new BoneWeight1
				{
					boneIndex = count,
					weight = weight
				});
			}
		}
		for (int k = 0; k < _document.AllGeometryGroups.Count; k++)
		{
			((IFBXGeometryGroup)_document.AllGeometryGroups[k]).LimitBoneWeights(Reader.AssetLoaderContext);
		}
	}

	private FBXBlendShapeGeometryGroup ProcessBlendShapeGeometryGroup(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXBlendShapeGeometryGroup fBXBlendShapeGeometryGroup = new FBXBlendShapeGeometryGroup(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.BlendShapeGeometryGroups.Add(fBXBlendShapeGeometryGroup);
		}
		fBXBlendShapeGeometryGroup.Node = node;
		FBXNode nodeByName = node.GetNodeByName("Vertices");
		if (nodeByName.Valid)
		{
			PropertyAccessorFloat floatValues = nodeByName.Properties.GetFloatValues();
			int propertyArrayLength = nodeByName.Properties.GetPropertyArrayLength();
			VerticesByVertexBlendShape(floatValues, propertyArrayLength, fBXBlendShapeGeometryGroup);
			nodeByName.Properties.ReleaseProperty(0);
		}
		if (Reader.AssetLoaderContext.Options.ImportNormals)
		{
			FBXNode nodeByName2 = node.GetNodeByName("Normals");
			if (nodeByName2.Valid)
			{
				PropertyAccessorFloat floatValues2 = nodeByName2.Properties.GetFloatValues();
				int propertyArrayLength2 = nodeByName2.Properties.GetPropertyArrayLength();
				NormalsByVertexBlendShape(floatValues2, propertyArrayLength2, fBXBlendShapeGeometryGroup);
				nodeByName2.Properties.ReleaseProperty(0);
			}
		}
		FBXNode nodeByName3 = node.GetNodeByName("Indexes");
		if (nodeByName3.Valid)
		{
			fBXBlendShapeGeometryGroup.Indices = nodeByName3.Properties.GetIntValues();
			fBXBlendShapeGeometryGroup.IndexMap = new Dictionary<int, int>(fBXBlendShapeGeometryGroup.Indices.Count);
			for (int i = 0; i < fBXBlendShapeGeometryGroup.Indices.Count; i++)
			{
				fBXBlendShapeGeometryGroup.IndexMap.Add(fBXBlendShapeGeometryGroup.Indices[i], i);
			}
		}
		return fBXBlendShapeGeometryGroup;
	}

	private FBXGeometryProcessor ProcessGeometryLayer(FBXNode layerElement, FBXLayerType layerType)
	{
		string name;
		string text;
		string text2;
		switch (layerType)
		{
		case FBXLayerType.Vertices:
			return ProcessFloatLayer(layerType, layerElement, default(FBXNode), "ByVertex", null, byIndexMapping: false);
		case FBXLayerType.Material:
			name = "Materials";
			text = null;
			text2 = null;
			break;
		case FBXLayerType.Normals:
			name = "Normals";
			text = "NormalsIndex";
			text2 = "NormalsW";
			break;
		case FBXLayerType.Tangents:
			name = "Tangents";
			text = "TangentsIndex";
			text2 = "TangentsW";
			break;
		case FBXLayerType.Colors:
			name = "Colors";
			text = "ColorIndex";
			text2 = null;
			break;
		default:
			name = "UV";
			text = "UVIndex";
			text2 = null;
			break;
		}
		FBXNode nodeByName = layerElement.GetNodeByName(name);
		if (!nodeByName.Valid)
		{
			return null;
		}
		FBXNode weightLayer = ((text2 == null) ? default(FBXNode) : layerElement.GetNodeByName(text2));
		FBXNode nodeByName2 = layerElement.GetNodeByName("MappingInformationType");
		FBXNode nodeByName3 = layerElement.GetNodeByName("ReferenceInformationType");
		if (nodeByName2.Valid && nodeByName3.Valid)
		{
			bool flag = false;
			PropertyAccessorInt indices = null;
			string stringValue = nodeByName2.Properties.GetStringValue(0);
			string stringValue2 = nodeByName3.Properties.GetStringValue(0);
			bool flag2 = false;
			bool flag3 = false;
			switch (stringValue2)
			{
			case "Direct":
				flag2 = true;
				break;
			case "IndexToDirect":
			case "Index":
				flag3 = true;
				if (text != null)
				{
					FBXNode nodeByName4 = layerElement.GetNodeByName(text);
					if (!nodeByName4.Valid)
					{
						throw new Exception("Property " + text + " for geometry not found.");
					}
					flag = true;
					indices = nodeByName4.Properties.GetIntValues();
					nodeByName4.Properties.ReleaseProperty(0);
				}
				flag2 = true;
				break;
			default:
				if (Reader.AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.Log("Reference mode not supported:" + stringValue2);
				}
				break;
			}
			if (flag2)
			{
				return ProcessFloatLayer(layerType, nodeByName, weightLayer, stringValue, indices, flag3 && flag);
			}
		}
		return null;
	}

	private FBXGeometryProcessor ProcessFloatLayer(FBXLayerType layerType, FBXNode dataLayer, FBXNode weightLayer, string mappingInformationTypeValue, PropertyAccessorInt indices, bool byIndexMapping)
	{
		PropertyAccessorFloat floatValues = dataLayer.Properties.GetFloatValues();
		dataLayer.Properties.ReleaseProperty(0);
		PropertyAccessorFloat weights;
		if (weightLayer.Valid)
		{
			weights = weightLayer.Properties.GetFloatValues();
			weightLayer.Properties.ReleaseProperty(0);
		}
		else
		{
			weights = null;
		}
		int elementsCount;
		switch (layerType)
		{
		case FBXLayerType.Material:
			elementsCount = 1;
			break;
		case FBXLayerType.Vertices:
		case FBXLayerType.Normals:
		case FBXLayerType.Tangents:
			elementsCount = 3;
			break;
		case FBXLayerType.UV:
		case FBXLayerType.UV2:
		case FBXLayerType.UV3:
		case FBXLayerType.UV4:
			elementsCount = 2;
			break;
		case FBXLayerType.Colors:
			elementsCount = 4;
			break;
		default:
			throw new ArgumentOutOfRangeException("layerType", layerType, null);
		}
		switch (mappingInformationTypeValue)
		{
		case "ByPolygonVertex":
			return new FBXGeometryProcessor(floatValues, indices, weights, elementsCount, byIndexMapping, FBXMeshMappingType.ByPolygonVertex);
		case "ByVertice":
		case "ByVertex":
			return new FBXGeometryProcessor(floatValues, indices, weights, elementsCount, byIndexMapping, FBXMeshMappingType.ByVertex);
		case "ByPolygon":
			return new FBXGeometryProcessor(floatValues, indices, weights, elementsCount, byIndexMapping, FBXMeshMappingType.ByPolygon);
		case "AllSame":
			return new FBXGeometryProcessor(floatValues, indices, weights, elementsCount, byIndexMapping, FBXMeshMappingType.AllSame);
		default:
			if (Reader.AssetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.Log("Mapping mode not supported");
			}
			return null;
		}
	}

	private FBXGeometry GetGeometryByPolygon(IFBXGeometryGroup geometryGroup, int materialIndex, bool isQuad)
	{
		return geometryGroup.GetGeometry<FBXGeometry>(Reader.AssetLoaderContext, materialIndex, isQuad);
	}

	private void PostProcessGeometries()
	{
		if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None || Reader.AssetLoaderContext.Options.ImportBlendShapes)
		{
			ProcessDeformers();
		}
		ProcessPolygons();
	}

	private IFBXGeometryGroup ProcessGeometryGroup(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXGeometryProcessor vertexProcessor = null;
		FBXGeometryProcessor fBXGeometryProcessor = null;
		FBXGeometryProcessor fBXGeometryProcessor2 = null;
		FBXGeometryProcessor tangentProcessor = null;
		FBXGeometryProcessor fBXGeometryProcessor3 = null;
		FBXGeometryProcessor fBXGeometryProcessor4 = null;
		FBXGeometryProcessor fBXGeometryProcessor5 = null;
		FBXGeometryProcessor fBXGeometryProcessor6 = null;
		FBXGeometryProcessor fBXGeometryProcessor7 = null;
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			FBXNode nodeByName = node.GetNodeByName("Vertices");
			if (nodeByName.Valid)
			{
				vertexProcessor = ProcessGeometryLayer(nodeByName, FBXLayerType.Vertices);
			}
			FBXNode nodeByName2 = node.GetNodeByName("LayerElementMaterial");
			if (nodeByName2.Valid && Reader.AssetLoaderContext.Options.ImportMaterials)
			{
				fBXGeometryProcessor = ProcessGeometryLayer(nodeByName2, FBXLayerType.Material);
			}
			FBXNode nodeByName3 = node.GetNodeByName("LayerElementNormal");
			if (nodeByName3.Valid && Reader.AssetLoaderContext.Options.ImportNormals)
			{
				fBXGeometryProcessor2 = ProcessGeometryLayer(nodeByName3, FBXLayerType.Normals);
			}
			FBXNode nodeByName4 = node.GetNodeByName("LayerElementTangent");
			if (nodeByName4.Valid && Reader.AssetLoaderContext.Options.ImportTangents)
			{
				tangentProcessor = ProcessGeometryLayer(nodeByName4, FBXLayerType.Tangents);
			}
			IEnumerable<FBXNode> nodesByName = node.GetNodesByName("LayerElementUV");
			if (nodesByName != null)
			{
				foreach (FBXNode item in nodesByName)
				{
					FBXProperties properties = item.Properties;
					switch (properties.GetIntValue(0))
					{
					case 0:
						fBXGeometryProcessor3 = ProcessGeometryLayer(item, FBXLayerType.UV);
						break;
					case 1:
						fBXGeometryProcessor4 = ProcessGeometryLayer(item, FBXLayerType.UV2);
						break;
					case 2:
						fBXGeometryProcessor5 = ProcessGeometryLayer(item, FBXLayerType.UV3);
						break;
					case 3:
						fBXGeometryProcessor6 = ProcessGeometryLayer(item, FBXLayerType.UV4);
						break;
					}
				}
			}
			FBXNode nodeByName5 = node.GetNodeByName("LayerElementColor");
			if (nodeByName5.Valid && Reader.AssetLoaderContext.Options.ImportColors)
			{
				fBXGeometryProcessor7 = ProcessGeometryLayer(nodeByName5, FBXLayerType.Colors);
			}
		}
		IFBXGeometryGroup iFBXGeometryGroup = FBXGeometryGroupFactory.Get(fBXGeometryProcessor2 != null, fBXGeometryProcessor != null, fBXGeometryProcessor7 != null, fBXGeometryProcessor3 != null, fBXGeometryProcessor4 != null, fBXGeometryProcessor5 != null, fBXGeometryProcessor6 != null, _document.DeformersCount > 0, _document, name, objectId, objectClass);
		iFBXGeometryGroup.Node = node;
		FBXNode nodeByName6 = node.GetNodeByName(PropertiesName);
		if (nodeByName6.Valid && nodeByName6.NodesCount > 0)
		{
			foreach (FBXNode item2 in nodeByName6)
			{
				FBXProperties properties = item2.Properties;
				switch (properties.GetStringValue(0))
				{
				case "Color":
					properties = item2.Properties;
					iFBXGeometryGroup.Color = properties.GetColorValue(4);
					break;
				case "BBoxMin":
					properties = item2.Properties;
					iFBXGeometryGroup.BBoxMin = properties.GetVector3Value(4);
					break;
				case "BBoxMax":
					properties = item2.Properties;
					iFBXGeometryGroup.BBoxMax = properties.GetVector3Value(4);
					break;
				case "Primary Visibility":
					properties = item2.Properties;
					iFBXGeometryGroup.PrimaryVisibility = properties.GetBoolValue(4);
					break;
				case "Cast Shadows":
					properties = item2.Properties;
					iFBXGeometryGroup.CastShadows = properties.GetBoolValue(4);
					break;
				case "Receive Shadows":
					properties = item2.Properties;
					iFBXGeometryGroup.ReceiveShadows = properties.GetBoolValue(4);
					break;
				}
			}
		}
		if (objectId != -1)
		{
			iFBXGeometryGroup.Setup(Reader.AssetLoaderContext, 8, 8, 32, 32);
			iFBXGeometryGroup.VertexProcessor = vertexProcessor;
			iFBXGeometryGroup.NormalProcessor = fBXGeometryProcessor2;
			iFBXGeometryGroup.TangentProcessor = tangentProcessor;
			iFBXGeometryGroup.ColorProcessor = fBXGeometryProcessor7;
			iFBXGeometryGroup.UVProcessor0 = fBXGeometryProcessor3;
			iFBXGeometryGroup.UVProcessor1 = fBXGeometryProcessor4;
			iFBXGeometryGroup.UVProcessor2 = fBXGeometryProcessor5;
			iFBXGeometryGroup.UVProcessor3 = fBXGeometryProcessor6;
			iFBXGeometryGroup.MaterialProcessor = fBXGeometryProcessor;
			_document.AllGeometryGroups.Add(iFBXGeometryGroup);
		}
		return iFBXGeometryGroup;
	}

	private void ProcessPolygons()
	{
		for (int i = 0; i < _document.AllGeometryGroups.Count; i++)
		{
			IFBXGeometryGroup iFBXGeometryGroup = (IFBXGeometryGroup)_document.AllGeometryGroups[i];
			Matrix4x4 geometricMatrix;
			if (iFBXGeometryGroup.Model != null)
			{
				Vector3 matrix = iFBXGeometryGroup.Model.Matrices.GetMatrix(FBXMatrixType.GeometricTranslation);
				Vector3 matrix2 = iFBXGeometryGroup.Model.Matrices.GetMatrix(FBXMatrixType.GeometricRotation);
				Vector3 matrix3 = iFBXGeometryGroup.Model.Matrices.GetMatrix(FBXMatrixType.GeometricScaling);
				Matrix4x4 matrix4x = Matrix4x4.Translate(matrix);
				Matrix4x4 matrix4x2 = FBXMatrices.ProcessRotationMatrix4x4(Reader.AssetLoaderContext, matrix2, FBXRotationOrder.OrderXYZ);
				Matrix4x4 matrix4x3 = Matrix4x4.Scale(matrix3);
				geometricMatrix = matrix4x * matrix4x2 * matrix4x3;
			}
			else
			{
				geometricMatrix = Matrix4x4.identity;
			}
			FBXNode nodeByName = iFBXGeometryGroup.Node.GetNodeByName("PolygonVertexIndex");
			if (!nodeByName.Valid)
			{
				continue;
			}
			int num = 0;
			int num2 = 0;
			PropertyAccessorInt intValues = nodeByName.Properties.GetIntValues();
			int propertyArrayLength = nodeByName.Properties.GetPropertyArrayLength();
			for (int j = 0; j < propertyArrayLength; j++)
			{
				int num3 = intValues[j];
				if (num3 < 0)
				{
					num3 ^= -1;
					_vertexIndicesBuffer[num++] = num3;
					switch (num)
					{
					case 3:
					{
						int polygonVertexIndex4 = j - 2;
						int polygonVertexIndex5 = j - 1;
						int polygonVertexIndex6 = j;
						if (_document.IsRightHanded)
						{
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[2], num2, polygonVertexIndex6, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[1], num2, polygonVertexIndex5, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[0], num2, polygonVertexIndex4, geometricMatrix, isQuad: false);
						}
						else
						{
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[0], num2, polygonVertexIndex4, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[1], num2, polygonVertexIndex5, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[2], num2, polygonVertexIndex6, geometricMatrix, isQuad: false);
						}
						break;
					}
					case 4:
					{
						int polygonVertexIndex7 = j - 3;
						int polygonVertexIndex8 = j - 2;
						int polygonVertexIndex9 = j - 1;
						int polygonVertexIndex10 = j;
						if (Reader.AssetLoaderContext.Options.KeepQuads)
						{
							if (_document.IsRightHanded)
							{
								AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[3], num2, polygonVertexIndex10, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[2], num2, polygonVertexIndex9, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[1], num2, polygonVertexIndex8, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[0], num2, polygonVertexIndex7, geometricMatrix, isQuad: true);
							}
							else
							{
								AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[0], num2, polygonVertexIndex7, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[1], num2, polygonVertexIndex8, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[2], num2, polygonVertexIndex9, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[3], num2, polygonVertexIndex10, geometricMatrix, isQuad: true);
							}
						}
						else if (_document.IsRightHanded)
						{
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[0], num2, polygonVertexIndex7, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[3], num2, polygonVertexIndex10, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[2], num2, polygonVertexIndex9, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[2], num2, polygonVertexIndex9, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[1], num2, polygonVertexIndex8, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[0], num2, polygonVertexIndex7, geometricMatrix, isQuad: false);
						}
						else
						{
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[0], num2, polygonVertexIndex7, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[1], num2, polygonVertexIndex8, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[2], num2, polygonVertexIndex9, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[2], num2, polygonVertexIndex9, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[3], num2, polygonVertexIndex10, geometricMatrix, isQuad: false);
							AddVertex(iFBXGeometryGroup, _vertexIndicesBuffer[0], num2, polygonVertexIndex7, geometricMatrix, isQuad: false);
						}
						break;
					}
					default:
					{
						List<ContourVertex> list = new List<ContourVertex>(num);
						List<int> list2 = new List<int>(num);
						List<int> list3 = new List<int>(num);
						for (int k = 0; k < num; k++)
						{
							int num4 = _vertexIndicesBuffer[k];
							int num5 = j - num + k + 1;
							IList<float> values = iFBXGeometryGroup.VertexProcessor.GetValues(num4, num2, num5);
							ContourVertex item = new ContourVertex(new Vec3(values[0], values[1], values[2]), k);
							list2.Add(num4);
							list3.Add(num5);
							list.Add(item);
						}
						Tess tess = new Tess();
						tess.AddContour(list);
						tess.Tessellate();
						for (int l = 0; l < tess.ElementCount; l++)
						{
							int num6 = l * 3;
							int data = tess.Vertices[tess.Elements[num6]].Data;
							int data2 = tess.Vertices[tess.Elements[num6 + 1]].Data;
							int data3 = tess.Vertices[tess.Elements[num6 + 2]].Data;
							int vertexIndex = list2[data];
							int vertexIndex2 = list2[data2];
							int vertexIndex3 = list2[data3];
							int polygonVertexIndex = list3[data];
							int polygonVertexIndex2 = list3[data2];
							int polygonVertexIndex3 = list3[data3];
							if (_document.IsRightHanded)
							{
								AddVertex(iFBXGeometryGroup, vertexIndex3, num2, polygonVertexIndex3, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, vertexIndex2, num2, polygonVertexIndex2, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, vertexIndex, num2, polygonVertexIndex, geometricMatrix, isQuad: true);
							}
							else
							{
								AddVertex(iFBXGeometryGroup, vertexIndex, num2, polygonVertexIndex, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, vertexIndex2, num2, polygonVertexIndex2, geometricMatrix, isQuad: true);
								AddVertex(iFBXGeometryGroup, vertexIndex3, num2, polygonVertexIndex3, geometricMatrix, isQuad: true);
							}
						}
						break;
					}
					}
					num2++;
					num = 0;
				}
				else
				{
					_vertexIndicesBuffer[num++] = num3;
				}
			}
		}
	}

	private void ProcessDeformers()
	{
		for (int i = 0; i < _document.SubDeformers.Count; i++)
		{
			FBXSubDeformer fBXSubDeformer = _document.SubDeformers[i];
			FBXDeformer fBXDeformer = fBXSubDeformer?.BaseDeformer;
			if (fBXDeformer?.Geometry == null || !(fBXSubDeformer is FBXBlendShapeSubDeformer fBXBlendShapeSubDeformer) || !Reader.AssetLoaderContext.Options.ImportBlendShapes)
			{
				continue;
			}
			FBXBlendShapeGeometryGroup fBXBlendShapeGeometryGroup = (FBXBlendShapeGeometryGroup)fBXBlendShapeSubDeformer.Geometry;
			if (fBXBlendShapeGeometryGroup.Processed)
			{
				continue;
			}
			if (fBXDeformer.Geometry.BlendShapeKeys == null)
			{
				fBXDeformer.Geometry.BlendShapeKeys = new List<IBlendShapeKey>(fBXDeformer.Geometry.BlendShapeGeometryBindingsCount);
			}
			fBXDeformer.Geometry.BlendShapeKeys.Add(fBXBlendShapeGeometryGroup);
			IList<float> fullWeights = fBXBlendShapeSubDeformer.FullWeights;
			float frameWeight = ((fullWeights != null && fullWeights.Count > 0) ? fBXBlendShapeSubDeformer.FullWeights[0] : 0f);
			IList<int> indices = fBXBlendShapeGeometryGroup.Indices;
			IList<Vector3> vertices = fBXBlendShapeGeometryGroup.Vertices;
			IList<Vector3> normals = fBXBlendShapeGeometryGroup.Normals;
			for (int j = 0; j < indices.Count; j++)
			{
				Vector3 vertex = vertices[j];
				vertex = _document.ScaleVector(vertex, Reader.AssetLoaderContext.Options.UseFileScale, Reader.AssetLoaderContext.Options.ScaleFactor);
				vertex = _document.ConvertVector(vertex);
				vertices[j] = vertex;
				if (normals != null)
				{
					Vector3 vertex2 = normals[j];
					vertex2 = _document.ConvertVector(vertex2);
					normals[j] = vertex2;
				}
			}
			fBXBlendShapeGeometryGroup.FrameWeight = frameWeight;
			fBXBlendShapeGeometryGroup.Vertices = vertices;
			fBXBlendShapeGeometryGroup.Normals = normals;
			fBXBlendShapeGeometryGroup.Processed = true;
		}
	}

	public static Vector4 ToVector4(IList<float> values, float weight)
	{
		return new Vector4(values[0], values[1], values[2], weight);
	}

	private static Vector3 ToVector3(IList<float> values)
	{
		return new Vector3(values[0], values[1], values[2]);
	}

	private static Vector2 ToVector2(IList<float> values)
	{
		return new Vector2(values[0], values[1]);
	}

	private static Color ToColor(IList<float> values)
	{
		return new Color(values[0], values[1], values[2], values[3]);
	}

	private void AddVertex(IFBXGeometryGroup geometryGroup, int vertexIndex, int polygonIndex, int polygonVertexIndex, Matrix4x4 geometricMatrix, bool isQuad)
	{
		float num = geometryGroup.MaterialProcessor?.GetValues(vertexIndex, polygonIndex, polygonVertexIndex)[0] ?? 0f;
		FBXGeometry geometryByPolygon = GetGeometryByPolygon(geometryGroup, (int)num, isQuad);
		Vector3 point = ((geometryGroup.VertexProcessor != null) ? ToVector3(geometryGroup.VertexProcessor.GetValues(vertexIndex, polygonIndex, polygonVertexIndex)) : default(Vector3));
		point = geometricMatrix.MultiplyPoint(point);
		point = _document.ScaleVector(point, Reader.AssetLoaderContext.Options.UseFileScale, Reader.AssetLoaderContext.Options.ScaleFactor);
		point = _document.ConvertVector(point);
		Vector3 vector = ((geometryGroup.NormalProcessor != null) ? ToVector3(geometryGroup.NormalProcessor.GetValues(vertexIndex, polygonIndex, polygonVertexIndex)) : default(Vector3));
		vector = geometricMatrix.MultiplyVector(vector);
		vector = _document.ConvertVector(vector);
		Vector4 vector2 = ((geometryGroup.TangentProcessor != null) ? ((Vector4)ToVector3(geometryGroup.TangentProcessor.GetValues(vertexIndex, polygonIndex, polygonVertexIndex))) : default(Vector4));
		vector2 = geometricMatrix.MultiplyVector(vector2);
		vector2 = _document.ConvertVector(vector2);
		vector2.w = CalculateTangentSign(vector, vector2);
		geometryByPolygon.AddVertex(color: (geometryGroup.ColorProcessor != null) ? ToColor(geometryGroup.ColorProcessor.GetValues(vertexIndex, polygonIndex, polygonVertexIndex)) : default(Color), uv0: (geometryGroup.UVProcessor0 != null) ? ToVector2(geometryGroup.UVProcessor0.GetValues(vertexIndex, polygonIndex, polygonVertexIndex)) : default(Vector2), uv1: (geometryGroup.UVProcessor1 != null) ? ToVector2(geometryGroup.UVProcessor1.GetValues(vertexIndex, polygonIndex, polygonVertexIndex)) : default(Vector2), uv2: (geometryGroup.UVProcessor2 != null) ? ToVector2(geometryGroup.UVProcessor2.GetValues(vertexIndex, polygonIndex, polygonVertexIndex)) : default(Vector2), uv3: (geometryGroup.UVProcessor3 != null) ? ToVector2(geometryGroup.UVProcessor3.GetValues(vertexIndex, polygonIndex, polygonVertexIndex)) : default(Vector2), assetLoaderContext: Reader.AssetLoaderContext, originalVertexIndex: vertexIndex, position: point, normal: vector, tangent: vector2);
	}

	private float CalculateTangentSign(Vector3 normal, Vector3 tangent)
	{
		Vector3 rhs = Vector3.Cross(tangent, normal);
		if (!(Vector3.Dot(Vector3.Cross(normal, tangent), rhs) > 0f))
		{
			return -1f;
		}
		return 1f;
	}

	private void ProcessGlobalSettings(FBXNode node)
	{
		_document.GlobalSettings = new FBXGlobalSettings
		{
			UnitScaleFactor = 1f,
			UpAxis = FBXUpVector.YAxis,
			UpAxisSign = 1,
			FrontAxis = FBXFrontVector.ParityEven,
			FrontAxisSign = 1,
			CoordAxis = FBXCoordSystem.RightHanded,
			CoordAxisSign = 1
		};
		FBXNode nodeByName = node.GetNodeByName("GlobalSettings");
		if (!nodeByName.Valid)
		{
			FBXNode nodeByName2 = node.GetNodeByName("Objects");
			if (nodeByName2.Valid)
			{
				nodeByName = nodeByName2.GetNodeByName("GlobalSettings");
			}
		}
		if (nodeByName.Valid)
		{
			FBXNode nodeByName3 = nodeByName.GetNodeByName(PropertiesName);
			if (nodeByName3.NodesCount > 0)
			{
				foreach (FBXNode item in nodeByName3)
				{
					FBXProperties properties = item.Properties;
					switch (properties.GetStringValue(0))
					{
					case "UnitScaleFactor":
					{
						FBXGlobalSettings globalSettings13 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings13.UnitScaleFactor = properties.GetFloatValue(4);
						break;
					}
					case "UpAxis":
					{
						FBXGlobalSettings globalSettings12 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings12.UpAxis = (FBXUpVector)properties.GetIntValue(4);
						break;
					}
					case "UpAxisSign":
					{
						FBXGlobalSettings globalSettings11 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings11.UpAxisSign = properties.GetIntValue(4);
						break;
					}
					case "OriginalUpAxis":
					{
						FBXGlobalSettings globalSettings10 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings10.OriginalUpAxis = (FBXUpVector)properties.GetIntValue(4);
						break;
					}
					case "OriginalUpAxisSign":
					{
						FBXGlobalSettings globalSettings9 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings9.OriginalUpAxisSign = properties.GetIntValue(4);
						break;
					}
					case "FrontAxis":
					{
						FBXGlobalSettings globalSettings8 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings8.FrontAxis = (FBXFrontVector)properties.GetIntValue(4);
						break;
					}
					case "FrontAxisSign":
					{
						FBXGlobalSettings globalSettings7 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings7.FrontAxisSign = properties.GetIntValue(4);
						break;
					}
					case "CoordAxis":
					{
						FBXGlobalSettings globalSettings6 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings6.CoordAxis = (FBXCoordSystem)properties.GetIntValue(4);
						break;
					}
					case "CoordAxisSign":
					{
						FBXGlobalSettings globalSettings5 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings5.CoordAxisSign = properties.GetIntValue(4);
						break;
					}
					case "TimeMode":
					{
						FBXGlobalSettings globalSettings4 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings4.TimeMode = (FBXMode)properties.GetIntValue(4);
						break;
					}
					case "CustomFrameRate":
					{
						FBXGlobalSettings globalSettings3 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings3.CustomFrameRate = properties.GetFloatValue(4);
						break;
					}
					case "TimeSpanStart":
					{
						FBXGlobalSettings globalSettings2 = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings2.TimeSpanStart = properties.GetLongValue(4);
						break;
					}
					case "TimeSpanStop":
					{
						FBXGlobalSettings globalSettings = _document.GlobalSettings;
						properties = item.Properties;
						globalSettings.TimeSpanStop = properties.GetLongValue(4);
						break;
					}
					}
				}
			}
		}
		FBXNode nodeByName4 = node.GetNodeByName("OtherFlags");
		if (nodeByName4.Valid)
		{
			FBXNode nodeByName5 = nodeByName4.GetNodeByName("TCDefinition");
			if (nodeByName5.Valid)
			{
				_document.NewTC = nodeByName5.Properties.GetIntValue(0) != 127;
			}
		}
	}

	private void ProcessHeaderExtension(FBXNode node)
	{
		FBXNode nodeByName = node.GetNodeByName("FBXHeaderExtension");
		if (!nodeByName.Valid)
		{
			return;
		}
		FBXNode nodeByName2 = nodeByName.GetNodeByName("FBXVersion");
		if (nodeByName2.Valid)
		{
			_document.Version = nodeByName2.Properties.GetIntValue(0);
			if (_document.Version < 7000)
			{
				throw new Exception("Only files generated with FBX SDK prior to version 7 can be loaded.");
			}
		}
	}

	private FBXMaterial ProcessMaterial(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXMaterial fBXMaterial = new FBXMaterial(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
			fBXMaterial.Index = -1;
		}
		else
		{
			fBXMaterial.Index = _document.AllMaterials.Count;
			_document.AllMaterials.Add(fBXMaterial);
		}
		FBXNode nodeByName = node.GetNodeByName(PropertiesName);
		if (nodeByName.Valid)
		{
			fBXMaterial.CreateLists(nodeByName.NodesCount);
			if (nodeByName.NodesCount > 0)
			{
				foreach (FBXNode item in nodeByName)
				{
					object propertyValue = null;
					FBXProperties properties = item.Properties;
					string text = properties.GetStringValue(0);
					int num = text.LastIndexOf('|');
					if (num >= 0)
					{
						text = text.Substring(num + 1);
					}
					properties = item.Properties;
					switch (properties.GetStringValue(1))
					{
					case "KString":
						properties = item.Properties;
						propertyValue = properties.GetStringValue(4);
						break;
					case "Color":
					case "ColorRGB":
						properties = item.Properties;
						propertyValue = properties.GetColorValue(4);
						break;
					case "ColorAndAlpha":
						properties = item.Properties;
						propertyValue = properties.GetColorAlphaValue(4);
						break;
					case "Number":
					case "float":
					case "double":
					case "Float":
						properties = item.Properties;
						propertyValue = properties.GetFloatValue(4);
						break;
					case "Int":
					case "int":
					case "enum":
					case "Integer":
						properties = item.Properties;
						propertyValue = properties.GetIntValue(4);
						break;
					case "Vector2D":
						properties = item.Properties;
						propertyValue = properties.GetVector2Value(4);
						break;
					case "Vector":
					case "Vector3D":
						properties = item.Properties;
						propertyValue = properties.GetVector3Value(4);
						break;
					case "Vector4D":
						properties = item.Properties;
						propertyValue = properties.GetVector4Value(4);
						break;
					case "bool":
					case "Bool":
						properties = item.Properties;
						propertyValue = properties.GetBoolValue(4);
						break;
					}
					fBXMaterial.AddProperty(text, propertyValue, isTexture: false);
				}
			}
		}
		FBXNode nodeByName2 = node.GetNodeByName("MultiLayer");
		if (nodeByName2.Valid)
		{
			fBXMaterial.MultiLayer = nodeByName2.Properties.GetIntValue(0);
		}
		FBXNode nodeByName3 = node.GetNodeByName("ShadingModel");
		if (nodeByName3.Valid)
		{
			fBXMaterial.ShadingModel = nodeByName3.Properties.GetStringValue(0);
		}
		return fBXMaterial;
	}

	private FBXModel ProcessModel(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXModel fBXModel;
		if (Reader.AssetLoaderContext.Options.ImportCameras && objectClass == "Camera")
		{
			fBXModel = new FBXCamera(_document, name, objectId, objectClass);
			_document.AllCameras.Add((FBXCamera)fBXModel);
		}
		else if (Reader.AssetLoaderContext.Options.ImportLights && objectClass == "Light")
		{
			fBXModel = new FBXLight(_document, name, objectId, objectClass);
			_document.AllLights.Add((FBXLight)fBXModel);
		}
		else
		{
			fBXModel = new FBXModel(_document, name, objectId, objectClass);
		}
		_document.AllModels.Add(fBXModel);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.Models.Add(fBXModel);
		}
		fBXModel.IsBone = objectClass == "LimbNode" || objectClass == "Null";
		FBXNode nodeByName = node.GetNodeByName(PropertiesName);
		if (nodeByName.Valid && nodeByName.NodesCount > 0)
		{
			foreach (FBXNode item in nodeByName)
			{
				FBXProperties properties = item.Properties;
				string stringValue = properties.GetStringValue(0);
				switch (stringValue)
				{
				case "Visibility":
				{
					FBXModel fBXModel5 = fBXModel;
					properties = item.Properties;
					fBXModel5.Visibility = properties.GetBoolValue(4);
					break;
				}
				case "Visibility Inheritance":
				{
					FBXModel fBXModel4 = fBXModel;
					properties = item.Properties;
					fBXModel4.VisibilityInheritance = properties.GetBoolValue(4);
					break;
				}
				case "RotationOrder":
				{
					FBXModel fBXModel3 = fBXModel;
					properties = item.Properties;
					fBXModel3.RotationOrder = (FBXRotationOrder)properties.GetIntValue(4);
					break;
				}
				case "InheritType":
				{
					FBXModel fBXModel2 = fBXModel;
					properties = item.Properties;
					fBXModel2.InheritType = (FBXInheritType)properties.GetIntValue(4);
					break;
				}
				case "Lcl Translation":
				{
					FBXMatrices matrices12 = fBXModel.Matrices;
					properties = item.Properties;
					matrices12.Update(FBXMatrixType.LclTranslation, properties.GetVector3Value(4));
					break;
				}
				case "RotationOffset":
				{
					FBXMatrices matrices11 = fBXModel.Matrices;
					properties = item.Properties;
					matrices11.Update(FBXMatrixType.RotationOffset, properties.GetVector3Value(4));
					break;
				}
				case "RotationPivot":
				{
					FBXMatrices matrices10 = fBXModel.Matrices;
					properties = item.Properties;
					matrices10.Update(FBXMatrixType.RotationPivot, properties.GetVector3Value(4));
					break;
				}
				case "PreRotation":
				{
					FBXMatrices matrices9 = fBXModel.Matrices;
					properties = item.Properties;
					matrices9.Update(FBXMatrixType.PreRotation, properties.GetVector3Value(4));
					break;
				}
				case "Lcl Rotation":
				{
					FBXMatrices matrices8 = fBXModel.Matrices;
					properties = item.Properties;
					matrices8.Update(FBXMatrixType.LclRotation, properties.GetVector3Value(4));
					break;
				}
				case "PostRotation":
				{
					FBXMatrices matrices7 = fBXModel.Matrices;
					properties = item.Properties;
					matrices7.Update(FBXMatrixType.PostRotation, properties.GetVector3Value(4));
					break;
				}
				case "ScalingOffset":
				{
					FBXMatrices matrices6 = fBXModel.Matrices;
					properties = item.Properties;
					matrices6.Update(FBXMatrixType.ScalingOffset, properties.GetVector3Value(4));
					break;
				}
				case "ScalingPivot":
				{
					FBXMatrices matrices5 = fBXModel.Matrices;
					properties = item.Properties;
					matrices5.Update(FBXMatrixType.ScalingPivot, properties.GetVector3Value(4));
					break;
				}
				case "Lcl Scaling":
				{
					FBXMatrices matrices4 = fBXModel.Matrices;
					properties = item.Properties;
					matrices4.Update(FBXMatrixType.LclScaling, properties.GetVector3Value(4));
					break;
				}
				case "GeometricTranslation":
				{
					FBXMatrices matrices3 = fBXModel.Matrices;
					properties = item.Properties;
					matrices3.Update(FBXMatrixType.GeometricTranslation, properties.GetVector3Value(4));
					break;
				}
				case "GeometricRotation":
				{
					FBXMatrices matrices2 = fBXModel.Matrices;
					properties = item.Properties;
					matrices2.Update(FBXMatrixType.GeometricRotation, properties.GetVector3Value(4));
					break;
				}
				case "GeometricScaling":
				{
					FBXMatrices matrices = fBXModel.Matrices;
					properties = item.Properties;
					matrices.Update(FBXMatrixType.GeometricScaling, properties.GetVector3Value(4));
					break;
				}
				}
				if (!(Reader.AssetLoaderContext.Options.UserPropertiesMapper != null))
				{
					continue;
				}
				properties = item.Properties;
				string stringValue2 = properties.GetStringValue(1);
				object value = null;
				switch (stringValue2)
				{
				case "KString":
					properties = item.Properties;
					value = properties.GetStringValue(4);
					break;
				case "Color":
				case "ColorRGB":
					properties = item.Properties;
					value = properties.GetColorValue(4);
					break;
				case "ColorAndAlpha":
					properties = item.Properties;
					value = properties.GetColorAlphaValue(4);
					break;
				case "Number":
				case "float":
				case "double":
				case "Float":
					properties = item.Properties;
					value = properties.GetFloatValue(4);
					break;
				case "Int":
				case "int":
				case "enum":
				case "Integer":
					properties = item.Properties;
					value = properties.GetIntValue(4);
					break;
				case "Vector2D":
					properties = item.Properties;
					value = properties.GetVector2Value(4);
					break;
				case "Vector":
				case "Vector3D":
					properties = item.Properties;
					value = properties.GetVector3Value(4);
					break;
				case "Vector4D":
					properties = item.Properties;
					value = properties.GetVector4Value(4);
					break;
				case "bool":
				case "Bool":
					properties = item.Properties;
					value = properties.GetBoolValue(4);
					break;
				default:
					if (Reader.AssetLoaderContext.Options.ShowLoadingWarnings)
					{
						Debug.Log("Unknown property type: " + stringValue2);
					}
					break;
				}
				if (fBXModel.UserProperties == null)
				{
					fBXModel.UserProperties = new Dictionary<string, object>(2);
				}
				fBXModel.UserProperties.Add(stringValue, value);
			}
		}
		return fBXModel;
	}

	private void PostProcessModelGeometries()
	{
		for (int i = 0; i < _document.Models.Count; i++)
		{
			FBXModel fBXModel = _document.Models[i];
			if (fBXModel.GeometryGroup == null)
			{
				continue;
			}
			IFBXGeometryGroup iFBXGeometryGroup = (IFBXGeometryGroup)fBXModel.GeometryGroup;
			fBXModel.MaterialIndices = new int[iFBXGeometryGroup.GeometriesData.Count];
			foreach (KeyValuePair<int, IGeometry> geometriesDatum in iFBXGeometryGroup.GeometriesData)
			{
				IFBXGeometry iFBXGeometry = (IFBXGeometry)geometriesDatum.Value;
				if (fBXModel.AllMaterialIndices == null || fBXModel.AllMaterialIndices.Count == 0)
				{
					fBXModel.MaterialIndices[iFBXGeometry.Index] = -1;
				}
				else if (iFBXGeometry.MaterialIndex >= fBXModel.AllMaterialIndices.Count)
				{
					fBXModel.MaterialIndices[iFBXGeometry.Index] = -1;
				}
				else
				{
					fBXModel.MaterialIndices[iFBXGeometry.Index] = fBXModel.AllMaterialIndices[iFBXGeometry.MaterialIndex];
				}
			}
		}
	}

	private void PostProcessModels()
	{
		_document.LocalPosition = Vector3.zero;
		_document.LocalRotation = Quaternion.identity;
		_document.LocalScale = Vector3.one;
		for (int i = 0; i < _document.Models.Count; i++)
		{
			FBXModel fBXModel = _document.Models[i];
			fBXModel.TransformMatrices(Reader.AssetLoaderContext);
			if (fBXModel.Parent == fBXModel.Document)
			{
				Vector3 localPosition = fBXModel.LocalPosition;
				Quaternion localRotation = fBXModel.LocalRotation;
				_document.ApplyDocumentOrientation(ref localPosition, ref localRotation);
				fBXModel.LocalPosition = localPosition;
				fBXModel.LocalRotation = localRotation;
			}
			fBXModel.LocalPosition = _document.ScaleVector(fBXModel.LocalPosition, Reader.AssetLoaderContext.Options.UseFileScale, Reader.AssetLoaderContext.Options.ScaleFactor);
			fBXModel.LocalPosition = _document.ConvertVector(fBXModel.LocalPosition);
			fBXModel.LocalRotation = _document.ConvertRotation(fBXModel.LocalRotation);
			if (fBXModel.LocalRotation.IsInvalid())
			{
				fBXModel.LocalRotation = Quaternion.identity;
			}
			fBXModel.ReleaseTemporary();
			if (fBXModel is FBXLight)
			{
				fBXModel.LocalRotation *= Quaternion.Euler(90f, 0f, 0f);
			}
		}
	}

	private void ProcessPivots(FBXModel model)
	{
		FBXMatrixType matrixType = ((FbxReader.PivotMode != FBXPivotMode.PreserveRotationPivot) ? FBXMatrixType.ScalingPivot : FBXMatrixType.RotationPivot);
		if (model != _document && model.Matrices.HasMatrix(matrixType) && (model.BindPoses == null || model.BindPoses.Length == 0))
		{
			Vector3 matrix = model.Matrices.GetMatrix(matrixType);
			matrix = _document.ScaleVector(matrix, Reader.AssetLoaderContext.Options.UseFileScale, Reader.AssetLoaderContext.Options.ScaleFactor);
			matrix = _document.ConvertVector(matrix);
			model.LocalPosition += matrix;
			model.Pivot = matrix;
			if (model.Children != null)
			{
				for (int i = 0; i < model.Children.Count; i++)
				{
					FBXModel fBXModel = (FBXModel)model.Children[i];
					Matrix4x4 matrix4x = Matrix4x4.TRS(fBXModel.LocalPosition, fBXModel.LocalRotation, fBXModel.LocalScale);
					Vector3 point = matrix4x.inverse.MultiplyPoint(-matrix);
					point = matrix4x.MultiplyPoint(point);
					fBXModel.LocalPosition += point;
				}
			}
			if (model.GeometryGroup != null)
			{
				Vector3 pivot = Matrix4x4.TRS(model.LocalPosition, model.LocalRotation, model.LocalScale).inverse.MultiplyVector(-matrix);
				model.GeometryGroup.Pivot = pivot;
			}
		}
		if (model.Children != null)
		{
			for (int j = 0; j < model.Children.Count; j++)
			{
				FBXModel model2 = (FBXModel)model.Children[j];
				ProcessPivots(model2);
			}
		}
	}

	private void ProcessObjects(FBXNode node)
	{
		FBXNode nodeByName = node.GetNodeByName("Objects");
		if (!nodeByName.Valid || nodeByName.NodesCount <= 0)
		{
			return;
		}
		foreach (FBXNode item in nodeByName)
		{
			FBXProperties properties = item.Properties;
			long longValue = properties.GetLongValue(0);
			if (_document.ObjectExists(longValue))
			{
				continue;
			}
			properties = item.Properties;
			SplitObjectNameData(properties.GetStringValue(1), out var name, out var type);
			properties = item.Properties;
			string stringValue = properties.GetStringValue(2);
			switch (type)
			{
			case "NodeAttribute":
			{
				FBXNodeAttribute value10 = ProcessNodeAttribute(item, longValue, name, stringValue);
				_document.Objects.Add(longValue, value10);
				break;
			}
			case "Model":
			{
				FBXModel value17 = ProcessModel(item, longValue, name, stringValue);
				_document.Objects.Add(longValue, value17);
				break;
			}
			case "Material":
				if (Reader.AssetLoaderContext.Options.ImportMaterials)
				{
					FBXMaterial value11 = ProcessMaterial(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value11);
				}
				break;
			case "Video":
				if (Reader.AssetLoaderContext.Options.ImportTextures)
				{
					FBXVideo value13 = ProcessVideo(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value13);
				}
				break;
			case "Texture":
				if (Reader.AssetLoaderContext.Options.ImportTextures)
				{
					FBXTexture value15 = ProcessTexture(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value15);
				}
				break;
			case "LayeredTexture":
				if (Reader.AssetLoaderContext.Options.ImportTextures)
				{
					FBXLayeredTexture value6 = ProcessLayeredTexture(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value6);
				}
				break;
			case "Geometry":
				if (Reader.AssetLoaderContext.Options.ImportMeshes)
				{
					if (Reader.AssetLoaderContext.Options.ImportBlendShapes && stringValue == "Shape")
					{
						FBXBlendShapeGeometryGroup value7 = ProcessBlendShapeGeometryGroup(item, longValue, name, stringValue);
						_document.Objects.Add(longValue, value7);
					}
					else if (stringValue == "Mesh")
					{
						IFBXGeometryGroup value8 = ProcessGeometryGroup(item, longValue, name, stringValue);
						_document.Objects.Add(longValue, value8);
					}
				}
				break;
			case "AnimStack":
			case "AnimationStack":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None)
				{
					FBXAnimationStack value5 = ProcessAnimationStack(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value5);
				}
				break;
			case "AnimLayer":
			case "AnimationLayer":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None)
				{
					FBXAnimationLayer value16 = ProcessAnimationLayer(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value16);
				}
				break;
			case "AnimCurve":
			case "AnimationCurve":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None)
				{
					FBXAnimationCurve value14 = ProcessAnimationCurve(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value14);
				}
				break;
			case "AnimCurveNode":
			case "AnimationCurveNode":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None)
				{
					FBXAnimationCurveNode value12 = ProcessAnimationCurveNode(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value12);
				}
				break;
			case "Deformer":
				if (Reader.AssetLoaderContext.Options.AnimationType != AnimationType.None || Reader.AssetLoaderContext.Options.ImportBlendShapes)
				{
					FBXDeformer value9 = ProcessDeformer(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value9);
				}
				break;
			case "SubDeformer":
				if (stringValue == "BlendShapeChannel")
				{
					FBXBlendShapeSubDeformer value3 = ProcessBlendShapeSubDeformer(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value3);
				}
				else if (stringValue == "Cluster")
				{
					FBXSubDeformer value4 = ProcessSubDeformer(item, longValue, name, stringValue);
					_document.Objects.Add(longValue, value4);
				}
				break;
			case "Implementation":
			{
				FBXImplementation value2 = ProcessImplementation(item, longValue, name, stringValue);
				_document.Objects.Add(longValue, value2);
				break;
			}
			case "BindingTable":
			{
				FBXBindingTable value = ProcessBindingTable(item, longValue, name, stringValue);
				_document.Objects.Add(longValue, value);
				break;
			}
			}
		}
	}

	private FBXNodeAttribute ProcessNodeAttribute(FBXNode fbxNode, long objectId, string name, string objectClass)
	{
		return new FBXNodeAttribute(_document, fbxNode, objectId, name, objectClass);
	}

	private FBXLayeredTexture ProcessLayeredTexture(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXLayeredTexture fBXLayeredTexture = new FBXLayeredTexture(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.AllTextures.Add(fBXLayeredTexture);
		}
		FBXNode nodeByName = node.GetNodeByName(PropertiesName);
		if (nodeByName.Valid && nodeByName.NodesCount > 0)
		{
			foreach (FBXNode item in nodeByName)
			{
				FBXProperties properties = item.Properties;
				string stringValue = properties.GetStringValue(0);
				if (!(stringValue == "BlendModes"))
				{
					if (stringValue == "LayeredTexture")
					{
						properties = item.Properties;
						fBXLayeredTexture.Weights = properties.GetFloatValues();
						properties = item.Properties;
						properties.ReleaseProperty(0);
					}
				}
				else
				{
					properties = item.Properties;
					fBXLayeredTexture.BlendModes = (FBXTextureBlendMode)properties.GetIntValue(4);
				}
			}
		}
		return (FBXLayeredTexture)ProcessTextureSubType(node, objectId, fBXLayeredTexture);
	}

	private FBXTexture ProcessTexture(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXTexture fBXTexture = new FBXTexture(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		else
		{
			_document.AllTextures.Add(fBXTexture);
		}
		return ProcessTextureSubType(node, objectId, fBXTexture);
	}

	private FBXTexture ProcessTextureSubType(FBXNode node, long objectId, FBXTexture texture)
	{
		FBXNode nodeByName = node.GetNodeByName(PropertiesName);
		if (nodeByName.Valid && nodeByName.NodesCount > 0)
		{
			foreach (FBXNode item in nodeByName)
			{
				FBXProperties properties = item.Properties;
				switch (properties.GetStringValue(0))
				{
				case "TextureTypeUse":
					properties = item.Properties;
					texture.TextureTypeUse = (FBXTextureUse6)properties.GetIntValue(4);
					break;
				case "Texture alpha":
					properties = item.Properties;
					texture.TextureAlpha = properties.GetFloatValue(4);
					break;
				case "CurrentMappingType":
					properties = item.Properties;
					texture.CurrentMappingType = (FBXUnifiedMappingType)properties.GetIntValue(4);
					break;
				case "WrapModeU":
					properties = item.Properties;
					texture.TextureWrapModeU = (FBXWrapMode)properties.GetIntValue(4);
					break;
				case "WrapModeV":
					properties = item.Properties;
					texture.TextureWrapModeV = (FBXWrapMode)properties.GetIntValue(4);
					break;
				case "UVSwap":
					properties = item.Properties;
					texture.UVSwap = properties.GetBoolValue(4);
					break;
				case "PremultiplyAlpha":
					properties = item.Properties;
					texture.PremultiplyAlpha = properties.GetBoolValue(4);
					break;
				case "Translation":
					properties = item.Properties;
					texture.Translation = properties.GetVector3Value(4);
					break;
				case "Rotation":
					properties = item.Properties;
					texture.Rotation = properties.GetVector3Value(4);
					break;
				case "Scaling":
					properties = item.Properties;
					texture.Scaling = properties.GetVector3Value(4);
					break;
				case "TextureRotationPivot":
					properties = item.Properties;
					texture.TextureRotationPivot = properties.GetVector3Value(4);
					break;
				case "TextureScalingPivot":
					properties = item.Properties;
					texture.TextureScalingPivot = properties.GetVector3Value(4);
					break;
				case "CurrentTextureBlendMode":
					properties = item.Properties;
					texture.CurrentTextureBlendMode = (FBXBlendMode)properties.GetIntValue(4);
					break;
				case "UVSet":
					properties = item.Properties;
					texture.UVSet = properties.GetStringValue(4);
					break;
				case "UseMaterial":
					properties = item.Properties;
					texture.UseMaterial = properties.GetBoolValue(4);
					break;
				case "AlphaSource":
					properties = item.Properties;
					texture.AlphaSource = (FBXAlphaSource)properties.GetIntValue(4);
					break;
				case "Cropping":
					properties = item.Properties;
					texture.Cropping = properties.GetVector4Value(4);
					break;
				}
			}
		}
		FBXNode nodeByName2 = node.GetNodeByName("TextureName");
		if (nodeByName2.Valid)
		{
			texture.TextureName = nodeByName2.Properties.GetStringValue(0);
		}
		FBXNode nodeByName3 = node.GetNodeByName("Media");
		if (nodeByName3.Valid)
		{
			texture.Media = nodeByName3.Properties.GetStringValue(0);
		}
		FBXNode nodeByName4 = node.GetNodeByName("Filename");
		if (nodeByName4.Valid)
		{
			texture.FullFilename = nodeByName4.Properties.GetStringValue(0);
		}
		FBXNode nodeByName5 = node.GetNodeByName("RelativeFilename");
		if (nodeByName5.Valid)
		{
			texture.RelativeFilename = nodeByName5.Properties.GetStringValue(0);
		}
		FBXNode nodeByName6 = node.GetNodeByName("ModelUVTranslation");
		if (nodeByName6.Valid)
		{
			float floatValue = nodeByName6.Properties.GetFloatValue(0);
			float floatValue2 = nodeByName6.Properties.GetFloatValue(1);
			texture.ModelUVTranslation = new Vector2(floatValue, floatValue2);
		}
		FBXNode nodeByName7 = node.GetNodeByName("ModelUVScaling");
		if (nodeByName7.Valid)
		{
			float floatValue3 = nodeByName7.Properties.GetFloatValue(0);
			float floatValue4 = nodeByName7.Properties.GetFloatValue(1);
			texture.ModelUVScaling = new Vector2(floatValue3, floatValue4);
		}
		FBXNode nodeByName8 = node.GetNodeByName("Texture_Alpha_Source");
		if (nodeByName8.Valid)
		{
			texture.Texture_Alpha_Source = nodeByName8.Properties.GetStringValue(0);
		}
		FBXNode nodeByName9 = node.GetNodeByName("Type");
		if (nodeByName9.Valid)
		{
			texture.Type = nodeByName9.Properties.GetStringValue(0);
		}
		if (texture.Filename == null && texture.RelativeFilename == null)
		{
			texture.Id = objectId.GetHashCode();
		}
		return texture;
	}

	private FBXVideo ProcessVideo(FBXNode node, long objectId, string name, string objectClass)
	{
		FBXVideo fBXVideo = new FBXVideo(_document, name, objectId, objectClass);
		if (objectId == -1)
		{
			node = node.GetNodeByName("PropertyTemplate");
		}
		FBXNode nodeByName = node.GetNodeByName(PropertiesName);
		if (nodeByName.Valid && nodeByName.NodesCount > 0)
		{
			foreach (FBXNode item in nodeByName)
			{
				FBXProperties properties = item.Properties;
				switch (properties.GetStringValue(0))
				{
				case "Path":
					properties = item.Properties;
					fBXVideo.Path = properties.GetStringValue(4);
					break;
				case "RelPath":
					properties = item.Properties;
					fBXVideo.RelPath = properties.GetStringValue(4);
					break;
				case "Color":
					properties = item.Properties;
					fBXVideo.Color = properties.GetColorValue(4);
					break;
				case "ClipIn":
					properties = item.Properties;
					fBXVideo.ClipIn = properties.GetLongValue(4);
					break;
				case "ClipOut":
					properties = item.Properties;
					fBXVideo.ClipOut = properties.GetLongValue(4);
					break;
				case "Mute":
					properties = item.Properties;
					fBXVideo.Mute = properties.GetBoolValue(4);
					break;
				case "ImageSequence":
					properties = item.Properties;
					fBXVideo.ImageSequence = properties.GetBoolValue(4);
					break;
				case "ImageSequenceOffset":
					properties = item.Properties;
					fBXVideo.ImageSequenceOffset = properties.GetIntValue(4);
					break;
				case "FrameRate":
					properties = item.Properties;
					fBXVideo.FrameRate = properties.GetIntValue(4);
					break;
				case "LastFrame":
					properties = item.Properties;
					fBXVideo.LastFrame = properties.GetIntValue(4);
					break;
				case "Width":
					properties = item.Properties;
					fBXVideo.Width = properties.GetIntValue(4);
					break;
				case "Height":
					properties = item.Properties;
					fBXVideo.Height = properties.GetIntValue(4);
					break;
				case "StartFrame":
					properties = item.Properties;
					fBXVideo.StartFrame = properties.GetIntValue(4);
					break;
				case "StopFrame":
					properties = item.Properties;
					fBXVideo.StopFrame = properties.GetIntValue(4);
					break;
				case "PlayOffset":
					properties = item.Properties;
					fBXVideo.PlayOffset = properties.GetFloatValue(4);
					break;
				case "Offset":
					properties = item.Properties;
					fBXVideo.Offset = properties.GetLongValue(4);
					break;
				case "InterlaceMode":
					properties = item.Properties;
					fBXVideo.InterlaceMode = (FBXInterlaceMode)properties.GetIntValue(4);
					break;
				case "FreeRunning":
					properties = item.Properties;
					fBXVideo.FreeRunning = properties.GetBoolValue(4);
					break;
				case "Loop":
					properties = item.Properties;
					fBXVideo.Loop = properties.GetBoolValue(4);
					break;
				case "AccessMode":
					properties = item.Properties;
					fBXVideo.AccessMode = (FBXAccessMode)properties.GetIntValue(4);
					break;
				}
			}
		}
		FBXNode nodeByName2 = node.GetNodeByName("Filename");
		if (nodeByName2.Valid)
		{
			fBXVideo.Filename = nodeByName2.Properties.GetStringValue(0);
		}
		FBXNode nodeByName3 = node.GetNodeByName("RelativeFilename");
		if (nodeByName3.Valid)
		{
			fBXVideo.RelativeFilename = nodeByName3.Properties.GetStringValue(0);
		}
		FBXNode nodeByName4 = node.GetNodeByName("Type");
		if (nodeByName4.Valid)
		{
			fBXVideo.Type = nodeByName4.Properties.GetStringValue(0);
		}
		FBXNode nodeByName5 = node.GetNodeByName("Content");
		if (nodeByName5.Valid)
		{
			fBXVideo.Content = nodeByName5.Properties.GetByteValues().ToArray();
			nodeByName5.Properties.ReleaseProperty(0);
		}
		return fBXVideo;
	}
}
