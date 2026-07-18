using System;
using System.Collections.Generic;
using TriLibCore.General;
using TriLibCore.Mappers;
using UnityEngine;
using UnityEngine.Rendering;

namespace TriLibCore;

[CreateAssetMenu(menuName = "TriLib/Asset Loader Options/Empty Asset Loader Options")]
public class AssetLoaderOptions : ScriptableObject
{
	public bool UseFileScale = true;

	public float ScaleFactor = 1f;

	public bool SortHierarchyByName = true;

	public bool ImportVisibility = true;

	public bool Static;

	public bool AddAssetUnloader = true;

	public bool ImportMeshes = true;

	[Obsolete("Not implemented yet.")]
	public bool LimitBoneWeights = true;

	public bool ReadEnabled = true;

	public bool ReadAndWriteEnabled;

	public bool OptimizeMeshes = true;

	public bool GenerateColliders;

	public bool ConvexColliders;

	public bool ImportBlendShapes = true;

	public bool ImportColors = true;

	[Obsolete("All meshes are created with 32 bits indices now.")]
	public IndexFormat IndexFormat = IndexFormat.UInt32;

	public float LODScreenRelativeTransitionHeightBase = 0.75f;

	public bool KeepQuads;

	public bool ImportNormals = true;

	public float SmoothingAngle = 60f;

	public bool ImportBlendShapeNormals;

	public bool CalculateBlendShapeNormals;

	public bool ImportTangents;

	public bool SwapUVs;

	public bool ImportMaterials = true;

	public MaterialMapper[] MaterialMappers;

	[Obsolete("Please use AlphaMaterialMode instead.")]
	public bool AddSecondAlphaMaterial;

	public bool ImportTextures = true;

	[Obsolete("Textures uses the original BPP information now.")]
	public bool Enforce16BitsTextures;

	public bool ScanForAlphaPixels = true;

	[Obsolete("Please use AlphaMaterialMode instead.")]
	public bool UseAlphaMaterials;

	public AlphaMaterialMode AlphaMaterialMode = AlphaMaterialMode.CutoutAndTransparent;

	public bool DoubleSidedMaterials;

	public TextureMapper TextureMapper;

	public TextureCompressionQuality TextureCompressionQuality = TextureCompressionQuality.Normal;

	public bool GenerateMipmaps = true;

	public bool FixNormalMaps;

	public AnimationType AnimationType;

	public AvatarDefinitionType AvatarDefinition;

	public Avatar Avatar;

	public TriLibCore.General.HumanDescription HumanDescription;

	public RootBoneMapper RootBoneMapper;

	public HumanoidAvatarMapper HumanoidAvatarMapper;

	public LipSyncMapper[] LipSyncMappers;

	public bool SampleBindPose;

	public bool EnforceTPose = true;

	[Obsolete("Not used anymore.")]
	public bool ResampleAnimations;

	public bool EnforceAnimatorWithLegacyAnimations;

	public bool AutomaticallyPlayLegacyAnimations;

	public float ResampleFrequency = 4f;

	public WrapMode AnimationWrapMode = WrapMode.Loop;

	public AnimationClipMapper[] AnimationClipMappers;

	public ExternalDataMapper ExternalDataMapper;

	public bool ShowLoadingWarnings;

	public bool CloseStreamAutomatically = true;

	public int Timeout = 180;

	public bool DestroyOnError = true;

	public bool EnsureQuaternionContinuity = true;

	public bool UseMaterialKeywords;

	public bool ForceGCCollectionWhileLoading = true;

	public bool MergeVertices = true;

	[Obsolete("To reduce allocated resources, all TriLib Textures CPU data is released after the Texture is loaded, turning the Texture non-readable.")]
	public bool MarkTexturesNoLongerReadable = true;

	public bool UseUnityNativeNormalCalculator;

	public float GCHelperCollectionInterval = 20f;

	public bool LoadTexturesAsSRGB = true;

	public UserPropertiesMapper UserPropertiesMapper;

	public bool ApplyTexturesOffsetAndScaling = true;

	[Obsolete("Autodesk Interactive materials are deprecated.")]
	public bool UseAutodeskInteractiveMaterials;

	public bool DiscardUnusedTextures = true;

	public PivotPosition PivotPosition;

	public bool ForcePowerOfTwoTextures;

	public int MaxTexturesResolution;

	public bool EnableProfiler;

	public bool UseUnityNativeTextureLoader;

	public bool LoadMaterialsProgressively;

	public bool ImportCameras;

	public bool ImportLights;

	public bool DisableObjectsRenaming;

	public bool MergeSingleChild;

	public bool SetUnusedTexturePropertiesToNull;

	[NonSerialized]
	[Obsolete("Not used anymore.")]
	public List<UnityEngine.Object> FixedAllocations;

	public void Deserialize(string json)
	{
		JsonUtility.FromJsonOverwrite(json, this);
	}

	public string Serialize()
	{
		return JsonUtility.ToJson(this);
	}
}
