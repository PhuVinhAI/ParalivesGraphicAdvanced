using System.Collections.Generic;
using Setting;

public class BuildModeCatalogTagsSetter : SetterBase
{
	public BuildModeCatalogTagsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<BuildModeCatalogTags>();
		Type = typeof(BuildModeCatalogTags);
	}

	public BuildModeCatalogTagSetter Tags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(BuildModeCatalogTag[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(BuildModeCatalogTag), index, guid));
		return new BuildModeCatalogTagSetter
		{
			Setter = this
		};
	}

	public void Tags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(BuildModeCatalogTag[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Tags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Tags", typeof(BuildModeCatalogTag[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDisplayItemNamesInCatalogue(bool displayItemNamesInCatalogue)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayItemNamesInCatalogue", typeof(bool), -1, 0uL));
		SetFieldValue(displayItemNamesInCatalogue);
	}

	public UlongAndGuidSetter BuildModeMainTags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BuildModeMainTags", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("BuildModeMainTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void BuildModeMainTags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BuildModeMainTags", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void BuildModeMainTags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BuildModeMainTags", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetWallModeTag(ulong wallModeTag)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("WallModeTag", typeof(ulong), -1, 0uL));
		SetFieldValue(wallModeTag);
	}

	public void SetLotPerimeterModeTag(ulong lotPerimeterModeTag)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LotPerimeterModeTag", typeof(ulong), -1, 0uL));
		SetFieldValue(lotPerimeterModeTag);
	}

	public void SetTerrainTools(ulong terrainTools)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TerrainTools", typeof(ulong), -1, 0uL));
		SetFieldValue(terrainTools);
	}

	public void SetCatalogue(ulong catalogue)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Catalogue", typeof(ulong), -1, 0uL));
		SetFieldValue(catalogue);
	}

	public void SetSearch(ulong search)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Search", typeof(ulong), -1, 0uL));
		SetFieldValue(search);
	}

	public void SetUIScaleThresholdForLowerUI(float uIScaleThresholdForLowerUI)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("UIScaleThresholdForLowerUI", typeof(float), -1, 0uL));
		SetFieldValue(uIScaleThresholdForLowerUI);
	}

	public UlongAndGuidSetter BedroomTags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BedroomTags", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("BedroomTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void BedroomTags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BedroomTags", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void BedroomTags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BedroomTags", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter BathroomTags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BathroomTags", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("BathroomTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void BathroomTags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BathroomTags", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void BathroomTags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BathroomTags", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter DoorTags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DoorTags", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("DoorTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void DoorTags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DoorTags", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void DoorTags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DoorTags", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetShowNonCategorizedItems(bool showNonCategorizedItems)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ShowNonCategorizedItems", typeof(bool), -1, 0uL));
		SetFieldValue(showNonCategorizedItems);
	}

	public BuildModeCatalogTagsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
