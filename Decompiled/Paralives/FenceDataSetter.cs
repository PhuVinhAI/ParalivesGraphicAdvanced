public class FenceDataSetter : SetterAdHoc
{
	public FenceDataSetter Reset()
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

	public void SetBuildModeCatalogTag(ulong buildModeCatalogTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BuildModeCatalogTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(buildModeCatalogTag);
	}

	public void SetMainMesh(ulong mainMesh)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MainMesh", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(mainMesh);
	}

	public void SetTopMesh(ulong topMesh)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TopMesh", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(topMesh);
	}

	public void SetExtremityMesh(ulong extremityMesh)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtremityMesh", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(extremityMesh);
	}

	public void SetExtremityPadding(float extremityPadding)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtremityPadding", typeof(float), -1, 0uL));
		Setter.SetFieldValue(extremityPadding);
	}

	public void SetHeightOffset(float heightOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HeightOffset", typeof(float), -1, 0uL));
		Setter.SetFieldValue(heightOffset);
	}

	public void SetFenceUsesHeight(bool fenceUsesHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FenceUsesHeight", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(fenceUsesHeight);
	}

	public void SetFencePostUsesHeight(bool fencePostUsesHeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FencePostUsesHeight", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(fencePostUsesHeight);
	}

	public UlongAndGuidSetter Surfaces_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Surfaces", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Surfaces", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void Surfaces_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Surfaces", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Surfaces_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Surfaces", typeof(UlongAndGuid[]), -1, 0uL));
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

	public void SetCostPerMeter(int costPerMeter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CostPerMeter", typeof(int), -1, 0uL));
		Setter.SetFieldValue(costPerMeter);
	}
}
