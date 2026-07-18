using Setting;

public class InteractionGroupItemSetter : SetterAdHoc
{
	public InteractionGroupItemSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetType(InteractionItemType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(InteractionItemType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetGroup(ulong group)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Group", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(group);
	}

	public void SetInteraction(ulong interaction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Interaction", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(interaction);
	}

	public void SetIsNestedNameDifferentThanInteractionName(bool isNestedNameDifferentThanInteractionName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsNestedNameDifferentThanInteractionName", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isNestedNameDifferentThanInteractionName);
	}

	public void SetDisplayNameOfNestedInteraction(string displayNameOfNestedInteraction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayNameOfNestedInteraction", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayNameOfNestedInteraction);
	}
}
