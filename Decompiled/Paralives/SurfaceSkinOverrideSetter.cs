using UnityEngine;

public class SurfaceSkinOverrideSetter : SetterAdHoc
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

	public SurfaceSkinOverrideSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetSurface(ulong surface)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Surface", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(surface);
	}

	public void SetOverrideSurface(bool overrideSurface)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideSurface", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideSurface);
	}

	public void SetOverrideTexture(bool overrideTexture)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideTexture", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideTexture);
	}

	public void SetTexture(ulong texture)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Texture", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(texture);
	}

	public void SetOverrideShaderDefiner(bool overrideShaderDefiner)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideShaderDefiner", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideShaderDefiner);
	}

	public void SetOverrideGrayMaskPureWhiteIsPureWhite(bool overrideGrayMaskPureWhiteIsPureWhite)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGrayMaskPureWhiteIsPureWhite", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGrayMaskPureWhiteIsPureWhite);
	}

	public void SetGrayMaskPureWhiteIsPureWhite(bool grayMaskPureWhiteIsPureWhite)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GrayMaskPureWhiteIsPureWhite", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(grayMaskPureWhiteIsPureWhite);
	}

	public void SetOverrideTiling(bool overrideTiling)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideTiling", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideTiling);
	}

	public void SetTiling(Vector2 tiling)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tiling", typeof(Vector2), -1, 0uL));
		Setter.SetFieldValue(tiling);
	}

	public void SetOverrideSmoothnessMap(bool overrideSmoothnessMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideSmoothnessMap", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideSmoothnessMap);
	}

	public void SetSmoothnessMap(ulong smoothnessMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SmoothnessMap", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(smoothnessMap);
	}

	public void SetOverrideSmoothnessValue(bool overrideSmoothnessValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideSmoothnessValue", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideSmoothnessValue);
	}

	public void SetSmoothnessValue(float smoothnessValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SmoothnessValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(smoothnessValue);
	}

	public void SetOverrideNormalAndAmbienOcclusionMap(bool overrideNormalAndAmbienOcclusionMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideNormalAndAmbienOcclusionMap", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideNormalAndAmbienOcclusionMap);
	}

	public void SetNormalAndAmbientOcclusionMap(ulong normalAndAmbientOcclusionMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NormalAndAmbientOcclusionMap", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(normalAndAmbientOcclusionMap);
	}

	public void SetOverrideAmbientOcclusionStrength(bool overrideAmbientOcclusionStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideAmbientOcclusionStrength", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideAmbientOcclusionStrength);
	}

	public void SetAmbientOcclusionStrength(float ambientOcclusionStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AmbientOcclusionStrength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(ambientOcclusionStrength);
	}

	public void SetOverrideMetallicValue(bool overrideMetallicValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideMetallicValue", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideMetallicValue);
	}

	public void SetMetallicValue(float metallicValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MetallicValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(metallicValue);
	}

	public void SetOverrideEmissiveStrength(bool overrideEmissiveStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideEmissiveStrength", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideEmissiveStrength);
	}

	public void SetEmissiveStrength(float emissiveStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EmissiveStrength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(emissiveStrength);
	}

	public void SetOverrideVariantStrength(bool overrideVariantStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideVariantStrength", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideVariantStrength);
	}

	public void SetVariantStrength(float variantStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VariantStrength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(variantStrength);
	}

	public void SetOverrideHueShift(bool overrideHueShift)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideHueShift", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideHueShift);
	}

	public void SetHueShift(float hueShift)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HueShift", typeof(float), -1, 0uL));
		Setter.SetFieldValue(hueShift);
	}

	public void SetOverrideAlphaClip(bool overrideAlphaClip)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideAlphaClip", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideAlphaClip);
	}

	public void SetAlphaClip(float alphaClip)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlphaClip", typeof(float), -1, 0uL));
		Setter.SetFieldValue(alphaClip);
	}

	public void SetOverrideSurfaceSpecificPattern(bool overrideSurfaceSpecificPattern)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideSurfaceSpecificPattern", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideSurfaceSpecificPattern);
	}

	public void SetSurfaceSpecificPattern(ulong surfaceSpecificPattern)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SurfaceSpecificPattern", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(surfaceSpecificPattern);
	}

	public void SetOverrideIsVegetation(bool overrideIsVegetation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideIsVegetation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideIsVegetation);
	}

	public void SetIsVegetation(bool isVegetation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsVegetation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isVegetation);
	}

	public void SetOverrideEdgePower(bool overrideEdgePower)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideEdgePower", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideEdgePower);
	}

	public void SetEdgePower(float edgePower)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EdgePower", typeof(float), -1, 0uL));
		Setter.SetFieldValue(edgePower);
	}

	public void SetOverrideRimStrength(bool overrideRimStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideRimStrength", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideRimStrength);
	}

	public void SetRimStrength(float rimStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RimStrength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(rimStrength);
	}

	public void SetOverrideRandomMovementNoiseScale(bool overrideRandomMovementNoiseScale)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideRandomMovementNoiseScale", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideRandomMovementNoiseScale);
	}

	public void SetRandomMovementNoiseScale(float randomMovementNoiseScale)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomMovementNoiseScale", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomMovementNoiseScale);
	}

	public void SetOverrideRandomMovementStrength(bool overrideRandomMovementStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideRandomMovementStrength", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideRandomMovementStrength);
	}

	public void SetRandomMovementStrength(float randomMovementStrength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomMovementStrength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomMovementStrength);
	}

	public void SetOverrideRandomMovementSpeed(bool overrideRandomMovementSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideRandomMovementSpeed", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideRandomMovementSpeed);
	}

	public void SetRandomMovementSpeed(float randomMovementSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomMovementSpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(randomMovementSpeed);
	}

	public void SetOverrideColorGradientMinHeight(bool overrideColorGradientMinHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideColorGradientMinHeight", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideColorGradientMinHeight);
	}

	public void SetColorGradientMinHeight(float colorGradientMinHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorGradientMinHeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(colorGradientMinHeight);
	}

	public void SetOverrideColorGradientMaxHeight(bool overrideColorGradientMaxHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideColorGradientMaxHeight", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideColorGradientMaxHeight);
	}

	public void SetColorGradientMaxHeight(float colorGradientMaxHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorGradientMaxHeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(colorGradientMaxHeight);
	}

	public void SetOverrideLeafMovement(bool overrideLeafMovement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideLeafMovement", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideLeafMovement);
	}

	public void SetLeafMovement(bool leafMovement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LeafMovement", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(leafMovement);
	}

	public void SetOverrideWindStregthBend(bool overrideWindStregthBend)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideWindStregthBend", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideWindStregthBend);
	}

	public void SetWindStregthBend(float windStregthBend)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WindStregthBend", typeof(float), -1, 0uL));
		Setter.SetFieldValue(windStregthBend);
	}

	public void SetOverrideWindDirection(bool overrideWindDirection)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideWindDirection", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideWindDirection);
	}

	public void SetWindDirection(Vector2 windDirection)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WindDirection", typeof(Vector2), -1, 0uL));
		Setter.SetFieldValue(windDirection);
	}

	public void SetOverrideMinWindHeight(bool overrideMinWindHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideMinWindHeight", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideMinWindHeight);
	}

	public void SetMinWindHeight(float minWindHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinWindHeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minWindHeight);
	}

	public void SetOverrideMaxWindHeight(bool overrideMaxWindHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideMaxWindHeight", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideMaxWindHeight);
	}

	public void SetMaxWindHeight(float maxWindHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxWindHeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(maxWindHeight);
	}

	public void SetOverrideIsGlass(bool overrideIsGlass)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideIsGlass", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideIsGlass);
	}

	public void SetIsGlass(bool isGlass)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGlass", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGlass);
	}

	public void SetOverrideIsGlassPane(bool overrideIsGlassPane)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideIsGlassPane", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideIsGlassPane);
	}

	public void SetIsGlassPane(bool isGlassPane)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGlassPane", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGlassPane);
	}

	public void SetOverrideGlassPaneColor1(bool overrideGlassPaneColor1)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassPaneColor1", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassPaneColor1);
	}

	public void SetGlassPaneColor1(Color glassPaneColor1)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassPaneColor1", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(glassPaneColor1);
	}

	public void SetOverrideGlassPaneColor2(bool overrideGlassPaneColor2)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassPaneColor2", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassPaneColor2);
	}

	public void SetGlassPaneColor2(Color glassPaneColor2)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassPaneColor2", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(glassPaneColor2);
	}

	public void SetOverrideGlassPaneOpacity(bool overrideGlassPaneOpacity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassPaneOpacity", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassPaneOpacity);
	}

	public void SetGlassPaneOpacity(float glassPaneOpacity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassPaneOpacity", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassPaneOpacity);
	}

	public void SetOverrideGlassPaneSmoothness(bool overrideGlassPaneSmoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassPaneSmoothness", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassPaneSmoothness);
	}

	public void SetGlassPaneSmoothness(float glassPaneSmoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassPaneSmoothness", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassPaneSmoothness);
	}

	public void SetOverrideIsGlassObject(bool overrideIsGlassObject)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideIsGlassObject", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideIsGlassObject);
	}

	public void SetIsGlassObject(bool isGlassObject)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGlassObject", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGlassObject);
	}

	public void SetOverrideGlassObjectColor(bool overrideGlassObjectColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassObjectColor", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassObjectColor);
	}

	public void SetGlassObjectColor(Color glassObjectColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassObjectColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(glassObjectColor);
	}

	public void SetOverrideGlassSpecularColor(bool overrideGlassSpecularColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassSpecularColor", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassSpecularColor);
	}

	public void SetGlassSpecularColor(Color glassSpecularColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassSpecularColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(glassSpecularColor);
	}

	public void SetOverrideGlassSpecularCutoff(bool overrideGlassSpecularCutoff)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassSpecularCutoff", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassSpecularCutoff);
	}

	public void SetGlassSpecularCutoff(float glassSpecularCutoff)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassSpecularCutoff", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassSpecularCutoff);
	}

	public void SetOverrideGlassSpecularSmoothness(bool overrideGlassSpecularSmoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassSpecularSmoothness", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassSpecularSmoothness);
	}

	public void SetGlassSpecularSmoothness(float glassSpecularSmoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassSpecularSmoothness", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassSpecularSmoothness);
	}

	public void SetOverrideGlassRimPower(bool overrideGlassRimPower)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassRimPower", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassRimPower);
	}

	public void SetGlassRimPower(float glassRimPower)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassRimPower", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassRimPower);
	}

	public void SetOverrideGlassRimSmoothnessR(bool overrideGlassRimSmoothnessR)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassRimSmoothnessR", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassRimSmoothnessR);
	}

	public void SetGlassRimSmoothnessR(float glassRimSmoothnessR)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassRimSmoothnessR", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassRimSmoothnessR);
	}

	public void SetOverrideGlassObjectOpacity(bool overrideGlassObjectOpacity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassObjectOpacity", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassObjectOpacity);
	}

	public void SetGlassObjectOpacity(float glassObjectOpacity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassObjectOpacity", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassObjectOpacity);
	}

	public void SetOverrideGlassSmoothness(bool overrideGlassSmoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideGlassSmoothness", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideGlassSmoothness);
	}

	public void SetGlassSmoothness(float glassSmoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlassSmoothness", typeof(float), -1, 0uL));
		Setter.SetFieldValue(glassSmoothness);
	}
}
