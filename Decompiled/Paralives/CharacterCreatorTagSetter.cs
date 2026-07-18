using Setting;

public class CharacterCreatorTagSetter : SetterAdHoc
{
	public CharacterCreatorTagSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetIsGlobal(bool isGlobal)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGlobal", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGlobal);
	}

	public void SetGlobalColorOverrideName(string globalColorOverrideName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalColorOverrideName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(globalColorOverrideName);
	}

	public void SetGlobalColorReferenceOverride(ulong globalColorReferenceOverride)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalColorReferenceOverride", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(globalColorReferenceOverride);
	}

	public void SetSwatchGroup(ulong swatchGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(swatchGroup);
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

	public void SetHasOverrideColors(bool hasOverrideColors)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasOverrideColors", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasOverrideColors);
	}

	public GlobalColorOverrideSetter GlobalColorOverrides_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalColorOverrides", typeof(GlobalColorOverride[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalColorOverrides", typeof(GlobalColorOverride), index, guid));
		return new GlobalColorOverrideSetter
		{
			Setter = Setter
		};
	}

	public void GlobalColorOverrides_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalColorOverrides", typeof(GlobalColorOverride[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void GlobalColorOverrides_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalColorOverrides", typeof(GlobalColorOverride[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultOpacityOverrideBasedOnSkinColor(bool defaultOpacityOverrideBasedOnSkinColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultOpacityOverrideBasedOnSkinColor", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(defaultOpacityOverrideBasedOnSkinColor);
	}

	public void SetDefaultOpacityOverrideForPaleSkinTone(float defaultOpacityOverrideForPaleSkinTone)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultOpacityOverrideForPaleSkinTone", typeof(float), -1, 0uL));
		Setter.SetFieldValue(defaultOpacityOverrideForPaleSkinTone);
	}

	public void SetDefaultOpacityOverrideForDarkSkinTone(float defaultOpacityOverrideForDarkSkinTone)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultOpacityOverrideForDarkSkinTone", typeof(float), -1, 0uL));
		Setter.SetFieldValue(defaultOpacityOverrideForDarkSkinTone);
	}

	public void SetColorThumbnailWithSkinTone(bool colorThumbnailWithSkinTone)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorThumbnailWithSkinTone", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(colorThumbnailWithSkinTone);
	}

	public UlongAndGuidSetter CharacterRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRequirements", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRequirements", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void CharacterRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRequirements", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void CharacterRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRequirements", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIcon(ulong icon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Icon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(icon);
	}

	public void SetCanOnlyEquipOneAtOnce(bool canOnlyEquipOneAtOnce)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanOnlyEquipOneAtOnce", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canOnlyEquipOneAtOnce);
	}

	public void SetCanOnlyEquipOneAtOnceConsiderParentTag(bool canOnlyEquipOneAtOnceConsiderParentTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanOnlyEquipOneAtOnceConsiderParentTag", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canOnlyEquipOneAtOnceConsiderParentTag);
	}

	public UlongAndGuidSetter CanOnlyEquipOneAtOnceExtraDependencies_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanOnlyEquipOneAtOnceExtraDependencies", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanOnlyEquipOneAtOnceExtraDependencies", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void CanOnlyEquipOneAtOnceExtraDependencies_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanOnlyEquipOneAtOnceExtraDependencies", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void CanOnlyEquipOneAtOnceExtraDependencies_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanOnlyEquipOneAtOnceExtraDependencies", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSavePresetActivation(bool savePresetActivation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SavePresetActivation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(savePresetActivation);
	}

	public UlongAndGuidSetter ChildrenTagsInCharacterCreatorUI_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildrenTagsInCharacterCreatorUI", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildrenTagsInCharacterCreatorUI", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ChildrenTagsInCharacterCreatorUI_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildrenTagsInCharacterCreatorUI", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ChildrenTagsInCharacterCreatorUI_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildrenTagsInCharacterCreatorUI", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetZoomRange(ulong zoomRange)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ZoomRange", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(zoomRange);
	}

	public void SetIsCloseZoom(bool isCloseZoom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsCloseZoom", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isCloseZoom);
	}

	public UlongAndGuidSetter HideOtherEquipmentsWhenOpened_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HideOtherEquipmentsWhenOpened", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HideOtherEquipmentsWhenOpened", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void HideOtherEquipmentsWhenOpened_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HideOtherEquipmentsWhenOpened", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void HideOtherEquipmentsWhenOpened_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HideOtherEquipmentsWhenOpened", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetAlwaysVisible(bool alwaysVisible)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlwaysVisible", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(alwaysVisible);
	}

	public void SetShowLimbSelection(bool showLimbSelection)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowLimbSelection", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showLimbSelection);
	}

	public void SetMatchByDefault(bool matchByDefault)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MatchByDefault", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(matchByDefault);
	}

	public void SetCanBeAutomaticallyRecoloredByTag(ulong canBeAutomaticallyRecoloredByTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanBeAutomaticallyRecoloredByTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(canBeAutomaticallyRecoloredByTag);
	}

	public void SetMustHaveOneEquiped(bool mustHaveOneEquiped)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustHaveOneEquiped", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(mustHaveOneEquiped);
	}

	public void SetAudioEquipmentCategory(AudioEquipmentCategory audioEquipmentCategory)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioEquipmentCategory", typeof(AudioEquipmentCategory), -1, 0uL));
		Setter.SetFieldValue(audioEquipmentCategory);
	}

	public void SetShowChildCategoryItems(bool showChildCategoryItems)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowChildCategoryItems", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showChildCategoryItems);
	}

	public void SetTagDecalSection(ulong tagDecalSection)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TagDecalSection", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(tagDecalSection);
	}

	public void SetAllowRandomization(bool allowRandomization)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AllowRandomization", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(allowRandomization);
	}

	public void SetIsEquippedPerOutfit(bool isEquippedPerOutfit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsEquippedPerOutfit", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isEquippedPerOutfit);
	}

	public void SetIgnoreForOutfitType(bool ignoreForOutfitType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreForOutfitType", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreForOutfitType);
	}

	public AnimationToPlayOnEquipSetter AnimationsToPlayOnEquip_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationsToPlayOnEquip", typeof(AnimationToPlayOnEquip[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationsToPlayOnEquip", typeof(AnimationToPlayOnEquip), index, guid));
		return new AnimationToPlayOnEquipSetter
		{
			Setter = Setter
		};
	}

	public void AnimationsToPlayOnEquip_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationsToPlayOnEquip", typeof(AnimationToPlayOnEquip[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AnimationsToPlayOnEquip_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationsToPlayOnEquip", typeof(AnimationToPlayOnEquip[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
