using Setting;
using UnityEngine;

public class BuildModeCatalogTagSetter : SetterAdHoc
{
	public LODQualitiesSetter LODQualitiesOverride
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LODQualitiesOverride", typeof(LODQualities), -1, 0uL));
			return new LODQualitiesSetter
			{
				Setter = Setter
			};
		}
	}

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

	public BuildModeCatalogTagSetter Reset()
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

	public UlongAndGuidSetter ChildTags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ChildTags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ChildTags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetIcon(ulong icon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Icon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(icon);
	}

	public void SetUIBackgroundColor(Color uIBackgroundColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UIBackgroundColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(uIBackgroundColor);
	}

	public void SetOverrideLODQualities(bool overrideLODQualities)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideLODQualities", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideLODQualities);
	}

	public void SetAutoSelected(bool autoSelected)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoSelected", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(autoSelected);
	}

	public void SetChangesState(bool changesState)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChangesState", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(changesState);
	}

	public void SetSetGameState(GameStates setGameState)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SetGameState", typeof(GameStates), -1, 0uL));
		Setter.SetFieldValue(setGameState);
	}

	public void SetSetSegmentType(SegmentTypes setSegmentType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SetSegmentType", typeof(SegmentTypes), -1, 0uL));
		Setter.SetFieldValue(setSegmentType);
	}

	public void SetSetWallHeightType(WallHeightType setWallHeightType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SetWallHeightType", typeof(WallHeightType), -1, 0uL));
		Setter.SetFieldValue(setWallHeightType);
	}

	public void SetPaintCategory(PaintCategory paintCategory)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PaintCategory", typeof(PaintCategory), -1, 0uL));
		Setter.SetFieldValue(paintCategory);
	}

	public void SetAudioForPainting(ulong audioForPainting)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioForPainting", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioForPainting);
	}

	public void SetSetTerrainTool(TerrainTools setTerrainTool)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SetTerrainTool", typeof(TerrainTools), -1, 0uL));
		Setter.SetFieldValue(setTerrainTool);
	}

	public void SetSetTerrainHeight(TerrainHeightTools setTerrainHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SetTerrainHeight", typeof(TerrainHeightTools), -1, 0uL));
		Setter.SetFieldValue(setTerrainHeight);
	}

	public void SetShowsItemsOfChildTags(bool showsItemsOfChildTags)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowsItemsOfChildTags", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showsItemsOfChildTags);
	}

	public void SetShowsChildAndGrandchildOfParentTag(bool showsChildAndGrandchildOfParentTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowsChildAndGrandchildOfParentTag", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showsChildAndGrandchildOfParentTag);
	}

	public void SetShowsSearchBox(bool showsSearchBox)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowsSearchBox", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showsSearchBox);
	}

	public void SetBackExitsTag(bool backExitsTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BackExitsTag", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(backExitsTag);
	}

	public void SetChildrenTagButtonsAreBigger(bool childrenTagButtonsAreBigger)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildrenTagButtonsAreBigger", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(childrenTagButtonsAreBigger);
	}

	public void SetVideoRef(VideosRef videoRef)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("VideoRef", typeof(VideosRef), -1, 0uL));
		Setter.SetFieldValue(videoRef);
	}

	public void SetHasEarlyAccessWarning(bool hasEarlyAccessWarning)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasEarlyAccessWarning", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasEarlyAccessWarning);
	}

	public void SetModes(BuildModeTagModes modes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Modes", typeof(BuildModeTagModes), -1, 0uL));
		Setter.SetFieldValue(modes);
	}

	public void SetBasePrice(int basePrice)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BasePrice", typeof(int), -1, 0uL));
		Setter.SetFieldValue(basePrice);
	}

	public void SetMultipurchase(MultipurchaseOverride multipurchase)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Multipurchase", typeof(MultipurchaseOverride), -1, 0uL));
		Setter.SetFieldValue(multipurchase);
	}

	public void SetHasSnapProfile(bool hasSnapProfile)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasSnapProfile", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasSnapProfile);
	}

	public void SetRotateToSnapOverride(RotateToSnapOverride rotateToSnapOverride)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RotateToSnapOverride", typeof(RotateToSnapOverride), -1, 0uL));
		Setter.SetFieldValue(rotateToSnapOverride);
	}

	public void SetOnlyCheckPivotAndNotBoundsForPlacement(bool onlyCheckPivotAndNotBoundsForPlacement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnlyCheckPivotAndNotBoundsForPlacement", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(onlyCheckPivotAndNotBoundsForPlacement);
	}

	public void SetAutoSelect(bool autoSelect)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoSelect", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(autoSelect);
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

	public void SetRememberVariantsIndexForThisTag(bool rememberVariantsIndexForThisTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RememberVariantsIndexForThisTag", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(rememberVariantsIndexForThisTag);
	}

	public void SetRememberSwatchIndexForThisTag(bool rememberSwatchIndexForThisTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RememberSwatchIndexForThisTag", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(rememberSwatchIndexForThisTag);
	}

	public void SetNestedPrefabToSpawn(ulong nestedPrefabToSpawn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NestedPrefabToSpawn", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(nestedPrefabToSpawn);
	}

	public void SetInteractionGroup(ulong interactionGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interactionGroup);
	}

	public void SetOverridesAnimationTween(bool overridesAnimationTween)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverridesAnimationTween", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overridesAnimationTween);
	}

	public void SetAnimationTween(ulong animationTween)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationTween", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(animationTween);
	}

	public void SetOnlyShowWhenInEditTownCheat(bool onlyShowWhenInEditTownCheat)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnlyShowWhenInEditTownCheat", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(onlyShowWhenInEditTownCheat);
	}

	public void SetOnlyShowWhenInUnityEditorOrEditTownCheat(bool onlyShowWhenInUnityEditorOrEditTownCheat)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnlyShowWhenInUnityEditorOrEditTownCheat", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(onlyShowWhenInUnityEditorOrEditTownCheat);
	}

	public void SetImpostorTexturePriority(ulong impostorTexturePriority)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ImpostorTexturePriority", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(impostorTexturePriority);
	}

	public void SetMakesWallNotFull(bool makesWallNotFull)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MakesWallNotFull", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(makesWallNotFull);
	}
}
