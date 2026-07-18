using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "CustomModGUID")]
public class Surface
{
	public ulong GUID;

	[AlwaysHidden]
	public ulong CustomModGUID;

	[TranslatedText("Surface_", "")]
	public string DisplayName;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] BuildModeTags;

	[SettingItemReference(typeof(Surfaces), "SurfaceGroups", true)]
	[Header("Surface Overrides")]
	[Tooltip("Group assigned for the surface override selection in the Swatch Creation")]
	public ulong GroupForOverrideSurfaceSelection;

	[Header("Parameters")]
	[AssetInspector(AssetType.Texture)]
	public ulong Texture;

	public ShaderDefiner ShaderDefiner = new ShaderDefiner
	{
		ShaderType = ShaderType.GrayMask,
		ShaderLightingMethod = ShaderLightingMethod.Default
	};

	public bool GrayMaskPureWhiteIsPureWhite;

	public Vector2 Tiling = Vector2.one;

	[AssetInspector(AssetType.Texture)]
	public ulong SmoothnessMap;

	public float SmoothnessValue;

	[Tooltip("RGB is normal map\nAlpha channel is occlusion map")]
	[AssetInspector(AssetType.Texture)]
	public ulong NormalAndAmbientOcclusionMap;

	public float AmbientOcclusionStrength = 1f;

	public float MetallicValue;

	public float EmissiveStrength;

	[Slider(0f, 1f)]
	public float VariantStrength = 1f;

	public float HueShift = 1f;

	[Slider(0f, 1f)]
	[Round(2)]
	public float AlphaClip = 0.5f;

	[Header("Patterns")]
	[SettingItemReference(typeof(Patterns), "PatternItems", true)]
	public ulong SurfaceSpecificPattern;

	[Header("Vegetation Parameters")]
	public bool IsVegetation;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool LeafMovement;

	[VisibilityBasedOnBoolField("LeafMovement", true)]
	public float RandomMovementNoiseScale = 30f;

	[VisibilityBasedOnBoolField("LeafMovement", true)]
	public float RandomMovementStrength = 0.15f;

	[VisibilityBasedOnBoolField("LeafMovement", true)]
	public float RandomMovementSpeed = 0.03f;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public float ColorGradientMinHeight;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public float ColorGradientMaxHeight = 1f;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public float WindStrengthBend = 1.5f;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public Vector2 WindDirection = Vector2.one;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public float MinWindHeight;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public float MaxWindHeight = 1f;

	[Header("Glass Parameters")]
	public bool IsGlass;

	[VisibilityBasedOnBoolField("IsGlass", true)]
	public bool IsGlassPane;

	[VisibilityBasedOnBoolField("IsGlassPane", true)]
	public Color GlassPaneColor1;

	[VisibilityBasedOnBoolField("IsGlassPane", true)]
	public Color GlassPaneColor2;

	[VisibilityBasedOnBoolField("IsGlassPane", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassPaneOpacity;

	[VisibilityBasedOnBoolField("IsGlassPane", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassPaneSmoothness;

	[VisibilityBasedOnBoolField("IsGlass", true)]
	public bool IsGlassObject;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public Color GlassObjectColor;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public Color GlassSpecularColor;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public float GlassSpecularCutoff;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassSpecularSmoothness;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	[Slider(1f, 20f)]
	[Round(2)]
	public float GlassRimPower;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public float GlassRimSmoothnessR;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassObjectOpacity;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassSmoothness;

	[Header("Wall/Floor Parameters")]
	public bool IsWallOrFloor;

	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong DefaultSwatchGroup;

	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	public ulong DefaultSwatch;

	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	public SwatchColorZoneCount SwatchColorZoneCount;

	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	public SwatchThumbnailType SwatchThumbnailType = SwatchThumbnailType.OneColor;

	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	[SettingItemReference(typeof(Swatches), "ColorZoneNames", true)]
	public UlongAndGuid[] ColorZoneNames;

	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	[AssetInspector(AssetType.Texture)]
	public ulong ColorZoneMap;

	[VisibilityBasedOnUndefinedUlongField("ColorZoneMap", false)]
	public Vector2 ColorZoneMapTiling = Vector2.one;

	[Header("Wall")]
	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	public bool WallYStretching;

	[Header("Wall Nine-Slice")]
	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	public float TopBorder;

	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	public float BottomBorder;

	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	public float RightBorder;

	[VisibilityBasedOnBoolField("IsWallOrFloor", true)]
	public float LeftBorder;

	public string TranslationKey => "Surface_" + DisplayName;
}
