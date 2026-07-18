public class AutonomyTagSetter : SetterAdHoc
{
	public AutonomyTagSetter Reset()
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

	public void SetOverrideIdleCooldownTime(bool overrideIdleCooldownTime)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideIdleCooldownTime", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideIdleCooldownTime);
	}

	public void SetIdleCooldownTime(float idleCooldownTime)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IdleCooldownTime", typeof(float), -1, 0uL));
		Setter.SetFieldValue(idleCooldownTime);
	}

	public void SetBlockForcedAutonomyWhenTagActive(bool blockForcedAutonomyWhenTagActive)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BlockForcedAutonomyWhenTagActive", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(blockForcedAutonomyWhenTagActive);
	}
}
