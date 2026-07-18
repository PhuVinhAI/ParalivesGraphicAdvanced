using Setting;

public class TestGenomeSetter : SetterAdHoc
{
	public TestGenomeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public ActiveGeneInControlPanelSetter Genes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Genes", typeof(ActiveGeneInControlPanel[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Genes", typeof(ActiveGeneInControlPanel), index, guid));
		return new ActiveGeneInControlPanelSetter
		{
			Setter = Setter
		};
	}

	public void Genes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Genes", typeof(ActiveGeneInControlPanel[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Genes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Genes", typeof(ActiveGeneInControlPanel[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
