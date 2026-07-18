using System.Collections.Generic;
using Setting;

public class MoldingsSetter : SetterBase
{
	public MoldingsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Moldings>();
		Type = typeof(Moldings);
	}

	public MoldingElementSetter AllMoldings_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllMoldings", typeof(MoldingElement[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllMoldings", typeof(MoldingElement), index, guid));
		return new MoldingElementSetter
		{
			Setter = this
		};
	}

	public void AllMoldings_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllMoldings", typeof(MoldingElement[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllMoldings_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllMoldings", typeof(MoldingElement[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public MoldingsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
