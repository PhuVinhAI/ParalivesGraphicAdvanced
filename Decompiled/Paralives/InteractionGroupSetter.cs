using Setting;

public class InteractionGroupSetter : SetterAdHoc
{
	public InteractionGroupSetter Reset()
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

	public void SetDisplayNameIsSkinnable(bool displayNameIsSkinnable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayNameIsSkinnable", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(displayNameIsSkinnable);
	}

	public void SetDisplayNameIsImpostorLotType(bool displayNameIsImpostorLotType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayNameIsImpostorLotType", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(displayNameIsImpostorLotType);
	}

	public void SetSkinTagGUID(ulong skinTagGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinTagGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinTagGUID);
	}

	public void SetItemMouseOverHightlight(bool itemMouseOverHightlight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemMouseOverHightlight", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(itemMouseOverHightlight);
	}

	public InteractionGroupItemSetter ChildrenInteractionAndGroups_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildrenInteractionAndGroups", typeof(InteractionGroupItem[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildrenInteractionAndGroups", typeof(InteractionGroupItem), index, guid));
		return new InteractionGroupItemSetter
		{
			Setter = Setter
		};
	}

	public void ChildrenInteractionAndGroups_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildrenInteractionAndGroups", typeof(InteractionGroupItem[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ChildrenInteractionAndGroups_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChildrenInteractionAndGroups", typeof(InteractionGroupItem[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
