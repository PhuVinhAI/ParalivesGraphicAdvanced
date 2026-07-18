using Setting;

public class MoldingMeshSetter : SetterAdHoc
{
	public MoldingMeshSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetMeshGUID(ulong meshGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(meshGUID);
	}

	public void SetPlacementStrategy(MoldingPlacementStrategy placementStrategy)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PlacementStrategy", typeof(MoldingPlacementStrategy), -1, 0uL));
		Setter.SetFieldValue(placementStrategy);
	}

	public void SetAdaptUVTiling(bool adaptUVTiling)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AdaptUVTiling", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(adaptUVTiling);
	}

	public void SetTilingX(float tilingX)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TilingX", typeof(float), -1, 0uL));
		Setter.SetFieldValue(tilingX);
	}

	public void SetPadding(float padding)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Padding", typeof(float), -1, 0uL));
		Setter.SetFieldValue(padding);
	}

	public void SetSpacing(float spacing)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Spacing", typeof(float), -1, 0uL));
		Setter.SetFieldValue(spacing);
	}
}
