public class StoryboardItemSetter : SetterAdHoc
{
	public StoryboardItemSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetItemInstanceID(int itemInstanceID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemInstanceID", typeof(int), -1, 0uL));
		Setter.SetFieldValue(itemInstanceID);
	}
}
