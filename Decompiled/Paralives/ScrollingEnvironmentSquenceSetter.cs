using Setting;

public class ScrollingEnvironmentSquenceSetter : SetterAdHoc
{
	public ScrollingEnvironmentSquenceSetter Reset()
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

	public ScrollingEnvironmentSquenceUnitSetter ScrollingEnvironments_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironments", typeof(ScrollingEnvironmentSquenceUnit[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironments", typeof(ScrollingEnvironmentSquenceUnit), index, guid));
		return new ScrollingEnvironmentSquenceUnitSetter
		{
			Setter = Setter
		};
	}

	public void ScrollingEnvironments_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironments", typeof(ScrollingEnvironmentSquenceUnit[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ScrollingEnvironments_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironments", typeof(ScrollingEnvironmentSquenceUnit[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
