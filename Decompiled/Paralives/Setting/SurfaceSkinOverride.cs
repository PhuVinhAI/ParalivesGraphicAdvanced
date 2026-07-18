using UnityEngine;

namespace Setting;

[ArrayItemNameBasedOnGUIDField("Surface", "")]
public class SurfaceSkinOverride
{
	[SettingItemReference(typeof(Surfaces), "AllSurfaces", true)]
	public ulong Surface;

	public bool OverrideSurface;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideTexture;

	[VisibilityBasedOnBoolField("OverrideTexture", true)]
	[AssetInspector(AssetType.Texture)]
	public ulong Texture;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideShaderDefiner;

	[VisibilityBasedOnBoolField("OverrideShaderDefiner", true)]
	public ShaderDefiner ShaderDefiner = new ShaderDefiner
	{
		ShaderType = ShaderType.GrayMask,
		ShaderLightingMethod = ShaderLightingMethod.Default
	};

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideGrayMaskPureWhiteIsPureWhite;

	[VisibilityBasedOnBoolField("OverrideGrayMaskPureWhiteIsPureWhite", true)]
	public bool GrayMaskPureWhiteIsPureWhite;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideTiling;

	[VisibilityBasedOnBoolField("OverrideTiling", true)]
	public Vector2 Tiling = Vector2.one;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideSmoothnessMap;

	[VisibilityBasedOnBoolField("OverrideSmoothnessMap", true)]
	[AssetInspector(AssetType.Texture)]
	public ulong SmoothnessMap;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideSmoothnessValue;

	[VisibilityBasedOnBoolField("OverrideSmoothnessValue", true)]
	public float SmoothnessValue;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideNormalAndAmbienOcclusionMap;

	[VisibilityBasedOnBoolField("OverrideNormalAndAmbienOcclusionMap", true)]
	[Tooltip("RGB is normal map\nAlpha channel is occlusion map")]
	[AssetInspector(AssetType.Texture)]
	public ulong NormalAndAmbientOcclusionMap;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideAmbientOcclusionStrength;

	[VisibilityBasedOnBoolField("OverrideAmbientOcclusionStrength", true)]
	public float AmbientOcclusionStrength = 1f;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideMetallicValue;

	[VisibilityBasedOnBoolField("OverrideMetallicValue", true)]
	public float MetallicValue;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideEmissiveStrength;

	[VisibilityBasedOnBoolField("OverrideEmissiveStrength", true)]
	public float EmissiveStrength;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideVariantStrength;

	[VisibilityBasedOnBoolField("OverrideVariantStrength", true)]
	[Slider(0f, 1f)]
	public float VariantStrength = 1f;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideHueShift;

	[VisibilityBasedOnBoolField("OverrideHueShift", true)]
	public float HueShift = 1f;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideAlphaClip;

