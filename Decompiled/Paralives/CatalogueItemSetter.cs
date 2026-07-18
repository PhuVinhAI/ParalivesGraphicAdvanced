using Setting;

public class CatalogueItemSetter : SetterAdHoc
{
	public ItemPlacementProfileSetter SnapProfile
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SnapProfile", typeof(ItemPlacementProfile), -1, 0uL));
			return new ItemPlacementProfileSetter
			{
				Setter = Setter
			};
		}
	}

	public CatalogueItemSetter Reset()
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

	public void SetPrefab(ulong prefab)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Prefab", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(prefab);
	}

	public void SetOverrideInteractionGroup(bool overrideInteractionGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideInteractionGroup", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideInteractionGroup);
	}

	public void SetInteraction(ulong interaction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Interaction", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interaction);
	}

	public void SetOverrideImpostorInteractions(bool overrideImpostorInteractions)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideImpostorInteractions", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideImpostorInteractions);
	}

	public void SetHideFromCatalog(bool hideFromCatalog)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HideFromCatalog", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hideFromCatalog);
	}

	public UlongAndGuidSetter Tag_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tag", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tag", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void Tag_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tag", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Tag_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tag", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetHasSwatches(bool hasSwatches)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasSwatches", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasSwatches);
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

	public void SetOverrideNestedPrefabToSpawn(bool overrideNestedPrefabToSpawn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideNestedPrefabToSpawn", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideNestedPrefabToSpawn);
	}

	public void SetNestedPrefabToSpawn(ulong nestedPrefabToSpawn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NestedPrefabToSpawn", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(nestedPrefabToSpawn);
	}

	public void SetPriceOverride(int priceOverride)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PriceOverride", typeof(int), -1, 0uL));
		Setter.SetFieldValue(priceOverride);
	}

	public void SetPriceMultiplier(float priceMultiplier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PriceMultiplier", typeof(float), -1, 0uL));
		Setter.SetFieldValue(priceMultiplier);
	}

	public void SetPriceSkinProperty(ulong priceSkinProperty)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PriceSkinProperty", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(priceSkinProperty);
	}

	public void SetMultipurchaseOverride(MultipurchaseOverride multipurchaseOverride)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultipurchaseOverride", typeof(MultipurchaseOverride), -1, 0uL));
		Setter.SetFieldValue(multipurchaseOverride);
	}

	public void SetAutoSelect(bool autoSelect)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoSelect", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(autoSelect);
	}

	public UlongAndGuidSetter ResizeSnapProfiles_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ResizeSnapProfiles", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ResizeSnapProfiles", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ResizeSnapProfiles_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ResizeSnapProfiles", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ResizeSnapProfiles_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ResizeSnapProfiles", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetItemPlacementTweenOverride(ulong itemPlacementTweenOverride)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemPlacementTweenOverride", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemPlacementTweenOverride);
	}

	public CatalogueItemMeshPartSetter MeshParts_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshParts", typeof(CatalogueItemMeshPart[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshParts", typeof(CatalogueItemMeshPart), index, guid));
		return new CatalogueItemMeshPartSetter
		{
			Setter = Setter
		};
	}

	public void MeshParts_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshParts", typeof(CatalogueItemMeshPart[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void MeshParts_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshParts", typeof(CatalogueItemMeshPart[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public CatalogueItemRopeSetter RopeItems_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RopeItems", typeof(CatalogueItemRope[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RopeItems", typeof(CatalogueItemRope), index, guid));
		return new CatalogueItemRopeSetter
		{
			Setter = Setter
		};
	}

	public void RopeItems_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RopeItems", typeof(CatalogueItemRope[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void RopeItems_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RopeItems", typeof(CatalogueItemRope[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetOverrideSnap(bool overrideSnap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideSnap", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideSnap);
	}

	public void SetRotateToSnapOverride(RotateToSnapOverride rotateToSnapOverride)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RotateToSnapOverride", typeof(RotateToSnapOverride), -1, 0uL));
		Setter.SetFieldValue(rotateToSnapOverride);
	}

	public void SetAlwaysVisibleOnWalls(bool alwaysVisibleOnWalls)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlwaysVisibleOnWalls", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(alwaysVisibleOnWalls);
	}

	public void SetRenderAsWall(bool renderAsWall)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RenderAsWall", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(renderAsWall);
	}

	public void SetOverrideItemFadingFromCamera(bool overrideItemFadingFromCamera)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideItemFadingFromCamera", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideItemFadingFromCamera);
	}

	public void SetItemShouldFadeFromCamera(bool itemShouldFadeFromCamera)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemShouldFadeFromCamera", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(itemShouldFadeFromCamera);
	}

	public void SetCannotBatch(bool cannotBatch)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CannotBatch", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(cannotBatch);
	}

	public void SetOverrideItemForAnimation(ulong overrideItemForAnimation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideItemForAnimation", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(overrideItemForAnimation);
	}

	public void SetIgnoreUsageLevelFromTags(bool ignoreUsageLevelFromTags)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreUsageLevelFromTags", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreUsageLevelFromTags);
	}

	public void SetDirtinessSpeedTier(ulong dirtinessSpeedTier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DirtinessSpeedTier", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(dirtinessSpeedTier);
	}

	public void SetBreakingSpeedTier(ulong breakingSpeedTier)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BreakingSpeedTier", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(breakingSpeedTier);
	}

	public UlongAndGuidSetter UsageLevels_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsageLevels", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsageLevels", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void UsageLevels_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsageLevels", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void UsageLevels_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsageLevels", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public ItemVariantSetter ItemVariants_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemVariants", typeof(ItemVariant[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemVariants", typeof(ItemVariant), index, guid));
		return new ItemVariantSetter
		{
			Setter = Setter
		};
	}

	public void ItemVariants_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemVariants", typeof(ItemVariant[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ItemVariants_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemVariants", typeof(ItemVariant[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetSynchronizeSwatchAmongVariants(bool synchronizeSwatchAmongVariants)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SynchronizeSwatchAmongVariants", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(synchronizeSwatchAmongVariants);
	}

	public void SetIgnoreRememberIndexForCategory(bool ignoreRememberIndexForCategory)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IgnoreRememberIndexForCategory", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(ignoreRememberIndexForCategory);
	}

	public void SetHasSizeVariantsOverrides(bool hasSizeVariantsOverrides)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasSizeVariantsOverrides", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasSizeVariantsOverrides);
	}

	public Vector3AndGuidSetter SizeVariants_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SizeVariants", typeof(Vector3AndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SizeVariants", typeof(Vector3AndGuid), index, guid));
		return new Vector3AndGuidSetter
		{
			Setter = Setter
		};
	}

	public void SizeVariants_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SizeVariants", typeof(Vector3AndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SizeVariants_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SizeVariants", typeof(Vector3AndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCollectibleCollection(ulong collectibleCollection)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CollectibleCollection", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(collectibleCollection);
	}

	public void SetPatreonName(string patreonName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PatreonName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(patreonName);
	}
}
