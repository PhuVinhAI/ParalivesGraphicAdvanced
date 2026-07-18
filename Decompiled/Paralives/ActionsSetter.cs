using System.Collections.Generic;
using Setting;

public class ActionsSetter : SetterBase
{
	public ActionsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Actions>();
		Type = typeof(Actions);
	}

	public ActionUnitSetter AllActions_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllActions", typeof(ActionUnit[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllActions", typeof(ActionUnit), index, guid));
		return new ActionUnitSetter
		{
			Setter = this
		};
	}

	public void AllActions_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllActions", typeof(ActionUnit[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllActions_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllActions", typeof(ActionUnit[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ActionsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
