using System.Collections.Generic;
using Setting;

public class CreditsSetter : SetterBase
{
	public CreditsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Credits>();
		Type = typeof(Credits);
	}

	public CreditSetter AllCredits_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCredits", typeof(Credit[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCredits", typeof(Credit), index, guid));
		return new CreditSetter
		{
			Setter = this
		};
	}

	public void AllCredits_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCredits", typeof(Credit[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllCredits_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllCredits", typeof(Credit[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetScrollSpeedInPixelsPerSecond(float scrollSpeedInPixelsPerSecond)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollSpeedInPixelsPerSecond", typeof(float), -1, 0uL));
		SetFieldValue(scrollSpeedInPixelsPerSecond);
	}

	public CreditsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
