public class ActionUnitBackpackSetter : SetterAdHoc
{
	public ActionUnitBackpackSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetActionUnit(ulong actionUnit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionUnit", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(actionUnit);
	}
}
