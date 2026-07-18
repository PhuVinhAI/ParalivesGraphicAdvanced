using System.Collections.Generic;
using Setting;
using UnityEngine;

public class MaterialBuilder
{
	public class MaterialBatchingKey
	{
		public ulong[] Surfaces;

		public Color[] Colors;

		public ulong DecalOrDetailMap;

		public GlassObjectSettings GlassObjectSetting;

		public GlassPaneSettings GlassPaneSetting;

		public bool IsWall;

		public bool IsHovered;

		public MaterialBatchingKey()
		{
			Surfaces = new ulong[4];
			Colors = new Color[4]
			{
				Color.black,
				Color.black,
				Color.black,
				Color.black
			};
			GlassObjectSetting = new GlassObjectSettings();
			GlassPaneSetting = new GlassPaneSettings();
			IsWall = false;
			IsHovered = false;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is MaterialBatchingKey))
			{
				return false;
			}
			MaterialBatchingKey materialBatchingKey = obj as MaterialBatchingKey;
			if (IsWall == materialBatchingKey.IsWall && IsHovered == materialBatchingKey.IsHovered && materialBatchingKey.Surfaces[0] == Surfaces[0] && materialBatchingKey.Surfaces[1] == Surfaces[1] && materialBatchingKey.Surfaces[2] == Surfaces[2] && materialBatchingKey.Surfaces[3] == Surfaces[3] && materialBatchingKey.DecalOrDetailMap == DecalOrDetailMap && materialBatchingKey.Colors[0] == Colors[0] && materialBatchingKey.Colors[1] == Colors[1] && materialBatchingKey.Colors[2] == Colors[2] && materialBatchingKey.Colors[3] == Colors[3] && GlassObjectSetting.Equals(materialBatchingKey.GlassObjectSetting))
			{
				return GlassPaneSetting.Equals(materialBatchingKey.GlassPaneSetting);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)(Surfaces[0] + Surfaces[1] + Surfaces[2] + Surfaces[3] + DecalOrDetailMap % int.MaxValue) + Colors[0].GetHashCode() + Colors[1].GetHashCode() + Colors[2].GetHashCode() + Colors[3].GetHashCode() + GlassObjectSetting.GetHashCode() + GlassPaneSetting.GetHashCode() + IsWall.GetHashCode() + IsHovered.GetHashCode() % int.MaxValue;
		}
	}

	public class MaterialZone
	{
		public ulong SurfaceGUID;

		public Color Color;

		public Texture2D MainTexture;

		public Texture2D SmoothnessMap;

		public Texture2D NormalAndAmbientOcclusionMap;

		public float MetallicValue;

		public float VariantTextureStrength;

		public float HueShift;

		public float SmoothnessValue;

		public float NoiseScale;

		public float EmissiveStrength;

		public float AmbientOcclusionStrength;

		public Vector2 Tiling;

		public float AlphaClipping;

		public bool GrayMaskPureWhiteIsPureWhite;
	}

	public class VegetationSettings
	{
		public float RandomMovementNoiseScale;

		public float RandomMovementStrength;

		public float RandomMovementSpeed;

		public float ColorGradientMinHeight;

		public float ColorGradientMaxHeight;

		public bool LeafMovement;

		public float WindStrengthBend;

		public Vector2 WindDirection;

		public float MinWindHeight;

		public float MaxWindHeight;
	}

	public class GlassPaneSettings
	{
		public Color Color1;

		public Color Color2;

		public float Opacity;

		public float Smoothness;

		public override bool Equals(object obj)
		{
			if (!(obj is GlassPaneSettings))
			{
				return false;
			}
			GlassPaneSettings glassPaneSettings = obj as GlassPaneSettings;
			if (Color1 == glassPaneSettings.Color1 && Color2 == glassPaneSettings.Color2 && Opacity == glassPaneSettings.Opacity)
			{
				return Smoothness == glassPaneSettings.Smoothness;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)((float)(Color1.GetHashCode() + Color2.GetHashCode()) + Opacity + Smoothness) % int.MaxValue;
		}
	}

	public class GlassObjectSettings
	{
		public Color Color;

		public Color SpecularColor;

		public float SpecularCutoff;

		public float SpecularSmoothness;

		public float RimPower;

		public float RimSmoothnessR;

		public float Opacity;

		public float Smoothness;

		public override bool Equals(object obj)
		{
			if (!(obj is GlassObjectSettings))
			{
				return false;
			}
			GlassObjectSettings glassObjectSettings = obj as GlassObjectSettings;
			if (Color == glassObjectSettings.Color && SpecularColor == glassObjectSettings.SpecularColor && SpecularCutoff == glassObjectSettings.SpecularCutoff && SpecularSmoothness == glassObjectSettings.SpecularSmoothness && RimPower == glassObjectSettings.RimPower && RimSmoothnessR == glassObjectSettings.RimSmoothnessR && Opacity == glassObjectSettings.Opacity)
			{
				return Smoothness == glassObjectSettings.Smoothness;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)((float)(Color.GetHashCode() + SpecularColor.GetHashCode()) + SpecularCutoff + SpecularSmoothness + RimPower + RimSmoothnessR + Opacity + Smoothness) % int.MaxValue;
		}
	}

	public class AnimatedScreenSettings
	{
		public Texture2D TextureAtlas;

		public float ColumnCount;

		public Vector2 FrameSizeInPixels;

		public float FrameCount;

		public float FrameDuration;
	}

	private static MaterialBuilder _instance;

	private Surfaces _settingMat;

	private ShaderType _shaderType;

	private ZoneDefinition _zoneDefinition;

	private ShaderLightingMethod _lightingMethod;

	private GlassPaneSettings _glassPaneSettings;

	private GlassObjectSettings _glassObjectSettings;

	private AnimatedScreenSettings _animatedScreenSettings;

	private bool _isTransparent;

	private bool _isRenderOnTop;

	private bool _isFloor;

	private bool _isWall;

	private bool _hasPattern;

	private bool _isSelected;

	private bool _isHovered;

	private bool _isItemHovered;

	private bool _isFlashingRed;

	private bool _isDisabledButVisible;

	private Vector2 _tilingScaling;

	private Vector2 _colorZoneMapTiling;

	private Vector2 _wallSize;

	private Vector2 _patternTiling;

	private Vector2[] _tilingScalingPerZone = new Vector2[4];

	private ShaderParameters _shaderParameters;

	private Texture2D _pattern;

	private Texture2D _colorZoneMap;

	private ulong _decalOrDetailMapGUID;

	private Texture2D _decalOrDetailMap;

	private Texture2D _dirtOverlay;

	private int _overrideRenderQueue;

	private float _overlayAlpha;

	private bool _isDecalMap;

	private bool _tilesInCenterY;

	private Vector4 _borders;

	private string[] _Color = new string[4] { "_Color1", "_Color2", "_Color3", "_Color4" };

	private string[] _Texture = new string[4] { "_Texture1", "_Texture2", "_Texture3", "_Texture4" };

	private string[] _NormalAndAmbientOcclusionMap = new string[4] { "_NormalAndAmbientOcclusionMap1", "_NormalAndAmbientOcclusionMap2", "_NormalAndAmbientOcclusionMap3", "_NormalAndAmbientOcclusionMap4" };

	private string[] _AmbientOcclusionStrength = new string[4] { "_AmbientOcclusionStrength1", "_AmbientOcclusionStrength2", "_AmbientOcclusionStrength3", "_AmbientOcclusionStrength4" };

	private string[] _Tiling = new string[4] { "_Tiling1", "_Tiling2", "_Tiling3", "_Tiling4" };

	private string[] _VariantStrength = new string[4] { "_VariantStrength1", "_VariantStrength2", "_VariantStrength3", "_VariantStrength4" };

	private string[] _HueShift = new string[4] { "_HueShift1", "_HueShift2", "_HueShift3", "_HueShift4" };

	private string[] _SmoothnessMap = new string[4] { "_SmoothnessMap1", "_SmoothnessMap2", "_SmoothnessMap3", "_SmoothnessMap4" };

	private string[] _Smoothness = new string[4] { "_Smoothness1", "_Smoothness2", "_Smoothness3", "_Smoothness4" };

	private string[] _Metallic = new string[4] { "_Metallic1", "_Metallic2", "_Metallic3", "_Metallic4" };

	private string[] _Emissive = new string[4] { "_Emissive1", "_Emissive2", "_Emissive3", "_Emissive4" };

	private string[] _AlphaClipTreshold = new string[4] { "_AlphaClipTreshold1", "_AlphaClipTreshold2", "_AlphaClipTreshold3", "_AlphaClipTreshold4" };

	private string[] _GrayMaskPureWhiteIsPureWhite = new string[4] { "_GrayMaskPureWhiteIsPureWhite1", "_GrayMaskPureWhiteIsPureWhite2", "_GrayMaskPureWhiteIsPureWhite3", "_GrayMaskPureWhiteIsPureWhite4" };

	private string[] _LeafMovement = new string[2] { "_LeafMovement1", "_LeafMovement2" };

	private string[] _RandomMovementNoiseScale = new string[2] { "_RandomMovementNoiseScale1", "_RandomMovementNoiseScale2" };

	private string[] _RandomMovementSpeed = new string[2] { "_RandomMovementSpeed1", "_RandomMovementSpeed2" };

	private string[] _RandomMovementStrength = new string[2] { "_RandomMovementStrength1", "_RandomMovementStrength2" };

	private string[] _WindStrengthBend = new string[2] { "_WindStrengthBend1", "_WindStrengthBend2" };

	private string[] _WindDirection = new string[2] { "_WindDirection1", "_WindDirection2" };

	private string[] _MinWindHeight = new string[2] { "_MinWindHeight1", "_MinWindHeight2" };

	private string[] _MaxWindHeight = new string[2] { "_MaxWindHeight1", "_MaxWindHeight2" };

	private List<VegetationSettings> _vegetationSettings = new List<VegetationSettings>();

	private List<MaterialZone> _materialZones = new List<MaterialZone>();

	private static Dictionary<MaterialBatchingKey, Material> _batchedMaterials = new Dictionary<MaterialBatchingKey, Material>();

	public static void ResetBatching()
	{
		_batchedMaterials.Clear();
	}

	public static MaterialBuilder Init()
	{
		MaterialCreationUtils.MaterialProfiler?.Start("Init", "Init", 306, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		if (_instance == null)
		{
			_instance = new MaterialBuilder();
			_instance._settingMat = Settings.Get<Surfaces>();
		}
		_instance._shaderType = ShaderType.Simple;
		_instance._zoneDefinition = ZoneDefinition.None;
		_instance._lightingMethod = ShaderLightingMethod.Lit;
		_instance._isTransparent = false;
		_instance._isRenderOnTop = false;
		_instance._isFloor = false;
		_instance._isWall = false;
		_instance._hasPattern = false;
		_instance._tilingScaling = Vector2.one;
		_instance._tilingScalingPerZone = new Vector2[4]
		{
			Vector2.one,
			Vector2.one,
			Vector2.one,
			Vector2.one
		};
		_instance._materialZones = new List<MaterialZone>();
		_instance._vegetationSettings = new List<VegetationSettings>();
		_instance._glassPaneSettings = new GlassPaneSettings
		{
			Color1 = Color.white,
			Color2 = Color.white,
			Opacity = 0f,
			Smoothness = 0f
		};
		_instance._glassObjectSettings = new GlassObjectSettings
		{
			Color = Color.white,
			Opacity = 0f,
			RimPower = 0f,
			RimSmoothnessR = 0f,
			Smoothness = 0f,
			SpecularColor = Color.white,
			SpecularCutoff = 0f,
			SpecularSmoothness = 0f
		};
		_instance._animatedScreenSettings = new AnimatedScreenSettings();
		_instance._colorZoneMapTiling = Vector2.one;
		_instance._tilesInCenterY = true;
		_instance._borders = Vector4.zero;
		for (int i = 0; i < 4; i++)
		{
			_instance._materialZones.Add(new MaterialZone
			{
				Color = Color.white,
				MainTexture = null,
				SmoothnessMap = null,
				NormalAndAmbientOcclusionMap = null,
				AmbientOcclusionStrength = 0f,
				MetallicValue = 0f,
				VariantTextureStrength = 0f,
				HueShift = 0f,
				SmoothnessValue = _instance._settingMat.DefaultSmoothness,
				NoiseScale = _instance._settingMat.DefaultNoiseScale,
				Tiling = Vector2.one,
				AlphaClipping = 0.5f,
				GrayMaskPureWhiteIsPureWhite = false
			});
		}
		for (int j = 0; j < 2; j++)
		{
			_instance._vegetationSettings.Add(new VegetationSettings
			{
				RandomMovementNoiseScale = 0f,
				RandomMovementSpeed = 0f,
				RandomMovementStrength = 0f,
				ColorGradientMinHeight = 0f,
				ColorGradientMaxHeight = 1f,
				LeafMovement = false,
				MinWindHeight = 0f,
				MaxWindHeight = 1f,
				WindDirection = Vector2.zero,
				WindStrengthBend = 0f
			});
		}
		_instance._isSelected = false;
		_instance._isHovered = false;
		_instance._isItemHovered = false;
		_instance._isFlashingRed = false;
		_instance._isFloor = false;
		_instance._isWall = false;
		_instance._isDisabledButVisible = false;
		_instance._shaderParameters = null;
		_instance._pattern = null;
		_instance._patternTiling = Vector2.one;
		_instance._colorZoneMap = null;
		_instance._decalOrDetailMapGUID = 0uL;
		_instance._decalOrDetailMap = null;
		_instance._dirtOverlay = null;
		_instance._overlayAlpha = 0f;
		_instance._overrideRenderQueue = -1;
		_instance._isDecalMap = false;
		MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
		return _instance;
	}

	public MaterialBuilder WithShaderType(ShaderType shaderType)
	{
		_shaderType = shaderType;
		return this;
	}

	public MaterialBuilder WithColor(Color color)
	{
		_materialZones[0].Color = color;
		return this;
	}

	public MaterialBuilder WithColors(Color[] colors)
	{
		float num = Mathf.Min(colors.Length, 4f);
		for (int i = 0; (float)i < num; i++)
		{
			_materialZones[i].Color = colors[i];
		}
		return this;
	}

	public MaterialBuilder WithColorZoneDefinition(ZoneDefinition zoneDefinition)
	{
		_zoneDefinition = zoneDefinition;
		return this;
	}

	public MaterialBuilder IsUnlit()
	{
		_lightingMethod = ShaderLightingMethod.Unlit;
		return this;
	}

	public MaterialBuilder IsLit()
	{
		_lightingMethod = ShaderLightingMethod.Lit;
		return this;
	}

	public MaterialBuilder IsToonlit()
	{
		_lightingMethod = ShaderLightingMethod.ToonLit;
		return this;
	}

	public MaterialBuilder WithLightingMethod(ShaderLightingMethod shaderLightingMethod)
	{
		_lightingMethod = shaderLightingMethod;
		return this;
	}

	public MaterialBuilder IsRenderOnTop(bool value = true)
	{
		_isRenderOnTop = value;
		return this;
	}

	public MaterialBuilder IsTransparent(bool value = true)
	{
		_isTransparent = value;
		return this;
	}

	public MaterialBuilder IsSelected(bool value = true)
	{
		_isSelected = value;
		return this;
	}

	public MaterialBuilder IsHovered(bool value = true)
	{
		_isHovered = value;
		return this;
	}

	public MaterialBuilder IsItemHovered(bool value = true)
	{
		_isItemHovered = value;
		return this;
	}

	public MaterialBuilder IsFlashingRed(bool value = true)
	{
		_isFlashingRed = value;
		return this;
	}

	public MaterialBuilder IsDisabledButVisible(bool value = true)
	{
		_isDisabledButVisible = value;
		_isTransparent = value;
		_isWall = value;
		return this;
	}

	public MaterialBuilder IsFloor(bool value = true)
	{
		_isFloor = value;
		return this;
	}

	public MaterialBuilder IsWall(bool value = true)
	{
		_isWall = value;
		return this;
	}

	public MaterialBuilder WithPatternTexture(ulong value = 0uL, Vector2 patternTiling = default(Vector2))
	{
		if (value == 0L)
		{
			return this;
		}
		_hasPattern = true;
		_pattern = AssetManager.Instance.GetTexture(value);
		_patternTiling = ((patternTiling == default(Vector2)) ? Vector2.one : patternTiling);
		return this;
	}

	public MaterialBuilder WithShaderParameters(ShaderParameters shaderParameters)
	{
		_shaderParameters = shaderParameters;
		return this;
	}

	public MaterialBuilder WithShaderDefiner(ShaderDefiner shaderDefiner)
	{
		_lightingMethod = shaderDefiner.ShaderLightingMethod;
		_isRenderOnTop = shaderDefiner.RenderOnTop;
		_shaderType = shaderDefiner.ShaderType;
		_isTransparent = shaderDefiner.Transparent;
		return this;
	}

	public MaterialBuilder WithColorZoneMap(ulong colorZoneMapGUID, Vector2 tiling = default(Vector2))
	{
		_colorZoneMap = AssetManager.Instance.GetTexture(colorZoneMapGUID);
		_colorZoneMapTiling = tiling;
		return this;
	}

	public MaterialBuilder WithDecalOrDetailMap(ulong decalOrDetailMapGUID, bool isDecalMap)
	{
		if (decalOrDetailMapGUID == 0L)
		{
			return this;
		}
		_decalOrDetailMapGUID = decalOrDetailMapGUID;
		_decalOrDetailMap = AssetManager.Instance.GetTexture(decalOrDetailMapGUID);
		_isDecalMap = isDecalMap;
		return this;
	}

	public MaterialBuilder WithTilingScaling(Vector2 scale)
	{
		_tilingScaling = scale;
		return this;
	}

	public MaterialBuilder WithTilingPerZone(Vector2[] scales)
	{
		_tilingScalingPerZone = scales;
		return this;
	}

	public MaterialBuilder WithWallSize(Vector2 size)
	{
		_wallSize = size;
		return this;
	}

	public MaterialBuilder WithDirtOverlay(Texture2D overlay, float alpha)
	{
		_dirtOverlay = overlay;
		_overlayAlpha = alpha;
		return this;
	}

	public MaterialBuilder WithOverrideRenderQueue(int renderQueue)
	{
		_overrideRenderQueue = renderQueue;
		return this;
	}

	public MaterialBuilder WithNineSlice(Vector4 borders)
	{
		_borders = borders;
		return this;
	}

	public MaterialBuilder TilesInCenter(bool tiles)
	{
		_tilesInCenterY = tiles;
		return this;
	}

	private void SetMaterialZone(Surface surfaceData, int zoneID)
	{
		MaterialCreationUtils.MaterialProfiler?.Start("SetMaterialZone", "SetMaterialZone", 586, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		float variantTextureStrength = surfaceData.VariantStrength;
		float hueShift = surfaceData.HueShift;
		_materialZones[zoneID].SurfaceGUID = surfaceData.GUID;
		if (surfaceData.Texture != 0L)
		{
			AssetTexture assetTexture = (AssetTexture)AssetManager.Instance.GetAsset(surfaceData.Texture);
			if (assetTexture != null)
			{
				if (!assetTexture.HasHueshiftMap)
				{
					hueShift = 0f;
				}
				if (!assetTexture.HasVariantMap)
				{
					variantTextureStrength = 0f;
				}
				_materialZones[zoneID].MainTexture = assetTexture.Texture;
			}
		}
		if (surfaceData.SmoothnessMap != 0L)
		{
			_materialZones[zoneID].SmoothnessMap = AssetManager.Instance.GetTexture(surfaceData.SmoothnessMap);
		}
		if (surfaceData.NormalAndAmbientOcclusionMap != 0L)
		{
			_materialZones[zoneID].NormalAndAmbientOcclusionMap = AssetManager.Instance.GetTexture(surfaceData.NormalAndAmbientOcclusionMap);
			_materialZones[zoneID].AmbientOcclusionStrength = surfaceData.AmbientOcclusionStrength;
		}
		_materialZones[zoneID].AlphaClipping = surfaceData.AlphaClip;
		_materialZones[zoneID].Tiling = Vector3.Scale(new Vector2(surfaceData.Tiling.x, surfaceData.Tiling.y), _tilingScaling);
		_materialZones[zoneID].SmoothnessValue = surfaceData.SmoothnessValue;
		_materialZones[zoneID].MetallicValue = surfaceData.MetallicValue;
		_materialZones[zoneID].EmissiveStrength = surfaceData.EmissiveStrength;
		_materialZones[zoneID].VariantTextureStrength = variantTextureStrength;
		_materialZones[zoneID].HueShift = hueShift;
		_materialZones[zoneID].GrayMaskPureWhiteIsPureWhite = surfaceData.GrayMaskPureWhiteIsPureWhite;
		MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
	}

	private void SetVegetationZone(Surface surfaceData, int zoneID)
	{
		if (zoneID <= 1)
		{
			_vegetationSettings[zoneID].RandomMovementNoiseScale = surfaceData.RandomMovementNoiseScale;
			_vegetationSettings[zoneID].RandomMovementSpeed = surfaceData.RandomMovementSpeed;
			_vegetationSettings[zoneID].RandomMovementStrength = surfaceData.RandomMovementStrength;
			_vegetationSettings[zoneID].ColorGradientMinHeight = surfaceData.ColorGradientMinHeight;
			_vegetationSettings[zoneID].ColorGradientMaxHeight = surfaceData.ColorGradientMaxHeight;
			_vegetationSettings[zoneID].LeafMovement = surfaceData.LeafMovement;
			_vegetationSettings[zoneID].WindStrengthBend = surfaceData.WindStrengthBend;
			_vegetationSettings[zoneID].WindDirection = surfaceData.WindDirection;
			_vegetationSettings[zoneID].MinWindHeight = surfaceData.MinWindHeight;
			_vegetationSettings[zoneID].MaxWindHeight = surfaceData.MaxWindHeight;
		}
	}

	public MaterialBuilder WithSurface(ulong surface)
	{
		Surface surfaceByGUID = _settingMat.GetSurfaceByGUID(surface);
		if (surfaceByGUID == null)
		{
			return this;
		}
		_isRenderOnTop = surfaceByGUID.ShaderDefiner.RenderOnTop;
		_shaderType = surfaceByGUID.ShaderDefiner.ShaderType;
		_isTransparent = surfaceByGUID.ShaderDefiner.Transparent;
		SetMaterialZone(surfaceByGUID, 0);
		return this;
	}

	public MaterialBuilder WithSurfaces(List<ulong> surfaces)
	{
		MaterialCreationUtils.MaterialProfiler?.Start("WithSurfaces", "WithSurfaces", 659, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		for (int i = 0; i < surfaces.Count; i++)
		{
			ulong guid = surfaces[i];
			Surface surfaceByGUID = _settingMat.GetSurfaceByGUID(guid);
			if (surfaceByGUID == null)
			{
				continue;
			}
			_isRenderOnTop = surfaceByGUID.ShaderDefiner.RenderOnTop;
			_shaderType = surfaceByGUID.ShaderDefiner.ShaderType;
			_isTransparent = surfaceByGUID.ShaderDefiner.Transparent;
			SetMaterialZone(surfaceByGUID, i);
			if (surfaceByGUID.IsVegetation)
			{
				SetVegetationZone(surfaceByGUID, i);
			}
			if (surfaceByGUID.IsGlass)
			{
				if (surfaceByGUID.IsGlassPane)
				{
					_glassPaneSettings = new GlassPaneSettings
					{
						Color1 = surfaceByGUID.GlassPaneColor1,
						Color2 = surfaceByGUID.GlassPaneColor2,
						Opacity = surfaceByGUID.GlassPaneOpacity,
						Smoothness = surfaceByGUID.GlassPaneSmoothness
					};
				}
				if (surfaceByGUID.IsGlassObject)
				{
					_glassObjectSettings = new GlassObjectSettings
					{
						Color = surfaceByGUID.GlassObjectColor,
						SpecularColor = surfaceByGUID.GlassSpecularColor,
						Opacity = surfaceByGUID.GlassObjectOpacity,
						RimPower = surfaceByGUID.GlassRimPower,
						RimSmoothnessR = surfaceByGUID.GlassRimSmoothnessR,
						Smoothness = surfaceByGUID.GlassSmoothness,
						SpecularCutoff = surfaceByGUID.GlassSpecularCutoff,
						SpecularSmoothness = surfaceByGUID.GlassSpecularSmoothness
					};
				}
			}
		}
		MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
		return this;
	}

	private void SetOverrideMaterialZone(SurfaceSkinOverride skinOverride, int zoneID)
	{
		MaterialCreationUtils.MaterialProfiler?.Start("SetOverrideMaterialZone", "SetOverrideMaterialZone", 710, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		float variantTextureStrength = skinOverride.VariantStrength;
		float hueShift = skinOverride.HueShift;
		if (skinOverride.OverrideTexture && skinOverride.Texture != 0L)
		{
			AssetTexture assetTexture = (AssetTexture)AssetManager.Instance.GetAsset(skinOverride.Texture);
			if (assetTexture != null)
			{
				if (!assetTexture.HasHueshiftMap)
				{
					hueShift = 0f;
				}
				if (!assetTexture.HasVariantMap)
				{
					variantTextureStrength = 0f;
				}
				_materialZones[zoneID].MainTexture = assetTexture.Texture;
			}
		}
		if (skinOverride.OverrideSmoothnessMap && skinOverride.SmoothnessMap != 0L)
		{
			_materialZones[zoneID].SmoothnessMap = AssetManager.Instance.GetTexture(skinOverride.SmoothnessMap);
		}
		if (skinOverride.OverrideNormalAndAmbienOcclusionMap && skinOverride.NormalAndAmbientOcclusionMap != 0L)
		{
			_materialZones[zoneID].NormalAndAmbientOcclusionMap = AssetManager.Instance.GetTexture(skinOverride.NormalAndAmbientOcclusionMap);
			_materialZones[zoneID].AmbientOcclusionStrength = skinOverride.AmbientOcclusionStrength;
		}
		if (skinOverride.OverrideAlphaClip)
		{
			_materialZones[zoneID].AlphaClipping = skinOverride.AlphaClip;
		}
		if (skinOverride.OverrideTiling)
		{
			_materialZones[zoneID].Tiling = Vector3.Scale(new Vector2(skinOverride.Tiling.x, skinOverride.Tiling.y), _tilingScaling);
		}
		if (skinOverride.OverrideSmoothnessValue)
		{
			_materialZones[zoneID].SmoothnessValue = skinOverride.SmoothnessValue;
		}
		if (skinOverride.OverrideMetallicValue)
		{
			_materialZones[zoneID].MetallicValue = skinOverride.MetallicValue;
		}
		if (skinOverride.OverrideEmissiveStrength)
		{
			_materialZones[zoneID].EmissiveStrength = skinOverride.EmissiveStrength;
		}
		if (skinOverride.OverrideVariantStrength)
		{
			_materialZones[zoneID].VariantTextureStrength = variantTextureStrength;
		}
		if (skinOverride.OverrideHueShift)
		{
			_materialZones[zoneID].HueShift = hueShift;
		}
		if (skinOverride.OverrideGrayMaskPureWhiteIsPureWhite)
		{
			_materialZones[zoneID].GrayMaskPureWhiteIsPureWhite = skinOverride.GrayMaskPureWhiteIsPureWhite;
		}
		MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
	}

	public MaterialBuilder WithSkinOverrides(List<SurfaceSkinOverride> skinOverrides)
	{
		MaterialCreationUtils.MaterialProfiler?.Start("WithSkinOverrides", "WithSkinOverrides", 766, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		if (skinOverrides == null || skinOverrides.Count == 0)
		{
			MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
			return this;
		}
		for (int i = 0; i < skinOverrides.Count; i++)
		{
			SurfaceSkinOverride surfaceSkinOverride = skinOverrides[i];
			if (surfaceSkinOverride.OverrideShaderDefiner)
			{
				_isRenderOnTop = surfaceSkinOverride.ShaderDefiner.RenderOnTop;
				_shaderType = surfaceSkinOverride.ShaderDefiner.ShaderType;
				_isTransparent = surfaceSkinOverride.ShaderDefiner.Transparent;
			}
			SetOverrideMaterialZone(surfaceSkinOverride, i);
			if (!surfaceSkinOverride.OverrideIsGlass)
			{
				continue;
			}
			if (!surfaceSkinOverride.IsGlass)
			{
				_glassPaneSettings = new GlassPaneSettings
				{
					Color1 = Color.white,
					Color2 = Color.white,
					Opacity = 0f,
					Smoothness = 0f
				};
				_glassObjectSettings = new GlassObjectSettings
				{
					Color = Color.white,
					Opacity = 0f,
					RimPower = 0f,
					RimSmoothnessR = 0f,
					Smoothness = 0f,
					SpecularColor = Color.white,
					SpecularCutoff = 0f,
					SpecularSmoothness = 0f
				};
				continue;
			}
			if (surfaceSkinOverride.IsGlassPane)
			{
				if (surfaceSkinOverride.OverrideGlassPaneColor1)
				{
					_glassPaneSettings.Color1 = surfaceSkinOverride.GlassPaneColor1;
				}
				if (surfaceSkinOverride.OverrideGlassPaneColor2)
				{
					_glassPaneSettings.Color2 = surfaceSkinOverride.GlassPaneColor2;
				}
				if (surfaceSkinOverride.OverrideGlassPaneOpacity)
				{
					_glassPaneSettings.Opacity = surfaceSkinOverride.GlassPaneOpacity;
				}
				if (surfaceSkinOverride.OverrideGlassPaneSmoothness)
				{
					_glassPaneSettings.Smoothness = surfaceSkinOverride.GlassPaneSmoothness;
				}
			}
			if (surfaceSkinOverride.IsGlassObject)
			{
				if (surfaceSkinOverride.OverrideGlassObjectColor)
				{
					_glassObjectSettings.Color = surfaceSkinOverride.GlassObjectColor;
				}
				if (surfaceSkinOverride.OverrideGlassSpecularColor)
				{
					_glassObjectSettings.SpecularColor = surfaceSkinOverride.GlassSpecularColor;
				}
				if (surfaceSkinOverride.OverrideGlassObjectOpacity)
				{
					_glassObjectSettings.Opacity = surfaceSkinOverride.GlassObjectOpacity;
				}
				if (surfaceSkinOverride.OverrideGlassRimPower)
				{
					_glassObjectSettings.RimPower = surfaceSkinOverride.GlassRimPower;
				}
				if (surfaceSkinOverride.OverrideGlassRimSmoothnessR)
				{
					_glassObjectSettings.RimSmoothnessR = surfaceSkinOverride.GlassRimSmoothnessR;
				}
				if (surfaceSkinOverride.OverrideGlassSmoothness)
				{
					_glassObjectSettings.Smoothness = surfaceSkinOverride.GlassSmoothness;
				}
				if (surfaceSkinOverride.OverrideGlassSpecularCutoff)
				{
					_glassObjectSettings.SpecularCutoff = surfaceSkinOverride.GlassSpecularCutoff;
				}
				if (surfaceSkinOverride.OverrideGlassSpecularSmoothness)
				{
					_glassObjectSettings.SpecularSmoothness = surfaceSkinOverride.GlassSpecularSmoothness;
				}
			}
		}
		MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
		return this;
	}

	public MaterialBuilder WithAnimatedScreenSettings(ulong skinGUID)
	{
		MaterialCreationUtils.MaterialProfiler?.Start("WithAnimatedScreenSettings", "WithAnimatedScreenSettings", 834, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		if (skinGUID == 0L || _shaderType != ShaderType.ScreenAnimations)
		{
			MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
			return this;
		}
		Skins skins = Settings.Get<Skins>();
		Skin skinByGUID = skins.GetSkinByGUID(skinGUID);
		if (skinByGUID == null)
		{
			MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
			return this;
		}
		SkinProperty[] properties = skinByGUID.GetProperties();
		if (properties == null)
		{
			MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
			return this;
		}
		SkinProperty[] array = properties;
		foreach (SkinProperty skinProperty in array)
		{
			SkinPropertyTag skinPropertyTagByGUID = skins.GetSkinPropertyTagByGUID(skinProperty.Tag);
			if (skinPropertyTagByGUID.HasShaderValue)
			{
				if (skinPropertyTagByGUID.ShaderValue == "_TextureAtlas")
				{
					_animatedScreenSettings.TextureAtlas = AssetManager.Instance.GetTexture(skinProperty.TextureReference);
				}
				if (skinPropertyTagByGUID.ShaderValue == "_ColumnCount")
				{
					_animatedScreenSettings.ColumnCount = skinProperty.FloatValue;
				}
				if (skinPropertyTagByGUID.ShaderValue == "_FrameSizeInPixels")
				{
					_animatedScreenSettings.FrameSizeInPixels = skinProperty.SizeXY;
				}
				if (skinPropertyTagByGUID.ShaderValue == "_FrameCount")
				{
					_animatedScreenSettings.FrameCount = skinProperty.FloatValue;
				}
				if (skinPropertyTagByGUID.ShaderValue == "_FrameDuration")
				{
					_animatedScreenSettings.FrameDuration = skinProperty.FloatValue;
				}
			}
		}
		MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
		return this;
	}

	public Material BuildNew()
	{
		Material material = new Material(MaterialCreationUtils.GetReferenceMaterial(_shaderType, _zoneDefinition, _lightingMethod, _isRenderOnTop, _isTransparent, _isFloor, _isWall, _hasPattern));
		return Build(material, isNew: true);
	}

	private Material Build(Material material, bool isNew)
	{
		MaterialCreationUtils.MaterialProfiler?.Start("Build", "Build", 890, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		if (_isDisabledButVisible)
		{
			_isTransparent = true;
			_shaderType = ShaderType.GrayMask;
			_zoneDefinition = ZoneDefinition.OneZoneNew;
			_lightingMethod = ShaderLightingMethod.Unlit;
		}
		if (!isNew)
		{
			Shader shader = GetShader();
			if (material.shader != shader)
			{
				Object.Destroy(material);
				material = new Material(MaterialCreationUtils.GetReferenceMaterial(_shaderType, _zoneDefinition, _lightingMethod, _isRenderOnTop, _isTransparent, _isFloor, _isWall, _hasPattern));
				isNew = true;
			}
		}
		if (_zoneDefinition == ZoneDefinition.VertexZones || _zoneDefinition == ZoneDefinition.ColorZoneMapNew || _zoneDefinition == ZoneDefinition.OneZoneNew)
		{
			material.SetFloat("_SelectionAlpha", _isSelected ? 1f : (_isHovered ? 0.5f : 0f));
			material.SetFloat("_RedGlowAlpha", _isFlashingRed ? 1f : 0f);
			if (_isDecalMap)
			{
				material.SetTexture("_DecalMap", _decalOrDetailMap);
				material.SetTexture("_DetailMap", null);
			}
			else
			{
				material.SetTexture("_DetailMap", _decalOrDetailMap);
				material.SetTexture("_DecalMap", null);
			}
			material.SetTexture("_ColorZoneMap", _colorZoneMap);
			material.SetVector("_ColorZoneMapTiling", _colorZoneMapTiling);
			material.SetTexture("_Pattern", _pattern);
			material.SetVector("_PatternTiling", _patternTiling);
			material.SetTexture("_DirtOverlay", _dirtOverlay);
			material.SetVector("_WorldSize", _wallSize);
			material.SetFloat("_TilesInCenterY", _tilesInCenterY ? 1f : 0f);
			material.SetVector("_Borders", _borders);
			if (_dirtOverlay != null)
			{
				material.SetFloat("_UV", 1f);
				material.SetFloat("_DirtyOverlayAlpha", _overlayAlpha);
			}
			for (int i = 0; i < _materialZones.Count; i++)
			{
				MaterialZone materialZone = _materialZones[i];
				if (_isDisabledButVisible)
				{
					materialZone.Color = new Color(0f, 0f, 0f, 1f);
				}
				if (i == 0)
				{
					float value = 0f;
					if (materialZone.MainTexture == null && !_isDecalMap && _decalOrDetailMap != null)
					{
						value = 1f;
					}
					material.SetFloat("_UsesDetailAlpha", value);
				}
				material.SetColor(_Color[i], materialZone.Color);
				if (!_isDisabledButVisible)
				{
					material.SetTexture(_Texture[i], materialZone.MainTexture);
				}
				material.SetTexture(_NormalAndAmbientOcclusionMap[i], materialZone.NormalAndAmbientOcclusionMap);
				material.SetFloat(_AmbientOcclusionStrength[i], materialZone.AmbientOcclusionStrength);
				material.SetVector(_Tiling[i], Vector2.Scale(materialZone.Tiling, (_tilingScaling == Vector2.one) ? _tilingScalingPerZone[i] : _tilingScaling));
				material.SetFloat(_VariantStrength[i], materialZone.VariantTextureStrength);
				material.SetFloat(_HueShift[i], materialZone.HueShift);
				material.SetTexture(_SmoothnessMap[i], materialZone.SmoothnessMap);
				material.SetFloat(_Smoothness[i], materialZone.SmoothnessValue);
				material.SetFloat(_Metallic[i], materialZone.MetallicValue);
				material.SetFloat(_Emissive[i], materialZone.EmissiveStrength);
				material.SetFloat(_AlphaClipTreshold[i], materialZone.AlphaClipping);
				material.SetFloat(_GrayMaskPureWhiteIsPureWhite[i], materialZone.GrayMaskPureWhiteIsPureWhite ? 1f : 0f);
			}
			material.SetFloat("_ColorGradientMinHeight", _vegetationSettings[0].ColorGradientMinHeight);
			material.SetFloat("_ColorGradientMaxHeight", _vegetationSettings[0].ColorGradientMaxHeight);
			for (int j = 0; j < _vegetationSettings.Count; j++)
			{
				VegetationSettings vegetationSettings = _vegetationSettings[j];
				material.SetFloat(_LeafMovement[j], vegetationSettings.LeafMovement ? 1f : 0f);
				material.SetFloat(_RandomMovementNoiseScale[j], vegetationSettings.RandomMovementNoiseScale);
				material.SetFloat(_RandomMovementSpeed[j], vegetationSettings.RandomMovementSpeed);
				material.SetFloat(_RandomMovementStrength[j], vegetationSettings.RandomMovementStrength);
				material.SetFloat(_WindStrengthBend[j], vegetationSettings.WindStrengthBend);
				material.SetVector(_WindDirection[j], vegetationSettings.WindDirection);
				material.SetFloat(_MinWindHeight[j], vegetationSettings.MinWindHeight);
				material.SetFloat(_MaxWindHeight[j], vegetationSettings.MaxWindHeight);
			}
			material.SetColor("_GlassPaneColor1", _glassPaneSettings.Color1);
			material.SetColor("_GlassPaneColor2", _glassPaneSettings.Color2);
			material.SetFloat("_GlassPaneOpacity", _glassPaneSettings.Opacity);
			material.SetFloat("_GlassPaneSmoothness", _glassPaneSettings.Smoothness);
			material.SetColor("_GlassObjectColor", _glassObjectSettings.Color);
			material.SetColor("_GlassSpecularColor", _glassObjectSettings.SpecularColor);
			material.SetFloat("_GlassSpecularCutoff", _glassObjectSettings.SpecularCutoff);
			material.SetFloat("_GlassSpecularSmoothness", _glassObjectSettings.SpecularSmoothness);
			material.SetFloat("_GlassRimPower", _glassObjectSettings.RimPower);
			material.SetFloat("_GlassRimSmoothnessR", _glassObjectSettings.RimSmoothnessR);
			material.SetFloat("_GlassObjectOpacity", _glassObjectSettings.Opacity);
			material.SetFloat("_GlassSmoothness", _glassObjectSettings.Smoothness);
			if (_overrideRenderQueue != -1)
			{
				material.renderQueue = _overrideRenderQueue;
			}
			if (_shaderType == ShaderType.ScreenAnimations)
			{
				material.SetTexture("_TextureAtlas", _animatedScreenSettings.TextureAtlas);
				material.SetFloat("_ColumnCount", _animatedScreenSettings.ColumnCount);
				material.SetVector("_FrameSizeInPixels", _animatedScreenSettings.FrameSizeInPixels);
				material.SetFloat("_FrameCount", _animatedScreenSettings.FrameCount);
				material.SetFloat("_FrameDuration", _animatedScreenSettings.FrameDuration);
			}
		}
		else
		{
			if (_isDisabledButVisible)
			{
				_materialZones[0].Color = new Color(1f, 1f, 1f, _isSelected ? 0.75f : 0.5f);
			}
			material.color = _materialZones[0].Color;
			material.SetColor("_Color", _materialZones[0].Color);
			if (_materialZones.Count > 1)
			{
				material.SetColor("_Color2", _materialZones[1].Color);
			}
			if (_materialZones.Count > 2)
			{
				material.SetColor("_Color3", _materialZones[2].Color);
			}
			if (_materialZones.Count > 3)
			{
				material.SetColor("_Color4", _materialZones[3].Color);
			}
			material.SetFloat("_SelectionAlpha", _isSelected ? 1f : (_isHovered ? 0.5f : 0f));
			material.SetFloat("_RedGlowAlpha", _isFlashingRed ? 1f : 0f);
			if (_overrideRenderQueue != -1)
			{
				material.renderQueue = _overrideRenderQueue;
			}
			if (_shaderParameters != null)
			{
				MaterialCreationUtils.ApplyShaderParameters(ref material, _shaderParameters);
			}
			if (isNew || ((_materialZones[0].MainTexture != null) ^ (material.mainTexture != null)) || (_materialZones[0].MainTexture != null && material.mainTexture != null && _materialZones[0].MainTexture.GetHashCode() != material.mainTexture.GetHashCode()))
			{
				material.mainTexture = _materialZones[0].MainTexture;
				material.SetFloat("_TextureVariantStrength", _materialZones[0].VariantTextureStrength);
				material.SetFloat("_TextureVariantNoiseScale", _materialZones[0].NoiseScale);
				material.SetTexture("_ColorZoneMap", _colorZoneMap);
				material.SetFloat("_Smoothness", _materialZones[0].SmoothnessValue);
				material.SetFloat("_Metallicness", _materialZones[0].MetallicValue);
				material.SetTexture("_TextureNormal", _materialZones[0].NormalAndAmbientOcclusionMap);
				material.SetTexture("_TextureSmoothness", _materialZones[0].SmoothnessMap);
				material.SetVector("_Tiling", _materialZones[0].Tiling);
			}
		}
		MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
		return material;
	}

	public Shader GetShader()
	{
		return MaterialCreationUtils.GetReferenceMaterial(_shaderType, _zoneDefinition, _lightingMethod, _isRenderOnTop, _isTransparent, _isFloor, _isWall, _hasPattern).shader;
	}

	public Material UpdateMaterial(Renderer renderer, bool withBatching = false)
	{
		MaterialCreationUtils.MaterialProfiler?.Start("UpdateMaterial", "UpdateMaterial", 1084, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		MaterialBatchingKey materialBatchingKey = new MaterialBatchingKey();
		if (withBatching)
		{
			for (int i = 0; i < _materialZones.Count; i++)
			{
				materialBatchingKey.Surfaces[i] = _materialZones[i].SurfaceGUID;
				materialBatchingKey.Colors[i] = _materialZones[i].Color;
			}
			materialBatchingKey.DecalOrDetailMap = _decalOrDetailMapGUID;
			materialBatchingKey.GlassObjectSetting = _glassObjectSettings;
			materialBatchingKey.GlassPaneSetting = _glassPaneSettings;
			materialBatchingKey.IsWall = _isWall;
			if (_isItemHovered)
			{
				materialBatchingKey.IsHovered = _isItemHovered;
			}
			else
			{
				materialBatchingKey.IsHovered = _isHovered;
			}
			if (_batchedMaterials.ContainsKey(materialBatchingKey))
			{
				MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
				return _batchedMaterials[materialBatchingKey];
			}
		}
		Material material = ((!(renderer.material == null || withBatching)) ? Build(renderer.material, isNew: false) : BuildNew());
		if (withBatching && renderer != null)
		{
			_batchedMaterials.Add(materialBatchingKey, material);
		}
		MaterialCreationUtils.MaterialProfiler?.StopOneLevel();
		return material;
	}
}
