using UnityEngine;

public class SurfaceSetter : SetterAdHoc
{
	public ShaderDefinerSetter ShaderDefiner
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShaderDefiner", typeof(ShaderDefiner), -1, 0uL));
			return new ShaderDefinerSetter
			{
				Setter = Setter
			};
		}
	}

	public SurfaceSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetCustomModGUID(ulong customModGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CustomModGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(customModGUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public UlongAndGuidSetter BuildModeTags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BuildModeTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BuildModeTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void BuildModeTags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BuildModeTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void BuildModeTags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BuildModeTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetGroupForOverrideSurfaceSelection(ulong groupForOverrideSurfaceSelection)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GroupForOverrideSurfaceSelection", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(groupForOverrideSurfaceSelection);
	}

	public void SetTexture(ulong texture)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Texture", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(texture);
	}

	public void SetGrayMaskPureWhiteIsPureWhite(bool grayMaskPureWhiteIsPureWhite)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GrayMaskPureWhiteIsPureWhite", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(grayMaskPureWhiteIsPureWhite);
	}

	public void SetTiling(Vector2 tiling)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tiling", typeof(Vector2), -1, 0uL));
		Setter.SetFieldValue(tiling);
	}

	public void SetSmoothnessMap(ulong smoothnessMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SmoothnessMap", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(smoothnessMap);
	}

	public void SetSmoothnessValue(float smoothnessValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SmoothnessValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(smoothnessValue);
	}

	public void SetNormalAndAmbientOcclusionMap(ulong normalAndAmbientOcclusionMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NormalAndAmbientOcclusionMap", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(normalAndAmbientOcclusionMap);
	}

	public void SetAmbientOcclusionStrength(float ambientOcclusionStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AmbientOcclusionStrength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(ambientOcclusionStrength);
	}

	public void SetMetallicValue(float metallicValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MetallicValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(metallicValue);
	}

	public void SetEmissiveStrength(float emissiveStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EmissiveStrength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(emissiveStrength);
	}

	public void SetVariantStrength(float variantStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VariantStrength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(variantStrength);
	}

	public void SetHueShift(float hueShift)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HueShift", typeof(float), -1, 0uL));
		Setter.SetFieldValue(hueShift);
	}

	public void SetAlphaClip(float alphaClip)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlphaClip", typeof(float), -1, 0uL));
		Setter.SetFieldValue(alphaClip);
	}

	public void SetSurfaceSpecificPattern(ulong surfaceSpecificPattern)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SurfaceSpecificPattern", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(surfaceSpecificPattern);
	}

	public void SetIsVegetation(bool isVegetation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsVegetation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isVegetation);
	}

	public void SetLeafMovement(bool leafMovement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LeafMovement", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(leafMovement);
	}

	public void SetRandomMovementNoiseScale(float randomMovementNoiseScale)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomMovementNoiseScale", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomMovementNoiseScale);
	}

	public void SetRandomMovementStrength(float randomMovementStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomMovementStrength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomMovementStrength);
	}

	public void SetRandomMovementSpeed(float randomMovementSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomMovementSpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomMovementSpeed);
	}

	public void SetColorGradientMinHeight(float colorGradientMinHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorGradientMinHeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(colorGradientMinHeight);
	}

	public void SetColorGradientMaxHeight(float colorGradientMaxHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorGradientMaxHeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(colorGradientMaxHeight);
	}

	public void SetWindStrengthBend(float windStrengthBend)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WindStrengthBend", typeof(float), -1, 0uL));
		Setter.SetFieldValue(windStrengthBend);
	}

	public void SetWindDirection(Vector2 windDirection)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WindDirection", typeof(Vector2), -1, 0uL));
		Setter.SetFieldValue(windDirection);
	}

	public void SetMinWindHeight(float minWindHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinWindHeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minWindHeight);
	}

	public void SetMaxWindHeight(float maxWindHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxWindHeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(maxWindHeight);
	}

	public void SetIsGlass(bool isGlass)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGlass", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGlass);
	}

	public void SetIsGlassPane(bool isGlassPane)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGlassPane", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGlassPane);
	}

	public void SetGlassPaneColor1(Color glassPaneColor1)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassPaneColor1", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(glassPaneColor1);
	}

	public void SetGlassPaneColor2(Color glassPaneColor2)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassPaneColor2", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(glassPaneColor2);
	}

	public void SetGlassPaneOpacity(float glassPaneOpacity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassPaneOpacity", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassPaneOpacity);
	}

	public void SetGlassPaneSmoothness(float glassPaneSmoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassPaneSmoothness", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassPaneSmoothness);
	}

	public void SetIsGlassObject(bool isGlassObject)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGlassObject", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGlassObject);
	}

	public void SetGlassObjectColor(Color glassObjectColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassObjectColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(glassObjectColor);
	}

	public void SetGlassSpecularColor(Color glassSpecularColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassSpecularColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(glassSpecularColor);
	}

	public void SetGlassSpecularCutoff(float glassSpecularCutoff)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassSpecularCutoff", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassSpecularCutoff);
	}

	public void SetGlassSpecularSmoothness(float glassSpecularSmoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassSpecularSmoothness", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassSpecularSmoothness);
	}

	public void SetGlassRimPower(float glassRimPower)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassRimPower", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassRimPower);
	}

	public void SetGlassRimSmoothnessR(float glassRimSmoothnessR)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassRimSmoothnessR", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassRimSmoothnessR);
	}

	public void SetGlassObjectOpacity(float glassObjectOpacity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassObjectOpacity", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassObjectOpacity);
	}

	public void SetGlassSmoothness(float glassSmoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassSmoothness", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassSmoothness);
	}

	public void SetIsWallOrFloor(bool isWallOrFloor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsWallOrFloor", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isWallOrFloor);
	}

	public void SetDefaultSwatchGroup(ulong defaultSwatchGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultSwatchGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(defaultSwatchGroup);
	}

	public void SetDefaultSwatch(ulong defaultSwatch)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultSwatch", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(defaultSwatch);
	}

	public void SetSwatchColorZoneCount(SwatchColorZoneCount swatchColorZoneCount)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchColorZoneCount", typeof(SwatchColorZoneCount), -1, 0uL));
		Setter.SetFieldValue(swatchColorZoneCount);
	}

	public void SetSwatchThumbnailType(SwatchThumbnailType swatchThumbnailType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchThumbnailType", typeof(SwatchThumbnailType), -1, 0uL));
		Setter.SetFieldValue(swatchThumbnailType);
	}

	public UlongAndGuidSetter ColorZoneNames_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneNames", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneNames", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ColorZoneNames_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneNames", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ColorZoneNames_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneNames", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetColorZoneMap(ulong colorZoneMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneMap", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(colorZoneMap);
	}

	public void SetColorZoneMapTiling(Vector2 colorZoneMapTiling)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneMapTiling", typeof(Vector2), -1, 0uL));
		Setter.SetFieldValue(colorZoneMapTiling);
	}

	public void SetWallYStretching(bool wallYStretching)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WallYStretching", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(wallYStretching);
	}

	public void SetTopBorder(float topBorder)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TopBorder", typeof(float), -1, 0uL));
		Setter.SetFieldValue(topBorder);
	}

	public void SetBottomBorder(float bottomBorder)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BottomBorder", typeof(float), -1, 0uL));
		Setter.SetFieldValue(bottomBorder);
	}

	public void SetRightBorder(float rightBorder)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RightBorder", typeof(float), -1, 0uL));
		Setter.SetFieldValue(rightBorder);
	}

	public void SetLeftBorder(float leftBorder)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LeftBorder", typeof(float), -1, 0uL));
		Setter.SetFieldValue(leftBorder);
	}
}
