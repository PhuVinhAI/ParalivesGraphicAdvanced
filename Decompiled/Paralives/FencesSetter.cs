using System.Collections.Generic;
using Setting;

public class FencesSetter : SetterBase
{
	public FencesSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Fences>();
		Type = typeof(Fences);
	}

	public FenceDataSetter AllFences_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFences", typeof(FenceData[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFences", typeof(FenceData), index, guid));
		return new FenceDataSetter
		{
			Setter = this
		};
	}

	public void AllFences_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFences", typeof(FenceData[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllFences_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFences", typeof(FenceData[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public FencesSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
