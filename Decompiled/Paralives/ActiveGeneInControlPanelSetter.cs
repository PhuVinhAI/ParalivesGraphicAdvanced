public class ActiveGeneInControlPanelSetter : SetterAdHoc
{
	public ActiveGeneInControlPanelSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetGeneGUID(ulong geneGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GeneGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(geneGUID);
	}

	public void SetAllele0(ulong allele0)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Allele0", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(allele0);
	}

	public void SetAllele1(ulong allele1)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Allele1", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(allele1);
	}
}
