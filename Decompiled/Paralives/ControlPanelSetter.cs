using System.Collections.Generic;
using Setting;

public class ControlPanelSetter : SetterBase
{
	public ControlPanelSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<ControlPanel>();
		Type = typeof(ControlPanel);
	}

	public ControlPanelCategoryItemSetter Categories_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Categories", typeof(ControlPanelCategoryItem[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Categories", typeof(ControlPanelCategoryItem), index, guid));
		return new ControlPanelCategoryItemSetter
		{
			Setter = this
		};
	}

	public void Categories_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Categories", typeof(ControlPanelCategoryItem[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Categories_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Categories", typeof(ControlPanelCategoryItem[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetForceOnlyOneUnfoldedItemAtATime(bool forceOnlyOneUnfoldedItemAtATime)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ForceOnlyOneUnfoldedItemAtATime", typeof(bool), -1, 0uL));
		SetFieldValue(forceOnlyOneUnfoldedItemAtATime);
	}

	public void SetUnfoldArrayInTheSamePanelInSplitView(bool unfoldArrayInTheSamePanelInSplitView)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("UnfoldArrayInTheSamePanelInSplitView", typeof(bool), -1, 0uL));
		SetFieldValue(unfoldArrayInTheSamePanelInSplitView);
	}

	public ControlPanelSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
