using System.Collections.Generic;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXDocument : FBXRootModel
{
	private const long FBX_TC_MILLISECOND = 46186158000L;

	private const long FBX_TC_MILLISECOND_NEW = 141120000L;

	public int Version;

	public bool IsBinary;

	public FBXGlobalSettings GlobalSettings;

	public FBXModel ModelDefinition;

	public FBXAnimationLayer AnimationLayerDefinition;

	public FBXAnimationCurve AnimationCurveDefinition;

	public FBXAnimationCurveNode AnimationCurveNodeDefinition;

	public FBXAnimationStack AnimationStackDefinition;

	public FBXDeformer DeformerDefinition;

	public FBXPose PoseDefinition;

	public FBXMaterial MaterialDefinition;

	public FBXVideo VideoDefinition;

	public FBXTexture TextureDefinition;

	public FBXBlendShapeGeometryGroup BlendShapeGeometryGroupDefinition;

	public IFBXGeometryGroup GeometryGroupDefinition;

	public FBXBlendShapeSubDeformer BlendShapeChannelDefinition;

	public FBXSubDeformer SubDeformerDefinition;

	public FBXNodeAttribute NodeAttributeDefinition;

	public Dictionary<long, IFBXObject> Objects;

	public IList<FBXModel> Models;

	public IList<FBXDeformer> Deformers;

	public IList<FBXSubDeformer> SubDeformers;

	public IList<FBXAnimationCurveNode> AnimationCurveNodes;

	public IList<FBXAnimationCurve> AnimationCurves;

	public IList<FBXAnimationLayer> AnimationLayers;

	public IList<FBXBlendShapeGeometryGroup> BlendShapeGeometryGroups;

	public int ModelsCount;

	public int MaterialsCount;

	public int VideosCount;

	public int TexturesCount;

	public int LayeredTexturesCount;

	public int GeometriesCount;

	public int AnimationStacksCount;

	public int AnimationLayersCount;

	public int AnimationCurvesCount;

	public int AnimationCurveNodesCount;

	public int DeformersCount;

	public int SubDeformersCount;

	public int ObjectsCount;

	public int ConnectedGeometriesCount;

	public int CamerasCount;

	public int LightsCount;

	public readonly FBXMatrixBuffer MatrixBuffer = new FBXMatrixBuffer();

	public bool NewTC;

	public bool IsRightHanded => GlobalSettings.CoordAxis == FBXCoordSystem.RightHanded;

	public FBXDocument()
	{
	}

	public FBXDocument(bool isBinary, FBXNode node)
	{
		IsBinary = isBinary;
		Objects = new Dictionary<long, IFBXObject>(ObjectsCount);
		base.AllModels = new List<IModel>(ModelsCount);
		base.AllMaterials = new List<IMaterial>(MaterialsCount);
		base.AllGeometryGroups = new List<IGeometryGroup>(GeometriesCount);
		base.AllAnimations = new List<IAnimation>(AnimationStacksCount);
		base.AllTextures = new List<ITexture>(TexturesCount + LayeredTexturesCount);
		base.AllCameras = new List<ICamera>(CamerasCount);
		base.AllLights = new List<ILight>(LightsCount);
		Deformers = new List<FBXDeformer>(DeformersCount);
		SubDeformers = new List<FBXSubDeformer>(SubDeformersCount);
		AnimationCurveNodes = new List<FBXAnimationCurveNode>(AnimationCurveNodesCount);
		AnimationCurves = new List<FBXAnimationCurve>(AnimationCurvesCount);
		AnimationLayers = new List<FBXAnimationLayer>(AnimationLayersCount);
		BlendShapeGeometryGroups = new List<FBXBlendShapeGeometryGroup>(GeometriesCount);
		Models = new List<FBXModel>(ModelsCount);
	}

	public bool ObjectExists(long id)
	{
		return Objects.ContainsKey(id);
	}

	public IFBXObject GetObjectById(long objectId)
	{
		if (Objects != null && Objects.TryGetValue(objectId, out var value))
		{
			return value;
		}
		return null;
	}

	public override Matrix4x4 GetLocalMatrix()
	{
		return Matrix4x4.identity;
	}

	public float GetDocumentScale()
	{
		return GlobalSettings.UnitScaleFactor / 100f;
	}

	public void ApplyDocumentOrientation(ref int[] axis)
	{
		int num = Mathf.Abs((int)GlobalSettings.UpAxis);
		Vector3 vector = MathUtils.Axis[num] * GlobalSettings.UpAxisSign;
		int num2 = ((GlobalSettings.FrontAxis == FBXFrontVector.ParityEven) ? (num + 2) : (num + 1));
		Vector3 vector2 = MathUtils.Axis[num2 % 3] * GlobalSettings.FrontAxisSign;
		Vector3 vector3 = Vector3.Cross(vector, vector2);
		Matrix4x4 identity = Matrix4x4.identity;
		identity.SetColumn(0, vector3);
		identity.SetColumn(1, vector);
		identity.SetColumn(2, vector2);
		identity = identity.inverse;
		Vector3 vector4 = new Vector3(axis[0], axis[1], axis[2]);
		vector4 = identity.MultiplyVector(vector4);
		axis[0] = (int)Mathf.Abs(vector4[0]);
		axis[1] = (int)Mathf.Abs(vector4[1]);
		axis[2] = (int)Mathf.Abs(vector4[2]);
	}

	public void ApplyDocumentOrientation(ref Vector3 localPosition, ref Quaternion localRotation)
	{
		int num = Mathf.Abs((int)GlobalSettings.UpAxis);
		Vector3 vector = MathUtils.Axis[num] * GlobalSettings.UpAxisSign;
		int num2 = ((GlobalSettings.FrontAxis == FBXFrontVector.ParityEven) ? (num + 2) : (num + 1));
		Vector3 vector2 = MathUtils.Axis[num2 % 3] * GlobalSettings.FrontAxisSign;
		Vector3 vector3 = Vector3.Cross(vector, vector2);
		Matrix4x4 identity = Matrix4x4.identity;
		identity.SetColumn(0, vector3);
		identity.SetColumn(1, vector);
		identity.SetColumn(2, vector2);
		identity = identity.inverse;
		localPosition = identity.MultiplyVector(localPosition);
		localRotation = identity.rotation * localRotation;
	}

	public Vector3 ConvertVector(Vector3 vertex)
	{
		if (IsRightHanded)
		{
			vertex = RightHandToLeftHandConverter.ConvertVector(vertex);
		}
		return vertex;
	}

	public Quaternion ConvertRotation(Quaternion rotation)
	{
		if (IsRightHanded)
		{
			rotation = RightHandToLeftHandConverter.ConvertRotation(rotation);
		}
		return rotation;
	}

	public Matrix4x4 ConvertMatrix(Matrix4x4 matrix)
	{
		if (IsRightHanded)
		{
			matrix = RightHandToLeftHandConverter.ConvertMatrix(matrix);
		}
		return matrix;
	}

	public Vector3 ScaleVector(Vector3 vertex, bool useFileScale, float scaleFactor)
	{
		if (useFileScale)
		{
			vertex *= GetDocumentScale();
		}
		vertex *= scaleFactor;
		return vertex;
	}

	public float Scale(float vertex, bool useFileScale, float scaleFactor)
	{
		if (useFileScale)
		{
			vertex *= GetDocumentScale();
		}
		vertex *= scaleFactor;
		return vertex;
	}

	public float ConvertFromFBXTime(long time)
	{
		return (float)time / (float)((Version >= 7700 && NewTC) ? 141120000 : 46186158000L);
	}

	public long ConvertToFBXTime(double time)
	{
		return (long)(time * (double)((Version >= 7700 && NewTC) ? 141120000 : 46186158000L));
	}
}
