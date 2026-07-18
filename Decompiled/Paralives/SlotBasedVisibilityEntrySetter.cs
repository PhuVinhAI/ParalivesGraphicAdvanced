public class SlotBasedVisibilityEntrySetter : SetterAdHoc
{
	public SlotBasedVisibilityEntrySetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetEquipmentSlot(ulong equipmentSlot)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentSlot", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(equipmentSlot);
	}

	public void SetMustBeOccupied(bool mustBeOccupied)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustBeOccupied", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(mustBeOccupied);
	}
}
