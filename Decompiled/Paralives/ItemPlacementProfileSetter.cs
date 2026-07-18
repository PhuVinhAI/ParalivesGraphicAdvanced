using Unity.Mathematics;

public class ItemPlacementProfileSetter : SetterAdHoc
{
	public ItemPlacementProfileSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetWithWalls(bool withWalls)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithWalls", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(withWalls);
	}

	public void SetWithOutsideOfWalls(bool withOutsideOfWalls)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithOutsideOfWalls", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(withOutsideOfWalls);
	}

	public UlongAndGuidSetter WithLayers_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithLayers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithLayers", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void WithLayers_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithLayers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void WithLayers_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WithLayers", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetAxisPositive(bool3 axisPositive)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AxisPositive", typeof(bool3), -1, 0uL));
		Setter.SetFieldValue(axisPositive);
	}

	public void SetAxisNegative(bool3 axisNegative)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AxisNegative", typeof(bool3), -1, 0uL));
		Setter.SetFieldValue(axisNegative);
	}
}
