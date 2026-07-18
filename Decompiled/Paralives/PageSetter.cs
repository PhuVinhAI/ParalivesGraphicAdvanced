using Setting;

public class PageSetter : SetterAdHoc
{
	public PageSetter Reset()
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

	public PageElementSetter Elements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Elements", typeof(PageElement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Elements", typeof(PageElement), index, guid));
		return new PageElementSetter
		{
			Setter = Setter
		};
	}

	public void Elements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Elements", typeof(PageElement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Elements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Elements", typeof(PageElement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetPageIcon(ulong pageIcon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PageIcon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(pageIcon);
	}

	public void SetParentPage(ulong parentPage)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ParentPage", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(parentPage);
	}
}
