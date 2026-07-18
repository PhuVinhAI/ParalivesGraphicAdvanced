using Setting;

public class SymmetricalLabelOutcomeSetter : SetterAdHoc
{
	public SymmetricalLabelOutcomeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetType(SymmetricalLabelOutcomeType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(SymmetricalLabelOutcomeType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetLabelToAdd(ulong labelToAdd)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LabelToAdd", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(labelToAdd);
	}

	public void SetLabelWithOtherCharacter(ulong labelWithOtherCharacter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LabelWithOtherCharacter", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(labelWithOtherCharacter);
	}
}
