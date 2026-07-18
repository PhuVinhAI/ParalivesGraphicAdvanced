using System;
using Setting;

public class EquipmentItemSetter : SetterAdHoc
{
	public ShaderDefinerSetter StandaloneShader
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StandaloneShader", typeof(ShaderDefiner), -1, 0uL));
			return new ShaderDefinerSetter
			{
				Setter = Setter
			};
		}
	}

	public ShaderParametersSetter StandaloneShaderParameters
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StandaloneShaderParameters", typeof(ShaderParameters), -1, 0uL));
			return new ShaderParametersSetter
			{
				Setter = Setter
			};
		}
	}

	public ContextRequirementSetter AutoEquipContextRequirement
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipContextRequirement", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionDuplicate
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionDuplicate", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public EquipmentItemSetter Reset()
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

	public void SetCharacterModelGUID(ulong characterModelGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterModelGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterModelGUID);
	}

	public EquipmentMeshSetter Meshes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Meshes", typeof(EquipmentMesh[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Meshes", typeof(EquipmentMesh), index, guid));
		return new EquipmentMeshSetter
		{
			Setter = Setter
		};
	}

	public void Meshes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Meshes", typeof(EquipmentMesh[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Meshes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Meshes", typeof(EquipmentMesh[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public EquipmentTextureSetter Textures_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Textures", typeof(EquipmentTexture[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Textures", typeof(EquipmentTexture), index, guid));
		return new EquipmentTextureSetter
		{
			Setter = Setter
		};
	}

	public void Textures_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Textures", typeof(EquipmentTexture[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Textures_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Textures", typeof(EquipmentTexture[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIsStandalone(bool isStandalone)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsStandalone", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isStandalone);
	}

	public void SetVisibleInCatalog(bool visibleInCatalog)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VisibleInCatalog", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(visibleInCatalog);
	}

	public void SetTextureIconGUID(ulong textureIconGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextureIconGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(textureIconGUID);
	}

	public UlongAndGuidSetter Tags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void Tags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Tags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSwatchGroup(ulong swatchGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(swatchGroup);
	}

	public void SetDefaultSwatch(ulong defaultSwatch)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultSwatch", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(defaultSwatch);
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

	public UlongAndGuidSetter GeneticsTags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GeneticsTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GeneticsTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void GeneticsTags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GeneticsTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void GeneticsTags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GeneticsTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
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

	public void SetCanChangeOpacity(bool canChangeOpacity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CanChangeOpacity", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(canChangeOpacity);
	}

	public void SetDefaultOpacity(float defaultOpacity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultOpacity", typeof(float), -1, 0uL));
		Setter.SetFieldValue(defaultOpacity);
	}

	public void SetOpacityAttenuationRatio(float opacityAttenuationRatio)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OpacityAttenuationRatio", typeof(float), -1, 0uL));
		Setter.SetFieldValue(opacityAttenuationRatio);
	}

	public UlongAndGuidSetter EquipmentVariants_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentVariants", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentVariants", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void EquipmentVariants_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentVariants", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void EquipmentVariants_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentVariants", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetOverrideCharacterRequirementTag(bool overrideCharacterRequirementTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideCharacterRequirementTag", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideCharacterRequirementTag);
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

	public void SetAutoEquipWhenSlotIsEmpty(ulong autoEquipWhenSlotIsEmpty)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipWhenSlotIsEmpty", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(autoEquipWhenSlotIsEmpty);
	}

	public void SetAutoEquipIfTagIsEmpty(ulong autoEquipIfTagIsEmpty)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipIfTagIsEmpty", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(autoEquipIfTagIsEmpty);
	}

	public void SetAutoEquipRandomlyIfEmptyTag(bool autoEquipRandomlyIfEmptyTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipRandomlyIfEmptyTag", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(autoEquipRandomlyIfEmptyTag);
	}

	public void SetAutoEquipWhenLifeStageChangedIfTagIsEmpty(ulong autoEquipWhenLifeStageChangedIfTagIsEmpty)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipWhenLifeStageChangedIfTagIsEmpty", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(autoEquipWhenLifeStageChangedIfTagIsEmpty);
	}

	public void SetAutoEquipRandomlyWhenLifeStageChangedIfEmptyTag(bool autoEquipRandomlyWhenLifeStageChangedIfEmptyTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipRandomlyWhenLifeStageChangedIfEmptyTag", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(autoEquipRandomlyWhenLifeStageChangedIfEmptyTag);
	}

	public AutoEquipSliderLogicGroupSetter AutoEquipBasedOnSliderGroups_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnSliderGroups", typeof(AutoEquipSliderLogicGroup[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnSliderGroups", typeof(AutoEquipSliderLogicGroup), index, guid));
		return new AutoEquipSliderLogicGroupSetter
		{
			Setter = Setter
		};
	}

	public void AutoEquipBasedOnSliderGroups_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnSliderGroups", typeof(AutoEquipSliderLogicGroup[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AutoEquipBasedOnSliderGroups_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnSliderGroups", typeof(AutoEquipSliderLogicGroup[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetAutoEquipHasAdditionalRequirements(bool autoEquipHasAdditionalRequirements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipHasAdditionalRequirements", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(autoEquipHasAdditionalRequirements);
	}

	public void SetAutoEquipCharacterRequirement(ulong autoEquipCharacterRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipCharacterRequirement", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(autoEquipCharacterRequirement);
	}

	public void SetIsDecal(bool isDecal)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsDecal", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isDecal);
	}

	public EquipmentDecalSectionDataSetter DecalSectionData_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DecalSectionData", typeof(EquipmentDecalSectionData[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DecalSectionData", typeof(EquipmentDecalSectionData), index, guid));
		return new EquipmentDecalSectionDataSetter
		{
			Setter = Setter
		};
	}

	public void DecalSectionData_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DecalSectionData", typeof(EquipmentDecalSectionData[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void DecalSectionData_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DecalSectionData", typeof(EquipmentDecalSectionData[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCharacterYOffset(ulong characterYOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterYOffset", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterYOffset);
	}

	public void SetAlternateDeformationTextureMap(ulong alternateDeformationTextureMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlternateDeformationTextureMap", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(alternateDeformationTextureMap);
	}

	public UlongAndGuidSetter SecondaryPiecesOfEquipment_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SecondaryPiecesOfEquipment", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SecondaryPiecesOfEquipment", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void SecondaryPiecesOfEquipment_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SecondaryPiecesOfEquipment", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SecondaryPiecesOfEquipment_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SecondaryPiecesOfEquipment", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter CompatibleWithAlternateZOrders_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompatibleWithAlternateZOrders", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompatibleWithAlternateZOrders", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void CompatibleWithAlternateZOrders_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompatibleWithAlternateZOrders", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void CompatibleWithAlternateZOrders_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CompatibleWithAlternateZOrders", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
