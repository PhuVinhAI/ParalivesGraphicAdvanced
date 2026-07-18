using Setting;

public class SkinDuplicator
{
	public static void Duplicate(Skin item)
	{
		int num = Settings.Get<Skins>().AllSkins.Length;
		Settings.SkinsSetterAPI.AllSkins_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.SkinType != 0L)
		{
			Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SetSkinType(item.SkinType);
		}
		if (item.SkinProperties != null)
		{
			Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_SetArraySize(item.SkinProperties.Length);
			for (int i = 0; i < item.SkinProperties.Length; i++)
			{
				SkinProperty skinProperty = item.SkinProperties[i];
				ulong gUID = skinProperty.GUID;
				if (skinProperty.GUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetGUID(skinProperty.GUID);
				}
				if (skinProperty.Tag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetTag(skinProperty.Tag);
				}
				if (skinProperty.SkinnedSteps != null)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_SetArraySize(skinProperty.SkinnedSteps.Length);
					for (int j = 0; j < skinProperty.SkinnedSteps.Length; j++)
					{
						SkinProperty skinProperty2 = skinProperty.SkinnedSteps[j];
						ulong gUID2 = skinProperty2.GUID;
						if (skinProperty2.GUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetGUID(skinProperty2.GUID);
						}
						if (skinProperty2.Tag != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetTag(skinProperty2.Tag);
						}
						if (skinProperty2.Mesh != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetMesh(skinProperty2.Mesh);
						}
						if (skinProperty2.DetailMap != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetDetailMap(skinProperty2.DetailMap);
						}
						if (skinProperty2.DecalMap != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetDecalMap(skinProperty2.DecalMap);
						}
						if (skinProperty2.FloatValue != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetFloatValue(skinProperty2.FloatValue);
						}
						if (skinProperty2.StringValue != null)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetStringValue(skinProperty2.StringValue);
						}
						if (skinProperty2.CatalogueItem != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetCatalogueItem(skinProperty2.CatalogueItem);
						}
						if (skinProperty2.SwatchGroup != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetSwatchGroup(skinProperty2.SwatchGroup);
						}
						if (skinProperty2.SwatchGUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetSwatchGUID(skinProperty2.SwatchGUID);
						}
						_ = skinProperty2.SizeXY;
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
							.SetSizeXY(skinProperty2.SizeXY);
						_ = skinProperty2.SizeXYZ;
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
							.SetSizeXYZ(skinProperty2.SizeXYZ);
						if (skinProperty2.ActionUnit != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetActionUnit(skinProperty2.ActionUnit);
						}
						if (skinProperty2.AnimationTag != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetAnimationTag(skinProperty2.AnimationTag);
						}
						if (skinProperty2.AudioToPlay != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetAudioToPlay(skinProperty2.AudioToPlay);
						}
						if (skinProperty2.SkinReference != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetSkinReference(skinProperty2.SkinReference);
						}
						if (skinProperty2.TextureReference != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetTextureReference(skinProperty2.TextureReference);
						}
						if (skinProperty2.TranslationReference != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetTranslationReference(skinProperty2.TranslationReference);
						}
						if (skinProperty2.SkillRequirement != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetSkillRequirement(skinProperty2.SkillRequirement);
						}
						if (skinProperty2.SkillLevelRequirement != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetSkillLevelRequirement(skinProperty2.SkillLevelRequirement);
						}
						if (skinProperty2.ShowSkillInUI)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetShowSkillInUI(skinProperty2.ShowSkillInUI);
						}
						if (skinProperty2.SuccessRate != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetSuccessRate(skinProperty2.SuccessRate);
						}
						if (skinProperty2.Price != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinnedSteps_GetArrayElement(j, gUID2)
								.SetPrice(skinProperty2.Price);
						}
					}
				}
				if (skinProperty.Mesh != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetMesh(skinProperty.Mesh);
				}
				if (skinProperty.DetailMap != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetDetailMap(skinProperty.DetailMap);
				}
				if (skinProperty.DecalMap != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetDecalMap(skinProperty.DecalMap);
				}
				if (skinProperty.Surfaces != null)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_SetArraySize(skinProperty.Surfaces.Count);
					for (int k = 0; k < skinProperty.Surfaces.Count; k++)
					{
						SurfaceSkinOverride surfaceSkinOverride = skinProperty.Surfaces[k];
						ulong guid = 0uL;
						if (surfaceSkinOverride.Surface != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetSurface(surfaceSkinOverride.Surface);
						}
						if (surfaceSkinOverride.OverrideSurface)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideSurface(surfaceSkinOverride.OverrideSurface);
						}
						if (surfaceSkinOverride.OverrideTexture)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideTexture(surfaceSkinOverride.OverrideTexture);
						}
						if (surfaceSkinOverride.Texture != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetTexture(surfaceSkinOverride.Texture);
						}
						if (surfaceSkinOverride.OverrideShaderDefiner)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideShaderDefiner(surfaceSkinOverride.OverrideShaderDefiner);
						}
						if (surfaceSkinOverride.OverrideGrayMaskPureWhiteIsPureWhite)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGrayMaskPureWhiteIsPureWhite(surfaceSkinOverride.OverrideGrayMaskPureWhiteIsPureWhite);
						}
						if (surfaceSkinOverride.GrayMaskPureWhiteIsPureWhite)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetGrayMaskPureWhiteIsPureWhite(surfaceSkinOverride.GrayMaskPureWhiteIsPureWhite);
						}
						if (surfaceSkinOverride.OverrideTiling)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideTiling(surfaceSkinOverride.OverrideTiling);
						}
						_ = surfaceSkinOverride.Tiling;
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
							.SetTiling(surfaceSkinOverride.Tiling);
						if (surfaceSkinOverride.OverrideSmoothnessMap)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideSmoothnessMap(surfaceSkinOverride.OverrideSmoothnessMap);
						}
						if (surfaceSkinOverride.SmoothnessMap != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetSmoothnessMap(surfaceSkinOverride.SmoothnessMap);
						}
						if (surfaceSkinOverride.OverrideSmoothnessValue)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideSmoothnessValue(surfaceSkinOverride.OverrideSmoothnessValue);
						}
						if (surfaceSkinOverride.SmoothnessValue != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetSmoothnessValue(surfaceSkinOverride.SmoothnessValue);
						}
						if (surfaceSkinOverride.OverrideNormalAndAmbienOcclusionMap)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideNormalAndAmbienOcclusionMap(surfaceSkinOverride.OverrideNormalAndAmbienOcclusionMap);
						}
						if (surfaceSkinOverride.NormalAndAmbientOcclusionMap != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetNormalAndAmbientOcclusionMap(surfaceSkinOverride.NormalAndAmbientOcclusionMap);
						}
						if (surfaceSkinOverride.OverrideAmbientOcclusionStrength)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideAmbientOcclusionStrength(surfaceSkinOverride.OverrideAmbientOcclusionStrength);
						}
						if (surfaceSkinOverride.AmbientOcclusionStrength != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetAmbientOcclusionStrength(surfaceSkinOverride.AmbientOcclusionStrength);
						}
						if (surfaceSkinOverride.OverrideMetallicValue)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideMetallicValue(surfaceSkinOverride.OverrideMetallicValue);
						}
						if (surfaceSkinOverride.MetallicValue != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetMetallicValue(surfaceSkinOverride.MetallicValue);
						}
						if (surfaceSkinOverride.OverrideEmissiveStrength)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideEmissiveStrength(surfaceSkinOverride.OverrideEmissiveStrength);
						}
						if (surfaceSkinOverride.EmissiveStrength != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetEmissiveStrength(surfaceSkinOverride.EmissiveStrength);
						}
						if (surfaceSkinOverride.OverrideVariantStrength)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideVariantStrength(surfaceSkinOverride.OverrideVariantStrength);
						}
						if (surfaceSkinOverride.VariantStrength != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetVariantStrength(surfaceSkinOverride.VariantStrength);
						}
						if (surfaceSkinOverride.OverrideHueShift)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideHueShift(surfaceSkinOverride.OverrideHueShift);
						}
						if (surfaceSkinOverride.HueShift != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetHueShift(surfaceSkinOverride.HueShift);
						}
						if (surfaceSkinOverride.OverrideAlphaClip)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideAlphaClip(surfaceSkinOverride.OverrideAlphaClip);
						}
						if (surfaceSkinOverride.AlphaClip != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetAlphaClip(surfaceSkinOverride.AlphaClip);
						}
						if (surfaceSkinOverride.OverrideSurfaceSpecificPattern)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideSurfaceSpecificPattern(surfaceSkinOverride.OverrideSurfaceSpecificPattern);
						}
						if (surfaceSkinOverride.SurfaceSpecificPattern != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetSurfaceSpecificPattern(surfaceSkinOverride.SurfaceSpecificPattern);
						}
						if (surfaceSkinOverride.OverrideIsVegetation)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideIsVegetation(surfaceSkinOverride.OverrideIsVegetation);
						}
						if (surfaceSkinOverride.IsVegetation)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetIsVegetation(surfaceSkinOverride.IsVegetation);
						}
						if (surfaceSkinOverride.OverrideEdgePower)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideEdgePower(surfaceSkinOverride.OverrideEdgePower);
						}
						if (surfaceSkinOverride.EdgePower != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetEdgePower(surfaceSkinOverride.EdgePower);
						}
						if (surfaceSkinOverride.OverrideRimStrength)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideRimStrength(surfaceSkinOverride.OverrideRimStrength);
						}
						if (surfaceSkinOverride.RimStrength != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetRimStrength(surfaceSkinOverride.RimStrength);
						}
						if (surfaceSkinOverride.OverrideRandomMovementNoiseScale)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideRandomMovementNoiseScale(surfaceSkinOverride.OverrideRandomMovementNoiseScale);
						}
						if (surfaceSkinOverride.RandomMovementNoiseScale != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetRandomMovementNoiseScale(surfaceSkinOverride.RandomMovementNoiseScale);
						}
						if (surfaceSkinOverride.OverrideRandomMovementStrength)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideRandomMovementStrength(surfaceSkinOverride.OverrideRandomMovementStrength);
						}
						if (surfaceSkinOverride.RandomMovementStrength != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetRandomMovementStrength(surfaceSkinOverride.RandomMovementStrength);
						}
						if (surfaceSkinOverride.OverrideRandomMovementSpeed)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideRandomMovementSpeed(surfaceSkinOverride.OverrideRandomMovementSpeed);
						}
						if (surfaceSkinOverride.RandomMovementSpeed != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetRandomMovementSpeed(surfaceSkinOverride.RandomMovementSpeed);
						}
						if (surfaceSkinOverride.OverrideColorGradientMinHeight)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideColorGradientMinHeight(surfaceSkinOverride.OverrideColorGradientMinHeight);
						}
						if (surfaceSkinOverride.ColorGradientMinHeight != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetColorGradientMinHeight(surfaceSkinOverride.ColorGradientMinHeight);
						}
						if (surfaceSkinOverride.OverrideColorGradientMaxHeight)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideColorGradientMaxHeight(surfaceSkinOverride.OverrideColorGradientMaxHeight);
						}
						if (surfaceSkinOverride.ColorGradientMaxHeight != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetColorGradientMaxHeight(surfaceSkinOverride.ColorGradientMaxHeight);
						}
						if (surfaceSkinOverride.OverrideLeafMovement)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideLeafMovement(surfaceSkinOverride.OverrideLeafMovement);
						}
						if (surfaceSkinOverride.LeafMovement)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetLeafMovement(surfaceSkinOverride.LeafMovement);
						}
						if (surfaceSkinOverride.OverrideWindStregthBend)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideWindStregthBend(surfaceSkinOverride.OverrideWindStregthBend);
						}
						if (surfaceSkinOverride.WindStregthBend != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetWindStregthBend(surfaceSkinOverride.WindStregthBend);
						}
						if (surfaceSkinOverride.OverrideWindDirection)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideWindDirection(surfaceSkinOverride.OverrideWindDirection);
						}
						_ = surfaceSkinOverride.WindDirection;
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
							.SetWindDirection(surfaceSkinOverride.WindDirection);
						if (surfaceSkinOverride.OverrideMinWindHeight)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideMinWindHeight(surfaceSkinOverride.OverrideMinWindHeight);
						}
						if (surfaceSkinOverride.MinWindHeight != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetMinWindHeight(surfaceSkinOverride.MinWindHeight);
						}
						if (surfaceSkinOverride.OverrideMaxWindHeight)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideMaxWindHeight(surfaceSkinOverride.OverrideMaxWindHeight);
						}
						if (surfaceSkinOverride.MaxWindHeight != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetMaxWindHeight(surfaceSkinOverride.MaxWindHeight);
						}
						if (surfaceSkinOverride.OverrideIsGlass)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideIsGlass(surfaceSkinOverride.OverrideIsGlass);
						}
						if (surfaceSkinOverride.IsGlass)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetIsGlass(surfaceSkinOverride.IsGlass);
						}
						if (surfaceSkinOverride.OverrideIsGlassPane)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideIsGlassPane(surfaceSkinOverride.OverrideIsGlassPane);
						}
						if (surfaceSkinOverride.IsGlassPane)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetIsGlassPane(surfaceSkinOverride.IsGlassPane);
						}
						if (surfaceSkinOverride.OverrideGlassPaneColor1)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassPaneColor1(surfaceSkinOverride.OverrideGlassPaneColor1);
						}
						_ = surfaceSkinOverride.GlassPaneColor1;
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
							.SetGlassPaneColor1(surfaceSkinOverride.GlassPaneColor1);
						if (surfaceSkinOverride.OverrideGlassPaneColor2)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassPaneColor2(surfaceSkinOverride.OverrideGlassPaneColor2);
						}
						_ = surfaceSkinOverride.GlassPaneColor2;
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
							.SetGlassPaneColor2(surfaceSkinOverride.GlassPaneColor2);
						if (surfaceSkinOverride.OverrideGlassPaneOpacity)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassPaneOpacity(surfaceSkinOverride.OverrideGlassPaneOpacity);
						}
						if (surfaceSkinOverride.GlassPaneOpacity != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetGlassPaneOpacity(surfaceSkinOverride.GlassPaneOpacity);
						}
						if (surfaceSkinOverride.OverrideGlassPaneSmoothness)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassPaneSmoothness(surfaceSkinOverride.OverrideGlassPaneSmoothness);
						}
						if (surfaceSkinOverride.GlassPaneSmoothness != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetGlassPaneSmoothness(surfaceSkinOverride.GlassPaneSmoothness);
						}
						if (surfaceSkinOverride.OverrideIsGlassObject)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideIsGlassObject(surfaceSkinOverride.OverrideIsGlassObject);
						}
						if (surfaceSkinOverride.IsGlassObject)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetIsGlassObject(surfaceSkinOverride.IsGlassObject);
						}
						if (surfaceSkinOverride.OverrideGlassObjectColor)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassObjectColor(surfaceSkinOverride.OverrideGlassObjectColor);
						}
						_ = surfaceSkinOverride.GlassObjectColor;
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
							.SetGlassObjectColor(surfaceSkinOverride.GlassObjectColor);
						if (surfaceSkinOverride.OverrideGlassSpecularColor)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassSpecularColor(surfaceSkinOverride.OverrideGlassSpecularColor);
						}
						_ = surfaceSkinOverride.GlassSpecularColor;
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
							.SetGlassSpecularColor(surfaceSkinOverride.GlassSpecularColor);
						if (surfaceSkinOverride.OverrideGlassSpecularCutoff)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassSpecularCutoff(surfaceSkinOverride.OverrideGlassSpecularCutoff);
						}
						if (surfaceSkinOverride.GlassSpecularCutoff != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetGlassSpecularCutoff(surfaceSkinOverride.GlassSpecularCutoff);
						}
						if (surfaceSkinOverride.OverrideGlassSpecularSmoothness)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassSpecularSmoothness(surfaceSkinOverride.OverrideGlassSpecularSmoothness);
						}
						if (surfaceSkinOverride.GlassSpecularSmoothness != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetGlassSpecularSmoothness(surfaceSkinOverride.GlassSpecularSmoothness);
						}
						if (surfaceSkinOverride.OverrideGlassRimPower)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassRimPower(surfaceSkinOverride.OverrideGlassRimPower);
						}
						if (surfaceSkinOverride.GlassRimPower != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetGlassRimPower(surfaceSkinOverride.GlassRimPower);
						}
						if (surfaceSkinOverride.OverrideGlassRimSmoothnessR)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassRimSmoothnessR(surfaceSkinOverride.OverrideGlassRimSmoothnessR);
						}
						if (surfaceSkinOverride.GlassRimSmoothnessR != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetGlassRimSmoothnessR(surfaceSkinOverride.GlassRimSmoothnessR);
						}
						if (surfaceSkinOverride.OverrideGlassObjectOpacity)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassObjectOpacity(surfaceSkinOverride.OverrideGlassObjectOpacity);
						}
						if (surfaceSkinOverride.GlassObjectOpacity != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetGlassObjectOpacity(surfaceSkinOverride.GlassObjectOpacity);
						}
						if (surfaceSkinOverride.OverrideGlassSmoothness)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetOverrideGlassSmoothness(surfaceSkinOverride.OverrideGlassSmoothness);
						}
						if (surfaceSkinOverride.GlassSmoothness != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Surfaces_GetArrayElement(k, guid)
								.SetGlassSmoothness(surfaceSkinOverride.GlassSmoothness);
						}
					}
				}
				if (skinProperty.FloatValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetFloatValue(skinProperty.FloatValue);
				}
				if (skinProperty.StringValue != null)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetStringValue(skinProperty.StringValue);
				}
				if (skinProperty.Outcomes != null)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_SetArraySize(skinProperty.Outcomes.Length);
					for (int l = 0; l < skinProperty.Outcomes.Length; l++)
					{
						Outcome outcome = skinProperty.Outcomes[l];
						ulong gUID3 = outcome.GUID;
						if (outcome.GUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetGUID(outcome.GUID);
						}
						if (outcome.Type != OutcomeType.None)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetType(outcome.Type);
						}
						if (outcome.Timing != ActionTiming.Start)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetTiming(outcome.Timing);
						}
						if (outcome.Skill != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkill(outcome.Skill);
						}
						if (outcome.SkillLevelToSet != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkillLevelToSet(outcome.SkillLevelToSet);
						}
						if (outcome.SkillExperienceGained != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkillExperienceGained(outcome.SkillExperienceGained);
						}
						if (outcome.AmongSkillsAlreadyPractised)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAmongSkillsAlreadyPractised(outcome.AmongSkillsAlreadyPractised);
						}
						if (outcome.AmongSkillsUsefulForOccupation)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAmongSkillsUsefulForOccupation(outcome.AmongSkillsUsefulForOccupation);
						}
						if (outcome.AmongSkillsWorkedOnToday)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAmongSkillsWorkedOnToday(outcome.AmongSkillsWorkedOnToday);
						}
						if (outcome.PreventSkillLevelUp)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetPreventSkillLevelUp(outcome.PreventSkillLevelUp);
						}
						if (outcome.MessageToCall != null)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetMessageToCall(outcome.MessageToCall);
						}
						if (outcome.CheatToCall != null)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCheatToCall(outcome.CheatToCall);
						}
						if (outcome.LabelToAffect != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetLabelToAffect(outcome.LabelToAffect);
						}
						if (outcome.LabelToImprove != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetLabelToImprove(outcome.LabelToImprove);
						}
						if (outcome.InformationToGet != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetInformationToGet(outcome.InformationToGet);
						}
						if (outcome.Occupation != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetOccupation(outcome.Occupation);
						}
						if (outcome.TargetsSpecificCharacter)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetTargetsSpecificCharacter(outcome.TargetsSpecificCharacter);
						}
						if (outcome.CharacterIndex != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCharacterIndex(outcome.CharacterIndex);
						}
						if (outcome.BillableElement != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetBillableElement(outcome.BillableElement);
						}
						if (outcome.UsageAmount != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetUsageAmount(outcome.UsageAmount);
						}
						if (outcome.MoneyAmount != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetMoneyAmount(outcome.MoneyAmount);
						}
						if (outcome.SkinMoneyProperty != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkinMoneyProperty(outcome.SkinMoneyProperty);
						}
						if (outcome.StanceChangeValue != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetStanceChangeValue(outcome.StanceChangeValue);
						}
						if (outcome.UsesStaticSuccessRate)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetUsesStaticSuccessRate(outcome.UsesStaticSuccessRate);
						}
						if (outcome.IgnoreGlobalModifiers)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetIgnoreGlobalModifiers(outcome.IgnoreGlobalModifiers);
						}
						if (outcome.SuccessRateBaseLevel != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSuccessRateBaseLevel(outcome.SuccessRateBaseLevel);
						}
						if (outcome.SuccessRate != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSuccessRate(outcome.SuccessRate);
						}
						if (outcome.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetRandomSeedType(outcome.RandomSeedType);
						}
						if (outcome.InteractionSkinGUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetInteractionSkinGUID(outcome.InteractionSkinGUID);
						}
						if (outcome.Notification != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNotification(outcome.Notification);
						}
						if (outcome.IgnoreNonHouseholdCharacters)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetIgnoreNonHouseholdCharacters(outcome.IgnoreNonHouseholdCharacters);
						}
						if (outcome.NotificationNoMoreSkins != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNotificationNoMoreSkins(outcome.NotificationNoMoreSkins);
						}
						if (outcome.NotificationAlreadyKnown != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNotificationAlreadyKnown(outcome.NotificationAlreadyKnown);
						}
						if (outcome.PrefabGUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetPrefabGUID(outcome.PrefabGUID);
						}
						if (outcome.CatalogueItemGUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCatalogueItemGUID(outcome.CatalogueItemGUID);
						}
						if (outcome.DoNotAttemptToAddDataItem)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetDoNotAttemptToAddDataItem(outcome.DoNotAttemptToAddDataItem);
						}
						if (outcome.ShowNotification)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetShowNotification(outcome.ShowNotification);
						}
						if (outcome.CatalogueItemSkinnedByTag != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCatalogueItemSkinnedByTag(outcome.CatalogueItemSkinnedByTag);
						}
						if (outcome.CatalogueItemSkinnedByTagHasSteps)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCatalogueItemSkinnedByTagHasSteps(outcome.CatalogueItemSkinnedByTagHasSteps);
						}
						if (outcome.CatalogueItemSkinnedByTagStepState != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCatalogueItemSkinnedByTagStepState(outcome.CatalogueItemSkinnedByTagStepState);
						}
						if (outcome.CatalogueItemFurtherSkinned)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCatalogueItemFurtherSkinned(outcome.CatalogueItemFurtherSkinned);
						}
						if (outcome.CatalogueItemFurtherSkinnedByTagStepState != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCatalogueItemFurtherSkinnedByTagStepState(outcome.CatalogueItemFurtherSkinnedByTagStepState);
						}
						if (outcome.CatalogueItemTag != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCatalogueItemTag(outcome.CatalogueItemTag);
						}
						if (outcome.CopyItemStates)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCopyItemStates(outcome.CopyItemStates);
						}
						if (outcome.WholeNumberOnly)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetWholeNumberOnly(outcome.WholeNumberOnly);
						}
						if (outcome.CollectibleElement != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCollectibleElement(outcome.CollectibleElement);
						}
						if (outcome.ItemLocatorTagGUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetItemLocatorTagGUID(outcome.ItemLocatorTagGUID);
						}
						if (outcome.Want != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetWant(outcome.Want);
						}
						if (outcome.WantIgnoresLimit)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetWantIgnoresLimit(outcome.WantIgnoresLimit);
						}
						if (outcome.IsGenericEmotion)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetIsGenericEmotion(outcome.IsGenericEmotion);
						}
						if (outcome.Emotion != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetEmotion(outcome.Emotion);
						}
						if (outcome.ExperienceToLevelUpPercentage != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetExperienceToLevelUpPercentage(outcome.ExperienceToLevelUpPercentage);
						}
						if (outcome.IsSkillRangeValues)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetIsSkillRangeValues(outcome.IsSkillRangeValues);
						}
						if (outcome.SkillLevelRule != ComparaisonOperator.LessThan)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkillLevelRule(outcome.SkillLevelRule);
						}
						if (outcome.SkillLevelValue != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkillLevelValue(outcome.SkillLevelValue);
						}
						if (outcome.StartSkillLevelValue != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetStartSkillLevelValue(outcome.StartSkillLevelValue);
						}
						if (outcome.EndSkillLevelValue != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetEndSkillLevelValue(outcome.EndSkillLevelValue);
						}
						if (outcome.EmotionType != EmotionsInControl.None)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetEmotionType(outcome.EmotionType);
						}
						if (outcome.ConsumeEmotionHasRules)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetConsumeEmotionHasRules(outcome.ConsumeEmotionHasRules);
						}
						if (outcome.ConsumeEmotionRule != ComparaisonOperator.LessThan)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetConsumeEmotionRule(outcome.ConsumeEmotionRule);
						}
						if (outcome.ConsumeEmotionRuleValue != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetConsumeEmotionRuleValue(outcome.ConsumeEmotionRuleValue);
						}
						if (outcome.Secret != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSecret(outcome.Secret);
						}
						if (outcome.AffectedOccupation != OccupationFrom.AnyActiveOccupation)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAffectedOccupation(outcome.AffectedOccupation);
						}
						if (outcome.Company != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCompany(outcome.Company);
						}
						if (outcome.Unlockable != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetUnlockable(outcome.Unlockable);
						}
						if (outcome.NumberOfVacationDays != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNumberOfVacationDays(outcome.NumberOfVacationDays);
						}
						if (outcome.StayInCurrentInteraction)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetStayInCurrentInteraction(outcome.StayInCurrentInteraction);
						}
						if (outcome.ItemTarget != ItemTargetType.ClickedItem)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetItemTarget(outcome.ItemTarget);
						}
						if (outcome.GiveMoney)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetGiveMoney(outcome.GiveMoney);
						}
						if (outcome.BodyLocatorGUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetBodyLocatorGUID(outcome.BodyLocatorGUID);
						}
						if (outcome.MakeTakenItemCreatedItem)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetMakeTakenItemCreatedItem(outcome.MakeTakenItemCreatedItem);
						}
						if (outcome.InjectSkinFromItemIntoInteraction)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetInjectSkinFromItemIntoInteraction(outcome.InjectSkinFromItemIntoInteraction);
						}
						if (outcome.MakeItemPlacedOnClickedItem)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetMakeItemPlacedOnClickedItem(outcome.MakeItemPlacedOnClickedItem);
						}
						if (outcome.InjectSkinnedSkin)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetInjectSkinnedSkin(outcome.InjectSkinnedSkin);
						}
						if (outcome.SkinPropertyTagToGrabSkinFrom != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkinPropertyTagToGrabSkinFrom(outcome.SkinPropertyTagToGrabSkinFrom);
						}
						if (outcome.Duration != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetDuration(outcome.Duration);
						}
						if (outcome.PullCovers)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetPullCovers(outcome.PullCovers);
						}
						if (outcome.RemoveFromDeformation)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetRemoveFromDeformation(outcome.RemoveFromDeformation);
						}
						if (outcome.ItemDirtinessLogic != ActionTiming.Start)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetItemDirtinessLogic(outcome.ItemDirtinessLogic);
						}
						if (outcome.SkinToInject != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkinToInject(outcome.SkinToInject);
						}
						if (outcome.ItemSkinType != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetItemSkinType(outcome.ItemSkinType);
						}
						if (outcome.SkinSkillRequirementProperty != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkinSkillRequirementProperty(outcome.SkinSkillRequirementProperty);
						}
						if (outcome.AudioContainerSkinTag != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAudioContainerSkinTag(outcome.AudioContainerSkinTag);
						}
						if (outcome.Equipment != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetEquipment(outcome.Equipment);
						}
						if (outcome.NeedToAffect != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNeedToAffect(outcome.NeedToAffect);
						}
						if (outcome.StatusEffectGUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetStatusEffectGUID(outcome.StatusEffectGUID);
						}
						if (outcome.StatusEffectHasOverrideDuration)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetStatusEffectHasOverrideDuration(outcome.StatusEffectHasOverrideDuration);
						}
						if (outcome.StatusEffectOverrideDuration != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetStatusEffectOverrideDuration(outcome.StatusEffectOverrideDuration);
						}
						if (outcome.ShowStatusEffectAdded)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetShowStatusEffectAdded(outcome.ShowStatusEffectAdded);
						}
						if (outcome.PersonalityExperienceGained != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetPersonalityExperienceGained(outcome.PersonalityExperienceGained);
						}
						if (outcome.BasedOnVariable)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetBasedOnVariable(outcome.BasedOnVariable);
						}
						if (outcome.Multiplier != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetMultiplier(outcome.Multiplier);
						}
						if (outcome.NeedDecayValue != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNeedDecayValue(outcome.NeedDecayValue);
						}
						if (outcome.NeedReliefValue != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNeedReliefValue(outcome.NeedReliefValue);
						}
						if (outcome.NeedValue != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNeedValue(outcome.NeedValue);
						}
						if (outcome.SkillPercentageValueToLevelUp != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSkillPercentageValueToLevelUp(outcome.SkillPercentageValueToLevelUp);
						}
						if (outcome.FloatingTextProfile != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetFloatingTextProfile(outcome.FloatingTextProfile);
						}
						if (outcome.FloatingTextTranslationKey != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetFloatingTextTranslationKey(outcome.FloatingTextTranslationKey);
						}
						if (outcome.NumberOfPoints != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNumberOfPoints(outcome.NumberOfPoints);
						}
						if (outcome.Domain != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetDomain(outcome.Domain);
						}
						if (outcome.Increment != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetIncrement(outcome.Increment);
						}
						if (outcome.UnlockableValue != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetUnlockableValue(outcome.UnlockableValue);
						}
						if (outcome.MakeTargetMainCharacter)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetMakeTargetMainCharacter(outcome.MakeTargetMainCharacter);
						}
						if (outcome.IgnoringSelf)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetIgnoringSelf(outcome.IgnoringSelf);
						}
						if (outcome.MinutesValue != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetMinutesValue(outcome.MinutesValue);
						}
						if (outcome.AngleOffset != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAngleOffset(outcome.AngleOffset);
						}
						if (outcome.SpecialLot != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSpecialLot(outcome.SpecialLot);
						}
						if (outcome.ScrollingEnvironmentSquence != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetScrollingEnvironmentSquence(outcome.ScrollingEnvironmentSquence);
						}
						if (outcome.AchievementToTrigger != null)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAchievementToTrigger(outcome.AchievementToTrigger);
						}
						if (outcome.Name != null)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetName(outcome.Name);
						}
						if (outcome.NormalizedPosition != 0f)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNormalizedPosition(outcome.NormalizedPosition);
						}
						if (outcome.Storyboard != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetStoryboard(outcome.Storyboard);
						}
						if (outcome.OutfitType != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetOutfitType(outcome.OutfitType);
						}
						if (outcome.SpecificOutfit != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetSpecificOutfit(outcome.SpecificOutfit);
						}
						if (outcome.LimitedCharacterCreatorAccess != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetLimitedCharacterCreatorAccess(outcome.LimitedCharacterCreatorAccess);
						}
						if (outcome.Value != 0)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetValue(outcome.Value);
						}
						if (outcome.CalendarEvent != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCalendarEvent(outcome.CalendarEvent);
						}
						if (outcome.Goal != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetGoal(outcome.Goal);
						}
						if (outcome.Letter != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetLetter(outcome.Letter);
						}
						if (outcome.Aura != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAura(outcome.Aura);
						}
						if (outcome.AlsoUpdateInteraction)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAlsoUpdateInteraction(outcome.AlsoUpdateInteraction);
						}
						if (outcome.ItemPlacementSlotsTypeGUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetItemPlacementSlotsTypeGUID(outcome.ItemPlacementSlotsTypeGUID);
						}
						if (outcome.PlaceItemOnTargetedItemPlacementSlot)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetPlaceItemOnTargetedItemPlacementSlot(outcome.PlaceItemOnTargetedItemPlacementSlot);
						}
						if (outcome.PageToOpen != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetPageToOpen(outcome.PageToOpen);
						}
						if (outcome.AudioContainer != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetAudioContainer(outcome.AudioContainer);
						}
						if (outcome.TownAutonomyRule != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetTownAutonomyRule(outcome.TownAutonomyRule);
						}
						if (outcome.NotificationOnUserSelectedCharacter != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetNotificationOnUserSelectedCharacter(outcome.NotificationOnUserSelectedCharacter);
						}
						if (outcome.DropOnFloor)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetDropOnFloor(outcome.DropOnFloor);
						}
						if (outcome.FastTravelMethod != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetFastTravelMethod(outcome.FastTravelMethod);
						}
						if (outcome.LotTypeToZoom != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetLotTypeToZoom(outcome.LotTypeToZoom);
						}
						if (outcome.CompanyLotToZoom != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCompanyLotToZoom(outcome.CompanyLotToZoom);
						}
						if (outcome.LotGUIDToZoom != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetLotGUIDToZoom(outcome.LotGUIDToZoom);
						}
						if (outcome.CameraShakeProfile != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).Outcomes_GetArrayElement(l, gUID3)
								.SetCameraShakeProfile(outcome.CameraShakeProfile);
						}
					}
				}
				if (skinProperty.CatalogueItem != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetCatalogueItem(skinProperty.CatalogueItem);
				}
				if (skinProperty.SwatchGroup != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetSwatchGroup(skinProperty.SwatchGroup);
				}
				if (skinProperty.SwatchGUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetSwatchGUID(skinProperty.SwatchGUID);
				}
				_ = skinProperty.SizeXY;
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetSizeXY(skinProperty.SizeXY);
				_ = skinProperty.SizeXYZ;
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetSizeXYZ(skinProperty.SizeXYZ);
				if (skinProperty.ActionUnit != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetActionUnit(skinProperty.ActionUnit);
				}
				if (skinProperty.AnimationTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetAnimationTag(skinProperty.AnimationTag);
				}
				if (skinProperty.AudioToPlay != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetAudioToPlay(skinProperty.AudioToPlay);
				}
				if (skinProperty.SkinReference != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetSkinReference(skinProperty.SkinReference);
				}
				if (skinProperty.SkinReferences != null)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinReferences_SetArraySize(skinProperty.SkinReferences.Length);
					for (int m = 0; m < skinProperty.SkinReferences.Length; m++)
					{
						UlongAndGuid ulongAndGuid = skinProperty.SkinReferences[m];
						ulong gUID4 = ulongAndGuid.GUID;
						if (ulongAndGuid.GUID != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinReferences_GetArrayElement(m, gUID4)
								.SetGUID(ulongAndGuid.GUID);
						}
						if (ulongAndGuid.Value != 0L)
						{
							Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SkinReferences_GetArrayElement(m, gUID4)
								.SetValue(ulongAndGuid.Value);
						}
					}
				}
				if (skinProperty.TextureReference != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetTextureReference(skinProperty.TextureReference);
				}
				if (skinProperty.TranslationReference != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetTranslationReference(skinProperty.TranslationReference);
				}
				if (skinProperty.SkillRequirement != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetSkillRequirement(skinProperty.SkillRequirement);
				}
				if (skinProperty.SkillLevelRequirement != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetSkillLevelRequirement(skinProperty.SkillLevelRequirement);
				}
				if (skinProperty.ShowSkillInUI)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetShowSkillInUI(skinProperty.ShowSkillInUI);
				}
				if (skinProperty.SuccessRate != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetSuccessRate(skinProperty.SuccessRate);
				}
				if (skinProperty.Price != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SkinProperties_GetArrayElement(i, gUID).SetPrice(skinProperty.Price);
				}
			}
		}
		if (item.ParentSkins != null)
		{
			Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).ParentSkins_SetArraySize(item.ParentSkins.Length);
			for (int n = 0; n < item.ParentSkins.Length; n++)
			{
				UlongAndGuid ulongAndGuid2 = item.ParentSkins[n];
				ulong gUID5 = ulongAndGuid2.GUID;
				if (ulongAndGuid2.GUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).ParentSkins_GetArrayElement(n, gUID5).SetGUID(ulongAndGuid2.GUID);
				}
				if (ulongAndGuid2.Value != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).ParentSkins_GetArrayElement(n, gUID5).SetValue(ulongAndGuid2.Value);
				}
			}
		}
		if (item.IsVisibleInSkinSelectionMenu)
		{
			Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).SetIsVisibleInSkinSelectionMenu(item.IsVisibleInSkinSelectionMenu);
		}
		if (item.VisibilityRequirements == null)
		{
			return;
		}
		Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_SetArraySize(item.VisibilityRequirements.Length);
		for (int num2 = 0; num2 < item.VisibilityRequirements.Length; num2++)
		{
			ContextRequirement contextRequirement = item.VisibilityRequirements[num2];
			ulong gUID6 = contextRequirement.GUID;
			if (contextRequirement.GUID != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetGUID(contextRequirement.GUID);
			}
			if (contextRequirement.Type != ContextRequirementType.Undefined)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetType(contextRequirement.Type);
			}
			if (contextRequirement.MultipleRequirements != null)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_SetArraySize(contextRequirement.MultipleRequirements.Length);
				for (int num3 = 0; num3 < contextRequirement.MultipleRequirements.Length; num3++)
				{
					ContextRequirement contextRequirement2 = contextRequirement.MultipleRequirements[num3];
					ulong gUID7 = contextRequirement2.GUID;
					if (contextRequirement2.GUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetGUID(contextRequirement2.GUID);
					}
					if (contextRequirement2.Type != ContextRequirementType.Undefined)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetType(contextRequirement2.Type);
					}
					if (contextRequirement2.IgnoringSelf)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetIgnoringSelf(contextRequirement2.IgnoringSelf);
					}
					if (contextRequirement2.OneSideOfPairMustBeInHousehold)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOneSideOfPairMustBeInHousehold(contextRequirement2.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement2.RecentAction != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRecentAction(contextRequirement2.RecentAction);
					}
					if (contextRequirement2.RelationshipLabel != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRelationshipLabel(contextRequirement2.RelationshipLabel);
					}
					if (contextRequirement2.RelationshipLabelUseEquivalences)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRelationshipLabelUseEquivalences(contextRequirement2.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement2.WithRelationshipLabel != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetWithRelationshipLabel(contextRequirement2.WithRelationshipLabel);
					}
					if (contextRequirement2.OtherCharacterMustBeInHousehold)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOtherCharacterMustBeInHousehold(contextRequirement2.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement2.OtherCharacterMustNotBeInHousehold)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOtherCharacterMustNotBeInHousehold(contextRequirement2.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement2.Skill != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSkill(contextRequirement2.Skill);
					}
					if (contextRequirement2.ItemSkinType != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetItemSkinType(contextRequirement2.ItemSkinType);
					}
					if (contextRequirement2.SkinSkillRequirementProperty != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSkinSkillRequirementProperty(contextRequirement2.SkinSkillRequirementProperty);
					}
					if (contextRequirement2.InteractionSkin != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetInteractionSkin(contextRequirement2.InteractionSkin);
					}
					if (contextRequirement2.IgnoreKnowledgeSkills)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetIgnoreKnowledgeSkills(contextRequirement2.IgnoreKnowledgeSkills);
					}
					if (contextRequirement2.WithLevelRequirement)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetWithLevelRequirement(contextRequirement2.WithLevelRequirement);
					}
					if (contextRequirement2.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSkillLevelingRequirementRule(contextRequirement2.SkillLevelingRequirementRule);
					}
					if (contextRequirement2.SkillLevelingRequirementValue != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSkillLevelingRequirementValue(contextRequirement2.SkillLevelingRequirementValue);
					}
					if (contextRequirement2.Want != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetWant(contextRequirement2.Want);
					}
					if (contextRequirement2.Aura != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetAura(contextRequirement2.Aura);
					}
					if (contextRequirement2.Occupation != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOccupation(contextRequirement2.Occupation);
					}
					if (contextRequirement2.OccupationType != SchoolJobTypes.Job)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOccupationType(contextRequirement2.OccupationType);
					}
					if (contextRequirement2.OccupationUnlockable != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOccupationUnlockable(contextRequirement2.OccupationUnlockable);
					}
					if (contextRequirement2.IsUnlockableFromPresentOccupation)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetIsUnlockableFromPresentOccupation(contextRequirement2.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement2.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOccupationFrom(contextRequirement2.OccupationFrom);
					}
					if (contextRequirement2.MinLevel != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetMinLevel(contextRequirement2.MinLevel);
					}
					if (contextRequirement2.CompanyTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCompanyTag(contextRequirement2.CompanyTag);
					}
					if (contextRequirement2.Company != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCompany(contextRequirement2.Company);
					}
					if (contextRequirement2.Domain != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetDomain(contextRequirement2.Domain);
					}
					if (contextRequirement2.Interaction != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetInteraction(contextRequirement2.Interaction);
					}
					if (contextRequirement2.InteractionGroup != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetInteractionGroup(contextRequirement2.InteractionGroup);
					}
					if (contextRequirement2.InteractionGroupToIgnore != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetInteractionGroupToIgnore(contextRequirement2.InteractionGroupToIgnore);
					}
					if (contextRequirement2.ItemState != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetItemState(contextRequirement2.ItemState);
					}
					if (contextRequirement2.PersonalityTrait != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetPersonalityTrait(contextRequirement2.PersonalityTrait);
					}
					if (contextRequirement2.OtherPersonalityTrait != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOtherPersonalityTrait(contextRequirement2.OtherPersonalityTrait);
					}
					if (contextRequirement2.PersonalityTraitCategory != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetPersonalityTraitCategory(contextRequirement2.PersonalityTraitCategory);
					}
					if (contextRequirement2.LotType != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetLotType(contextRequirement2.LotType);
					}
					if (contextRequirement2.IsLotTypeForbidden)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetIsLotTypeForbidden(contextRequirement2.IsLotTypeForbidden);
					}
					if (contextRequirement2.Need != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetNeed(contextRequirement2.Need);
					}
					if (contextRequirement2.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRandomSeedType(contextRequirement2.RandomSeedType);
					}
					if (contextRequirement2.ValueFrom != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetValueFrom(contextRequirement2.ValueFrom);
					}
					if (contextRequirement2.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetNumberOfSkillsToHaveLeveled(contextRequirement2.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement2.Emotion != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetEmotion(contextRequirement2.Emotion);
					}
					if (contextRequirement2.PositiveEmotion)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetPositiveEmotion(contextRequirement2.PositiveEmotion);
					}
					if (contextRequirement2.BrainLogicGUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetBrainLogicGUID(contextRequirement2.BrainLogicGUID);
					}
					if (contextRequirement2.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetEmotionsInControl(contextRequirement2.EmotionsInControl);
					}
					if (contextRequirement2.BodySlider != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetBodySlider(contextRequirement2.BodySlider);
					}
					if (contextRequirement2.TogetherCard != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTogetherCard(contextRequirement2.TogetherCard);
					}
					if (contextRequirement2.TogetherCardCategory != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTogetherCardCategory(contextRequirement2.TogetherCardCategory);
					}
					if (contextRequirement2.CheckLevelValue)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCheckLevelValue(contextRequirement2.CheckLevelValue);
					}
					if (contextRequirement2.Rule != ComparaisonOperator.LessThan)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRule(contextRequirement2.Rule);
					}
					if (contextRequirement2.Value != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetValue(contextRequirement2.Value);
					}
					if (contextRequirement2.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetNumberOfItemsRule(contextRequirement2.NumberOfItemsRule);
					}
					if (contextRequirement2.NumberOfItemsValue != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetNumberOfItemsValue(contextRequirement2.NumberOfItemsValue);
					}
					if (contextRequirement2.MinutesValue != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetMinutesValue(contextRequirement2.MinutesValue);
					}
					if (contextRequirement2.TimeOfDayMinimum != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTimeOfDayMinimum(contextRequirement2.TimeOfDayMinimum);
					}
					if (contextRequirement2.TimeOfDayMaximum != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTimeOfDayMaximum(contextRequirement2.TimeOfDayMaximum);
					}
					if (contextRequirement2.MemoryType != MemoryLogType.Action)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetMemoryType(contextRequirement2.MemoryType);
					}
					if (contextRequirement2.Interval != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetInterval(contextRequirement2.Interval);
					}
					if (contextRequirement2.CheckInside)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCheckInside(contextRequirement2.CheckInside);
					}
					if (contextRequirement2.TargettingSpecificItemTag)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTargettingSpecificItemTag(contextRequirement2.TargettingSpecificItemTag);
					}
					if (contextRequirement2.CatalogueItem != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCatalogueItem(contextRequirement2.CatalogueItem);
					}
					if (contextRequirement2.CatalogueItemTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCatalogueItemTag(contextRequirement2.CatalogueItemTag);
					}
					if (contextRequirement2.TargettingSpecificItemSkin)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTargettingSpecificItemSkin(contextRequirement2.TargettingSpecificItemSkin);
					}
					if (contextRequirement2.ItemSkin != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetItemSkin(contextRequirement2.ItemSkin);
					}
					if (contextRequirement2.TargettingSpecificItemSkinProperty)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTargettingSpecificItemSkinProperty(contextRequirement2.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement2.SkinPropertyTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSkinPropertyTag(contextRequirement2.SkinPropertyTag);
					}
					if (contextRequirement2.Price != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetPrice(contextRequirement2.Price);
					}
					if (contextRequirement2.Equipment != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetEquipment(contextRequirement2.Equipment);
					}
					if (contextRequirement2.EquipmentTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetEquipmentTag(contextRequirement2.EquipmentTag);
					}
					if (contextRequirement2.NewspaperArticle != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetNewspaperArticle(contextRequirement2.NewspaperArticle);
					}
					if (contextRequirement2.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetNumberOfIssuesSinceLastPublished(contextRequirement2.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement2.TimePeriodSinceInMinutes != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTimePeriodSinceInMinutes(contextRequirement2.TimePeriodSinceInMinutes);
					}
					if (contextRequirement2.OnlyCheckActiveOccupations)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOnlyCheckActiveOccupations(contextRequirement2.OnlyCheckActiveOccupations);
					}
					if (contextRequirement2.KnownInformation != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetKnownInformation(contextRequirement2.KnownInformation);
					}
					if (contextRequirement2.Letter != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetLetter(contextRequirement2.Letter);
					}
					if (contextRequirement2.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSocialActivityCharacterState(contextRequirement2.SocialActivityCharacterState);
					}
					if (contextRequirement2.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSocialClusterCharacterStatus(contextRequirement2.SocialClusterCharacterStatus);
					}
					if (contextRequirement2.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSocialClusterStatus(contextRequirement2.SocialClusterStatus);
					}
					if (contextRequirement2.Secret != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSecret(contextRequirement2.Secret);
					}
					if (contextRequirement2.StatusEffect != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetStatusEffect(contextRequirement2.StatusEffect);
					}
					if (contextRequirement2.OutcomeType != OutcomeType.None)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetOutcomeType(contextRequirement2.OutcomeType);
					}
					if (contextRequirement2.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetItemTarget(contextRequirement2.ItemTarget);
					}
					if (contextRequirement2.Goal != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetGoal(contextRequirement2.Goal);
					}
					if (contextRequirement2.CheckForAnyCharacterInHousehold)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCheckForAnyCharacterInHousehold(contextRequirement2.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement2.Score != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetScore(contextRequirement2.Score);
					}
					if (contextRequirement2.MaximumScoreValue != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetMaximumScoreValue(contextRequirement2.MaximumScoreValue);
					}
					if (contextRequirement2.CharacterRequirement != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCharacterRequirement(contextRequirement2.CharacterRequirement);
					}
					if (contextRequirement2.ModelType != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetModelType(contextRequirement2.ModelType);
					}
					if (contextRequirement2.LocatorTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetLocatorTag(contextRequirement2.LocatorTag);
					}
					if (contextRequirement2.LifeStage != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetLifeStage(contextRequirement2.LifeStage);
					}
					if (contextRequirement2.EmotionToIgnore != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetEmotionToIgnore(contextRequirement2.EmotionToIgnore);
					}
					if (contextRequirement2.Days != ScheduleDaysOfWeek.None)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetDays(contextRequirement2.Days);
					}
					if (contextRequirement2.SuccessRateBaseLevel != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSuccessRateBaseLevel(contextRequirement2.SuccessRateBaseLevel);
					}
					if (contextRequirement2.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCharacterConversationRole(contextRequirement2.CharacterConversationRole);
					}
					if (contextRequirement2.ConversationTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetConversationTag(contextRequirement2.ConversationTag);
					}
					if (contextRequirement2.CheckOnlyIdleCharacters)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCheckOnlyIdleCharacters(contextRequirement2.CheckOnlyIdleCharacters);
					}
					if (contextRequirement2.MustBeDifferentActions)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetMustBeDifferentActions(contextRequirement2.MustBeDifferentActions);
					}
					if (contextRequirement2.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetMultipleRequirementConditionType(contextRequirement2.MultipleRequirementConditionType);
					}
					if (contextRequirement2.RandomValueMinIsDynamic)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRandomValueMinIsDynamic(contextRequirement2.RandomValueMinIsDynamic);
					}
					if (contextRequirement2.RandomValueMaxIsDynamic)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRandomValueMaxIsDynamic(contextRequirement2.RandomValueMaxIsDynamic);
					}
					if (contextRequirement2.RandomValueMin != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRandomValueMin(contextRequirement2.RandomValueMin);
					}
					if (contextRequirement2.RandomValueMax != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRandomValueMax(contextRequirement2.RandomValueMax);
					}
					if (contextRequirement2.RandomValueWeighted)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRandomValueWeighted(contextRequirement2.RandomValueWeighted);
					}
					if (contextRequirement2.RoundToInt)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetRoundToInt(contextRequirement2.RoundToInt);
					}
					if (contextRequirement2.TogetherCardMustSucceed)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTogetherCardMustSucceed(contextRequirement2.TogetherCardMustSucceed);
					}
					if (contextRequirement2.SpecialLot != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetSpecialLot(contextRequirement2.SpecialLot);
					}
					if (contextRequirement2.Gender != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetGender(contextRequirement2.Gender);
					}
					if (contextRequirement2.CommunityBundle != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCommunityBundle(contextRequirement2.CommunityBundle);
					}
					if (contextRequirement2.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetStorytellerBool(contextRequirement2.StorytellerBool);
					}
					if (contextRequirement2.Level != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetLevel(contextRequirement2.Level);
					}
					if (contextRequirement2.DoNotUseForTargetting)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetDoNotUseForTargetting(contextRequirement2.DoNotUseForTargetting);
					}
					if (contextRequirement2.TownAutonomyRule != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTownAutonomyRule(contextRequirement2.TownAutonomyRule);
					}
					if (contextRequirement2.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetTownAutonomyDestinationState(contextRequirement2.TownAutonomyDestinationState);
					}
					if (contextRequirement2.LotItemLayer != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetLotItemLayer(contextRequirement2.LotItemLayer);
					}
					if (contextRequirement2.FastTravelMethod != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetFastTravelMethod(contextRequirement2.FastTravelMethod);
					}
					if (contextRequirement2.ItemFinderRule != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetItemFinderRule(contextRequirement2.ItemFinderRule);
					}
					if (contextRequirement2.ItemSlotType != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetItemSlotType(contextRequirement2.ItemSlotType);
					}
					if (contextRequirement2.AllSlotMustBeAvailable)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetAllSlotMustBeAvailable(contextRequirement2.AllSlotMustBeAvailable);
					}
					if (contextRequirement2.CharacterGUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetCharacterGUID(contextRequirement2.CharacterGUID);
					}
					if (contextRequirement2.MustBeTrue)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetMustBeTrue(contextRequirement2.MustBeTrue);
					}
					if (contextRequirement2.ItemSpawnerGroup != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetItemSpawnerGroup(contextRequirement2.ItemSpawnerGroup);
					}
					if (contextRequirement2.FromCollection != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetFromCollection(contextRequirement2.FromCollection);
					}
					if (contextRequirement2.DistanceFromLot != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetDistanceFromLot(contextRequirement2.DistanceFromLot);
					}
					if (contextRequirement2.WithCurrentGroup)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetWithCurrentGroup(contextRequirement2.WithCurrentGroup);
					}
					if (contextRequirement2.WithAnyCharacter)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleRequirements_GetArrayElement(num3, gUID7)
							.SetWithAnyCharacter(contextRequirement2.WithAnyCharacter);
					}
				}
			}
			if (contextRequirement.Requirement != null)
			{
				if (contextRequirement.Requirement.GUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetGUID(contextRequirement.Requirement.GUID);
				}
				if (contextRequirement.Requirement.Type != ContextRequirementType.Undefined)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetType(contextRequirement.Requirement.Type);
				}
				if (contextRequirement.Requirement.IgnoringSelf)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetIgnoringSelf(contextRequirement.Requirement.IgnoringSelf);
				}
				if (contextRequirement.Requirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOneSideOfPairMustBeInHousehold(contextRequirement.Requirement.OneSideOfPairMustBeInHousehold);
				}
				if (contextRequirement.Requirement.RecentAction != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRecentAction(contextRequirement.Requirement.RecentAction);
				}
				if (contextRequirement.Requirement.RelationshipLabel != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRelationshipLabel(contextRequirement.Requirement.RelationshipLabel);
				}
				if (contextRequirement.Requirement.RelationshipLabelUseEquivalences)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRelationshipLabelUseEquivalences(contextRequirement.Requirement.RelationshipLabelUseEquivalences);
				}
				if (contextRequirement.Requirement.WithRelationshipLabel != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetWithRelationshipLabel(contextRequirement.Requirement.WithRelationshipLabel);
				}
				if (contextRequirement.Requirement.OtherCharacterMustBeInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOtherCharacterMustBeInHousehold(contextRequirement.Requirement.OtherCharacterMustBeInHousehold);
				}
				if (contextRequirement.Requirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement.Requirement.OtherCharacterMustNotBeInHousehold);
				}
				if (contextRequirement.Requirement.Skill != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSkill(contextRequirement.Requirement.Skill);
				}
				if (contextRequirement.Requirement.ItemSkinType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetItemSkinType(contextRequirement.Requirement.ItemSkinType);
				}
				if (contextRequirement.Requirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSkinSkillRequirementProperty(contextRequirement.Requirement.SkinSkillRequirementProperty);
				}
				if (contextRequirement.Requirement.InteractionSkin != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetInteractionSkin(contextRequirement.Requirement.InteractionSkin);
				}
				if (contextRequirement.Requirement.IgnoreKnowledgeSkills)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetIgnoreKnowledgeSkills(contextRequirement.Requirement.IgnoreKnowledgeSkills);
				}
				if (contextRequirement.Requirement.WithLevelRequirement)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetWithLevelRequirement(contextRequirement.Requirement.WithLevelRequirement);
				}
				if (contextRequirement.Requirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSkillLevelingRequirementRule(contextRequirement.Requirement.SkillLevelingRequirementRule);
				}
				if (contextRequirement.Requirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSkillLevelingRequirementValue(contextRequirement.Requirement.SkillLevelingRequirementValue);
				}
				if (contextRequirement.Requirement.Want != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetWant(contextRequirement.Requirement.Want);
				}
				if (contextRequirement.Requirement.Aura != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetAura(contextRequirement.Requirement.Aura);
				}
				if (contextRequirement.Requirement.Occupation != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOccupation(contextRequirement.Requirement.Occupation);
				}
				if (contextRequirement.Requirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOccupationType(contextRequirement.Requirement.OccupationType);
				}
				if (contextRequirement.Requirement.OccupationUnlockable != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOccupationUnlockable(contextRequirement.Requirement.OccupationUnlockable);
				}
				if (contextRequirement.Requirement.IsUnlockableFromPresentOccupation)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetIsUnlockableFromPresentOccupation(contextRequirement.Requirement.IsUnlockableFromPresentOccupation);
				}
				if (contextRequirement.Requirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOccupationFrom(contextRequirement.Requirement.OccupationFrom);
				}
				if (contextRequirement.Requirement.MinLevel != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetMinLevel(contextRequirement.Requirement.MinLevel);
				}
				if (contextRequirement.Requirement.CompanyTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCompanyTag(contextRequirement.Requirement.CompanyTag);
				}
				if (contextRequirement.Requirement.Company != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCompany(contextRequirement.Requirement.Company);
				}
				if (contextRequirement.Requirement.Domain != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetDomain(contextRequirement.Requirement.Domain);
				}
				if (contextRequirement.Requirement.Interaction != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetInteraction(contextRequirement.Requirement.Interaction);
				}
				if (contextRequirement.Requirement.InteractionGroup != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetInteractionGroup(contextRequirement.Requirement.InteractionGroup);
				}
				if (contextRequirement.Requirement.InteractionGroupToIgnore != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetInteractionGroupToIgnore(contextRequirement.Requirement.InteractionGroupToIgnore);
				}
				if (contextRequirement.Requirement.ItemState != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetItemState(contextRequirement.Requirement.ItemState);
				}
				if (contextRequirement.Requirement.PersonalityTrait != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetPersonalityTrait(contextRequirement.Requirement.PersonalityTrait);
				}
				if (contextRequirement.Requirement.OtherPersonalityTrait != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOtherPersonalityTrait(contextRequirement.Requirement.OtherPersonalityTrait);
				}
				if (contextRequirement.Requirement.PersonalityTraitCategory != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetPersonalityTraitCategory(contextRequirement.Requirement.PersonalityTraitCategory);
				}
				if (contextRequirement.Requirement.LotType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetLotType(contextRequirement.Requirement.LotType);
				}
				if (contextRequirement.Requirement.IsLotTypeForbidden)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetIsLotTypeForbidden(contextRequirement.Requirement.IsLotTypeForbidden);
				}
				if (contextRequirement.Requirement.Need != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetNeed(contextRequirement.Requirement.Need);
				}
				if (contextRequirement.Requirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRandomSeedType(contextRequirement.Requirement.RandomSeedType);
				}
				if (contextRequirement.Requirement.ValueFrom != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetValueFrom(contextRequirement.Requirement.ValueFrom);
				}
				if (contextRequirement.Requirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetNumberOfSkillsToHaveLeveled(contextRequirement.Requirement.NumberOfSkillsToHaveLeveled);
				}
				if (contextRequirement.Requirement.Emotion != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetEmotion(contextRequirement.Requirement.Emotion);
				}
				if (contextRequirement.Requirement.PositiveEmotion)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetPositiveEmotion(contextRequirement.Requirement.PositiveEmotion);
				}
				if (contextRequirement.Requirement.BrainLogicGUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetBrainLogicGUID(contextRequirement.Requirement.BrainLogicGUID);
				}
				if (contextRequirement.Requirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetEmotionsInControl(contextRequirement.Requirement.EmotionsInControl);
				}
				if (contextRequirement.Requirement.BodySlider != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetBodySlider(contextRequirement.Requirement.BodySlider);
				}
				if (contextRequirement.Requirement.TogetherCard != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTogetherCard(contextRequirement.Requirement.TogetherCard);
				}
				if (contextRequirement.Requirement.TogetherCardCategory != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTogetherCardCategory(contextRequirement.Requirement.TogetherCardCategory);
				}
				if (contextRequirement.Requirement.CheckLevelValue)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCheckLevelValue(contextRequirement.Requirement.CheckLevelValue);
				}
				if (contextRequirement.Requirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRule(contextRequirement.Requirement.Rule);
				}
				if (contextRequirement.Requirement.Value != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetValue(contextRequirement.Requirement.Value);
				}
				if (contextRequirement.Requirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetNumberOfItemsRule(contextRequirement.Requirement.NumberOfItemsRule);
				}
				if (contextRequirement.Requirement.NumberOfItemsValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetNumberOfItemsValue(contextRequirement.Requirement.NumberOfItemsValue);
				}
				if (contextRequirement.Requirement.MinutesValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetMinutesValue(contextRequirement.Requirement.MinutesValue);
				}
				if (contextRequirement.Requirement.TimeOfDayMinimum != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTimeOfDayMinimum(contextRequirement.Requirement.TimeOfDayMinimum);
				}
				if (contextRequirement.Requirement.TimeOfDayMaximum != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTimeOfDayMaximum(contextRequirement.Requirement.TimeOfDayMaximum);
				}
				if (contextRequirement.Requirement.MemoryType != MemoryLogType.Action)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetMemoryType(contextRequirement.Requirement.MemoryType);
				}
				if (contextRequirement.Requirement.Interval != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetInterval(contextRequirement.Requirement.Interval);
				}
				if (contextRequirement.Requirement.CheckInside)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCheckInside(contextRequirement.Requirement.CheckInside);
				}
				if (contextRequirement.Requirement.TargettingSpecificItemTag)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTargettingSpecificItemTag(contextRequirement.Requirement.TargettingSpecificItemTag);
				}
				if (contextRequirement.Requirement.CatalogueItem != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCatalogueItem(contextRequirement.Requirement.CatalogueItem);
				}
				if (contextRequirement.Requirement.CatalogueItemTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCatalogueItemTag(contextRequirement.Requirement.CatalogueItemTag);
				}
				if (contextRequirement.Requirement.TargettingSpecificItemSkin)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTargettingSpecificItemSkin(contextRequirement.Requirement.TargettingSpecificItemSkin);
				}
				if (contextRequirement.Requirement.ItemSkin != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetItemSkin(contextRequirement.Requirement.ItemSkin);
				}
				if (contextRequirement.Requirement.TargettingSpecificItemSkinProperty)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTargettingSpecificItemSkinProperty(contextRequirement.Requirement.TargettingSpecificItemSkinProperty);
				}
				if (contextRequirement.Requirement.SkinPropertyTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSkinPropertyTag(contextRequirement.Requirement.SkinPropertyTag);
				}
				if (contextRequirement.Requirement.Price != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetPrice(contextRequirement.Requirement.Price);
				}
				if (contextRequirement.Requirement.Equipment != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetEquipment(contextRequirement.Requirement.Equipment);
				}
				if (contextRequirement.Requirement.EquipmentTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetEquipmentTag(contextRequirement.Requirement.EquipmentTag);
				}
				if (contextRequirement.Requirement.NewspaperArticle != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetNewspaperArticle(contextRequirement.Requirement.NewspaperArticle);
				}
				if (contextRequirement.Requirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetNumberOfIssuesSinceLastPublished(contextRequirement.Requirement.NumberOfIssuesSinceLastPublished);
				}
				if (contextRequirement.Requirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTimePeriodSinceInMinutes(contextRequirement.Requirement.TimePeriodSinceInMinutes);
				}
				if (contextRequirement.Requirement.OnlyCheckActiveOccupations)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOnlyCheckActiveOccupations(contextRequirement.Requirement.OnlyCheckActiveOccupations);
				}
				if (contextRequirement.Requirement.KnownInformation != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetKnownInformation(contextRequirement.Requirement.KnownInformation);
				}
				if (contextRequirement.Requirement.Letter != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetLetter(contextRequirement.Requirement.Letter);
				}
				if (contextRequirement.Requirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSocialActivityCharacterState(contextRequirement.Requirement.SocialActivityCharacterState);
				}
				if (contextRequirement.Requirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSocialClusterCharacterStatus(contextRequirement.Requirement.SocialClusterCharacterStatus);
				}
				if (contextRequirement.Requirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSocialClusterStatus(contextRequirement.Requirement.SocialClusterStatus);
				}
				if (contextRequirement.Requirement.Secret != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSecret(contextRequirement.Requirement.Secret);
				}
				if (contextRequirement.Requirement.StatusEffect != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetStatusEffect(contextRequirement.Requirement.StatusEffect);
				}
				if (contextRequirement.Requirement.OutcomeType != OutcomeType.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetOutcomeType(contextRequirement.Requirement.OutcomeType);
				}
				if (contextRequirement.Requirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetItemTarget(contextRequirement.Requirement.ItemTarget);
				}
				if (contextRequirement.Requirement.Goal != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetGoal(contextRequirement.Requirement.Goal);
				}
				if (contextRequirement.Requirement.CheckForAnyCharacterInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCheckForAnyCharacterInHousehold(contextRequirement.Requirement.CheckForAnyCharacterInHousehold);
				}
				if (contextRequirement.Requirement.Score != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetScore(contextRequirement.Requirement.Score);
				}
				if (contextRequirement.Requirement.MaximumScoreValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetMaximumScoreValue(contextRequirement.Requirement.MaximumScoreValue);
				}
				if (contextRequirement.Requirement.CharacterRequirement != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCharacterRequirement(contextRequirement.Requirement.CharacterRequirement);
				}
				if (contextRequirement.Requirement.ModelType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetModelType(contextRequirement.Requirement.ModelType);
				}
				if (contextRequirement.Requirement.LocatorTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetLocatorTag(contextRequirement.Requirement.LocatorTag);
				}
				if (contextRequirement.Requirement.LifeStage != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetLifeStage(contextRequirement.Requirement.LifeStage);
				}
				if (contextRequirement.Requirement.EmotionToIgnore != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetEmotionToIgnore(contextRequirement.Requirement.EmotionToIgnore);
				}
				if (contextRequirement.Requirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetDays(contextRequirement.Requirement.Days);
				}
				if (contextRequirement.Requirement.SuccessRateBaseLevel != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSuccessRateBaseLevel(contextRequirement.Requirement.SuccessRateBaseLevel);
				}
				if (contextRequirement.Requirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCharacterConversationRole(contextRequirement.Requirement.CharacterConversationRole);
				}
				if (contextRequirement.Requirement.ConversationTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetConversationTag(contextRequirement.Requirement.ConversationTag);
				}
				if (contextRequirement.Requirement.CheckOnlyIdleCharacters)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCheckOnlyIdleCharacters(contextRequirement.Requirement.CheckOnlyIdleCharacters);
				}
				if (contextRequirement.Requirement.MustBeDifferentActions)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetMustBeDifferentActions(contextRequirement.Requirement.MustBeDifferentActions);
				}
				if (contextRequirement.Requirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetMultipleRequirementConditionType(contextRequirement.Requirement.MultipleRequirementConditionType);
				}
				if (contextRequirement.Requirement.RandomValueMinIsDynamic)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRandomValueMinIsDynamic(contextRequirement.Requirement.RandomValueMinIsDynamic);
				}
				if (contextRequirement.Requirement.RandomValueMaxIsDynamic)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRandomValueMaxIsDynamic(contextRequirement.Requirement.RandomValueMaxIsDynamic);
				}
				if (contextRequirement.Requirement.RandomValueMin != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRandomValueMin(contextRequirement.Requirement.RandomValueMin);
				}
				if (contextRequirement.Requirement.RandomValueMax != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRandomValueMax(contextRequirement.Requirement.RandomValueMax);
				}
				if (contextRequirement.Requirement.RandomValueWeighted)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRandomValueWeighted(contextRequirement.Requirement.RandomValueWeighted);
				}
				if (contextRequirement.Requirement.RoundToInt)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetRoundToInt(contextRequirement.Requirement.RoundToInt);
				}
				if (contextRequirement.Requirement.TogetherCardMustSucceed)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTogetherCardMustSucceed(contextRequirement.Requirement.TogetherCardMustSucceed);
				}
				if (contextRequirement.Requirement.SpecialLot != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetSpecialLot(contextRequirement.Requirement.SpecialLot);
				}
				if (contextRequirement.Requirement.Gender != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetGender(contextRequirement.Requirement.Gender);
				}
				if (contextRequirement.Requirement.CommunityBundle != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCommunityBundle(contextRequirement.Requirement.CommunityBundle);
				}
				if (contextRequirement.Requirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetStorytellerBool(contextRequirement.Requirement.StorytellerBool);
				}
				if (contextRequirement.Requirement.Level != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetLevel(contextRequirement.Requirement.Level);
				}
				if (contextRequirement.Requirement.DoNotUseForTargetting)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetDoNotUseForTargetting(contextRequirement.Requirement.DoNotUseForTargetting);
				}
				if (contextRequirement.Requirement.TownAutonomyRule != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTownAutonomyRule(contextRequirement.Requirement.TownAutonomyRule);
				}
				if (contextRequirement.Requirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetTownAutonomyDestinationState(contextRequirement.Requirement.TownAutonomyDestinationState);
				}
				if (contextRequirement.Requirement.LotItemLayer != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetLotItemLayer(contextRequirement.Requirement.LotItemLayer);
				}
				if (contextRequirement.Requirement.FastTravelMethod != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetFastTravelMethod(contextRequirement.Requirement.FastTravelMethod);
				}
				if (contextRequirement.Requirement.ItemFinderRule != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetItemFinderRule(contextRequirement.Requirement.ItemFinderRule);
				}
				if (contextRequirement.Requirement.ItemSlotType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetItemSlotType(contextRequirement.Requirement.ItemSlotType);
				}
				if (contextRequirement.Requirement.AllSlotMustBeAvailable)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetAllSlotMustBeAvailable(contextRequirement.Requirement.AllSlotMustBeAvailable);
				}
				if (contextRequirement.Requirement.CharacterGUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetCharacterGUID(contextRequirement.Requirement.CharacterGUID);
				}
				if (contextRequirement.Requirement.MustBeTrue)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetMustBeTrue(contextRequirement.Requirement.MustBeTrue);
				}
				if (contextRequirement.Requirement.ItemSpawnerGroup != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetItemSpawnerGroup(contextRequirement.Requirement.ItemSpawnerGroup);
				}
				if (contextRequirement.Requirement.FromCollection != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetFromCollection(contextRequirement.Requirement.FromCollection);
				}
				if (contextRequirement.Requirement.DistanceFromLot != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetDistanceFromLot(contextRequirement.Requirement.DistanceFromLot);
				}
				if (contextRequirement.Requirement.WithCurrentGroup)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetWithCurrentGroup(contextRequirement.Requirement.WithCurrentGroup);
				}
				if (contextRequirement.Requirement.WithAnyCharacter)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).Requirement.SetWithAnyCharacter(contextRequirement.Requirement.WithAnyCharacter);
				}
			}
			if (contextRequirement.IgnoringSelf)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetIgnoringSelf(contextRequirement.IgnoringSelf);
			}
			if (contextRequirement.OneSideOfPairMustBeInHousehold)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOneSideOfPairMustBeInHousehold(contextRequirement.OneSideOfPairMustBeInHousehold);
			}
			if (contextRequirement.RecentAction != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRecentAction(contextRequirement.RecentAction);
			}
			if (contextRequirement.RecentActions != null)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RecentActions_SetArraySize(contextRequirement.RecentActions.Length);
				for (int num4 = 0; num4 < contextRequirement.RecentActions.Length; num4++)
				{
					UlongAndGuid ulongAndGuid3 = contextRequirement.RecentActions[num4];
					ulong gUID8 = ulongAndGuid3.GUID;
					if (ulongAndGuid3.GUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RecentActions_GetArrayElement(num4, gUID8)
							.SetGUID(ulongAndGuid3.GUID);
					}
					if (ulongAndGuid3.Value != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RecentActions_GetArrayElement(num4, gUID8)
							.SetValue(ulongAndGuid3.Value);
					}
				}
			}
			if (contextRequirement.RelationshipLabel != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRelationshipLabel(contextRequirement.RelationshipLabel);
			}
			if (contextRequirement.RelationshipLabelUseEquivalences)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRelationshipLabelUseEquivalences(contextRequirement.RelationshipLabelUseEquivalences);
			}
			if (contextRequirement.WithRelationshipLabel != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetWithRelationshipLabel(contextRequirement.WithRelationshipLabel);
			}
			if (contextRequirement.OtherCharacterMustBeInHousehold)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOtherCharacterMustBeInHousehold(contextRequirement.OtherCharacterMustBeInHousehold);
			}
			if (contextRequirement.OtherCharacterMustNotBeInHousehold)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOtherCharacterMustNotBeInHousehold(contextRequirement.OtherCharacterMustNotBeInHousehold);
			}
			if (contextRequirement.MustHaveAtLeastOneOfTheseLabels != null)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MustHaveAtLeastOneOfTheseLabels_SetArraySize(contextRequirement.MustHaveAtLeastOneOfTheseLabels.Length);
				for (int num5 = 0; num5 < contextRequirement.MustHaveAtLeastOneOfTheseLabels.Length; num5++)
				{
					UlongAndGuid ulongAndGuid4 = contextRequirement.MustHaveAtLeastOneOfTheseLabels[num5];
					ulong gUID9 = ulongAndGuid4.GUID;
					if (ulongAndGuid4.GUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num5, gUID9)
							.SetGUID(ulongAndGuid4.GUID);
					}
					if (ulongAndGuid4.Value != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num5, gUID9)
							.SetValue(ulongAndGuid4.Value);
					}
				}
			}
			if (contextRequirement.Skill != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSkill(contextRequirement.Skill);
			}
			if (contextRequirement.ItemSkinType != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetItemSkinType(contextRequirement.ItemSkinType);
			}
			if (contextRequirement.SkinSkillRequirementProperty != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSkinSkillRequirementProperty(contextRequirement.SkinSkillRequirementProperty);
			}
			if (contextRequirement.InteractionSkin != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetInteractionSkin(contextRequirement.InteractionSkin);
			}
			if (contextRequirement.IgnoreKnowledgeSkills)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetIgnoreKnowledgeSkills(contextRequirement.IgnoreKnowledgeSkills);
			}
			if (contextRequirement.WithLevelRequirement)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetWithLevelRequirement(contextRequirement.WithLevelRequirement);
			}
			if (contextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSkillLevelingRequirementRule(contextRequirement.SkillLevelingRequirementRule);
			}
			if (contextRequirement.SkillLevelingRequirementValue != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSkillLevelingRequirementValue(contextRequirement.SkillLevelingRequirementValue);
			}
			if (contextRequirement.Want != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetWant(contextRequirement.Want);
			}
			if (contextRequirement.Aura != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetAura(contextRequirement.Aura);
			}
			if (contextRequirement.Occupation != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOccupation(contextRequirement.Occupation);
			}
			if (contextRequirement.OccupationType != SchoolJobTypes.Job)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOccupationType(contextRequirement.OccupationType);
			}
			if (contextRequirement.OccupationUnlockable != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOccupationUnlockable(contextRequirement.OccupationUnlockable);
			}
			if (contextRequirement.IsUnlockableFromPresentOccupation)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetIsUnlockableFromPresentOccupation(contextRequirement.IsUnlockableFromPresentOccupation);
			}
			if (contextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOccupationFrom(contextRequirement.OccupationFrom);
			}
			if (contextRequirement.MinLevel != 0)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetMinLevel(contextRequirement.MinLevel);
			}
			if (contextRequirement.CompanyTag != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCompanyTag(contextRequirement.CompanyTag);
			}
			if (contextRequirement.Company != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCompany(contextRequirement.Company);
			}
			if (contextRequirement.Domain != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetDomain(contextRequirement.Domain);
			}
			if (contextRequirement.Interaction != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetInteraction(contextRequirement.Interaction);
			}
			if (contextRequirement.MultipleInteractions != null)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleInteractions_SetArraySize(contextRequirement.MultipleInteractions.Length);
				for (int num6 = 0; num6 < contextRequirement.MultipleInteractions.Length; num6++)
				{
					UlongAndGuid ulongAndGuid5 = contextRequirement.MultipleInteractions[num6];
					ulong gUID10 = ulongAndGuid5.GUID;
					if (ulongAndGuid5.GUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleInteractions_GetArrayElement(num6, gUID10)
							.SetGUID(ulongAndGuid5.GUID);
					}
					if (ulongAndGuid5.Value != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).MultipleInteractions_GetArrayElement(num6, gUID10)
							.SetValue(ulongAndGuid5.Value);
					}
				}
			}
			if (contextRequirement.InteractionGroup != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetInteractionGroup(contextRequirement.InteractionGroup);
			}
			if (contextRequirement.InteractionGroupToIgnore != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetInteractionGroupToIgnore(contextRequirement.InteractionGroupToIgnore);
			}
			if (contextRequirement.ItemState != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetItemState(contextRequirement.ItemState);
			}
			if (contextRequirement.PersonalityTrait != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetPersonalityTrait(contextRequirement.PersonalityTrait);
			}
			if (contextRequirement.OtherPersonalityTrait != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOtherPersonalityTrait(contextRequirement.OtherPersonalityTrait);
			}
			if (contextRequirement.PersonalityTraitCategory != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetPersonalityTraitCategory(contextRequirement.PersonalityTraitCategory);
			}
			if (contextRequirement.LotType != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetLotType(contextRequirement.LotType);
			}
			if (contextRequirement.IsLotTypeForbidden)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetIsLotTypeForbidden(contextRequirement.IsLotTypeForbidden);
			}
			if (contextRequirement.Need != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetNeed(contextRequirement.Need);
			}
			if (contextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRandomSeedType(contextRequirement.RandomSeedType);
			}
			if (contextRequirement.ValueFrom != 0)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetValueFrom(contextRequirement.ValueFrom);
			}
			if (contextRequirement.NumberOfSkillsToHaveLeveled != 0)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetNumberOfSkillsToHaveLeveled(contextRequirement.NumberOfSkillsToHaveLeveled);
			}
			if (contextRequirement.Emotion != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetEmotion(contextRequirement.Emotion);
			}
			if (contextRequirement.PositiveEmotion)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetPositiveEmotion(contextRequirement.PositiveEmotion);
			}
			if (contextRequirement.BrainLogicGUID != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetBrainLogicGUID(contextRequirement.BrainLogicGUID);
			}
			if (contextRequirement.EmotionsInControl != EmotionsInControl.None)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetEmotionsInControl(contextRequirement.EmotionsInControl);
			}
			if (contextRequirement.StatusEffectsToIgnore != null)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).StatusEffectsToIgnore_SetArraySize(contextRequirement.StatusEffectsToIgnore.Length);
				for (int num7 = 0; num7 < contextRequirement.StatusEffectsToIgnore.Length; num7++)
				{
					UlongAndGuid ulongAndGuid6 = contextRequirement.StatusEffectsToIgnore[num7];
					ulong gUID11 = ulongAndGuid6.GUID;
					if (ulongAndGuid6.GUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).StatusEffectsToIgnore_GetArrayElement(num7, gUID11)
							.SetGUID(ulongAndGuid6.GUID);
					}
					if (ulongAndGuid6.Value != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).StatusEffectsToIgnore_GetArrayElement(num7, gUID11)
							.SetValue(ulongAndGuid6.Value);
					}
				}
			}
			if (contextRequirement.BodySlider != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetBodySlider(contextRequirement.BodySlider);
			}
			if (contextRequirement.TogetherCard != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTogetherCard(contextRequirement.TogetherCard);
			}
			if (contextRequirement.TogetherCardCategory != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTogetherCardCategory(contextRequirement.TogetherCardCategory);
			}
			if (contextRequirement.CheckLevelValue)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCheckLevelValue(contextRequirement.CheckLevelValue);
			}
			if (contextRequirement.Rule != ComparaisonOperator.LessThan)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRule(contextRequirement.Rule);
			}
			if (contextRequirement.Value != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetValue(contextRequirement.Value);
			}
			if (contextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetNumberOfItemsRule(contextRequirement.NumberOfItemsRule);
			}
			if (contextRequirement.NumberOfItemsValue != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetNumberOfItemsValue(contextRequirement.NumberOfItemsValue);
			}
			if (contextRequirement.MinutesValue != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetMinutesValue(contextRequirement.MinutesValue);
			}
			if (contextRequirement.TimeOfDayMinimum != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTimeOfDayMinimum(contextRequirement.TimeOfDayMinimum);
			}
			if (contextRequirement.TimeOfDayMaximum != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTimeOfDayMaximum(contextRequirement.TimeOfDayMaximum);
			}
			if (contextRequirement.MemoryType != MemoryLogType.Action)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetMemoryType(contextRequirement.MemoryType);
			}
			if (contextRequirement.Interval != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetInterval(contextRequirement.Interval);
			}
			if (contextRequirement.CheckInside)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCheckInside(contextRequirement.CheckInside);
			}
			if (contextRequirement.TargettingSpecificItemTag)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTargettingSpecificItemTag(contextRequirement.TargettingSpecificItemTag);
			}
			if (contextRequirement.CatalogueItem != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCatalogueItem(contextRequirement.CatalogueItem);
			}
			if (contextRequirement.CatalogueItemTag != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCatalogueItemTag(contextRequirement.CatalogueItemTag);
			}
			if (contextRequirement.TargettingSpecificItemSkin)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTargettingSpecificItemSkin(contextRequirement.TargettingSpecificItemSkin);
			}
			if (contextRequirement.ItemSkin != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetItemSkin(contextRequirement.ItemSkin);
			}
			if (contextRequirement.ItemSkins != null)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).ItemSkins_SetArraySize(contextRequirement.ItemSkins.Length);
				for (int num8 = 0; num8 < contextRequirement.ItemSkins.Length; num8++)
				{
					UlongAndGuid ulongAndGuid7 = contextRequirement.ItemSkins[num8];
					ulong gUID12 = ulongAndGuid7.GUID;
					if (ulongAndGuid7.GUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).ItemSkins_GetArrayElement(num8, gUID12)
							.SetGUID(ulongAndGuid7.GUID);
					}
					if (ulongAndGuid7.Value != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).ItemSkins_GetArrayElement(num8, gUID12)
							.SetValue(ulongAndGuid7.Value);
					}
				}
			}
			if (contextRequirement.TargettingSpecificItemSkinProperty)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTargettingSpecificItemSkinProperty(contextRequirement.TargettingSpecificItemSkinProperty);
			}
			if (contextRequirement.SkinPropertyTag != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSkinPropertyTag(contextRequirement.SkinPropertyTag);
			}
			if (contextRequirement.Price != 0)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetPrice(contextRequirement.Price);
			}
			if (contextRequirement.Equipment != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetEquipment(contextRequirement.Equipment);
			}
			if (contextRequirement.EquipmentTag != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetEquipmentTag(contextRequirement.EquipmentTag);
			}
			if (contextRequirement.NewspaperArticle != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetNewspaperArticle(contextRequirement.NewspaperArticle);
			}
			if (contextRequirement.NumberOfIssuesSinceLastPublished != 0)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetNumberOfIssuesSinceLastPublished(contextRequirement.NumberOfIssuesSinceLastPublished);
			}
			if (contextRequirement.TimePeriodSinceInMinutes != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTimePeriodSinceInMinutes(contextRequirement.TimePeriodSinceInMinutes);
			}
			if (contextRequirement.OnlyCheckActiveOccupations)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOnlyCheckActiveOccupations(contextRequirement.OnlyCheckActiveOccupations);
			}
			if (contextRequirement.WithOccupationRequirements != null)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_SetArraySize(contextRequirement.WithOccupationRequirements.Length);
				for (int num9 = 0; num9 < contextRequirement.WithOccupationRequirements.Length; num9++)
				{
					ContextRequirement contextRequirement3 = contextRequirement.WithOccupationRequirements[num9];
					ulong gUID13 = contextRequirement3.GUID;
					if (contextRequirement3.GUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetGUID(contextRequirement3.GUID);
					}
					if (contextRequirement3.Type != ContextRequirementType.Undefined)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetType(contextRequirement3.Type);
					}
					if (contextRequirement3.IgnoringSelf)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetIgnoringSelf(contextRequirement3.IgnoringSelf);
					}
					if (contextRequirement3.OneSideOfPairMustBeInHousehold)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOneSideOfPairMustBeInHousehold(contextRequirement3.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement3.RecentAction != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRecentAction(contextRequirement3.RecentAction);
					}
					if (contextRequirement3.RelationshipLabel != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRelationshipLabel(contextRequirement3.RelationshipLabel);
					}
					if (contextRequirement3.RelationshipLabelUseEquivalences)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRelationshipLabelUseEquivalences(contextRequirement3.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement3.WithRelationshipLabel != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetWithRelationshipLabel(contextRequirement3.WithRelationshipLabel);
					}
					if (contextRequirement3.OtherCharacterMustBeInHousehold)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOtherCharacterMustBeInHousehold(contextRequirement3.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement3.OtherCharacterMustNotBeInHousehold)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOtherCharacterMustNotBeInHousehold(contextRequirement3.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement3.Skill != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSkill(contextRequirement3.Skill);
					}
					if (contextRequirement3.ItemSkinType != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetItemSkinType(contextRequirement3.ItemSkinType);
					}
					if (contextRequirement3.SkinSkillRequirementProperty != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSkinSkillRequirementProperty(contextRequirement3.SkinSkillRequirementProperty);
					}
					if (contextRequirement3.InteractionSkin != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetInteractionSkin(contextRequirement3.InteractionSkin);
					}
					if (contextRequirement3.IgnoreKnowledgeSkills)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetIgnoreKnowledgeSkills(contextRequirement3.IgnoreKnowledgeSkills);
					}
					if (contextRequirement3.WithLevelRequirement)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetWithLevelRequirement(contextRequirement3.WithLevelRequirement);
					}
					if (contextRequirement3.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSkillLevelingRequirementRule(contextRequirement3.SkillLevelingRequirementRule);
					}
					if (contextRequirement3.SkillLevelingRequirementValue != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSkillLevelingRequirementValue(contextRequirement3.SkillLevelingRequirementValue);
					}
					if (contextRequirement3.Want != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetWant(contextRequirement3.Want);
					}
					if (contextRequirement3.Aura != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetAura(contextRequirement3.Aura);
					}
					if (contextRequirement3.Occupation != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOccupation(contextRequirement3.Occupation);
					}
					if (contextRequirement3.OccupationType != SchoolJobTypes.Job)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOccupationType(contextRequirement3.OccupationType);
					}
					if (contextRequirement3.OccupationUnlockable != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOccupationUnlockable(contextRequirement3.OccupationUnlockable);
					}
					if (contextRequirement3.IsUnlockableFromPresentOccupation)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetIsUnlockableFromPresentOccupation(contextRequirement3.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement3.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOccupationFrom(contextRequirement3.OccupationFrom);
					}
					if (contextRequirement3.MinLevel != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetMinLevel(contextRequirement3.MinLevel);
					}
					if (contextRequirement3.CompanyTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCompanyTag(contextRequirement3.CompanyTag);
					}
					if (contextRequirement3.Company != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCompany(contextRequirement3.Company);
					}
					if (contextRequirement3.Domain != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetDomain(contextRequirement3.Domain);
					}
					if (contextRequirement3.Interaction != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetInteraction(contextRequirement3.Interaction);
					}
					if (contextRequirement3.InteractionGroup != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetInteractionGroup(contextRequirement3.InteractionGroup);
					}
					if (contextRequirement3.InteractionGroupToIgnore != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetInteractionGroupToIgnore(contextRequirement3.InteractionGroupToIgnore);
					}
					if (contextRequirement3.ItemState != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetItemState(contextRequirement3.ItemState);
					}
					if (contextRequirement3.PersonalityTrait != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetPersonalityTrait(contextRequirement3.PersonalityTrait);
					}
					if (contextRequirement3.OtherPersonalityTrait != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOtherPersonalityTrait(contextRequirement3.OtherPersonalityTrait);
					}
					if (contextRequirement3.PersonalityTraitCategory != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetPersonalityTraitCategory(contextRequirement3.PersonalityTraitCategory);
					}
					if (contextRequirement3.LotType != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetLotType(contextRequirement3.LotType);
					}
					if (contextRequirement3.IsLotTypeForbidden)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetIsLotTypeForbidden(contextRequirement3.IsLotTypeForbidden);
					}
					if (contextRequirement3.Need != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetNeed(contextRequirement3.Need);
					}
					if (contextRequirement3.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRandomSeedType(contextRequirement3.RandomSeedType);
					}
					if (contextRequirement3.ValueFrom != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetValueFrom(contextRequirement3.ValueFrom);
					}
					if (contextRequirement3.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetNumberOfSkillsToHaveLeveled(contextRequirement3.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement3.Emotion != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetEmotion(contextRequirement3.Emotion);
					}
					if (contextRequirement3.PositiveEmotion)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetPositiveEmotion(contextRequirement3.PositiveEmotion);
					}
					if (contextRequirement3.BrainLogicGUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetBrainLogicGUID(contextRequirement3.BrainLogicGUID);
					}
					if (contextRequirement3.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetEmotionsInControl(contextRequirement3.EmotionsInControl);
					}
					if (contextRequirement3.BodySlider != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetBodySlider(contextRequirement3.BodySlider);
					}
					if (contextRequirement3.TogetherCard != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTogetherCard(contextRequirement3.TogetherCard);
					}
					if (contextRequirement3.TogetherCardCategory != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTogetherCardCategory(contextRequirement3.TogetherCardCategory);
					}
					if (contextRequirement3.CheckLevelValue)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCheckLevelValue(contextRequirement3.CheckLevelValue);
					}
					if (contextRequirement3.Rule != ComparaisonOperator.LessThan)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRule(contextRequirement3.Rule);
					}
					if (contextRequirement3.Value != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetValue(contextRequirement3.Value);
					}
					if (contextRequirement3.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetNumberOfItemsRule(contextRequirement3.NumberOfItemsRule);
					}
					if (contextRequirement3.NumberOfItemsValue != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetNumberOfItemsValue(contextRequirement3.NumberOfItemsValue);
					}
					if (contextRequirement3.MinutesValue != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetMinutesValue(contextRequirement3.MinutesValue);
					}
					if (contextRequirement3.TimeOfDayMinimum != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTimeOfDayMinimum(contextRequirement3.TimeOfDayMinimum);
					}
					if (contextRequirement3.TimeOfDayMaximum != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTimeOfDayMaximum(contextRequirement3.TimeOfDayMaximum);
					}
					if (contextRequirement3.MemoryType != MemoryLogType.Action)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetMemoryType(contextRequirement3.MemoryType);
					}
					if (contextRequirement3.Interval != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetInterval(contextRequirement3.Interval);
					}
					if (contextRequirement3.CheckInside)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCheckInside(contextRequirement3.CheckInside);
					}
					if (contextRequirement3.TargettingSpecificItemTag)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTargettingSpecificItemTag(contextRequirement3.TargettingSpecificItemTag);
					}
					if (contextRequirement3.CatalogueItem != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCatalogueItem(contextRequirement3.CatalogueItem);
					}
					if (contextRequirement3.CatalogueItemTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCatalogueItemTag(contextRequirement3.CatalogueItemTag);
					}
					if (contextRequirement3.TargettingSpecificItemSkin)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTargettingSpecificItemSkin(contextRequirement3.TargettingSpecificItemSkin);
					}
					if (contextRequirement3.ItemSkin != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetItemSkin(contextRequirement3.ItemSkin);
					}
					if (contextRequirement3.TargettingSpecificItemSkinProperty)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTargettingSpecificItemSkinProperty(contextRequirement3.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement3.SkinPropertyTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSkinPropertyTag(contextRequirement3.SkinPropertyTag);
					}
					if (contextRequirement3.Price != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetPrice(contextRequirement3.Price);
					}
					if (contextRequirement3.Equipment != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetEquipment(contextRequirement3.Equipment);
					}
					if (contextRequirement3.EquipmentTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetEquipmentTag(contextRequirement3.EquipmentTag);
					}
					if (contextRequirement3.NewspaperArticle != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetNewspaperArticle(contextRequirement3.NewspaperArticle);
					}
					if (contextRequirement3.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetNumberOfIssuesSinceLastPublished(contextRequirement3.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement3.TimePeriodSinceInMinutes != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTimePeriodSinceInMinutes(contextRequirement3.TimePeriodSinceInMinutes);
					}
					if (contextRequirement3.OnlyCheckActiveOccupations)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOnlyCheckActiveOccupations(contextRequirement3.OnlyCheckActiveOccupations);
					}
					if (contextRequirement3.KnownInformation != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetKnownInformation(contextRequirement3.KnownInformation);
					}
					if (contextRequirement3.Letter != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetLetter(contextRequirement3.Letter);
					}
					if (contextRequirement3.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSocialActivityCharacterState(contextRequirement3.SocialActivityCharacterState);
					}
					if (contextRequirement3.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSocialClusterCharacterStatus(contextRequirement3.SocialClusterCharacterStatus);
					}
					if (contextRequirement3.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSocialClusterStatus(contextRequirement3.SocialClusterStatus);
					}
					if (contextRequirement3.Secret != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSecret(contextRequirement3.Secret);
					}
					if (contextRequirement3.StatusEffect != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetStatusEffect(contextRequirement3.StatusEffect);
					}
					if (contextRequirement3.OutcomeType != OutcomeType.None)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetOutcomeType(contextRequirement3.OutcomeType);
					}
					if (contextRequirement3.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetItemTarget(contextRequirement3.ItemTarget);
					}
					if (contextRequirement3.Goal != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetGoal(contextRequirement3.Goal);
					}
					if (contextRequirement3.CheckForAnyCharacterInHousehold)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCheckForAnyCharacterInHousehold(contextRequirement3.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement3.Score != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetScore(contextRequirement3.Score);
					}
					if (contextRequirement3.MaximumScoreValue != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetMaximumScoreValue(contextRequirement3.MaximumScoreValue);
					}
					if (contextRequirement3.CharacterRequirement != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCharacterRequirement(contextRequirement3.CharacterRequirement);
					}
					if (contextRequirement3.ModelType != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetModelType(contextRequirement3.ModelType);
					}
					if (contextRequirement3.LocatorTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetLocatorTag(contextRequirement3.LocatorTag);
					}
					if (contextRequirement3.LifeStage != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetLifeStage(contextRequirement3.LifeStage);
					}
					if (contextRequirement3.EmotionToIgnore != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetEmotionToIgnore(contextRequirement3.EmotionToIgnore);
					}
					if (contextRequirement3.Days != ScheduleDaysOfWeek.None)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetDays(contextRequirement3.Days);
					}
					if (contextRequirement3.SuccessRateBaseLevel != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSuccessRateBaseLevel(contextRequirement3.SuccessRateBaseLevel);
					}
					if (contextRequirement3.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCharacterConversationRole(contextRequirement3.CharacterConversationRole);
					}
					if (contextRequirement3.ConversationTag != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetConversationTag(contextRequirement3.ConversationTag);
					}
					if (contextRequirement3.CheckOnlyIdleCharacters)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCheckOnlyIdleCharacters(contextRequirement3.CheckOnlyIdleCharacters);
					}
					if (contextRequirement3.MustBeDifferentActions)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetMustBeDifferentActions(contextRequirement3.MustBeDifferentActions);
					}
					if (contextRequirement3.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetMultipleRequirementConditionType(contextRequirement3.MultipleRequirementConditionType);
					}
					if (contextRequirement3.RandomValueMinIsDynamic)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRandomValueMinIsDynamic(contextRequirement3.RandomValueMinIsDynamic);
					}
					if (contextRequirement3.RandomValueMaxIsDynamic)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRandomValueMaxIsDynamic(contextRequirement3.RandomValueMaxIsDynamic);
					}
					if (contextRequirement3.RandomValueMin != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRandomValueMin(contextRequirement3.RandomValueMin);
					}
					if (contextRequirement3.RandomValueMax != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRandomValueMax(contextRequirement3.RandomValueMax);
					}
					if (contextRequirement3.RandomValueWeighted)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRandomValueWeighted(contextRequirement3.RandomValueWeighted);
					}
					if (contextRequirement3.RoundToInt)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetRoundToInt(contextRequirement3.RoundToInt);
					}
					if (contextRequirement3.TogetherCardMustSucceed)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTogetherCardMustSucceed(contextRequirement3.TogetherCardMustSucceed);
					}
					if (contextRequirement3.SpecialLot != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetSpecialLot(contextRequirement3.SpecialLot);
					}
					if (contextRequirement3.Gender != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetGender(contextRequirement3.Gender);
					}
					if (contextRequirement3.CommunityBundle != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCommunityBundle(contextRequirement3.CommunityBundle);
					}
					if (contextRequirement3.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetStorytellerBool(contextRequirement3.StorytellerBool);
					}
					if (contextRequirement3.Level != 0)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetLevel(contextRequirement3.Level);
					}
					if (contextRequirement3.DoNotUseForTargetting)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetDoNotUseForTargetting(contextRequirement3.DoNotUseForTargetting);
					}
					if (contextRequirement3.TownAutonomyRule != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTownAutonomyRule(contextRequirement3.TownAutonomyRule);
					}
					if (contextRequirement3.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetTownAutonomyDestinationState(contextRequirement3.TownAutonomyDestinationState);
					}
					if (contextRequirement3.LotItemLayer != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetLotItemLayer(contextRequirement3.LotItemLayer);
					}
					if (contextRequirement3.FastTravelMethod != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetFastTravelMethod(contextRequirement3.FastTravelMethod);
					}
					if (contextRequirement3.ItemFinderRule != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetItemFinderRule(contextRequirement3.ItemFinderRule);
					}
					if (contextRequirement3.ItemSlotType != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetItemSlotType(contextRequirement3.ItemSlotType);
					}
					if (contextRequirement3.AllSlotMustBeAvailable)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetAllSlotMustBeAvailable(contextRequirement3.AllSlotMustBeAvailable);
					}
					if (contextRequirement3.CharacterGUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetCharacterGUID(contextRequirement3.CharacterGUID);
					}
					if (contextRequirement3.MustBeTrue)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetMustBeTrue(contextRequirement3.MustBeTrue);
					}
					if (contextRequirement3.ItemSpawnerGroup != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetItemSpawnerGroup(contextRequirement3.ItemSpawnerGroup);
					}
					if (contextRequirement3.FromCollection != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetFromCollection(contextRequirement3.FromCollection);
					}
					if (contextRequirement3.DistanceFromLot != 0f)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetDistanceFromLot(contextRequirement3.DistanceFromLot);
					}
					if (contextRequirement3.WithCurrentGroup)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetWithCurrentGroup(contextRequirement3.WithCurrentGroup);
					}
					if (contextRequirement3.WithAnyCharacter)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).WithOccupationRequirements_GetArrayElement(num9, gUID13)
							.SetWithAnyCharacter(contextRequirement3.WithAnyCharacter);
					}
				}
			}
			if (contextRequirement.KnownInformation != 0)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetKnownInformation(contextRequirement.KnownInformation);
			}
			if (contextRequirement.Letter != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetLetter(contextRequirement.Letter);
			}
			if (contextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSocialActivityCharacterState(contextRequirement.SocialActivityCharacterState);
			}
			if (contextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSocialClusterCharacterStatus(contextRequirement.SocialClusterCharacterStatus);
			}
			if (contextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSocialClusterStatus(contextRequirement.SocialClusterStatus);
			}
			if (contextRequirement.Secret != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSecret(contextRequirement.Secret);
			}
			if (contextRequirement.StatusEffect != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetStatusEffect(contextRequirement.StatusEffect);
			}
			if (contextRequirement.OutcomeType != OutcomeType.None)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetOutcomeType(contextRequirement.OutcomeType);
			}
			if (contextRequirement.ItemTarget != ItemTargetType.ClickedItem)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetItemTarget(contextRequirement.ItemTarget);
			}
			if (contextRequirement.Goal != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetGoal(contextRequirement.Goal);
			}
			if (contextRequirement.CheckForAnyCharacterInHousehold)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCheckForAnyCharacterInHousehold(contextRequirement.CheckForAnyCharacterInHousehold);
			}
			if (contextRequirement.Score != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetScore(contextRequirement.Score);
			}
			if (contextRequirement.MaximumScoreValue != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetMaximumScoreValue(contextRequirement.MaximumScoreValue);
			}
			if (contextRequirement.CharacterRequirement != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCharacterRequirement(contextRequirement.CharacterRequirement);
			}
			if (contextRequirement.ModelType != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetModelType(contextRequirement.ModelType);
			}
			if (contextRequirement.LocatorTag != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetLocatorTag(contextRequirement.LocatorTag);
			}
			if (contextRequirement.LifeStage != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetLifeStage(contextRequirement.LifeStage);
			}
			if (contextRequirement.EmotionToIgnore != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetEmotionToIgnore(contextRequirement.EmotionToIgnore);
			}
			if (contextRequirement.Days != ScheduleDaysOfWeek.None)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetDays(contextRequirement.Days);
			}
			if (contextRequirement.SuccessRateBaseLevel != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSuccessRateBaseLevel(contextRequirement.SuccessRateBaseLevel);
			}
			if (contextRequirement.SuccessRateModifiers != null)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SuccessRateModifiers_SetArraySize(contextRequirement.SuccessRateModifiers.Length);
				for (int num10 = 0; num10 < contextRequirement.SuccessRateModifiers.Length; num10++)
				{
					UlongAndGuid ulongAndGuid8 = contextRequirement.SuccessRateModifiers[num10];
					ulong gUID14 = ulongAndGuid8.GUID;
					if (ulongAndGuid8.GUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SuccessRateModifiers_GetArrayElement(num10, gUID14)
							.SetGUID(ulongAndGuid8.GUID);
					}
					if (ulongAndGuid8.Value != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SuccessRateModifiers_GetArrayElement(num10, gUID14)
							.SetValue(ulongAndGuid8.Value);
					}
				}
			}
			if (contextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCharacterConversationRole(contextRequirement.CharacterConversationRole);
			}
			if (contextRequirement.ConversationTag != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetConversationTag(contextRequirement.ConversationTag);
			}
			if (contextRequirement.CheckOnlyIdleCharacters)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCheckOnlyIdleCharacters(contextRequirement.CheckOnlyIdleCharacters);
			}
			if (contextRequirement.MustBeDifferentActions)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetMustBeDifferentActions(contextRequirement.MustBeDifferentActions);
			}
			if (contextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetMultipleRequirementConditionType(contextRequirement.MultipleRequirementConditionType);
			}
			if (contextRequirement.RandomValueMinIsDynamic)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinIsDynamic);
			}
			if (contextRequirement.RandomValueMaxIsDynamic)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxIsDynamic);
			}
			if (contextRequirement.RandomValueMin != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRandomValueMin(contextRequirement.RandomValueMin);
			}
			if (contextRequirement.RandomValueMax != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRandomValueMax(contextRequirement.RandomValueMax);
			}
			if (contextRequirement.RandomValueMinDynamicRequirement != null)
			{
				if (contextRequirement.RandomValueMinDynamicRequirement.GUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetGUID(contextRequirement.RandomValueMinDynamicRequirement.GUID);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Type != ContextRequirementType.Undefined)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetType(contextRequirement.RandomValueMinDynamicRequirement.Type);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.IgnoringSelf)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetIgnoringSelf(contextRequirement.RandomValueMinDynamicRequirement.IgnoringSelf);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RecentAction != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRecentAction(contextRequirement.RandomValueMinDynamicRequirement.RecentAction);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabel != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRelationshipLabel(contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabel);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetWithRelationshipLabel(contextRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Skill != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSkill(contextRequirement.RandomValueMinDynamicRequirement.Skill);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ItemSkinType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetItemSkinType(contextRequirement.RandomValueMinDynamicRequirement.ItemSkinType);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.InteractionSkin != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetInteractionSkin(contextRequirement.RandomValueMinDynamicRequirement.InteractionSkin);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetWithLevelRequirement(contextRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Want != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetWant(contextRequirement.RandomValueMinDynamicRequirement.Want);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Aura != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetAura(contextRequirement.RandomValueMinDynamicRequirement.Aura);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Occupation != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOccupation(contextRequirement.RandomValueMinDynamicRequirement.Occupation);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOccupationType(contextRequirement.RandomValueMinDynamicRequirement.OccupationType);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOccupationUnlockable(contextRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOccupationFrom(contextRequirement.RandomValueMinDynamicRequirement.OccupationFrom);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.MinLevel != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetMinLevel(contextRequirement.RandomValueMinDynamicRequirement.MinLevel);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CompanyTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCompanyTag(contextRequirement.RandomValueMinDynamicRequirement.CompanyTag);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Company != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCompany(contextRequirement.RandomValueMinDynamicRequirement.Company);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Domain != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetDomain(contextRequirement.RandomValueMinDynamicRequirement.Domain);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Interaction != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetInteraction(contextRequirement.RandomValueMinDynamicRequirement.Interaction);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.InteractionGroup != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetInteractionGroup(contextRequirement.RandomValueMinDynamicRequirement.InteractionGroup);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ItemState != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetItemState(contextRequirement.RandomValueMinDynamicRequirement.ItemState);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.PersonalityTrait != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetPersonalityTrait(contextRequirement.RandomValueMinDynamicRequirement.PersonalityTrait);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOtherPersonalityTrait(contextRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetPersonalityTraitCategory(contextRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.LotType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetLotType(contextRequirement.RandomValueMinDynamicRequirement.LotType);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetIsLotTypeForbidden(contextRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Need != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetNeed(contextRequirement.RandomValueMinDynamicRequirement.Need);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRandomSeedType(contextRequirement.RandomValueMinDynamicRequirement.RandomSeedType);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ValueFrom != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetValueFrom(contextRequirement.RandomValueMinDynamicRequirement.ValueFrom);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Emotion != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetEmotion(contextRequirement.RandomValueMinDynamicRequirement.Emotion);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.PositiveEmotion)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetPositiveEmotion(contextRequirement.RandomValueMinDynamicRequirement.PositiveEmotion);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetBrainLogicGUID(contextRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetEmotionsInControl(contextRequirement.RandomValueMinDynamicRequirement.EmotionsInControl);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.BodySlider != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetBodySlider(contextRequirement.RandomValueMinDynamicRequirement.BodySlider);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TogetherCard != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTogetherCard(contextRequirement.RandomValueMinDynamicRequirement.TogetherCard);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTogetherCardCategory(contextRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CheckLevelValue)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCheckLevelValue(contextRequirement.RandomValueMinDynamicRequirement.CheckLevelValue);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRule(contextRequirement.RandomValueMinDynamicRequirement.Rule);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Value != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetValue(contextRequirement.RandomValueMinDynamicRequirement.Value);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetNumberOfItemsRule(contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetNumberOfItemsValue(contextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.MinutesValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetMinutesValue(contextRequirement.RandomValueMinDynamicRequirement.MinutesValue);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTimeOfDayMinimum(contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTimeOfDayMaximum(contextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.MemoryType != MemoryLogType.Action)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetMemoryType(contextRequirement.RandomValueMinDynamicRequirement.MemoryType);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Interval != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetInterval(contextRequirement.RandomValueMinDynamicRequirement.Interval);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CheckInside)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCheckInside(contextRequirement.RandomValueMinDynamicRequirement.CheckInside);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CatalogueItem != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCatalogueItem(contextRequirement.RandomValueMinDynamicRequirement.CatalogueItem);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCatalogueItemTag(contextRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ItemSkin != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetItemSkin(contextRequirement.RandomValueMinDynamicRequirement.ItemSkin);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSkinPropertyTag(contextRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Price != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetPrice(contextRequirement.RandomValueMinDynamicRequirement.Price);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Equipment != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetEquipment(contextRequirement.RandomValueMinDynamicRequirement.Equipment);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.EquipmentTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetEquipmentTag(contextRequirement.RandomValueMinDynamicRequirement.EquipmentTag);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.NewspaperArticle != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetNewspaperArticle(contextRequirement.RandomValueMinDynamicRequirement.NewspaperArticle);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.KnownInformation != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetKnownInformation(contextRequirement.RandomValueMinDynamicRequirement.KnownInformation);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Letter != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetLetter(contextRequirement.RandomValueMinDynamicRequirement.Letter);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSocialActivityCharacterState(contextRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSocialClusterStatus(contextRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Secret != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSecret(contextRequirement.RandomValueMinDynamicRequirement.Secret);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.StatusEffect != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetStatusEffect(contextRequirement.RandomValueMinDynamicRequirement.StatusEffect);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.OutcomeType != OutcomeType.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetOutcomeType(contextRequirement.RandomValueMinDynamicRequirement.OutcomeType);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetItemTarget(contextRequirement.RandomValueMinDynamicRequirement.ItemTarget);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Goal != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetGoal(contextRequirement.RandomValueMinDynamicRequirement.Goal);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Score != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetScore(contextRequirement.RandomValueMinDynamicRequirement.Score);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetMaximumScoreValue(contextRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CharacterRequirement != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCharacterRequirement(contextRequirement.RandomValueMinDynamicRequirement.CharacterRequirement);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ModelType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetModelType(contextRequirement.RandomValueMinDynamicRequirement.ModelType);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.LocatorTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetLocatorTag(contextRequirement.RandomValueMinDynamicRequirement.LocatorTag);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.LifeStage != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetLifeStage(contextRequirement.RandomValueMinDynamicRequirement.LifeStage);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetEmotionToIgnore(contextRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetDays(contextRequirement.RandomValueMinDynamicRequirement.Days);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCharacterConversationRole(contextRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ConversationTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetConversationTag(contextRequirement.RandomValueMinDynamicRequirement.ConversationTag);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetMustBeDifferentActions(contextRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMin != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRandomValueMin(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMin);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueMax != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRandomValueMax(contextRequirement.RandomValueMinDynamicRequirement.RandomValueMax);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRandomValueWeighted(contextRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.RoundToInt)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetRoundToInt(contextRequirement.RandomValueMinDynamicRequirement.RoundToInt);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.SpecialLot != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetSpecialLot(contextRequirement.RandomValueMinDynamicRequirement.SpecialLot);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Gender != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetGender(contextRequirement.RandomValueMinDynamicRequirement.Gender);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CommunityBundle != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCommunityBundle(contextRequirement.RandomValueMinDynamicRequirement.CommunityBundle);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetStorytellerBool(contextRequirement.RandomValueMinDynamicRequirement.StorytellerBool);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.Level != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetLevel(contextRequirement.RandomValueMinDynamicRequirement.Level);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetDoNotUseForTargetting(contextRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTownAutonomyRule(contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.LotItemLayer != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetLotItemLayer(contextRequirement.RandomValueMinDynamicRequirement.LotItemLayer);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.FastTravelMethod != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetFastTravelMethod(contextRequirement.RandomValueMinDynamicRequirement.FastTravelMethod);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ItemFinderRule != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetItemFinderRule(contextRequirement.RandomValueMinDynamicRequirement.ItemFinderRule);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ItemSlotType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetItemSlotType(contextRequirement.RandomValueMinDynamicRequirement.ItemSlotType);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.CharacterGUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetCharacterGUID(contextRequirement.RandomValueMinDynamicRequirement.CharacterGUID);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.MustBeTrue)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetMustBeTrue(contextRequirement.RandomValueMinDynamicRequirement.MustBeTrue);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetItemSpawnerGroup(contextRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.FromCollection != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetFromCollection(contextRequirement.RandomValueMinDynamicRequirement.FromCollection);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.DistanceFromLot != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetDistanceFromLot(contextRequirement.RandomValueMinDynamicRequirement.DistanceFromLot);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetWithCurrentGroup(contextRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup);
				}
				if (contextRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMinDynamicRequirement.SetWithAnyCharacter(contextRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter);
				}
			}
			if (contextRequirement.RandomValueMaxDynamicRequirement != null)
			{
				if (contextRequirement.RandomValueMaxDynamicRequirement.GUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetGUID(contextRequirement.RandomValueMaxDynamicRequirement.GUID);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Type != ContextRequirementType.Undefined)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetType(contextRequirement.RandomValueMaxDynamicRequirement.Type);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetIgnoringSelf(contextRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOneSideOfPairMustBeInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RecentAction != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRecentAction(contextRequirement.RandomValueMaxDynamicRequirement.RecentAction);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRelationshipLabel(contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRelationshipLabelUseEquivalences(contextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetWithRelationshipLabel(contextRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOtherCharacterMustBeInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Skill != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSkill(contextRequirement.RandomValueMaxDynamicRequirement.Skill);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSkinType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetItemSkinType(contextRequirement.RandomValueMaxDynamicRequirement.ItemSkinType);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSkinSkillRequirementProperty(contextRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.InteractionSkin != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetInteractionSkin(contextRequirement.RandomValueMaxDynamicRequirement.InteractionSkin);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetIgnoreKnowledgeSkills(contextRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetWithLevelRequirement(contextRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementRule(contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementValue(contextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Want != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetWant(contextRequirement.RandomValueMaxDynamicRequirement.Want);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Aura != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetAura(contextRequirement.RandomValueMaxDynamicRequirement.Aura);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Occupation != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOccupation(contextRequirement.RandomValueMaxDynamicRequirement.Occupation);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOccupationType(contextRequirement.RandomValueMaxDynamicRequirement.OccupationType);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOccupationUnlockable(contextRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetIsUnlockableFromPresentOccupation(contextRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOccupationFrom(contextRequirement.RandomValueMaxDynamicRequirement.OccupationFrom);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.MinLevel != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetMinLevel(contextRequirement.RandomValueMaxDynamicRequirement.MinLevel);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CompanyTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCompanyTag(contextRequirement.RandomValueMaxDynamicRequirement.CompanyTag);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Company != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCompany(contextRequirement.RandomValueMaxDynamicRequirement.Company);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Domain != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetDomain(contextRequirement.RandomValueMaxDynamicRequirement.Domain);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Interaction != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetInteraction(contextRequirement.RandomValueMaxDynamicRequirement.Interaction);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroup != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetInteractionGroup(contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroup);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetInteractionGroupToIgnore(contextRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ItemState != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetItemState(contextRequirement.RandomValueMaxDynamicRequirement.ItemState);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetPersonalityTrait(contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOtherPersonalityTrait(contextRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetPersonalityTraitCategory(contextRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.LotType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetLotType(contextRequirement.RandomValueMaxDynamicRequirement.LotType);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetIsLotTypeForbidden(contextRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Need != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetNeed(contextRequirement.RandomValueMaxDynamicRequirement.Need);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRandomSeedType(contextRequirement.RandomValueMaxDynamicRequirement.RandomSeedType);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ValueFrom != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetValueFrom(contextRequirement.RandomValueMaxDynamicRequirement.ValueFrom);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetNumberOfSkillsToHaveLeveled(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Emotion != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetEmotion(contextRequirement.RandomValueMaxDynamicRequirement.Emotion);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetPositiveEmotion(contextRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetBrainLogicGUID(contextRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetEmotionsInControl(contextRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.BodySlider != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetBodySlider(contextRequirement.RandomValueMaxDynamicRequirement.BodySlider);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TogetherCard != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTogetherCard(contextRequirement.RandomValueMaxDynamicRequirement.TogetherCard);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTogetherCardCategory(contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCheckLevelValue(contextRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRule(contextRequirement.RandomValueMaxDynamicRequirement.Rule);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Value != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetValue(contextRequirement.RandomValueMaxDynamicRequirement.Value);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetNumberOfItemsRule(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetNumberOfItemsValue(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.MinutesValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetMinutesValue(contextRequirement.RandomValueMaxDynamicRequirement.MinutesValue);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTimeOfDayMinimum(contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTimeOfDayMaximum(contextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.MemoryType != MemoryLogType.Action)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetMemoryType(contextRequirement.RandomValueMaxDynamicRequirement.MemoryType);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Interval != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetInterval(contextRequirement.RandomValueMaxDynamicRequirement.Interval);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CheckInside)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCheckInside(contextRequirement.RandomValueMaxDynamicRequirement.CheckInside);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemTag(contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItem != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCatalogueItem(contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItem);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCatalogueItemTag(contextRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkin(contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSkin != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetItemSkin(contextRequirement.RandomValueMaxDynamicRequirement.ItemSkin);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkinProperty(contextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSkinPropertyTag(contextRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Price != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetPrice(contextRequirement.RandomValueMaxDynamicRequirement.Price);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Equipment != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetEquipment(contextRequirement.RandomValueMaxDynamicRequirement.Equipment);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.EquipmentTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetEquipmentTag(contextRequirement.RandomValueMaxDynamicRequirement.EquipmentTag);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetNewspaperArticle(contextRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetNumberOfIssuesSinceLastPublished(contextRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTimePeriodSinceInMinutes(contextRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOnlyCheckActiveOccupations(contextRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.KnownInformation != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetKnownInformation(contextRequirement.RandomValueMaxDynamicRequirement.KnownInformation);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Letter != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetLetter(contextRequirement.RandomValueMaxDynamicRequirement.Letter);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSocialActivityCharacterState(contextRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSocialClusterCharacterStatus(contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSocialClusterStatus(contextRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Secret != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSecret(contextRequirement.RandomValueMaxDynamicRequirement.Secret);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.StatusEffect != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetStatusEffect(contextRequirement.RandomValueMaxDynamicRequirement.StatusEffect);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.OutcomeType != OutcomeType.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetOutcomeType(contextRequirement.RandomValueMaxDynamicRequirement.OutcomeType);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetItemTarget(contextRequirement.RandomValueMaxDynamicRequirement.ItemTarget);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Goal != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetGoal(contextRequirement.RandomValueMaxDynamicRequirement.Goal);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCheckForAnyCharacterInHousehold(contextRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Score != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetScore(contextRequirement.RandomValueMaxDynamicRequirement.Score);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetMaximumScoreValue(contextRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCharacterRequirement(contextRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ModelType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetModelType(contextRequirement.RandomValueMaxDynamicRequirement.ModelType);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.LocatorTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetLocatorTag(contextRequirement.RandomValueMaxDynamicRequirement.LocatorTag);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.LifeStage != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetLifeStage(contextRequirement.RandomValueMaxDynamicRequirement.LifeStage);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetEmotionToIgnore(contextRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetDays(contextRequirement.RandomValueMaxDynamicRequirement.Days);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSuccessRateBaseLevel(contextRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCharacterConversationRole(contextRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ConversationTag != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetConversationTag(contextRequirement.RandomValueMaxDynamicRequirement.ConversationTag);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCheckOnlyIdleCharacters(contextRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetMustBeDifferentActions(contextRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetMultipleRequirementConditionType(contextRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRandomValueMinIsDynamic(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMin != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRandomValueMin(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMin);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMax != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRandomValueMax(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueMax);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRandomValueWeighted(contextRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.RoundToInt)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetRoundToInt(contextRequirement.RandomValueMaxDynamicRequirement.RoundToInt);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTogetherCardMustSucceed(contextRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.SpecialLot != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetSpecialLot(contextRequirement.RandomValueMaxDynamicRequirement.SpecialLot);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Gender != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetGender(contextRequirement.RandomValueMaxDynamicRequirement.Gender);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CommunityBundle != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCommunityBundle(contextRequirement.RandomValueMaxDynamicRequirement.CommunityBundle);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetStorytellerBool(contextRequirement.RandomValueMaxDynamicRequirement.StorytellerBool);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.Level != 0)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetLevel(contextRequirement.RandomValueMaxDynamicRequirement.Level);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetDoNotUseForTargetting(contextRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTownAutonomyRule(contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetTownAutonomyDestinationState(contextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.LotItemLayer != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetLotItemLayer(contextRequirement.RandomValueMaxDynamicRequirement.LotItemLayer);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetFastTravelMethod(contextRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetItemFinderRule(contextRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSlotType != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetItemSlotType(contextRequirement.RandomValueMaxDynamicRequirement.ItemSlotType);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetAllSlotMustBeAvailable(contextRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.CharacterGUID != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetCharacterGUID(contextRequirement.RandomValueMaxDynamicRequirement.CharacterGUID);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.MustBeTrue)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetMustBeTrue(contextRequirement.RandomValueMaxDynamicRequirement.MustBeTrue);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetItemSpawnerGroup(contextRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.FromCollection != 0L)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetFromCollection(contextRequirement.RandomValueMaxDynamicRequirement.FromCollection);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot != 0f)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetDistanceFromLot(contextRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetWithCurrentGroup(contextRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup);
				}
				if (contextRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter)
				{
					Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).RandomValueMaxDynamicRequirement.SetWithAnyCharacter(contextRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter);
				}
			}
			if (contextRequirement.RandomValueWeighted)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRandomValueWeighted(contextRequirement.RandomValueWeighted);
			}
			if (contextRequirement.RoundToInt)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetRoundToInt(contextRequirement.RoundToInt);
			}
			if (contextRequirement.TogetherCardMustSucceed)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTogetherCardMustSucceed(contextRequirement.TogetherCardMustSucceed);
			}
			if (contextRequirement.SpecialLot != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetSpecialLot(contextRequirement.SpecialLot);
			}
			if (contextRequirement.Gender != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetGender(contextRequirement.Gender);
			}
			if (contextRequirement.AutonomyTags != null)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).AutonomyTags_SetArraySize(contextRequirement.AutonomyTags.Length);
				for (int num11 = 0; num11 < contextRequirement.AutonomyTags.Length; num11++)
				{
					UlongAndGuid ulongAndGuid9 = contextRequirement.AutonomyTags[num11];
					ulong gUID15 = ulongAndGuid9.GUID;
					if (ulongAndGuid9.GUID != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).AutonomyTags_GetArrayElement(num11, gUID15)
							.SetGUID(ulongAndGuid9.GUID);
					}
					if (ulongAndGuid9.Value != 0L)
					{
						Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).AutonomyTags_GetArrayElement(num11, gUID15)
							.SetValue(ulongAndGuid9.Value);
					}
				}
			}
			if (contextRequirement.CommunityBundle != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCommunityBundle(contextRequirement.CommunityBundle);
			}
			if (contextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetStorytellerBool(contextRequirement.StorytellerBool);
			}
			if (contextRequirement.Level != 0)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetLevel(contextRequirement.Level);
			}
			if (contextRequirement.DoNotUseForTargetting)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetDoNotUseForTargetting(contextRequirement.DoNotUseForTargetting);
			}
			if (contextRequirement.TownAutonomyRule != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTownAutonomyRule(contextRequirement.TownAutonomyRule);
			}
			if (contextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetTownAutonomyDestinationState(contextRequirement.TownAutonomyDestinationState);
			}
			if (contextRequirement.LotItemLayer != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetLotItemLayer(contextRequirement.LotItemLayer);
			}
			if (contextRequirement.FastTravelMethod != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetFastTravelMethod(contextRequirement.FastTravelMethod);
			}
			if (contextRequirement.ItemFinderRule != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetItemFinderRule(contextRequirement.ItemFinderRule);
			}
			if (contextRequirement.ItemSlotType != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetItemSlotType(contextRequirement.ItemSlotType);
			}
			if (contextRequirement.AllSlotMustBeAvailable)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetAllSlotMustBeAvailable(contextRequirement.AllSlotMustBeAvailable);
			}
			if (contextRequirement.CharacterGUID != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetCharacterGUID(contextRequirement.CharacterGUID);
			}
			if (contextRequirement.MustBeTrue)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetMustBeTrue(contextRequirement.MustBeTrue);
			}
			if (contextRequirement.ItemSpawnerGroup != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetItemSpawnerGroup(contextRequirement.ItemSpawnerGroup);
			}
			if (contextRequirement.FromCollection != 0L)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetFromCollection(contextRequirement.FromCollection);
			}
			if (contextRequirement.DistanceFromLot != 0f)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetDistanceFromLot(contextRequirement.DistanceFromLot);
			}
			if (contextRequirement.WithCurrentGroup)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetWithCurrentGroup(contextRequirement.WithCurrentGroup);
			}
			if (contextRequirement.WithAnyCharacter)
			{
				Settings.SkinsSetterAPI.AllSkins_GetArrayElement(num, newGUID).VisibilityRequirements_GetArrayElement(num2, gUID6).SetWithAnyCharacter(contextRequirement.WithAnyCharacter);
			}
		}
	}
}
