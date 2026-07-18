using Setting;

public class EquipmentItemDuplicator
{
	public static void Duplicate(EquipmentItem item)
	{
		int num = Settings.Get<Equipment>().EquipmentItems.Length;
		Settings.EquipmentSetterAPI.EquipmentItems_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetGUID(newGUID);
		if (item.CustomModGUID != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetCustomModGUID(item.CustomModGUID);
		}
		Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.CharacterModelGUID != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetCharacterModelGUID(item.CharacterModelGUID);
		}
		if (item.Meshes != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_SetArraySize(item.Meshes.Length);
			for (int i = 0; i < item.Meshes.Length; i++)
			{
				EquipmentMesh equipmentMesh = item.Meshes[i];
				ulong gUID = equipmentMesh.GUID;
				if (equipmentMesh.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).SetGUID(equipmentMesh.GUID);
				}
				if (equipmentMesh.MeshGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).SetMeshGUID(equipmentMesh.MeshGUID);
				}
				if (equipmentMesh.MeshTickness != MeshTickness.SkinTight)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).SetMeshTickness(equipmentMesh.MeshTickness);
				}
				if (equipmentMesh.Side != BodySides.Unspecified)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).SetSide(equipmentMesh.Side);
				}
				if (equipmentMesh.MeshSlotGUIDs != null)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).MeshSlotGUIDs_SetArraySize(equipmentMesh.MeshSlotGUIDs.Length);
					for (int j = 0; j < equipmentMesh.MeshSlotGUIDs.Length; j++)
					{
						UlongAndGuid ulongAndGuid = equipmentMesh.MeshSlotGUIDs[j];
						ulong gUID2 = ulongAndGuid.GUID;
						if (ulongAndGuid.GUID != 0L)
						{
							Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).MeshSlotGUIDs_GetArrayElement(j, gUID2)
								.SetGUID(ulongAndGuid.GUID);
						}
						if (ulongAndGuid.Value != 0L)
						{
							Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).MeshSlotGUIDs_GetArrayElement(j, gUID2)
								.SetValue(ulongAndGuid.Value);
						}
					}
				}
				if (equipmentMesh.SlotBasedVisibilityEntries == null)
				{
					continue;
				}
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).SlotBasedVisibilityEntries_SetArraySize(equipmentMesh.SlotBasedVisibilityEntries.Length);
				for (int k = 0; k < equipmentMesh.SlotBasedVisibilityEntries.Length; k++)
				{
					SlotBasedVisibilityEntry slotBasedVisibilityEntry = equipmentMesh.SlotBasedVisibilityEntries[k];
					ulong gUID3 = slotBasedVisibilityEntry.GUID;
					if (slotBasedVisibilityEntry.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).SlotBasedVisibilityEntries_GetArrayElement(k, gUID3)
							.SetGUID(slotBasedVisibilityEntry.GUID);
					}
					if (slotBasedVisibilityEntry.EquipmentSlot != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).SlotBasedVisibilityEntries_GetArrayElement(k, gUID3)
							.SetEquipmentSlot(slotBasedVisibilityEntry.EquipmentSlot);
					}
					if (slotBasedVisibilityEntry.MustBeOccupied)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Meshes_GetArrayElement(i, gUID).SlotBasedVisibilityEntries_GetArrayElement(k, gUID3)
							.SetMustBeOccupied(slotBasedVisibilityEntry.MustBeOccupied);
					}
				}
			}
		}
		if (item.Textures != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_SetArraySize(item.Textures.Length);
			for (int l = 0; l < item.Textures.Length; l++)
			{
				EquipmentTexture equipmentTexture = item.Textures[l];
				ulong gUID4 = equipmentTexture.GUID;
				if (equipmentTexture.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetGUID(equipmentTexture.GUID);
				}
				if (equipmentTexture.TextureGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetTextureGUID(equipmentTexture.TextureGUID);
				}
				if (equipmentTexture.MaskTextureGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetMaskTextureGUID(equipmentTexture.MaskTextureGUID);
				}
				if (equipmentTexture.AllowsPatterns)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetAllowsPatterns(equipmentTexture.AllowsPatterns);
				}
				if (equipmentTexture.ZOrderLayer != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetZOrderLayer(equipmentTexture.ZOrderLayer);
				}
				if (equipmentTexture.HasAlternateZOrder)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetHasAlternateZOrder(equipmentTexture.HasAlternateZOrder);
				}
				if (equipmentTexture.AlternateZOrder != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetAlternateZOrder(equipmentTexture.AlternateZOrder);
				}
				if (equipmentTexture.ShaderType != ShaderType.Simple)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetShaderType(equipmentTexture.ShaderType);
				}
				_ = equipmentTexture.Color;
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetColor(equipmentTexture.Color);
				if (equipmentTexture.TextureType != TextureType.Albedo)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetTextureType(equipmentTexture.TextureType);
				}
				if (equipmentTexture.GlobalColor != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetGlobalColor(equipmentTexture.GlobalColor);
				}
				if (equipmentTexture.UseSpecificSwatchColorIndex)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetUseSpecificSwatchColorIndex(equipmentTexture.UseSpecificSwatchColorIndex);
				}
				if (equipmentTexture.SpecificSwatchColorIndexToUse != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetSpecificSwatchColorIndexToUse(equipmentTexture.SpecificSwatchColorIndexToUse);
				}
				if (equipmentTexture.Side != BodySides.Unspecified)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetSide(equipmentTexture.Side);
				}
				if (equipmentTexture.TextureCondition != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetTextureCondition(equipmentTexture.TextureCondition);
				}
				if (equipmentTexture.MustMeetCondition)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Textures_GetArrayElement(l, gUID4).SetMustMeetCondition(equipmentTexture.MustMeetCondition);
				}
			}
		}
		if (item.IsStandalone)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetIsStandalone(item.IsStandalone);
		}
		if (item.StandaloneShader != null)
		{
			if (item.StandaloneShader.ShaderType != ShaderType.Simple)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShader.SetShaderType(item.StandaloneShader.ShaderType);
			}
			if (item.StandaloneShader.ShaderLightingMethod != ShaderLightingMethod.Default)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShader.SetShaderLightingMethod(item.StandaloneShader.ShaderLightingMethod);
			}
			if (item.StandaloneShader.RenderOnTop)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShader.SetRenderOnTop(item.StandaloneShader.RenderOnTop);
			}
			if (item.StandaloneShader.Transparent)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShader.SetTransparent(item.StandaloneShader.Transparent);
			}
		}
		if (item.StandaloneShaderParameters != null)
		{
			if (item.StandaloneShaderParameters.GUID != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShaderParameters.SetGUID(item.StandaloneShaderParameters.GUID);
			}
			_ = item.StandaloneShaderParameters._Color;
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShaderParameters.Set_Color(item.StandaloneShaderParameters._Color);
			_ = item.StandaloneShaderParameters._OutlineColor;
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShaderParameters.Set_OutlineColor(item.StandaloneShaderParameters._OutlineColor);
			_ = item.StandaloneShaderParameters._EmissionColor;
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShaderParameters.Set_EmissionColor(item.StandaloneShaderParameters._EmissionColor);
			if (item.StandaloneShaderParameters.EmissionColorIntensity != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShaderParameters.SetEmissionColorIntensity(item.StandaloneShaderParameters.EmissionColorIntensity);
			}
			if (item.StandaloneShaderParameters._OutlineWidth != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShaderParameters.Set_OutlineWidth(item.StandaloneShaderParameters._OutlineWidth);
			}
			if (item.StandaloneShaderParameters._UseAlphaClipping)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShaderParameters.Set_UseAlphaClipping(item.StandaloneShaderParameters._UseAlphaClipping);
			}
			if (item.StandaloneShaderParameters._Smoothness != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShaderParameters.Set_Smoothness(item.StandaloneShaderParameters._Smoothness);
			}
			if (item.StandaloneShaderParameters._Metallic != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).StandaloneShaderParameters.Set_Metallic(item.StandaloneShaderParameters._Metallic);
			}
		}
		if (item.VisibleInCatalog)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetVisibleInCatalog(item.VisibleInCatalog);
		}
		if (item.TextureIconGUID != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetTextureIconGUID(item.TextureIconGUID);
		}
		if (item.Tags != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Tags_SetArraySize(item.Tags.Length);
			for (int m = 0; m < item.Tags.Length; m++)
			{
				UlongAndGuid ulongAndGuid2 = item.Tags[m];
				ulong gUID5 = ulongAndGuid2.GUID;
				if (ulongAndGuid2.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Tags_GetArrayElement(m, gUID5).SetGUID(ulongAndGuid2.GUID);
				}
				if (ulongAndGuid2.Value != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).Tags_GetArrayElement(m, gUID5).SetValue(ulongAndGuid2.Value);
				}
			}
		}
		if (item.SwatchGroup != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetSwatchGroup(item.SwatchGroup);
		}
		if (item.DefaultSwatch != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetDefaultSwatch(item.DefaultSwatch);
		}
		if (item.ColorZoneNames != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).ColorZoneNames_SetArraySize(item.ColorZoneNames.Length);
			for (int n = 0; n < item.ColorZoneNames.Length; n++)
			{
				UlongAndGuid ulongAndGuid3 = item.ColorZoneNames[n];
				ulong gUID6 = ulongAndGuid3.GUID;
				if (ulongAndGuid3.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).ColorZoneNames_GetArrayElement(n, gUID6).SetGUID(ulongAndGuid3.GUID);
				}
				if (ulongAndGuid3.Value != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).ColorZoneNames_GetArrayElement(n, gUID6).SetValue(ulongAndGuid3.Value);
				}
			}
		}
		if (item.GeneticsTags != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).GeneticsTags_SetArraySize(item.GeneticsTags.Length);
			for (int num2 = 0; num2 < item.GeneticsTags.Length; num2++)
			{
				UlongAndGuid ulongAndGuid4 = item.GeneticsTags[num2];
				ulong gUID7 = ulongAndGuid4.GUID;
				if (ulongAndGuid4.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).GeneticsTags_GetArrayElement(num2, gUID7).SetGUID(ulongAndGuid4.GUID);
				}
				if (ulongAndGuid4.Value != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).GeneticsTags_GetArrayElement(num2, gUID7).SetValue(ulongAndGuid4.Value);
				}
			}
		}
		if (item.SwatchColorZoneCount != SwatchColorZoneCount.OneColor)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetSwatchColorZoneCount(item.SwatchColorZoneCount);
		}
		if (item.SwatchThumbnailType != SwatchThumbnailType.Hair)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetSwatchThumbnailType(item.SwatchThumbnailType);
		}
		if (item.CanChangeOpacity)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetCanChangeOpacity(item.CanChangeOpacity);
		}
		if (item.DefaultOpacity != 0f)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetDefaultOpacity(item.DefaultOpacity);
		}
		if (item.OpacityAttenuationRatio != 0f)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetOpacityAttenuationRatio(item.OpacityAttenuationRatio);
		}
		if (item.EquipmentVariants != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).EquipmentVariants_SetArraySize(item.EquipmentVariants.Length);
			for (int num3 = 0; num3 < item.EquipmentVariants.Length; num3++)
			{
				UlongAndGuid ulongAndGuid5 = item.EquipmentVariants[num3];
				ulong gUID8 = ulongAndGuid5.GUID;
				if (ulongAndGuid5.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).EquipmentVariants_GetArrayElement(num3, gUID8).SetGUID(ulongAndGuid5.GUID);
				}
				if (ulongAndGuid5.Value != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).EquipmentVariants_GetArrayElement(num3, gUID8).SetValue(ulongAndGuid5.Value);
				}
			}
		}
		if (item.OverrideCharacterRequirementTag)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetOverrideCharacterRequirementTag(item.OverrideCharacterRequirementTag);
		}
		if (item.CharacterRequirements != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).CharacterRequirements_SetArraySize(item.CharacterRequirements.Length);
			for (int num4 = 0; num4 < item.CharacterRequirements.Length; num4++)
			{
				UlongAndGuid ulongAndGuid6 = item.CharacterRequirements[num4];
				ulong gUID9 = ulongAndGuid6.GUID;
				if (ulongAndGuid6.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).CharacterRequirements_GetArrayElement(num4, gUID9).SetGUID(ulongAndGuid6.GUID);
				}
				if (ulongAndGuid6.Value != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).CharacterRequirements_GetArrayElement(num4, gUID9).SetValue(ulongAndGuid6.Value);
				}
			}
		}
		if (item.AutoEquipWhenSlotIsEmpty != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetAutoEquipWhenSlotIsEmpty(item.AutoEquipWhenSlotIsEmpty);
		}
		if (item.AutoEquipIfTagIsEmpty != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetAutoEquipIfTagIsEmpty(item.AutoEquipIfTagIsEmpty);
		}
		if (item.AutoEquipRandomlyIfEmptyTag)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetAutoEquipRandomlyIfEmptyTag(item.AutoEquipRandomlyIfEmptyTag);
		}
		if (item.AutoEquipWhenLifeStageChangedIfTagIsEmpty != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetAutoEquipWhenLifeStageChangedIfTagIsEmpty(item.AutoEquipWhenLifeStageChangedIfTagIsEmpty);
		}
		if (item.AutoEquipRandomlyWhenLifeStageChangedIfEmptyTag)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetAutoEquipRandomlyWhenLifeStageChangedIfEmptyTag(item.AutoEquipRandomlyWhenLifeStageChangedIfEmptyTag);
		}
		if (item.AutoEquipBasedOnSliderGroups != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_SetArraySize(item.AutoEquipBasedOnSliderGroups.Length);
			for (int num5 = 0; num5 < item.AutoEquipBasedOnSliderGroups.Length; num5++)
			{
				AutoEquipSliderLogicGroup autoEquipSliderLogicGroup = item.AutoEquipBasedOnSliderGroups[num5];
				ulong gUID10 = autoEquipSliderLogicGroup.GUID;
				if (autoEquipSliderLogicGroup.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).SetGUID(autoEquipSliderLogicGroup.GUID);
				}
				if (autoEquipSliderLogicGroup.AutoEquipBasedOnSlider != null)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnSlider_SetArraySize(autoEquipSliderLogicGroup.AutoEquipBasedOnSlider.Length);
					for (int num6 = 0; num6 < autoEquipSliderLogicGroup.AutoEquipBasedOnSlider.Length; num6++)
					{
						AutoEquipSliderLogic autoEquipSliderLogic = autoEquipSliderLogicGroup.AutoEquipBasedOnSlider[num6];
						ulong gUID11 = autoEquipSliderLogic.GUID;
						if (autoEquipSliderLogic.GUID != 0L)
						{
							Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnSlider_GetArrayElement(num6, gUID11)
								.SetGUID(autoEquipSliderLogic.GUID);
						}
						if (autoEquipSliderLogic.Slider != 0L)
						{
							Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnSlider_GetArrayElement(num6, gUID11)
								.SetSlider(autoEquipSliderLogic.Slider);
						}
						if (autoEquipSliderLogic.SliderThreshold != 0f)
						{
							Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnSlider_GetArrayElement(num6, gUID11)
								.SetSliderThreshold(autoEquipSliderLogic.SliderThreshold);
						}
						if (autoEquipSliderLogic.SliderThresholdOperation != ComparaisonOperator.LessThan)
						{
							Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnSlider_GetArrayElement(num6, gUID11)
								.SetSliderThresholdOperation(autoEquipSliderLogic.SliderThresholdOperation);
						}
						if (autoEquipSliderLogic.FadeRange != 0f)
						{
							Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnSlider_GetArrayElement(num6, gUID11)
								.SetFadeRange(autoEquipSliderLogic.FadeRange);
						}
					}
				}
				if (autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider == null)
				{
					continue;
				}
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnDeltaSlider_SetArraySize(autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider.Length);
				for (int num7 = 0; num7 < autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider.Length; num7++)
				{
					AutoEquipSliderDeltaLogic autoEquipSliderDeltaLogic = autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider[num7];
					ulong gUID12 = autoEquipSliderDeltaLogic.GUID;
					if (autoEquipSliderDeltaLogic.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnDeltaSlider_GetArrayElement(num7, gUID12)
							.SetGUID(autoEquipSliderDeltaLogic.GUID);
					}
					if (autoEquipSliderDeltaLogic.Slider1 != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnDeltaSlider_GetArrayElement(num7, gUID12)
							.SetSlider1(autoEquipSliderDeltaLogic.Slider1);
					}
					if (autoEquipSliderDeltaLogic.Slider2 != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnDeltaSlider_GetArrayElement(num7, gUID12)
							.SetSlider2(autoEquipSliderDeltaLogic.Slider2);
					}
					if (autoEquipSliderDeltaLogic.SliderDeltaThreshold != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnDeltaSlider_GetArrayElement(num7, gUID12)
							.SetSliderDeltaThreshold(autoEquipSliderDeltaLogic.SliderDeltaThreshold);
					}
					if (autoEquipSliderDeltaLogic.SliderThresholdOperation != ComparaisonOperator.LessThan)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnDeltaSlider_GetArrayElement(num7, gUID12)
							.SetSliderThresholdOperation(autoEquipSliderDeltaLogic.SliderThresholdOperation);
					}
					if (autoEquipSliderDeltaLogic.FadeRange != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipBasedOnSliderGroups_GetArrayElement(num5, gUID10).AutoEquipBasedOnDeltaSlider_GetArrayElement(num7, gUID12)
							.SetFadeRange(autoEquipSliderDeltaLogic.FadeRange);
					}
				}
			}
		}
		if (item.AutoEquipHasAdditionalRequirements)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetAutoEquipHasAdditionalRequirements(item.AutoEquipHasAdditionalRequirements);
		}
		if (item.AutoEquipCharacterRequirement != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetAutoEquipCharacterRequirement(item.AutoEquipCharacterRequirement);
		}
		if (item.AutoEquipContextRequirement != null)
		{
			if (item.AutoEquipContextRequirement.GUID != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetGUID(item.AutoEquipContextRequirement.GUID);
			}
			if (item.AutoEquipContextRequirement.Type != ContextRequirementType.Undefined)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetType(item.AutoEquipContextRequirement.Type);
			}
			if (item.AutoEquipContextRequirement.MultipleRequirements != null)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_SetArraySize(item.AutoEquipContextRequirement.MultipleRequirements.Length);
				for (int num8 = 0; num8 < item.AutoEquipContextRequirement.MultipleRequirements.Length; num8++)
				{
					ContextRequirement contextRequirement = item.AutoEquipContextRequirement.MultipleRequirements[num8];
					ulong gUID13 = contextRequirement.GUID;
					if (contextRequirement.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetGUID(contextRequirement.GUID);
					}
					if (contextRequirement.Type != ContextRequirementType.Undefined)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetType(contextRequirement.Type);
					}
					if (contextRequirement.IgnoringSelf)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetIgnoringSelf(contextRequirement.IgnoringSelf);
					}
					if (contextRequirement.OneSideOfPairMustBeInHousehold)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOneSideOfPairMustBeInHousehold(contextRequirement.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement.RecentAction != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRecentAction(contextRequirement.RecentAction);
					}
					if (contextRequirement.RelationshipLabel != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRelationshipLabel(contextRequirement.RelationshipLabel);
					}
					if (contextRequirement.RelationshipLabelUseEquivalences)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRelationshipLabelUseEquivalences(contextRequirement.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement.WithRelationshipLabel != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetWithRelationshipLabel(contextRequirement.WithRelationshipLabel);
					}
					if (contextRequirement.OtherCharacterMustBeInHousehold)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOtherCharacterMustBeInHousehold(contextRequirement.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement.OtherCharacterMustNotBeInHousehold)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOtherCharacterMustNotBeInHousehold(contextRequirement.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement.Skill != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSkill(contextRequirement.Skill);
					}
					if (contextRequirement.ItemSkinType != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetItemSkinType(contextRequirement.ItemSkinType);
					}
					if (contextRequirement.SkinSkillRequirementProperty != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSkinSkillRequirementProperty(contextRequirement.SkinSkillRequirementProperty);
					}
					if (contextRequirement.InteractionSkin != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetInteractionSkin(contextRequirement.InteractionSkin);
					}
					if (contextRequirement.IgnoreKnowledgeSkills)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetIgnoreKnowledgeSkills(contextRequirement.IgnoreKnowledgeSkills);
					}
					if (contextRequirement.WithLevelRequirement)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetWithLevelRequirement(contextRequirement.WithLevelRequirement);
					}
					if (contextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSkillLevelingRequirementRule(contextRequirement.SkillLevelingRequirementRule);
					}
					if (contextRequirement.SkillLevelingRequirementValue != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSkillLevelingRequirementValue(contextRequirement.SkillLevelingRequirementValue);
					}
					if (contextRequirement.Want != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetWant(contextRequirement.Want);
					}
					if (contextRequirement.Aura != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetAura(contextRequirement.Aura);
					}
					if (contextRequirement.Occupation != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOccupation(contextRequirement.Occupation);
					}
					if (contextRequirement.OccupationType != SchoolJobTypes.Job)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOccupationType(contextRequirement.OccupationType);
					}
					if (contextRequirement.OccupationUnlockable != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOccupationUnlockable(contextRequirement.OccupationUnlockable);
					}
					if (contextRequirement.IsUnlockableFromPresentOccupation)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetIsUnlockableFromPresentOccupation(contextRequirement.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOccupationFrom(contextRequirement.OccupationFrom);
					}
					if (contextRequirement.MinLevel != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetMinLevel(contextRequirement.MinLevel);
					}
					if (contextRequirement.CompanyTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCompanyTag(contextRequirement.CompanyTag);
					}
					if (contextRequirement.Company != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCompany(contextRequirement.Company);
					}
					if (contextRequirement.Domain != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetDomain(contextRequirement.Domain);
					}
					if (contextRequirement.Interaction != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetInteraction(contextRequirement.Interaction);
					}
					if (contextRequirement.InteractionGroup != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetInteractionGroup(contextRequirement.InteractionGroup);
					}
					if (contextRequirement.InteractionGroupToIgnore != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetInteractionGroupToIgnore(contextRequirement.InteractionGroupToIgnore);
					}
					if (contextRequirement.ItemState != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetItemState(contextRequirement.ItemState);
					}
					if (contextRequirement.PersonalityTrait != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetPersonalityTrait(contextRequirement.PersonalityTrait);
					}
					if (contextRequirement.OtherPersonalityTrait != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOtherPersonalityTrait(contextRequirement.OtherPersonalityTrait);
					}
					if (contextRequirement.PersonalityTraitCategory != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetPersonalityTraitCategory(contextRequirement.PersonalityTraitCategory);
					}
					if (contextRequirement.LotType != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetLotType(contextRequirement.LotType);
					}
					if (contextRequirement.IsLotTypeForbidden)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetIsLotTypeForbidden(contextRequirement.IsLotTypeForbidden);
					}
					if (contextRequirement.Need != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetNeed(contextRequirement.Need);
					}
					if (contextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRandomSeedType(contextRequirement.RandomSeedType);
					}
					if (contextRequirement.ValueFrom != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetValueFrom(contextRequirement.ValueFrom);
					}
					if (contextRequirement.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetNumberOfSkillsToHaveLeveled(contextRequirement.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement.Emotion != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetEmotion(contextRequirement.Emotion);
					}
					if (contextRequirement.PositiveEmotion)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetPositiveEmotion(contextRequirement.PositiveEmotion);
					}
					if (contextRequirement.BrainLogicGUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetBrainLogicGUID(contextRequirement.BrainLogicGUID);
					}
					if (contextRequirement.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetEmotionsInControl(contextRequirement.EmotionsInControl);
					}
					if (contextRequirement.BodySlider != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetBodySlider(contextRequirement.BodySlider);
					}
					if (contextRequirement.TogetherCard != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTogetherCard(contextRequirement.TogetherCard);
					}
					if (contextRequirement.TogetherCardCategory != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTogetherCardCategory(contextRequirement.TogetherCardCategory);
					}
					if (contextRequirement.CheckLevelValue)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCheckLevelValue(contextRequirement.CheckLevelValue);
					}
					if (contextRequirement.Rule != ComparaisonOperator.LessThan)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRule(contextRequirement.Rule);
					}
					if (contextRequirement.Value != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetValue(contextRequirement.Value);
					}
					if (contextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetNumberOfItemsRule(contextRequirement.NumberOfItemsRule);
					}
					if (contextRequirement.NumberOfItemsValue != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetNumberOfItemsValue(contextRequirement.NumberOfItemsValue);
					}
					if (contextRequirement.MinutesValue != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetMinutesValue(contextRequirement.MinutesValue);
					}
					if (contextRequirement.TimeOfDayMinimum != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTimeOfDayMinimum(contextRequirement.TimeOfDayMinimum);
					}
					if (contextRequirement.TimeOfDayMaximum != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTimeOfDayMaximum(contextRequirement.TimeOfDayMaximum);
					}
					if (contextRequirement.MemoryType != MemoryLogType.Action)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetMemoryType(contextRequirement.MemoryType);
					}
					if (contextRequirement.Interval != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetInterval(contextRequirement.Interval);
					}
					if (contextRequirement.CheckInside)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCheckInside(contextRequirement.CheckInside);
					}
					if (contextRequirement.TargettingSpecificItemTag)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTargettingSpecificItemTag(contextRequirement.TargettingSpecificItemTag);
					}
					if (contextRequirement.CatalogueItem != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCatalogueItem(contextRequirement.CatalogueItem);
					}
					if (contextRequirement.CatalogueItemTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCatalogueItemTag(contextRequirement.CatalogueItemTag);
					}
					if (contextRequirement.TargettingSpecificItemSkin)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTargettingSpecificItemSkin(contextRequirement.TargettingSpecificItemSkin);
					}
					if (contextRequirement.ItemSkin != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetItemSkin(contextRequirement.ItemSkin);
					}
					if (contextRequirement.TargettingSpecificItemSkinProperty)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTargettingSpecificItemSkinProperty(contextRequirement.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement.SkinPropertyTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSkinPropertyTag(contextRequirement.SkinPropertyTag);
					}
					if (contextRequirement.Price != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetPrice(contextRequirement.Price);
					}
					if (contextRequirement.Equipment != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetEquipment(contextRequirement.Equipment);
					}
					if (contextRequirement.EquipmentTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetEquipmentTag(contextRequirement.EquipmentTag);
					}
					if (contextRequirement.NewspaperArticle != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetNewspaperArticle(contextRequirement.NewspaperArticle);
					}
					if (contextRequirement.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetNumberOfIssuesSinceLastPublished(contextRequirement.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement.TimePeriodSinceInMinutes != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTimePeriodSinceInMinutes(contextRequirement.TimePeriodSinceInMinutes);
					}
					if (contextRequirement.OnlyCheckActiveOccupations)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOnlyCheckActiveOccupations(contextRequirement.OnlyCheckActiveOccupations);
					}
					if (contextRequirement.KnownInformation != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetKnownInformation(contextRequirement.KnownInformation);
					}
					if (contextRequirement.Letter != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetLetter(contextRequirement.Letter);
					}
					if (contextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSocialActivityCharacterState(contextRequirement.SocialActivityCharacterState);
					}
					if (contextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSocialClusterCharacterStatus(contextRequirement.SocialClusterCharacterStatus);
					}
					if (contextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSocialClusterStatus(contextRequirement.SocialClusterStatus);
					}
					if (contextRequirement.Secret != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSecret(contextRequirement.Secret);
					}
					if (contextRequirement.StatusEffect != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetStatusEffect(contextRequirement.StatusEffect);
					}
					if (contextRequirement.OutcomeType != OutcomeType.None)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetOutcomeType(contextRequirement.OutcomeType);
					}
					if (contextRequirement.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetItemTarget(contextRequirement.ItemTarget);
					}
					if (contextRequirement.Goal != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetGoal(contextRequirement.Goal);
					}
					if (contextRequirement.CheckForAnyCharacterInHousehold)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCheckForAnyCharacterInHousehold(contextRequirement.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement.Score != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetScore(contextRequirement.Score);
					}
					if (contextRequirement.MaximumScoreValue != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetMaximumScoreValue(contextRequirement.MaximumScoreValue);
					}
					if (contextRequirement.CharacterRequirement != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCharacterRequirement(contextRequirement.CharacterRequirement);
					}
					if (contextRequirement.ModelType != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetModelType(contextRequirement.ModelType);
					}
					if (contextRequirement.LocatorTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetLocatorTag(contextRequirement.LocatorTag);
					}
					if (contextRequirement.LifeStage != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetLifeStage(contextRequirement.LifeStage);
					}
					if (contextRequirement.EmotionToIgnore != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetEmotionToIgnore(contextRequirement.EmotionToIgnore);
					}
					if (contextRequirement.Days != ScheduleDaysOfWeek.None)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetDays(contextRequirement.Days);
					}
					if (contextRequirement.SuccessRateBaseLevel != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSuccessRateBaseLevel(contextRequirement.SuccessRateBaseLevel);
					}
					if (contextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCharacterConversationRole(contextRequirement.CharacterConversationRole);
					}
					if (contextRequirement.ConversationTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetConversationTag(contextRequirement.ConversationTag);
					}
					if (contextRequirement.CheckOnlyIdleCharacters)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCheckOnlyIdleCharacters(contextRequirement.CheckOnlyIdleCharacters);
					}
					if (contextRequirement.MustBeDifferentActions)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetMustBeDifferentActions(contextRequirement.MustBeDifferentActions);
					}
					if (contextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetMultipleRequirementConditionType(contextRequirement.MultipleRequirementConditionType);
					}
					if (contextRequirement.RandomValueMinIsDynamic)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRandomValueMinIsDynamic(contextRequirement.RandomValueMinIsDynamic);
					}
					if (contextRequirement.RandomValueMaxIsDynamic)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRandomValueMaxIsDynamic(contextRequirement.RandomValueMaxIsDynamic);
					}
					if (contextRequirement.RandomValueMin != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRandomValueMin(contextRequirement.RandomValueMin);
					}
					if (contextRequirement.RandomValueMax != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRandomValueMax(contextRequirement.RandomValueMax);
					}
					if (contextRequirement.RandomValueWeighted)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRandomValueWeighted(contextRequirement.RandomValueWeighted);
					}
					if (contextRequirement.RoundToInt)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetRoundToInt(contextRequirement.RoundToInt);
					}
					if (contextRequirement.TogetherCardMustSucceed)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTogetherCardMustSucceed(contextRequirement.TogetherCardMustSucceed);
					}
					if (contextRequirement.SpecialLot != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetSpecialLot(contextRequirement.SpecialLot);
					}
					if (contextRequirement.Gender != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetGender(contextRequirement.Gender);
					}
					if (contextRequirement.CommunityBundle != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCommunityBundle(contextRequirement.CommunityBundle);
					}
					if (contextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetStorytellerBool(contextRequirement.StorytellerBool);
					}
					if (contextRequirement.Level != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetLevel(contextRequirement.Level);
					}
					if (contextRequirement.DoNotUseForTargetting)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetDoNotUseForTargetting(contextRequirement.DoNotUseForTargetting);
					}
					if (contextRequirement.TownAutonomyRule != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTownAutonomyRule(contextRequirement.TownAutonomyRule);
					}
					if (contextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetTownAutonomyDestinationState(contextRequirement.TownAutonomyDestinationState);
					}
					if (contextRequirement.LotItemLayer != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetLotItemLayer(contextRequirement.LotItemLayer);
					}
					if (contextRequirement.FastTravelMethod != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetFastTravelMethod(contextRequirement.FastTravelMethod);
					}
					if (contextRequirement.ItemFinderRule != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetItemFinderRule(contextRequirement.ItemFinderRule);
					}
					if (contextRequirement.ItemSlotType != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetItemSlotType(contextRequirement.ItemSlotType);
					}
					if (contextRequirement.AllSlotMustBeAvailable)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetAllSlotMustBeAvailable(contextRequirement.AllSlotMustBeAvailable);
					}
					if (contextRequirement.CharacterGUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetCharacterGUID(contextRequirement.CharacterGUID);
					}
					if (contextRequirement.MustBeTrue)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetMustBeTrue(contextRequirement.MustBeTrue);
					}
					if (contextRequirement.ItemSpawnerGroup != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetItemSpawnerGroup(contextRequirement.ItemSpawnerGroup);
					}
					if (contextRequirement.FromCollection != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetFromCollection(contextRequirement.FromCollection);
					}
					if (contextRequirement.DistanceFromLot != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetDistanceFromLot(contextRequirement.DistanceFromLot);
					}
					if (contextRequirement.WithCurrentGroup)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetWithCurrentGroup(contextRequirement.WithCurrentGroup);
					}
					if (contextRequirement.WithAnyCharacter)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleRequirements_GetArrayElement(num8, gUID13).SetWithAnyCharacter(contextRequirement.WithAnyCharacter);
					}
				}
			}
			if (item.AutoEquipContextRequirement.Requirement != null)
			{
				if (item.AutoEquipContextRequirement.Requirement.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetGUID(item.AutoEquipContextRequirement.Requirement.GUID);
				}
				if (item.AutoEquipContextRequirement.Requirement.Type != ContextRequirementType.Undefined)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetType(item.AutoEquipContextRequirement.Requirement.Type);
				}
				if (item.AutoEquipContextRequirement.Requirement.IgnoringSelf)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetIgnoringSelf(item.AutoEquipContextRequirement.Requirement.IgnoringSelf);
				}
				if (item.AutoEquipContextRequirement.Requirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOneSideOfPairMustBeInHousehold(item.AutoEquipContextRequirement.Requirement.OneSideOfPairMustBeInHousehold);
				}
				if (item.AutoEquipContextRequirement.Requirement.RecentAction != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRecentAction(item.AutoEquipContextRequirement.Requirement.RecentAction);
				}
				if (item.AutoEquipContextRequirement.Requirement.RelationshipLabel != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRelationshipLabel(item.AutoEquipContextRequirement.Requirement.RelationshipLabel);
				}
				if (item.AutoEquipContextRequirement.Requirement.RelationshipLabelUseEquivalences)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRelationshipLabelUseEquivalences(item.AutoEquipContextRequirement.Requirement.RelationshipLabelUseEquivalences);
				}
				if (item.AutoEquipContextRequirement.Requirement.WithRelationshipLabel != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetWithRelationshipLabel(item.AutoEquipContextRequirement.Requirement.WithRelationshipLabel);
				}
				if (item.AutoEquipContextRequirement.Requirement.OtherCharacterMustBeInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOtherCharacterMustBeInHousehold(item.AutoEquipContextRequirement.Requirement.OtherCharacterMustBeInHousehold);
				}
				if (item.AutoEquipContextRequirement.Requirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOtherCharacterMustNotBeInHousehold(item.AutoEquipContextRequirement.Requirement.OtherCharacterMustNotBeInHousehold);
				}
				if (item.AutoEquipContextRequirement.Requirement.Skill != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSkill(item.AutoEquipContextRequirement.Requirement.Skill);
				}
				if (item.AutoEquipContextRequirement.Requirement.ItemSkinType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetItemSkinType(item.AutoEquipContextRequirement.Requirement.ItemSkinType);
				}
				if (item.AutoEquipContextRequirement.Requirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSkinSkillRequirementProperty(item.AutoEquipContextRequirement.Requirement.SkinSkillRequirementProperty);
				}
				if (item.AutoEquipContextRequirement.Requirement.InteractionSkin != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetInteractionSkin(item.AutoEquipContextRequirement.Requirement.InteractionSkin);
				}
				if (item.AutoEquipContextRequirement.Requirement.IgnoreKnowledgeSkills)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetIgnoreKnowledgeSkills(item.AutoEquipContextRequirement.Requirement.IgnoreKnowledgeSkills);
				}
				if (item.AutoEquipContextRequirement.Requirement.WithLevelRequirement)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetWithLevelRequirement(item.AutoEquipContextRequirement.Requirement.WithLevelRequirement);
				}
				if (item.AutoEquipContextRequirement.Requirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSkillLevelingRequirementRule(item.AutoEquipContextRequirement.Requirement.SkillLevelingRequirementRule);
				}
				if (item.AutoEquipContextRequirement.Requirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSkillLevelingRequirementValue(item.AutoEquipContextRequirement.Requirement.SkillLevelingRequirementValue);
				}
				if (item.AutoEquipContextRequirement.Requirement.Want != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetWant(item.AutoEquipContextRequirement.Requirement.Want);
				}
				if (item.AutoEquipContextRequirement.Requirement.Aura != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetAura(item.AutoEquipContextRequirement.Requirement.Aura);
				}
				if (item.AutoEquipContextRequirement.Requirement.Occupation != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOccupation(item.AutoEquipContextRequirement.Requirement.Occupation);
				}
				if (item.AutoEquipContextRequirement.Requirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOccupationType(item.AutoEquipContextRequirement.Requirement.OccupationType);
				}
				if (item.AutoEquipContextRequirement.Requirement.OccupationUnlockable != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOccupationUnlockable(item.AutoEquipContextRequirement.Requirement.OccupationUnlockable);
				}
				if (item.AutoEquipContextRequirement.Requirement.IsUnlockableFromPresentOccupation)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetIsUnlockableFromPresentOccupation(item.AutoEquipContextRequirement.Requirement.IsUnlockableFromPresentOccupation);
				}
				if (item.AutoEquipContextRequirement.Requirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOccupationFrom(item.AutoEquipContextRequirement.Requirement.OccupationFrom);
				}
				if (item.AutoEquipContextRequirement.Requirement.MinLevel != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetMinLevel(item.AutoEquipContextRequirement.Requirement.MinLevel);
				}
				if (item.AutoEquipContextRequirement.Requirement.CompanyTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCompanyTag(item.AutoEquipContextRequirement.Requirement.CompanyTag);
				}
				if (item.AutoEquipContextRequirement.Requirement.Company != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCompany(item.AutoEquipContextRequirement.Requirement.Company);
				}
				if (item.AutoEquipContextRequirement.Requirement.Domain != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetDomain(item.AutoEquipContextRequirement.Requirement.Domain);
				}
				if (item.AutoEquipContextRequirement.Requirement.Interaction != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetInteraction(item.AutoEquipContextRequirement.Requirement.Interaction);
				}
				if (item.AutoEquipContextRequirement.Requirement.InteractionGroup != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetInteractionGroup(item.AutoEquipContextRequirement.Requirement.InteractionGroup);
				}
				if (item.AutoEquipContextRequirement.Requirement.InteractionGroupToIgnore != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetInteractionGroupToIgnore(item.AutoEquipContextRequirement.Requirement.InteractionGroupToIgnore);
				}
				if (item.AutoEquipContextRequirement.Requirement.ItemState != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetItemState(item.AutoEquipContextRequirement.Requirement.ItemState);
				}
				if (item.AutoEquipContextRequirement.Requirement.PersonalityTrait != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetPersonalityTrait(item.AutoEquipContextRequirement.Requirement.PersonalityTrait);
				}
				if (item.AutoEquipContextRequirement.Requirement.OtherPersonalityTrait != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOtherPersonalityTrait(item.AutoEquipContextRequirement.Requirement.OtherPersonalityTrait);
				}
				if (item.AutoEquipContextRequirement.Requirement.PersonalityTraitCategory != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetPersonalityTraitCategory(item.AutoEquipContextRequirement.Requirement.PersonalityTraitCategory);
				}
				if (item.AutoEquipContextRequirement.Requirement.LotType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetLotType(item.AutoEquipContextRequirement.Requirement.LotType);
				}
				if (item.AutoEquipContextRequirement.Requirement.IsLotTypeForbidden)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetIsLotTypeForbidden(item.AutoEquipContextRequirement.Requirement.IsLotTypeForbidden);
				}
				if (item.AutoEquipContextRequirement.Requirement.Need != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetNeed(item.AutoEquipContextRequirement.Requirement.Need);
				}
				if (item.AutoEquipContextRequirement.Requirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRandomSeedType(item.AutoEquipContextRequirement.Requirement.RandomSeedType);
				}
				if (item.AutoEquipContextRequirement.Requirement.ValueFrom != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetValueFrom(item.AutoEquipContextRequirement.Requirement.ValueFrom);
				}
				if (item.AutoEquipContextRequirement.Requirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetNumberOfSkillsToHaveLeveled(item.AutoEquipContextRequirement.Requirement.NumberOfSkillsToHaveLeveled);
				}
				if (item.AutoEquipContextRequirement.Requirement.Emotion != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetEmotion(item.AutoEquipContextRequirement.Requirement.Emotion);
				}
				if (item.AutoEquipContextRequirement.Requirement.PositiveEmotion)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetPositiveEmotion(item.AutoEquipContextRequirement.Requirement.PositiveEmotion);
				}
				if (item.AutoEquipContextRequirement.Requirement.BrainLogicGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetBrainLogicGUID(item.AutoEquipContextRequirement.Requirement.BrainLogicGUID);
				}
				if (item.AutoEquipContextRequirement.Requirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetEmotionsInControl(item.AutoEquipContextRequirement.Requirement.EmotionsInControl);
				}
				if (item.AutoEquipContextRequirement.Requirement.BodySlider != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetBodySlider(item.AutoEquipContextRequirement.Requirement.BodySlider);
				}
				if (item.AutoEquipContextRequirement.Requirement.TogetherCard != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTogetherCard(item.AutoEquipContextRequirement.Requirement.TogetherCard);
				}
				if (item.AutoEquipContextRequirement.Requirement.TogetherCardCategory != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTogetherCardCategory(item.AutoEquipContextRequirement.Requirement.TogetherCardCategory);
				}
				if (item.AutoEquipContextRequirement.Requirement.CheckLevelValue)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCheckLevelValue(item.AutoEquipContextRequirement.Requirement.CheckLevelValue);
				}
				if (item.AutoEquipContextRequirement.Requirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRule(item.AutoEquipContextRequirement.Requirement.Rule);
				}
				if (item.AutoEquipContextRequirement.Requirement.Value != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetValue(item.AutoEquipContextRequirement.Requirement.Value);
				}
				if (item.AutoEquipContextRequirement.Requirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetNumberOfItemsRule(item.AutoEquipContextRequirement.Requirement.NumberOfItemsRule);
				}
				if (item.AutoEquipContextRequirement.Requirement.NumberOfItemsValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetNumberOfItemsValue(item.AutoEquipContextRequirement.Requirement.NumberOfItemsValue);
				}
				if (item.AutoEquipContextRequirement.Requirement.MinutesValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetMinutesValue(item.AutoEquipContextRequirement.Requirement.MinutesValue);
				}
				if (item.AutoEquipContextRequirement.Requirement.TimeOfDayMinimum != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTimeOfDayMinimum(item.AutoEquipContextRequirement.Requirement.TimeOfDayMinimum);
				}
				if (item.AutoEquipContextRequirement.Requirement.TimeOfDayMaximum != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTimeOfDayMaximum(item.AutoEquipContextRequirement.Requirement.TimeOfDayMaximum);
				}
				if (item.AutoEquipContextRequirement.Requirement.MemoryType != MemoryLogType.Action)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetMemoryType(item.AutoEquipContextRequirement.Requirement.MemoryType);
				}
				if (item.AutoEquipContextRequirement.Requirement.Interval != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetInterval(item.AutoEquipContextRequirement.Requirement.Interval);
				}
				if (item.AutoEquipContextRequirement.Requirement.CheckInside)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCheckInside(item.AutoEquipContextRequirement.Requirement.CheckInside);
				}
				if (item.AutoEquipContextRequirement.Requirement.TargettingSpecificItemTag)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTargettingSpecificItemTag(item.AutoEquipContextRequirement.Requirement.TargettingSpecificItemTag);
				}
				if (item.AutoEquipContextRequirement.Requirement.CatalogueItem != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCatalogueItem(item.AutoEquipContextRequirement.Requirement.CatalogueItem);
				}
				if (item.AutoEquipContextRequirement.Requirement.CatalogueItemTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCatalogueItemTag(item.AutoEquipContextRequirement.Requirement.CatalogueItemTag);
				}
				if (item.AutoEquipContextRequirement.Requirement.TargettingSpecificItemSkin)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTargettingSpecificItemSkin(item.AutoEquipContextRequirement.Requirement.TargettingSpecificItemSkin);
				}
				if (item.AutoEquipContextRequirement.Requirement.ItemSkin != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetItemSkin(item.AutoEquipContextRequirement.Requirement.ItemSkin);
				}
				if (item.AutoEquipContextRequirement.Requirement.TargettingSpecificItemSkinProperty)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTargettingSpecificItemSkinProperty(item.AutoEquipContextRequirement.Requirement.TargettingSpecificItemSkinProperty);
				}
				if (item.AutoEquipContextRequirement.Requirement.SkinPropertyTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSkinPropertyTag(item.AutoEquipContextRequirement.Requirement.SkinPropertyTag);
				}
				if (item.AutoEquipContextRequirement.Requirement.Price != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetPrice(item.AutoEquipContextRequirement.Requirement.Price);
				}
				if (item.AutoEquipContextRequirement.Requirement.Equipment != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetEquipment(item.AutoEquipContextRequirement.Requirement.Equipment);
				}
				if (item.AutoEquipContextRequirement.Requirement.EquipmentTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetEquipmentTag(item.AutoEquipContextRequirement.Requirement.EquipmentTag);
				}
				if (item.AutoEquipContextRequirement.Requirement.NewspaperArticle != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetNewspaperArticle(item.AutoEquipContextRequirement.Requirement.NewspaperArticle);
				}
				if (item.AutoEquipContextRequirement.Requirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetNumberOfIssuesSinceLastPublished(item.AutoEquipContextRequirement.Requirement.NumberOfIssuesSinceLastPublished);
				}
				if (item.AutoEquipContextRequirement.Requirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTimePeriodSinceInMinutes(item.AutoEquipContextRequirement.Requirement.TimePeriodSinceInMinutes);
				}
				if (item.AutoEquipContextRequirement.Requirement.OnlyCheckActiveOccupations)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOnlyCheckActiveOccupations(item.AutoEquipContextRequirement.Requirement.OnlyCheckActiveOccupations);
				}
				if (item.AutoEquipContextRequirement.Requirement.KnownInformation != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetKnownInformation(item.AutoEquipContextRequirement.Requirement.KnownInformation);
				}
				if (item.AutoEquipContextRequirement.Requirement.Letter != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetLetter(item.AutoEquipContextRequirement.Requirement.Letter);
				}
				if (item.AutoEquipContextRequirement.Requirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSocialActivityCharacterState(item.AutoEquipContextRequirement.Requirement.SocialActivityCharacterState);
				}
				if (item.AutoEquipContextRequirement.Requirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSocialClusterCharacterStatus(item.AutoEquipContextRequirement.Requirement.SocialClusterCharacterStatus);
				}
				if (item.AutoEquipContextRequirement.Requirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSocialClusterStatus(item.AutoEquipContextRequirement.Requirement.SocialClusterStatus);
				}
				if (item.AutoEquipContextRequirement.Requirement.Secret != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSecret(item.AutoEquipContextRequirement.Requirement.Secret);
				}
				if (item.AutoEquipContextRequirement.Requirement.StatusEffect != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetStatusEffect(item.AutoEquipContextRequirement.Requirement.StatusEffect);
				}
				if (item.AutoEquipContextRequirement.Requirement.OutcomeType != OutcomeType.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetOutcomeType(item.AutoEquipContextRequirement.Requirement.OutcomeType);
				}
				if (item.AutoEquipContextRequirement.Requirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetItemTarget(item.AutoEquipContextRequirement.Requirement.ItemTarget);
				}
				if (item.AutoEquipContextRequirement.Requirement.Goal != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetGoal(item.AutoEquipContextRequirement.Requirement.Goal);
				}
				if (item.AutoEquipContextRequirement.Requirement.CheckForAnyCharacterInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCheckForAnyCharacterInHousehold(item.AutoEquipContextRequirement.Requirement.CheckForAnyCharacterInHousehold);
				}
				if (item.AutoEquipContextRequirement.Requirement.Score != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetScore(item.AutoEquipContextRequirement.Requirement.Score);
				}
				if (item.AutoEquipContextRequirement.Requirement.MaximumScoreValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetMaximumScoreValue(item.AutoEquipContextRequirement.Requirement.MaximumScoreValue);
				}
				if (item.AutoEquipContextRequirement.Requirement.CharacterRequirement != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCharacterRequirement(item.AutoEquipContextRequirement.Requirement.CharacterRequirement);
				}
				if (item.AutoEquipContextRequirement.Requirement.ModelType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetModelType(item.AutoEquipContextRequirement.Requirement.ModelType);
				}
				if (item.AutoEquipContextRequirement.Requirement.LocatorTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetLocatorTag(item.AutoEquipContextRequirement.Requirement.LocatorTag);
				}
				if (item.AutoEquipContextRequirement.Requirement.LifeStage != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetLifeStage(item.AutoEquipContextRequirement.Requirement.LifeStage);
				}
				if (item.AutoEquipContextRequirement.Requirement.EmotionToIgnore != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetEmotionToIgnore(item.AutoEquipContextRequirement.Requirement.EmotionToIgnore);
				}
				if (item.AutoEquipContextRequirement.Requirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetDays(item.AutoEquipContextRequirement.Requirement.Days);
				}
				if (item.AutoEquipContextRequirement.Requirement.SuccessRateBaseLevel != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSuccessRateBaseLevel(item.AutoEquipContextRequirement.Requirement.SuccessRateBaseLevel);
				}
				if (item.AutoEquipContextRequirement.Requirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCharacterConversationRole(item.AutoEquipContextRequirement.Requirement.CharacterConversationRole);
				}
				if (item.AutoEquipContextRequirement.Requirement.ConversationTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetConversationTag(item.AutoEquipContextRequirement.Requirement.ConversationTag);
				}
				if (item.AutoEquipContextRequirement.Requirement.CheckOnlyIdleCharacters)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCheckOnlyIdleCharacters(item.AutoEquipContextRequirement.Requirement.CheckOnlyIdleCharacters);
				}
				if (item.AutoEquipContextRequirement.Requirement.MustBeDifferentActions)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetMustBeDifferentActions(item.AutoEquipContextRequirement.Requirement.MustBeDifferentActions);
				}
				if (item.AutoEquipContextRequirement.Requirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetMultipleRequirementConditionType(item.AutoEquipContextRequirement.Requirement.MultipleRequirementConditionType);
				}
				if (item.AutoEquipContextRequirement.Requirement.RandomValueMinIsDynamic)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRandomValueMinIsDynamic(item.AutoEquipContextRequirement.Requirement.RandomValueMinIsDynamic);
				}
				if (item.AutoEquipContextRequirement.Requirement.RandomValueMaxIsDynamic)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRandomValueMaxIsDynamic(item.AutoEquipContextRequirement.Requirement.RandomValueMaxIsDynamic);
				}
				if (item.AutoEquipContextRequirement.Requirement.RandomValueMin != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRandomValueMin(item.AutoEquipContextRequirement.Requirement.RandomValueMin);
				}
				if (item.AutoEquipContextRequirement.Requirement.RandomValueMax != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRandomValueMax(item.AutoEquipContextRequirement.Requirement.RandomValueMax);
				}
				if (item.AutoEquipContextRequirement.Requirement.RandomValueWeighted)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRandomValueWeighted(item.AutoEquipContextRequirement.Requirement.RandomValueWeighted);
				}
				if (item.AutoEquipContextRequirement.Requirement.RoundToInt)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetRoundToInt(item.AutoEquipContextRequirement.Requirement.RoundToInt);
				}
				if (item.AutoEquipContextRequirement.Requirement.TogetherCardMustSucceed)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTogetherCardMustSucceed(item.AutoEquipContextRequirement.Requirement.TogetherCardMustSucceed);
				}
				if (item.AutoEquipContextRequirement.Requirement.SpecialLot != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetSpecialLot(item.AutoEquipContextRequirement.Requirement.SpecialLot);
				}
				if (item.AutoEquipContextRequirement.Requirement.Gender != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetGender(item.AutoEquipContextRequirement.Requirement.Gender);
				}
				if (item.AutoEquipContextRequirement.Requirement.CommunityBundle != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCommunityBundle(item.AutoEquipContextRequirement.Requirement.CommunityBundle);
				}
				if (item.AutoEquipContextRequirement.Requirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetStorytellerBool(item.AutoEquipContextRequirement.Requirement.StorytellerBool);
				}
				if (item.AutoEquipContextRequirement.Requirement.Level != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetLevel(item.AutoEquipContextRequirement.Requirement.Level);
				}
				if (item.AutoEquipContextRequirement.Requirement.DoNotUseForTargetting)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetDoNotUseForTargetting(item.AutoEquipContextRequirement.Requirement.DoNotUseForTargetting);
				}
				if (item.AutoEquipContextRequirement.Requirement.TownAutonomyRule != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTownAutonomyRule(item.AutoEquipContextRequirement.Requirement.TownAutonomyRule);
				}
				if (item.AutoEquipContextRequirement.Requirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetTownAutonomyDestinationState(item.AutoEquipContextRequirement.Requirement.TownAutonomyDestinationState);
				}
				if (item.AutoEquipContextRequirement.Requirement.LotItemLayer != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetLotItemLayer(item.AutoEquipContextRequirement.Requirement.LotItemLayer);
				}
				if (item.AutoEquipContextRequirement.Requirement.FastTravelMethod != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetFastTravelMethod(item.AutoEquipContextRequirement.Requirement.FastTravelMethod);
				}
				if (item.AutoEquipContextRequirement.Requirement.ItemFinderRule != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetItemFinderRule(item.AutoEquipContextRequirement.Requirement.ItemFinderRule);
				}
				if (item.AutoEquipContextRequirement.Requirement.ItemSlotType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetItemSlotType(item.AutoEquipContextRequirement.Requirement.ItemSlotType);
				}
				if (item.AutoEquipContextRequirement.Requirement.AllSlotMustBeAvailable)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetAllSlotMustBeAvailable(item.AutoEquipContextRequirement.Requirement.AllSlotMustBeAvailable);
				}
				if (item.AutoEquipContextRequirement.Requirement.CharacterGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetCharacterGUID(item.AutoEquipContextRequirement.Requirement.CharacterGUID);
				}
				if (item.AutoEquipContextRequirement.Requirement.MustBeTrue)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetMustBeTrue(item.AutoEquipContextRequirement.Requirement.MustBeTrue);
				}
				if (item.AutoEquipContextRequirement.Requirement.ItemSpawnerGroup != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetItemSpawnerGroup(item.AutoEquipContextRequirement.Requirement.ItemSpawnerGroup);
				}
				if (item.AutoEquipContextRequirement.Requirement.FromCollection != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetFromCollection(item.AutoEquipContextRequirement.Requirement.FromCollection);
				}
				if (item.AutoEquipContextRequirement.Requirement.DistanceFromLot != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetDistanceFromLot(item.AutoEquipContextRequirement.Requirement.DistanceFromLot);
				}
				if (item.AutoEquipContextRequirement.Requirement.WithCurrentGroup)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetWithCurrentGroup(item.AutoEquipContextRequirement.Requirement.WithCurrentGroup);
				}
				if (item.AutoEquipContextRequirement.Requirement.WithAnyCharacter)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.Requirement.SetWithAnyCharacter(item.AutoEquipContextRequirement.Requirement.WithAnyCharacter);
				}
			}
			if (item.AutoEquipContextRequirement.IgnoringSelf)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetIgnoringSelf(item.AutoEquipContextRequirement.IgnoringSelf);
			}
			if (item.AutoEquipContextRequirement.OneSideOfPairMustBeInHousehold)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOneSideOfPairMustBeInHousehold(item.AutoEquipContextRequirement.OneSideOfPairMustBeInHousehold);
			}
			if (item.AutoEquipContextRequirement.RecentAction != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRecentAction(item.AutoEquipContextRequirement.RecentAction);
			}
			if (item.AutoEquipContextRequirement.RecentActions != null)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RecentActions_SetArraySize(item.AutoEquipContextRequirement.RecentActions.Length);
				for (int num9 = 0; num9 < item.AutoEquipContextRequirement.RecentActions.Length; num9++)
				{
					UlongAndGuid ulongAndGuid7 = item.AutoEquipContextRequirement.RecentActions[num9];
					ulong gUID14 = ulongAndGuid7.GUID;
					if (ulongAndGuid7.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RecentActions_GetArrayElement(num9, gUID14).SetGUID(ulongAndGuid7.GUID);
					}
					if (ulongAndGuid7.Value != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RecentActions_GetArrayElement(num9, gUID14).SetValue(ulongAndGuid7.Value);
					}
				}
			}
			if (item.AutoEquipContextRequirement.RelationshipLabel != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRelationshipLabel(item.AutoEquipContextRequirement.RelationshipLabel);
			}
			if (item.AutoEquipContextRequirement.RelationshipLabelUseEquivalences)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRelationshipLabelUseEquivalences(item.AutoEquipContextRequirement.RelationshipLabelUseEquivalences);
			}
			if (item.AutoEquipContextRequirement.WithRelationshipLabel != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetWithRelationshipLabel(item.AutoEquipContextRequirement.WithRelationshipLabel);
			}
			if (item.AutoEquipContextRequirement.OtherCharacterMustBeInHousehold)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOtherCharacterMustBeInHousehold(item.AutoEquipContextRequirement.OtherCharacterMustBeInHousehold);
			}
			if (item.AutoEquipContextRequirement.OtherCharacterMustNotBeInHousehold)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOtherCharacterMustNotBeInHousehold(item.AutoEquipContextRequirement.OtherCharacterMustNotBeInHousehold);
			}
			if (item.AutoEquipContextRequirement.MustHaveAtLeastOneOfTheseLabels != null)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MustHaveAtLeastOneOfTheseLabels_SetArraySize(item.AutoEquipContextRequirement.MustHaveAtLeastOneOfTheseLabels.Length);
				for (int num10 = 0; num10 < item.AutoEquipContextRequirement.MustHaveAtLeastOneOfTheseLabels.Length; num10++)
				{
					UlongAndGuid ulongAndGuid8 = item.AutoEquipContextRequirement.MustHaveAtLeastOneOfTheseLabels[num10];
					ulong gUID15 = ulongAndGuid8.GUID;
					if (ulongAndGuid8.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num10, gUID15).SetGUID(ulongAndGuid8.GUID);
					}
					if (ulongAndGuid8.Value != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MustHaveAtLeastOneOfTheseLabels_GetArrayElement(num10, gUID15).SetValue(ulongAndGuid8.Value);
					}
				}
			}
			if (item.AutoEquipContextRequirement.Skill != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSkill(item.AutoEquipContextRequirement.Skill);
			}
			if (item.AutoEquipContextRequirement.ItemSkinType != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetItemSkinType(item.AutoEquipContextRequirement.ItemSkinType);
			}
			if (item.AutoEquipContextRequirement.SkinSkillRequirementProperty != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSkinSkillRequirementProperty(item.AutoEquipContextRequirement.SkinSkillRequirementProperty);
			}
			if (item.AutoEquipContextRequirement.InteractionSkin != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetInteractionSkin(item.AutoEquipContextRequirement.InteractionSkin);
			}
			if (item.AutoEquipContextRequirement.IgnoreKnowledgeSkills)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetIgnoreKnowledgeSkills(item.AutoEquipContextRequirement.IgnoreKnowledgeSkills);
			}
			if (item.AutoEquipContextRequirement.WithLevelRequirement)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetWithLevelRequirement(item.AutoEquipContextRequirement.WithLevelRequirement);
			}
			if (item.AutoEquipContextRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSkillLevelingRequirementRule(item.AutoEquipContextRequirement.SkillLevelingRequirementRule);
			}
			if (item.AutoEquipContextRequirement.SkillLevelingRequirementValue != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSkillLevelingRequirementValue(item.AutoEquipContextRequirement.SkillLevelingRequirementValue);
			}
			if (item.AutoEquipContextRequirement.Want != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetWant(item.AutoEquipContextRequirement.Want);
			}
			if (item.AutoEquipContextRequirement.Aura != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetAura(item.AutoEquipContextRequirement.Aura);
			}
			if (item.AutoEquipContextRequirement.Occupation != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOccupation(item.AutoEquipContextRequirement.Occupation);
			}
			if (item.AutoEquipContextRequirement.OccupationType != SchoolJobTypes.Job)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOccupationType(item.AutoEquipContextRequirement.OccupationType);
			}
			if (item.AutoEquipContextRequirement.OccupationUnlockable != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOccupationUnlockable(item.AutoEquipContextRequirement.OccupationUnlockable);
			}
			if (item.AutoEquipContextRequirement.IsUnlockableFromPresentOccupation)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetIsUnlockableFromPresentOccupation(item.AutoEquipContextRequirement.IsUnlockableFromPresentOccupation);
			}
			if (item.AutoEquipContextRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOccupationFrom(item.AutoEquipContextRequirement.OccupationFrom);
			}
			if (item.AutoEquipContextRequirement.MinLevel != 0)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetMinLevel(item.AutoEquipContextRequirement.MinLevel);
			}
			if (item.AutoEquipContextRequirement.CompanyTag != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCompanyTag(item.AutoEquipContextRequirement.CompanyTag);
			}
			if (item.AutoEquipContextRequirement.Company != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCompany(item.AutoEquipContextRequirement.Company);
			}
			if (item.AutoEquipContextRequirement.Domain != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetDomain(item.AutoEquipContextRequirement.Domain);
			}
			if (item.AutoEquipContextRequirement.Interaction != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetInteraction(item.AutoEquipContextRequirement.Interaction);
			}
			if (item.AutoEquipContextRequirement.MultipleInteractions != null)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleInteractions_SetArraySize(item.AutoEquipContextRequirement.MultipleInteractions.Length);
				for (int num11 = 0; num11 < item.AutoEquipContextRequirement.MultipleInteractions.Length; num11++)
				{
					UlongAndGuid ulongAndGuid9 = item.AutoEquipContextRequirement.MultipleInteractions[num11];
					ulong gUID16 = ulongAndGuid9.GUID;
					if (ulongAndGuid9.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleInteractions_GetArrayElement(num11, gUID16).SetGUID(ulongAndGuid9.GUID);
					}
					if (ulongAndGuid9.Value != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.MultipleInteractions_GetArrayElement(num11, gUID16).SetValue(ulongAndGuid9.Value);
					}
				}
			}
			if (item.AutoEquipContextRequirement.InteractionGroup != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetInteractionGroup(item.AutoEquipContextRequirement.InteractionGroup);
			}
			if (item.AutoEquipContextRequirement.InteractionGroupToIgnore != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetInteractionGroupToIgnore(item.AutoEquipContextRequirement.InteractionGroupToIgnore);
			}
			if (item.AutoEquipContextRequirement.ItemState != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetItemState(item.AutoEquipContextRequirement.ItemState);
			}
			if (item.AutoEquipContextRequirement.PersonalityTrait != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetPersonalityTrait(item.AutoEquipContextRequirement.PersonalityTrait);
			}
			if (item.AutoEquipContextRequirement.OtherPersonalityTrait != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOtherPersonalityTrait(item.AutoEquipContextRequirement.OtherPersonalityTrait);
			}
			if (item.AutoEquipContextRequirement.PersonalityTraitCategory != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetPersonalityTraitCategory(item.AutoEquipContextRequirement.PersonalityTraitCategory);
			}
			if (item.AutoEquipContextRequirement.LotType != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetLotType(item.AutoEquipContextRequirement.LotType);
			}
			if (item.AutoEquipContextRequirement.IsLotTypeForbidden)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetIsLotTypeForbidden(item.AutoEquipContextRequirement.IsLotTypeForbidden);
			}
			if (item.AutoEquipContextRequirement.Need != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetNeed(item.AutoEquipContextRequirement.Need);
			}
			if (item.AutoEquipContextRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRandomSeedType(item.AutoEquipContextRequirement.RandomSeedType);
			}
			if (item.AutoEquipContextRequirement.ValueFrom != 0)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetValueFrom(item.AutoEquipContextRequirement.ValueFrom);
			}
			if (item.AutoEquipContextRequirement.NumberOfSkillsToHaveLeveled != 0)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetNumberOfSkillsToHaveLeveled(item.AutoEquipContextRequirement.NumberOfSkillsToHaveLeveled);
			}
			if (item.AutoEquipContextRequirement.Emotion != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetEmotion(item.AutoEquipContextRequirement.Emotion);
			}
			if (item.AutoEquipContextRequirement.PositiveEmotion)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetPositiveEmotion(item.AutoEquipContextRequirement.PositiveEmotion);
			}
			if (item.AutoEquipContextRequirement.BrainLogicGUID != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetBrainLogicGUID(item.AutoEquipContextRequirement.BrainLogicGUID);
			}
			if (item.AutoEquipContextRequirement.EmotionsInControl != EmotionsInControl.None)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetEmotionsInControl(item.AutoEquipContextRequirement.EmotionsInControl);
			}
			if (item.AutoEquipContextRequirement.StatusEffectsToIgnore != null)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.StatusEffectsToIgnore_SetArraySize(item.AutoEquipContextRequirement.StatusEffectsToIgnore.Length);
				for (int num12 = 0; num12 < item.AutoEquipContextRequirement.StatusEffectsToIgnore.Length; num12++)
				{
					UlongAndGuid ulongAndGuid10 = item.AutoEquipContextRequirement.StatusEffectsToIgnore[num12];
					ulong gUID17 = ulongAndGuid10.GUID;
					if (ulongAndGuid10.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.StatusEffectsToIgnore_GetArrayElement(num12, gUID17).SetGUID(ulongAndGuid10.GUID);
					}
					if (ulongAndGuid10.Value != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.StatusEffectsToIgnore_GetArrayElement(num12, gUID17).SetValue(ulongAndGuid10.Value);
					}
				}
			}
			if (item.AutoEquipContextRequirement.BodySlider != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetBodySlider(item.AutoEquipContextRequirement.BodySlider);
			}
			if (item.AutoEquipContextRequirement.TogetherCard != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTogetherCard(item.AutoEquipContextRequirement.TogetherCard);
			}
			if (item.AutoEquipContextRequirement.TogetherCardCategory != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTogetherCardCategory(item.AutoEquipContextRequirement.TogetherCardCategory);
			}
			if (item.AutoEquipContextRequirement.CheckLevelValue)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCheckLevelValue(item.AutoEquipContextRequirement.CheckLevelValue);
			}
			if (item.AutoEquipContextRequirement.Rule != ComparaisonOperator.LessThan)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRule(item.AutoEquipContextRequirement.Rule);
			}
			if (item.AutoEquipContextRequirement.Value != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetValue(item.AutoEquipContextRequirement.Value);
			}
			if (item.AutoEquipContextRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetNumberOfItemsRule(item.AutoEquipContextRequirement.NumberOfItemsRule);
			}
			if (item.AutoEquipContextRequirement.NumberOfItemsValue != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetNumberOfItemsValue(item.AutoEquipContextRequirement.NumberOfItemsValue);
			}
			if (item.AutoEquipContextRequirement.MinutesValue != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetMinutesValue(item.AutoEquipContextRequirement.MinutesValue);
			}
			if (item.AutoEquipContextRequirement.TimeOfDayMinimum != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTimeOfDayMinimum(item.AutoEquipContextRequirement.TimeOfDayMinimum);
			}
			if (item.AutoEquipContextRequirement.TimeOfDayMaximum != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTimeOfDayMaximum(item.AutoEquipContextRequirement.TimeOfDayMaximum);
			}
			if (item.AutoEquipContextRequirement.MemoryType != MemoryLogType.Action)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetMemoryType(item.AutoEquipContextRequirement.MemoryType);
			}
			if (item.AutoEquipContextRequirement.Interval != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetInterval(item.AutoEquipContextRequirement.Interval);
			}
			if (item.AutoEquipContextRequirement.CheckInside)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCheckInside(item.AutoEquipContextRequirement.CheckInside);
			}
			if (item.AutoEquipContextRequirement.TargettingSpecificItemTag)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTargettingSpecificItemTag(item.AutoEquipContextRequirement.TargettingSpecificItemTag);
			}
			if (item.AutoEquipContextRequirement.CatalogueItem != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCatalogueItem(item.AutoEquipContextRequirement.CatalogueItem);
			}
			if (item.AutoEquipContextRequirement.CatalogueItemTag != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCatalogueItemTag(item.AutoEquipContextRequirement.CatalogueItemTag);
			}
			if (item.AutoEquipContextRequirement.TargettingSpecificItemSkin)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTargettingSpecificItemSkin(item.AutoEquipContextRequirement.TargettingSpecificItemSkin);
			}
			if (item.AutoEquipContextRequirement.ItemSkin != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetItemSkin(item.AutoEquipContextRequirement.ItemSkin);
			}
			if (item.AutoEquipContextRequirement.ItemSkins != null)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.ItemSkins_SetArraySize(item.AutoEquipContextRequirement.ItemSkins.Length);
				for (int num13 = 0; num13 < item.AutoEquipContextRequirement.ItemSkins.Length; num13++)
				{
					UlongAndGuid ulongAndGuid11 = item.AutoEquipContextRequirement.ItemSkins[num13];
					ulong gUID18 = ulongAndGuid11.GUID;
					if (ulongAndGuid11.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.ItemSkins_GetArrayElement(num13, gUID18).SetGUID(ulongAndGuid11.GUID);
					}
					if (ulongAndGuid11.Value != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.ItemSkins_GetArrayElement(num13, gUID18).SetValue(ulongAndGuid11.Value);
					}
				}
			}
			if (item.AutoEquipContextRequirement.TargettingSpecificItemSkinProperty)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTargettingSpecificItemSkinProperty(item.AutoEquipContextRequirement.TargettingSpecificItemSkinProperty);
			}
			if (item.AutoEquipContextRequirement.SkinPropertyTag != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSkinPropertyTag(item.AutoEquipContextRequirement.SkinPropertyTag);
			}
			if (item.AutoEquipContextRequirement.Price != 0)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetPrice(item.AutoEquipContextRequirement.Price);
			}
			if (item.AutoEquipContextRequirement.Equipment != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetEquipment(item.AutoEquipContextRequirement.Equipment);
			}
			if (item.AutoEquipContextRequirement.EquipmentTag != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetEquipmentTag(item.AutoEquipContextRequirement.EquipmentTag);
			}
			if (item.AutoEquipContextRequirement.NewspaperArticle != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetNewspaperArticle(item.AutoEquipContextRequirement.NewspaperArticle);
			}
			if (item.AutoEquipContextRequirement.NumberOfIssuesSinceLastPublished != 0)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetNumberOfIssuesSinceLastPublished(item.AutoEquipContextRequirement.NumberOfIssuesSinceLastPublished);
			}
			if (item.AutoEquipContextRequirement.TimePeriodSinceInMinutes != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTimePeriodSinceInMinutes(item.AutoEquipContextRequirement.TimePeriodSinceInMinutes);
			}
			if (item.AutoEquipContextRequirement.OnlyCheckActiveOccupations)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOnlyCheckActiveOccupations(item.AutoEquipContextRequirement.OnlyCheckActiveOccupations);
			}
			if (item.AutoEquipContextRequirement.WithOccupationRequirements != null)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_SetArraySize(item.AutoEquipContextRequirement.WithOccupationRequirements.Length);
				for (int num14 = 0; num14 < item.AutoEquipContextRequirement.WithOccupationRequirements.Length; num14++)
				{
					ContextRequirement contextRequirement2 = item.AutoEquipContextRequirement.WithOccupationRequirements[num14];
					ulong gUID19 = contextRequirement2.GUID;
					if (contextRequirement2.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetGUID(contextRequirement2.GUID);
					}
					if (contextRequirement2.Type != ContextRequirementType.Undefined)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetType(contextRequirement2.Type);
					}
					if (contextRequirement2.IgnoringSelf)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetIgnoringSelf(contextRequirement2.IgnoringSelf);
					}
					if (contextRequirement2.OneSideOfPairMustBeInHousehold)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOneSideOfPairMustBeInHousehold(contextRequirement2.OneSideOfPairMustBeInHousehold);
					}
					if (contextRequirement2.RecentAction != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRecentAction(contextRequirement2.RecentAction);
					}
					if (contextRequirement2.RelationshipLabel != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRelationshipLabel(contextRequirement2.RelationshipLabel);
					}
					if (contextRequirement2.RelationshipLabelUseEquivalences)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRelationshipLabelUseEquivalences(contextRequirement2.RelationshipLabelUseEquivalences);
					}
					if (contextRequirement2.WithRelationshipLabel != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetWithRelationshipLabel(contextRequirement2.WithRelationshipLabel);
					}
					if (contextRequirement2.OtherCharacterMustBeInHousehold)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOtherCharacterMustBeInHousehold(contextRequirement2.OtherCharacterMustBeInHousehold);
					}
					if (contextRequirement2.OtherCharacterMustNotBeInHousehold)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOtherCharacterMustNotBeInHousehold(contextRequirement2.OtherCharacterMustNotBeInHousehold);
					}
					if (contextRequirement2.Skill != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSkill(contextRequirement2.Skill);
					}
					if (contextRequirement2.ItemSkinType != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetItemSkinType(contextRequirement2.ItemSkinType);
					}
					if (contextRequirement2.SkinSkillRequirementProperty != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSkinSkillRequirementProperty(contextRequirement2.SkinSkillRequirementProperty);
					}
					if (contextRequirement2.InteractionSkin != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetInteractionSkin(contextRequirement2.InteractionSkin);
					}
					if (contextRequirement2.IgnoreKnowledgeSkills)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetIgnoreKnowledgeSkills(contextRequirement2.IgnoreKnowledgeSkills);
					}
					if (contextRequirement2.WithLevelRequirement)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetWithLevelRequirement(contextRequirement2.WithLevelRequirement);
					}
					if (contextRequirement2.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSkillLevelingRequirementRule(contextRequirement2.SkillLevelingRequirementRule);
					}
					if (contextRequirement2.SkillLevelingRequirementValue != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSkillLevelingRequirementValue(contextRequirement2.SkillLevelingRequirementValue);
					}
					if (contextRequirement2.Want != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetWant(contextRequirement2.Want);
					}
					if (contextRequirement2.Aura != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetAura(contextRequirement2.Aura);
					}
					if (contextRequirement2.Occupation != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOccupation(contextRequirement2.Occupation);
					}
					if (contextRequirement2.OccupationType != SchoolJobTypes.Job)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOccupationType(contextRequirement2.OccupationType);
					}
					if (contextRequirement2.OccupationUnlockable != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOccupationUnlockable(contextRequirement2.OccupationUnlockable);
					}
					if (contextRequirement2.IsUnlockableFromPresentOccupation)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetIsUnlockableFromPresentOccupation(contextRequirement2.IsUnlockableFromPresentOccupation);
					}
					if (contextRequirement2.OccupationFrom != OccupationFrom.AnyActiveOccupation)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOccupationFrom(contextRequirement2.OccupationFrom);
					}
					if (contextRequirement2.MinLevel != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetMinLevel(contextRequirement2.MinLevel);
					}
					if (contextRequirement2.CompanyTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCompanyTag(contextRequirement2.CompanyTag);
					}
					if (contextRequirement2.Company != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCompany(contextRequirement2.Company);
					}
					if (contextRequirement2.Domain != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetDomain(contextRequirement2.Domain);
					}
					if (contextRequirement2.Interaction != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetInteraction(contextRequirement2.Interaction);
					}
					if (contextRequirement2.InteractionGroup != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetInteractionGroup(contextRequirement2.InteractionGroup);
					}
					if (contextRequirement2.InteractionGroupToIgnore != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetInteractionGroupToIgnore(contextRequirement2.InteractionGroupToIgnore);
					}
					if (contextRequirement2.ItemState != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetItemState(contextRequirement2.ItemState);
					}
					if (contextRequirement2.PersonalityTrait != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetPersonalityTrait(contextRequirement2.PersonalityTrait);
					}
					if (contextRequirement2.OtherPersonalityTrait != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOtherPersonalityTrait(contextRequirement2.OtherPersonalityTrait);
					}
					if (contextRequirement2.PersonalityTraitCategory != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetPersonalityTraitCategory(contextRequirement2.PersonalityTraitCategory);
					}
					if (contextRequirement2.LotType != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetLotType(contextRequirement2.LotType);
					}
					if (contextRequirement2.IsLotTypeForbidden)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetIsLotTypeForbidden(contextRequirement2.IsLotTypeForbidden);
					}
					if (contextRequirement2.Need != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetNeed(contextRequirement2.Need);
					}
					if (contextRequirement2.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRandomSeedType(contextRequirement2.RandomSeedType);
					}
					if (contextRequirement2.ValueFrom != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetValueFrom(contextRequirement2.ValueFrom);
					}
					if (contextRequirement2.NumberOfSkillsToHaveLeveled != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetNumberOfSkillsToHaveLeveled(contextRequirement2.NumberOfSkillsToHaveLeveled);
					}
					if (contextRequirement2.Emotion != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetEmotion(contextRequirement2.Emotion);
					}
					if (contextRequirement2.PositiveEmotion)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetPositiveEmotion(contextRequirement2.PositiveEmotion);
					}
					if (contextRequirement2.BrainLogicGUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetBrainLogicGUID(contextRequirement2.BrainLogicGUID);
					}
					if (contextRequirement2.EmotionsInControl != EmotionsInControl.None)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetEmotionsInControl(contextRequirement2.EmotionsInControl);
					}
					if (contextRequirement2.BodySlider != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetBodySlider(contextRequirement2.BodySlider);
					}
					if (contextRequirement2.TogetherCard != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTogetherCard(contextRequirement2.TogetherCard);
					}
					if (contextRequirement2.TogetherCardCategory != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTogetherCardCategory(contextRequirement2.TogetherCardCategory);
					}
					if (contextRequirement2.CheckLevelValue)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCheckLevelValue(contextRequirement2.CheckLevelValue);
					}
					if (contextRequirement2.Rule != ComparaisonOperator.LessThan)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRule(contextRequirement2.Rule);
					}
					if (contextRequirement2.Value != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetValue(contextRequirement2.Value);
					}
					if (contextRequirement2.NumberOfItemsRule != ComparaisonOperator.LessThan)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetNumberOfItemsRule(contextRequirement2.NumberOfItemsRule);
					}
					if (contextRequirement2.NumberOfItemsValue != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetNumberOfItemsValue(contextRequirement2.NumberOfItemsValue);
					}
					if (contextRequirement2.MinutesValue != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetMinutesValue(contextRequirement2.MinutesValue);
					}
					if (contextRequirement2.TimeOfDayMinimum != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTimeOfDayMinimum(contextRequirement2.TimeOfDayMinimum);
					}
					if (contextRequirement2.TimeOfDayMaximum != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTimeOfDayMaximum(contextRequirement2.TimeOfDayMaximum);
					}
					if (contextRequirement2.MemoryType != MemoryLogType.Action)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetMemoryType(contextRequirement2.MemoryType);
					}
					if (contextRequirement2.Interval != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetInterval(contextRequirement2.Interval);
					}
					if (contextRequirement2.CheckInside)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCheckInside(contextRequirement2.CheckInside);
					}
					if (contextRequirement2.TargettingSpecificItemTag)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTargettingSpecificItemTag(contextRequirement2.TargettingSpecificItemTag);
					}
					if (contextRequirement2.CatalogueItem != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCatalogueItem(contextRequirement2.CatalogueItem);
					}
					if (contextRequirement2.CatalogueItemTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCatalogueItemTag(contextRequirement2.CatalogueItemTag);
					}
					if (contextRequirement2.TargettingSpecificItemSkin)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTargettingSpecificItemSkin(contextRequirement2.TargettingSpecificItemSkin);
					}
					if (contextRequirement2.ItemSkin != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetItemSkin(contextRequirement2.ItemSkin);
					}
					if (contextRequirement2.TargettingSpecificItemSkinProperty)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTargettingSpecificItemSkinProperty(contextRequirement2.TargettingSpecificItemSkinProperty);
					}
					if (contextRequirement2.SkinPropertyTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSkinPropertyTag(contextRequirement2.SkinPropertyTag);
					}
					if (contextRequirement2.Price != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetPrice(contextRequirement2.Price);
					}
					if (contextRequirement2.Equipment != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetEquipment(contextRequirement2.Equipment);
					}
					if (contextRequirement2.EquipmentTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetEquipmentTag(contextRequirement2.EquipmentTag);
					}
					if (contextRequirement2.NewspaperArticle != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetNewspaperArticle(contextRequirement2.NewspaperArticle);
					}
					if (contextRequirement2.NumberOfIssuesSinceLastPublished != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetNumberOfIssuesSinceLastPublished(contextRequirement2.NumberOfIssuesSinceLastPublished);
					}
					if (contextRequirement2.TimePeriodSinceInMinutes != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTimePeriodSinceInMinutes(contextRequirement2.TimePeriodSinceInMinutes);
					}
					if (contextRequirement2.OnlyCheckActiveOccupations)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOnlyCheckActiveOccupations(contextRequirement2.OnlyCheckActiveOccupations);
					}
					if (contextRequirement2.KnownInformation != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetKnownInformation(contextRequirement2.KnownInformation);
					}
					if (contextRequirement2.Letter != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetLetter(contextRequirement2.Letter);
					}
					if (contextRequirement2.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSocialActivityCharacterState(contextRequirement2.SocialActivityCharacterState);
					}
					if (contextRequirement2.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSocialClusterCharacterStatus(contextRequirement2.SocialClusterCharacterStatus);
					}
					if (contextRequirement2.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSocialClusterStatus(contextRequirement2.SocialClusterStatus);
					}
					if (contextRequirement2.Secret != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSecret(contextRequirement2.Secret);
					}
					if (contextRequirement2.StatusEffect != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetStatusEffect(contextRequirement2.StatusEffect);
					}
					if (contextRequirement2.OutcomeType != OutcomeType.None)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetOutcomeType(contextRequirement2.OutcomeType);
					}
					if (contextRequirement2.ItemTarget != ItemTargetType.ClickedItem)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetItemTarget(contextRequirement2.ItemTarget);
					}
					if (contextRequirement2.Goal != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetGoal(contextRequirement2.Goal);
					}
					if (contextRequirement2.CheckForAnyCharacterInHousehold)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCheckForAnyCharacterInHousehold(contextRequirement2.CheckForAnyCharacterInHousehold);
					}
					if (contextRequirement2.Score != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetScore(contextRequirement2.Score);
					}
					if (contextRequirement2.MaximumScoreValue != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetMaximumScoreValue(contextRequirement2.MaximumScoreValue);
					}
					if (contextRequirement2.CharacterRequirement != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCharacterRequirement(contextRequirement2.CharacterRequirement);
					}
					if (contextRequirement2.ModelType != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetModelType(contextRequirement2.ModelType);
					}
					if (contextRequirement2.LocatorTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetLocatorTag(contextRequirement2.LocatorTag);
					}
					if (contextRequirement2.LifeStage != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetLifeStage(contextRequirement2.LifeStage);
					}
					if (contextRequirement2.EmotionToIgnore != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetEmotionToIgnore(contextRequirement2.EmotionToIgnore);
					}
					if (contextRequirement2.Days != ScheduleDaysOfWeek.None)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetDays(contextRequirement2.Days);
					}
					if (contextRequirement2.SuccessRateBaseLevel != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSuccessRateBaseLevel(contextRequirement2.SuccessRateBaseLevel);
					}
					if (contextRequirement2.CharacterConversationRole != CharacterConversationRole.Talker)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCharacterConversationRole(contextRequirement2.CharacterConversationRole);
					}
					if (contextRequirement2.ConversationTag != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetConversationTag(contextRequirement2.ConversationTag);
					}
					if (contextRequirement2.CheckOnlyIdleCharacters)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCheckOnlyIdleCharacters(contextRequirement2.CheckOnlyIdleCharacters);
					}
					if (contextRequirement2.MustBeDifferentActions)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetMustBeDifferentActions(contextRequirement2.MustBeDifferentActions);
					}
					if (contextRequirement2.MultipleRequirementConditionType != ConditionEvaluation.All)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetMultipleRequirementConditionType(contextRequirement2.MultipleRequirementConditionType);
					}
					if (contextRequirement2.RandomValueMinIsDynamic)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRandomValueMinIsDynamic(contextRequirement2.RandomValueMinIsDynamic);
					}
					if (contextRequirement2.RandomValueMaxIsDynamic)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRandomValueMaxIsDynamic(contextRequirement2.RandomValueMaxIsDynamic);
					}
					if (contextRequirement2.RandomValueMin != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRandomValueMin(contextRequirement2.RandomValueMin);
					}
					if (contextRequirement2.RandomValueMax != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRandomValueMax(contextRequirement2.RandomValueMax);
					}
					if (contextRequirement2.RandomValueWeighted)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRandomValueWeighted(contextRequirement2.RandomValueWeighted);
					}
					if (contextRequirement2.RoundToInt)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetRoundToInt(contextRequirement2.RoundToInt);
					}
					if (contextRequirement2.TogetherCardMustSucceed)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTogetherCardMustSucceed(contextRequirement2.TogetherCardMustSucceed);
					}
					if (contextRequirement2.SpecialLot != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetSpecialLot(contextRequirement2.SpecialLot);
					}
					if (contextRequirement2.Gender != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetGender(contextRequirement2.Gender);
					}
					if (contextRequirement2.CommunityBundle != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCommunityBundle(contextRequirement2.CommunityBundle);
					}
					if (contextRequirement2.StorytellerBool != StorytellerBools.EatAtWork)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetStorytellerBool(contextRequirement2.StorytellerBool);
					}
					if (contextRequirement2.Level != 0)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetLevel(contextRequirement2.Level);
					}
					if (contextRequirement2.DoNotUseForTargetting)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetDoNotUseForTargetting(contextRequirement2.DoNotUseForTargetting);
					}
					if (contextRequirement2.TownAutonomyRule != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTownAutonomyRule(contextRequirement2.TownAutonomyRule);
					}
					if (contextRequirement2.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetTownAutonomyDestinationState(contextRequirement2.TownAutonomyDestinationState);
					}
					if (contextRequirement2.LotItemLayer != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetLotItemLayer(contextRequirement2.LotItemLayer);
					}
					if (contextRequirement2.FastTravelMethod != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetFastTravelMethod(contextRequirement2.FastTravelMethod);
					}
					if (contextRequirement2.ItemFinderRule != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetItemFinderRule(contextRequirement2.ItemFinderRule);
					}
					if (contextRequirement2.ItemSlotType != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetItemSlotType(contextRequirement2.ItemSlotType);
					}
					if (contextRequirement2.AllSlotMustBeAvailable)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetAllSlotMustBeAvailable(contextRequirement2.AllSlotMustBeAvailable);
					}
					if (contextRequirement2.CharacterGUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetCharacterGUID(contextRequirement2.CharacterGUID);
					}
					if (contextRequirement2.MustBeTrue)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetMustBeTrue(contextRequirement2.MustBeTrue);
					}
					if (contextRequirement2.ItemSpawnerGroup != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetItemSpawnerGroup(contextRequirement2.ItemSpawnerGroup);
					}
					if (contextRequirement2.FromCollection != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetFromCollection(contextRequirement2.FromCollection);
					}
					if (contextRequirement2.DistanceFromLot != 0f)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetDistanceFromLot(contextRequirement2.DistanceFromLot);
					}
					if (contextRequirement2.WithCurrentGroup)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetWithCurrentGroup(contextRequirement2.WithCurrentGroup);
					}
					if (contextRequirement2.WithAnyCharacter)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.WithOccupationRequirements_GetArrayElement(num14, gUID19).SetWithAnyCharacter(contextRequirement2.WithAnyCharacter);
					}
				}
			}
			if (item.AutoEquipContextRequirement.KnownInformation != 0)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetKnownInformation(item.AutoEquipContextRequirement.KnownInformation);
			}
			if (item.AutoEquipContextRequirement.Letter != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetLetter(item.AutoEquipContextRequirement.Letter);
			}
			if (item.AutoEquipContextRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSocialActivityCharacterState(item.AutoEquipContextRequirement.SocialActivityCharacterState);
			}
			if (item.AutoEquipContextRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSocialClusterCharacterStatus(item.AutoEquipContextRequirement.SocialClusterCharacterStatus);
			}
			if (item.AutoEquipContextRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSocialClusterStatus(item.AutoEquipContextRequirement.SocialClusterStatus);
			}
			if (item.AutoEquipContextRequirement.Secret != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSecret(item.AutoEquipContextRequirement.Secret);
			}
			if (item.AutoEquipContextRequirement.StatusEffect != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetStatusEffect(item.AutoEquipContextRequirement.StatusEffect);
			}
			if (item.AutoEquipContextRequirement.OutcomeType != OutcomeType.None)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetOutcomeType(item.AutoEquipContextRequirement.OutcomeType);
			}
			if (item.AutoEquipContextRequirement.ItemTarget != ItemTargetType.ClickedItem)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetItemTarget(item.AutoEquipContextRequirement.ItemTarget);
			}
			if (item.AutoEquipContextRequirement.Goal != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetGoal(item.AutoEquipContextRequirement.Goal);
			}
			if (item.AutoEquipContextRequirement.CheckForAnyCharacterInHousehold)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCheckForAnyCharacterInHousehold(item.AutoEquipContextRequirement.CheckForAnyCharacterInHousehold);
			}
			if (item.AutoEquipContextRequirement.Score != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetScore(item.AutoEquipContextRequirement.Score);
			}
			if (item.AutoEquipContextRequirement.MaximumScoreValue != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetMaximumScoreValue(item.AutoEquipContextRequirement.MaximumScoreValue);
			}
			if (item.AutoEquipContextRequirement.CharacterRequirement != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCharacterRequirement(item.AutoEquipContextRequirement.CharacterRequirement);
			}
			if (item.AutoEquipContextRequirement.ModelType != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetModelType(item.AutoEquipContextRequirement.ModelType);
			}
			if (item.AutoEquipContextRequirement.LocatorTag != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetLocatorTag(item.AutoEquipContextRequirement.LocatorTag);
			}
			if (item.AutoEquipContextRequirement.LifeStage != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetLifeStage(item.AutoEquipContextRequirement.LifeStage);
			}
			if (item.AutoEquipContextRequirement.EmotionToIgnore != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetEmotionToIgnore(item.AutoEquipContextRequirement.EmotionToIgnore);
			}
			if (item.AutoEquipContextRequirement.Days != ScheduleDaysOfWeek.None)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetDays(item.AutoEquipContextRequirement.Days);
			}
			if (item.AutoEquipContextRequirement.SuccessRateBaseLevel != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSuccessRateBaseLevel(item.AutoEquipContextRequirement.SuccessRateBaseLevel);
			}
			if (item.AutoEquipContextRequirement.SuccessRateModifiers != null)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SuccessRateModifiers_SetArraySize(item.AutoEquipContextRequirement.SuccessRateModifiers.Length);
				for (int num15 = 0; num15 < item.AutoEquipContextRequirement.SuccessRateModifiers.Length; num15++)
				{
					UlongAndGuid ulongAndGuid12 = item.AutoEquipContextRequirement.SuccessRateModifiers[num15];
					ulong gUID20 = ulongAndGuid12.GUID;
					if (ulongAndGuid12.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SuccessRateModifiers_GetArrayElement(num15, gUID20).SetGUID(ulongAndGuid12.GUID);
					}
					if (ulongAndGuid12.Value != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SuccessRateModifiers_GetArrayElement(num15, gUID20).SetValue(ulongAndGuid12.Value);
					}
				}
			}
			if (item.AutoEquipContextRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCharacterConversationRole(item.AutoEquipContextRequirement.CharacterConversationRole);
			}
			if (item.AutoEquipContextRequirement.ConversationTag != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetConversationTag(item.AutoEquipContextRequirement.ConversationTag);
			}
			if (item.AutoEquipContextRequirement.CheckOnlyIdleCharacters)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCheckOnlyIdleCharacters(item.AutoEquipContextRequirement.CheckOnlyIdleCharacters);
			}
			if (item.AutoEquipContextRequirement.MustBeDifferentActions)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetMustBeDifferentActions(item.AutoEquipContextRequirement.MustBeDifferentActions);
			}
			if (item.AutoEquipContextRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetMultipleRequirementConditionType(item.AutoEquipContextRequirement.MultipleRequirementConditionType);
			}
			if (item.AutoEquipContextRequirement.RandomValueMinIsDynamic)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRandomValueMinIsDynamic(item.AutoEquipContextRequirement.RandomValueMinIsDynamic);
			}
			if (item.AutoEquipContextRequirement.RandomValueMaxIsDynamic)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRandomValueMaxIsDynamic(item.AutoEquipContextRequirement.RandomValueMaxIsDynamic);
			}
			if (item.AutoEquipContextRequirement.RandomValueMin != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRandomValueMin(item.AutoEquipContextRequirement.RandomValueMin);
			}
			if (item.AutoEquipContextRequirement.RandomValueMax != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRandomValueMax(item.AutoEquipContextRequirement.RandomValueMax);
			}
			if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement != null)
			{
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetGUID(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.GUID);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Type != ContextRequirementType.Undefined)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Type);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.IgnoringSelf)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetIgnoringSelf(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.IgnoringSelf);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOneSideOfPairMustBeInHousehold(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OneSideOfPairMustBeInHousehold);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RecentAction != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRecentAction(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RecentAction);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RelationshipLabel != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRelationshipLabel(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RelationshipLabel);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRelationshipLabelUseEquivalences(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RelationshipLabelUseEquivalences);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetWithRelationshipLabel(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.WithRelationshipLabel);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOtherCharacterMustBeInHousehold(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustBeInHousehold);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OtherCharacterMustNotBeInHousehold);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Skill != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSkill(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Skill);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemSkinType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetItemSkinType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemSkinType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSkinSkillRequirementProperty(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SkinSkillRequirementProperty);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.InteractionSkin != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetInteractionSkin(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.InteractionSkin);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetIgnoreKnowledgeSkills(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.IgnoreKnowledgeSkills);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetWithLevelRequirement(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.WithLevelRequirement);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSkillLevelingRequirementRule(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementRule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSkillLevelingRequirementValue(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SkillLevelingRequirementValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Want != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetWant(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Want);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Aura != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetAura(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Aura);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Occupation != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOccupation(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Occupation);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOccupationType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OccupationType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOccupationUnlockable(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OccupationUnlockable);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetIsUnlockableFromPresentOccupation(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.IsUnlockableFromPresentOccupation);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOccupationFrom(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OccupationFrom);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MinLevel != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetMinLevel(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MinLevel);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CompanyTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCompanyTag(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CompanyTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Company != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCompany(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Company);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Domain != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetDomain(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Domain);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Interaction != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetInteraction(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Interaction);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.InteractionGroup != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetInteractionGroup(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.InteractionGroup);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetInteractionGroupToIgnore(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.InteractionGroupToIgnore);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemState != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetItemState(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemState);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.PersonalityTrait != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetPersonalityTrait(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.PersonalityTrait);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOtherPersonalityTrait(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OtherPersonalityTrait);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetPersonalityTraitCategory(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.PersonalityTraitCategory);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.LotType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetLotType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.LotType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetIsLotTypeForbidden(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.IsLotTypeForbidden);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Need != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetNeed(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Need);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRandomSeedType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomSeedType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ValueFrom != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetValueFrom(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ValueFrom);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetNumberOfSkillsToHaveLeveled(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NumberOfSkillsToHaveLeveled);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Emotion != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetEmotion(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Emotion);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.PositiveEmotion)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetPositiveEmotion(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.PositiveEmotion);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetBrainLogicGUID(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.BrainLogicGUID);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetEmotionsInControl(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.EmotionsInControl);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.BodySlider != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetBodySlider(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.BodySlider);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TogetherCard != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTogetherCard(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TogetherCard);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTogetherCardCategory(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TogetherCardCategory);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CheckLevelValue)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCheckLevelValue(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CheckLevelValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRule(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Rule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Value != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetValue(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Value);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetNumberOfItemsRule(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsRule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetNumberOfItemsValue(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NumberOfItemsValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MinutesValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetMinutesValue(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MinutesValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTimeOfDayMinimum(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMinimum);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTimeOfDayMaximum(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TimeOfDayMaximum);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MemoryType != MemoryLogType.Action)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetMemoryType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MemoryType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Interval != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetInterval(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Interval);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CheckInside)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCheckInside(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CheckInside);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTargettingSpecificItemTag(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CatalogueItem != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCatalogueItem(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CatalogueItem);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCatalogueItemTag(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CatalogueItemTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkin(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkin);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemSkin != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetItemSkin(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemSkin);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTargettingSpecificItemSkinProperty(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TargettingSpecificItemSkinProperty);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSkinPropertyTag(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SkinPropertyTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Price != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetPrice(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Price);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Equipment != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetEquipment(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Equipment);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.EquipmentTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetEquipmentTag(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.EquipmentTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NewspaperArticle != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetNewspaperArticle(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NewspaperArticle);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetNumberOfIssuesSinceLastPublished(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.NumberOfIssuesSinceLastPublished);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTimePeriodSinceInMinutes(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TimePeriodSinceInMinutes);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOnlyCheckActiveOccupations(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OnlyCheckActiveOccupations);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.KnownInformation != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetKnownInformation(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.KnownInformation);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Letter != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetLetter(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Letter);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSocialActivityCharacterState(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SocialActivityCharacterState);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSocialClusterCharacterStatus(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SocialClusterCharacterStatus);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSocialClusterStatus(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SocialClusterStatus);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Secret != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSecret(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Secret);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.StatusEffect != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetStatusEffect(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.StatusEffect);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OutcomeType != OutcomeType.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetOutcomeType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.OutcomeType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetItemTarget(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemTarget);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Goal != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetGoal(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Goal);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCheckForAnyCharacterInHousehold(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CheckForAnyCharacterInHousehold);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Score != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetScore(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Score);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetMaximumScoreValue(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MaximumScoreValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CharacterRequirement != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCharacterRequirement(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CharacterRequirement);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ModelType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetModelType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ModelType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.LocatorTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetLocatorTag(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.LocatorTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.LifeStage != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetLifeStage(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.LifeStage);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetEmotionToIgnore(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.EmotionToIgnore);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetDays(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Days);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSuccessRateBaseLevel(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SuccessRateBaseLevel);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCharacterConversationRole(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CharacterConversationRole);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ConversationTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetConversationTag(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ConversationTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCheckOnlyIdleCharacters(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CheckOnlyIdleCharacters);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetMustBeDifferentActions(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MustBeDifferentActions);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetMultipleRequirementConditionType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MultipleRequirementConditionType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRandomValueMinIsDynamic(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueMinIsDynamic);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRandomValueMaxIsDynamic(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueMaxIsDynamic);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueMin != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRandomValueMin(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueMin);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueMax != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRandomValueMax(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueMax);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRandomValueWeighted(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RandomValueWeighted);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RoundToInt)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetRoundToInt(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.RoundToInt);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTogetherCardMustSucceed(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TogetherCardMustSucceed);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SpecialLot != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetSpecialLot(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SpecialLot);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Gender != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetGender(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Gender);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CommunityBundle != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCommunityBundle(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CommunityBundle);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetStorytellerBool(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.StorytellerBool);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Level != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetLevel(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.Level);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetDoNotUseForTargetting(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.DoNotUseForTargetting);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTownAutonomyRule(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TownAutonomyRule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetTownAutonomyDestinationState(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.TownAutonomyDestinationState);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.LotItemLayer != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetLotItemLayer(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.LotItemLayer);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.FastTravelMethod != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetFastTravelMethod(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.FastTravelMethod);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemFinderRule != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetItemFinderRule(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemFinderRule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemSlotType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetItemSlotType(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemSlotType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetAllSlotMustBeAvailable(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.AllSlotMustBeAvailable);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CharacterGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetCharacterGUID(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.CharacterGUID);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MustBeTrue)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetMustBeTrue(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.MustBeTrue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetItemSpawnerGroup(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.ItemSpawnerGroup);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.FromCollection != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetFromCollection(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.FromCollection);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.DistanceFromLot != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetDistanceFromLot(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.DistanceFromLot);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetWithCurrentGroup(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.WithCurrentGroup);
				}
				if (item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMinDynamicRequirement.SetWithAnyCharacter(item.AutoEquipContextRequirement.RandomValueMinDynamicRequirement.WithAnyCharacter);
				}
			}
			if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement != null)
			{
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetGUID(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.GUID);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Type != ContextRequirementType.Undefined)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Type);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetIgnoringSelf(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.IgnoringSelf);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOneSideOfPairMustBeInHousehold(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OneSideOfPairMustBeInHousehold);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RecentAction != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRecentAction(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RecentAction);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRelationshipLabel(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabel);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRelationshipLabelUseEquivalences(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RelationshipLabelUseEquivalences);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetWithRelationshipLabel(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.WithRelationshipLabel);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOtherCharacterMustBeInHousehold(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustBeInHousehold);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOtherCharacterMustNotBeInHousehold(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OtherCharacterMustNotBeInHousehold);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Skill != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSkill(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Skill);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemSkinType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetItemSkinType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemSkinType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSkinSkillRequirementProperty(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SkinSkillRequirementProperty);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.InteractionSkin != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetInteractionSkin(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.InteractionSkin);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetIgnoreKnowledgeSkills(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.IgnoreKnowledgeSkills);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetWithLevelRequirement(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.WithLevelRequirement);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule != ComparaisonOperator.LessThan)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementRule(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementRule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSkillLevelingRequirementValue(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SkillLevelingRequirementValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Want != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetWant(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Want);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Aura != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetAura(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Aura);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Occupation != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOccupation(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Occupation);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OccupationType != SchoolJobTypes.Job)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOccupationType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OccupationType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOccupationUnlockable(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OccupationUnlockable);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetIsUnlockableFromPresentOccupation(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.IsUnlockableFromPresentOccupation);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OccupationFrom != OccupationFrom.AnyActiveOccupation)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOccupationFrom(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OccupationFrom);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MinLevel != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetMinLevel(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MinLevel);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CompanyTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCompanyTag(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CompanyTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Company != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCompany(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Company);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Domain != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetDomain(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Domain);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Interaction != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetInteraction(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Interaction);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.InteractionGroup != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetInteractionGroup(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.InteractionGroup);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetInteractionGroupToIgnore(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.InteractionGroupToIgnore);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemState != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetItemState(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemState);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetPersonalityTrait(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.PersonalityTrait);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOtherPersonalityTrait(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OtherPersonalityTrait);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetPersonalityTraitCategory(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.PersonalityTraitCategory);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.LotType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetLotType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.LotType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetIsLotTypeForbidden(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.IsLotTypeForbidden);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Need != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetNeed(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Need);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomSeedType != PickSeedType.DailyFixedCharacterBasedSeed)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRandomSeedType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomSeedType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ValueFrom != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetValueFrom(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ValueFrom);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetNumberOfSkillsToHaveLeveled(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NumberOfSkillsToHaveLeveled);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Emotion != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetEmotion(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Emotion);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetPositiveEmotion(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.PositiveEmotion);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetBrainLogicGUID(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.BrainLogicGUID);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl != EmotionsInControl.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetEmotionsInControl(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.EmotionsInControl);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.BodySlider != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetBodySlider(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.BodySlider);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TogetherCard != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTogetherCard(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TogetherCard);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTogetherCardCategory(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TogetherCardCategory);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCheckLevelValue(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CheckLevelValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Rule != ComparaisonOperator.LessThan)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRule(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Rule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Value != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetValue(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Value);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule != ComparaisonOperator.LessThan)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetNumberOfItemsRule(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsRule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetNumberOfItemsValue(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NumberOfItemsValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MinutesValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetMinutesValue(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MinutesValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTimeOfDayMinimum(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMinimum);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTimeOfDayMaximum(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TimeOfDayMaximum);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MemoryType != MemoryLogType.Action)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetMemoryType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MemoryType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Interval != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetInterval(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Interval);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CheckInside)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCheckInside(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CheckInside);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTargettingSpecificItemTag(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CatalogueItem != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCatalogueItem(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CatalogueItem);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCatalogueItemTag(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CatalogueItemTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkin(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkin);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemSkin != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetItemSkin(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemSkin);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTargettingSpecificItemSkinProperty(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TargettingSpecificItemSkinProperty);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSkinPropertyTag(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SkinPropertyTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Price != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetPrice(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Price);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Equipment != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetEquipment(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Equipment);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.EquipmentTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetEquipmentTag(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.EquipmentTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetNewspaperArticle(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NewspaperArticle);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetNumberOfIssuesSinceLastPublished(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.NumberOfIssuesSinceLastPublished);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTimePeriodSinceInMinutes(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TimePeriodSinceInMinutes);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOnlyCheckActiveOccupations(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OnlyCheckActiveOccupations);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.KnownInformation != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetKnownInformation(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.KnownInformation);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Letter != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetLetter(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Letter);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState != SocialGroupActivity.CharacterState.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSocialActivityCharacterState(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SocialActivityCharacterState);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSocialClusterCharacterStatus(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SocialClusterCharacterStatus);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus != SocialGroup.ClusterStatus.BeforeForming)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSocialClusterStatus(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SocialClusterStatus);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Secret != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSecret(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Secret);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.StatusEffect != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetStatusEffect(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.StatusEffect);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OutcomeType != OutcomeType.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetOutcomeType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.OutcomeType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemTarget != ItemTargetType.ClickedItem)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetItemTarget(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemTarget);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Goal != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetGoal(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Goal);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCheckForAnyCharacterInHousehold(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CheckForAnyCharacterInHousehold);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Score != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetScore(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Score);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetMaximumScoreValue(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MaximumScoreValue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCharacterRequirement(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CharacterRequirement);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ModelType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetModelType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ModelType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.LocatorTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetLocatorTag(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.LocatorTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.LifeStage != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetLifeStage(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.LifeStage);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetEmotionToIgnore(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.EmotionToIgnore);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Days != ScheduleDaysOfWeek.None)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetDays(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Days);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSuccessRateBaseLevel(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SuccessRateBaseLevel);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole != CharacterConversationRole.Talker)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCharacterConversationRole(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CharacterConversationRole);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ConversationTag != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetConversationTag(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ConversationTag);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCheckOnlyIdleCharacters(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CheckOnlyIdleCharacters);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetMustBeDifferentActions(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MustBeDifferentActions);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType != ConditionEvaluation.All)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetMultipleRequirementConditionType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MultipleRequirementConditionType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRandomValueMinIsDynamic(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueMinIsDynamic);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRandomValueMaxIsDynamic(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueMaxIsDynamic);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueMin != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRandomValueMin(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueMin);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueMax != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRandomValueMax(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueMax);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRandomValueWeighted(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RandomValueWeighted);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RoundToInt)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetRoundToInt(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.RoundToInt);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTogetherCardMustSucceed(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TogetherCardMustSucceed);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SpecialLot != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetSpecialLot(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SpecialLot);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Gender != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetGender(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Gender);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CommunityBundle != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCommunityBundle(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CommunityBundle);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.StorytellerBool != StorytellerBools.EatAtWork)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetStorytellerBool(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.StorytellerBool);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Level != 0)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetLevel(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.Level);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetDoNotUseForTargetting(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.DoNotUseForTargetting);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTownAutonomyRule(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyRule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetTownAutonomyDestinationState(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.TownAutonomyDestinationState);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.LotItemLayer != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetLotItemLayer(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.LotItemLayer);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetFastTravelMethod(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.FastTravelMethod);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetItemFinderRule(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemFinderRule);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemSlotType != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetItemSlotType(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemSlotType);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetAllSlotMustBeAvailable(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.AllSlotMustBeAvailable);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CharacterGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetCharacterGUID(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.CharacterGUID);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MustBeTrue)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetMustBeTrue(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.MustBeTrue);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetItemSpawnerGroup(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.ItemSpawnerGroup);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.FromCollection != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetFromCollection(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.FromCollection);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetDistanceFromLot(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.DistanceFromLot);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetWithCurrentGroup(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.WithCurrentGroup);
				}
				if (item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.SetWithAnyCharacter(item.AutoEquipContextRequirement.RandomValueMaxDynamicRequirement.WithAnyCharacter);
				}
			}
			if (item.AutoEquipContextRequirement.RandomValueWeighted)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRandomValueWeighted(item.AutoEquipContextRequirement.RandomValueWeighted);
			}
			if (item.AutoEquipContextRequirement.RoundToInt)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetRoundToInt(item.AutoEquipContextRequirement.RoundToInt);
			}
			if (item.AutoEquipContextRequirement.TogetherCardMustSucceed)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTogetherCardMustSucceed(item.AutoEquipContextRequirement.TogetherCardMustSucceed);
			}
			if (item.AutoEquipContextRequirement.SpecialLot != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetSpecialLot(item.AutoEquipContextRequirement.SpecialLot);
			}
			if (item.AutoEquipContextRequirement.Gender != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetGender(item.AutoEquipContextRequirement.Gender);
			}
			if (item.AutoEquipContextRequirement.AutonomyTags != null)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.AutonomyTags_SetArraySize(item.AutoEquipContextRequirement.AutonomyTags.Length);
				for (int num16 = 0; num16 < item.AutoEquipContextRequirement.AutonomyTags.Length; num16++)
				{
					UlongAndGuid ulongAndGuid13 = item.AutoEquipContextRequirement.AutonomyTags[num16];
					ulong gUID21 = ulongAndGuid13.GUID;
					if (ulongAndGuid13.GUID != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.AutonomyTags_GetArrayElement(num16, gUID21).SetGUID(ulongAndGuid13.GUID);
					}
					if (ulongAndGuid13.Value != 0L)
					{
						Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.AutonomyTags_GetArrayElement(num16, gUID21).SetValue(ulongAndGuid13.Value);
					}
				}
			}
			if (item.AutoEquipContextRequirement.CommunityBundle != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCommunityBundle(item.AutoEquipContextRequirement.CommunityBundle);
			}
			if (item.AutoEquipContextRequirement.StorytellerBool != StorytellerBools.EatAtWork)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetStorytellerBool(item.AutoEquipContextRequirement.StorytellerBool);
			}
			if (item.AutoEquipContextRequirement.Level != 0)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetLevel(item.AutoEquipContextRequirement.Level);
			}
			if (item.AutoEquipContextRequirement.DoNotUseForTargetting)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetDoNotUseForTargetting(item.AutoEquipContextRequirement.DoNotUseForTargetting);
			}
			if (item.AutoEquipContextRequirement.TownAutonomyRule != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTownAutonomyRule(item.AutoEquipContextRequirement.TownAutonomyRule);
			}
			if (item.AutoEquipContextRequirement.TownAutonomyDestinationState != TownAutonomyDestinationState.Idle)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetTownAutonomyDestinationState(item.AutoEquipContextRequirement.TownAutonomyDestinationState);
			}
			if (item.AutoEquipContextRequirement.LotItemLayer != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetLotItemLayer(item.AutoEquipContextRequirement.LotItemLayer);
			}
			if (item.AutoEquipContextRequirement.FastTravelMethod != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetFastTravelMethod(item.AutoEquipContextRequirement.FastTravelMethod);
			}
			if (item.AutoEquipContextRequirement.ItemFinderRule != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetItemFinderRule(item.AutoEquipContextRequirement.ItemFinderRule);
			}
			if (item.AutoEquipContextRequirement.ItemSlotType != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetItemSlotType(item.AutoEquipContextRequirement.ItemSlotType);
			}
			if (item.AutoEquipContextRequirement.AllSlotMustBeAvailable)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetAllSlotMustBeAvailable(item.AutoEquipContextRequirement.AllSlotMustBeAvailable);
			}
			if (item.AutoEquipContextRequirement.CharacterGUID != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetCharacterGUID(item.AutoEquipContextRequirement.CharacterGUID);
			}
			if (item.AutoEquipContextRequirement.MustBeTrue)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetMustBeTrue(item.AutoEquipContextRequirement.MustBeTrue);
			}
			if (item.AutoEquipContextRequirement.ItemSpawnerGroup != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetItemSpawnerGroup(item.AutoEquipContextRequirement.ItemSpawnerGroup);
			}
			if (item.AutoEquipContextRequirement.FromCollection != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetFromCollection(item.AutoEquipContextRequirement.FromCollection);
			}
			if (item.AutoEquipContextRequirement.DistanceFromLot != 0f)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetDistanceFromLot(item.AutoEquipContextRequirement.DistanceFromLot);
			}
			if (item.AutoEquipContextRequirement.WithCurrentGroup)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetWithCurrentGroup(item.AutoEquipContextRequirement.WithCurrentGroup);
			}
			if (item.AutoEquipContextRequirement.WithAnyCharacter)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).AutoEquipContextRequirement.SetWithAnyCharacter(item.AutoEquipContextRequirement.WithAnyCharacter);
			}
		}
		if (item.IsDecal)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetIsDecal(item.IsDecal);
		}
		if (item.DecalSectionData != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).DecalSectionData_SetArraySize(item.DecalSectionData.Length);
			for (int num17 = 0; num17 < item.DecalSectionData.Length; num17++)
			{
				EquipmentDecalSectionData equipmentDecalSectionData = item.DecalSectionData[num17];
				ulong gUID22 = equipmentDecalSectionData.GUID;
				if (equipmentDecalSectionData.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).DecalSectionData_GetArrayElement(num17, gUID22).SetGUID(equipmentDecalSectionData.GUID);
				}
				if (equipmentDecalSectionData.DecalSectionGUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).DecalSectionData_GetArrayElement(num17, gUID22).SetDecalSectionGUID(equipmentDecalSectionData.DecalSectionGUID);
				}
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).DecalSectionData_GetArrayElement(num17, gUID22).SetDefaultPosition(equipmentDecalSectionData.DefaultPosition);
				if (equipmentDecalSectionData.DefaultScale != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).DecalSectionData_GetArrayElement(num17, gUID22).SetDefaultScale(equipmentDecalSectionData.DefaultScale);
				}
				if (equipmentDecalSectionData.DefaultRotation != 0f)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).DecalSectionData_GetArrayElement(num17, gUID22).SetDefaultRotation(equipmentDecalSectionData.DefaultRotation);
				}
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).DecalSectionData_GetArrayElement(num17, gUID22).SetDefaultFlip(equipmentDecalSectionData.DefaultFlip);
			}
		}
		if (item.CharacterYOffset != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetCharacterYOffset(item.CharacterYOffset);
		}
		if (item.AlternateDeformationTextureMap != 0L)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SetAlternateDeformationTextureMap(item.AlternateDeformationTextureMap);
		}
		if (item.SecondaryPiecesOfEquipment != null)
		{
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SecondaryPiecesOfEquipment_SetArraySize(item.SecondaryPiecesOfEquipment.Length);
			for (int num18 = 0; num18 < item.SecondaryPiecesOfEquipment.Length; num18++)
			{
				UlongAndGuid ulongAndGuid14 = item.SecondaryPiecesOfEquipment[num18];
				ulong gUID23 = ulongAndGuid14.GUID;
				if (ulongAndGuid14.GUID != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SecondaryPiecesOfEquipment_GetArrayElement(num18, gUID23).SetGUID(ulongAndGuid14.GUID);
				}
				if (ulongAndGuid14.Value != 0L)
				{
					Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).SecondaryPiecesOfEquipment_GetArrayElement(num18, gUID23).SetValue(ulongAndGuid14.Value);
				}
			}
		}
		if (item.CompatibleWithAlternateZOrders == null)
		{
			return;
		}
		Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).CompatibleWithAlternateZOrders_SetArraySize(item.CompatibleWithAlternateZOrders.Length);
		for (int num19 = 0; num19 < item.CompatibleWithAlternateZOrders.Length; num19++)
		{
			UlongAndGuid ulongAndGuid15 = item.CompatibleWithAlternateZOrders[num19];
			ulong gUID24 = ulongAndGuid15.GUID;
			if (ulongAndGuid15.GUID != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).CompatibleWithAlternateZOrders_GetArrayElement(num19, gUID24).SetGUID(ulongAndGuid15.GUID);
			}
			if (ulongAndGuid15.Value != 0L)
			{
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(num, newGUID).CompatibleWithAlternateZOrders_GetArrayElement(num19, gUID24).SetValue(ulongAndGuid15.Value);
			}
		}
	}
}
