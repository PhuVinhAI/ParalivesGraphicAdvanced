public class UsedAlleleSetter : SetterAdHoc
{
	public UsedAlleleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetAlleleGUID(ulong alleleGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlleleGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(alleleGUID);
	}

	public void SetIsForbidden(bool isForbidden)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsForbidden", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isForbidden);
	}
}