	[VisibilityBasedOnBoolField("OverrideAlphaClip", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float AlphaClip = 0.5f;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideSurfaceSpecificPattern;

	[VisibilityBasedOnBoolField("OverrideSurfaceSpecificPattern", true)]
	[Header("Patterns")]
	[SettingItemReference(typeof(Patterns), "PatternItems", true)]
	public ulong SurfaceSpecificPattern;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideIsVegetation;

	[VisibilityBasedOnBoolField("OverrideIsVegetation", true)]
	[Header("Vegetation Parameters")]
	public bool IsVegetation;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideEdgePower;

	[VisibilityBasedOnBoolField("OverrideEdgePower", true)]
	public float EdgePower = 1f;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideRimStrength;

	[VisibilityBasedOnBoolField("OverrideRimStrength", true)]
	public float RimStrength = 1f;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideRandomMovementNoiseScale;

	[VisibilityBasedOnBoolField("OverrideRandomMovementNoiseScale", true)]
	public float RandomMovementNoiseScale = 30f;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideRandomMovementStrength;

	[VisibilityBasedOnBoolField("OverrideRandomMovementStrength", true)]
	public float RandomMovementStrength = 0.15f;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideRandomMovementSpeed;

	[VisibilityBasedOnBoolField("OverrideRandomMovementSpeed", true)]
	public float RandomMovementSpeed = 0.03f;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideColorGradientMinHeight;

	[VisibilityBasedOnBoolField("OverrideColorGradientMinHeight", true)]
	public float ColorGradientMinHeight;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideColorGradientMaxHeight;

	[VisibilityBasedOnBoolField("OverrideColorGradientMaxHeight", true)]
	public float ColorGradientMaxHeight;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideLeafMovement;

	[VisibilityBasedOnBoolField("OverrideLeafMovement", true)]
	public bool LeafMovement;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideWindStregthBend;

	[VisibilityBasedOnBoolField("OverrideWindStregthBend", true)]
	public float WindStregthBend;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideWindDirection;

	[VisibilityBasedOnBoolField("OverrideWindDirection", true)]
	public Vector2 WindDirection;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideMinWindHeight;

	[VisibilityBasedOnBoolField("OverrideMinWindHeight", true)]
	public float MinWindHeight;

	[VisibilityBasedOnBoolField("IsVegetation", true)]
	public bool OverrideMaxWindHeight;

	[VisibilityBasedOnBoolField("OverrideMaxWindHeight", true)]
	public float MaxWindHeight;

	[VisibilityBasedOnBoolField("OverrideSurface", true)]
	public bool OverrideIsGlass;

	[VisibilityBasedOnBoolField("OverrideIsGlass", true)]
	[Header("Glass Parameters")]
	public bool IsGlass;

	[VisibilityBasedOnBoolField("IsGlass", true)]
	public bool OverrideIsGlassPane;

	[VisibilityBasedOnBoolField("OverrideIsGlassPane", true)]
	public bool IsGlassPane;

	[VisibilityBasedOnBoolField("IsGlassPane", true)]
	public bool OverrideGlassPaneColor1;

	[VisibilityBasedOnBoolField("OverrideGlassPaneColor1", true)]
	public Color GlassPaneColor1;

	[VisibilityBasedOnBoolField("IsGlassPane", true)]
	public bool OverrideGlassPaneColor2;

	[VisibilityBasedOnBoolField("OverrideGlassPaneColor2", true)]
	public Color GlassPaneColor2;

	[VisibilityBasedOnBoolField("IsGlassPane", true)]
	public bool OverrideGlassPaneOpacity;

	[VisibilityBasedOnBoolField("OverrideGlassPaneOpacity", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassPaneOpacity;

	[VisibilityBasedOnBoolField("IsGlassPane", true)]
	public bool OverrideGlassPaneSmoothness;

	[VisibilityBasedOnBoolField("OverrideGlassPaneSmoothness", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassPaneSmoothness;

	[VisibilityBasedOnBoolField("IsGlass", true)]
	public bool OverrideIsGlassObject;

	[VisibilityBasedOnBoolField("OverrideIsGlassObject", true)]
	public bool IsGlassObject;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public bool OverrideGlassObjectColor;

	[VisibilityBasedOnBoolField("OverrideGlassObjectColor", true)]
	public Color GlassObjectColor;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public bool OverrideGlassSpecularColor;

	[VisibilityBasedOnBoolField("OverrideGlassSpecularColor", true)]
	public Color GlassSpecularColor;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public bool OverrideGlassSpecularCutoff;

	[VisibilityBasedOnBoolField("OverrideGlassSpecularCutoff", true)]
	public float GlassSpecularCutoff;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public bool OverrideGlassSpecularSmoothness;

	[VisibilityBasedOnBoolField("OverrideGlassSpecularSmoothness", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassSpecularSmoothness;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public bool OverrideGlassRimPower;

	[VisibilityBasedOnBoolField("OverrideGlassRimPower", true)]
	[Slider(1f, 20f)]
	[Round(2)]
	public float GlassRimPower;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public bool OverrideGlassRimSmoothnessR;

	[VisibilityBasedOnBoolField("OverrideGlassRimSmoothnessR", true)]
	public float GlassRimSmoothnessR;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public bool OverrideGlassObjectOpacity;

	[VisibilityBasedOnBoolField("OverrideGlassObjectOpacity", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassObjectOpacity;

	[VisibilityBasedOnBoolField("IsGlassObject", true)]
	public bool OverrideGlassSmoothness;

	[VisibilityBasedOnBoolField("OverrideGlassSmoothness", true)]
	[Slider(0f, 1f)]
	[Round(2)]
	public float GlassSmoothness;
}
