using Setting;

public class MoldingElementSetter : SetterAdHoc
{
	public MoldingElementSetter Reset()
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

	public void SetTop(MoldingSide top)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Top", typeof(MoldingSide), -1, 0uL));
		Setter.SetFieldValue(top);
	}

	public void SetBottom(MoldingSide bottom)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Bottom", typeof(MoldingSide), -1, 0uL));
		Setter.SetFieldValue(bottom);
	}

	public void SetPricePerMeter(float pricePerMeter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PricePerMeter", typeof(float), -1, 0uL));
		Setter.SetFieldValue(pricePerMeter);
	}

	public MoldingMeshSetter Meshes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Meshes", typeof(MoldingMesh[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Meshes", typeof(MoldingMesh), index, guid));
		return new MoldingMeshSetter
		{
			Setter = Setter
		};
	}

	public void Meshes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Meshes", typeof(MoldingMesh[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Meshes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Meshes", typeof(MoldingMesh[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetWallHeightPivot(float wallHeightPivot)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WallHeightPivot", typeof(float), -1, 0uL));
		Setter.SetFieldValue(wallHeightPivot);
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

	public void SetColorZoneMap(ulong colorZoneMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneMap", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(colorZoneMap);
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
}
