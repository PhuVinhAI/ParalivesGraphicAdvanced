using System.Collections.Generic;
using Setting;
using UnityEngine;

public class WantsSetter : SetterBase
{
	public WantsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Wants>();
		Type = typeof(Wants);
	}

	public WantSetter AllWants_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllWants", typeof(Want[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllWants", typeof(Want), index, guid));
		return new WantSetter
		{
			Setter = this
		};
	}

	public void AllWants_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllWants", typeof(Want[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllWants_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllWants", typeof(Want[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultWantIcon(ulong defaultWantIcon)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultWantIcon", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultWantIcon);
	}

	public void SetOfferedWantIconColor(Color offeredWantIconColor)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("OfferedWantIconColor", typeof(Color), -1, 0uL));
		SetFieldValue(offeredWantIconColor);
	}

	public void SetActiveWantIconColor(Color activeWantIconColor)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ActiveWantIconColor", typeof(Color), -1, 0uL));
		SetFieldValue(activeWantIconColor);
	}

	public void SetRandomWantAngleRange(Vector2 randomWantAngleRange)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("RandomWantAngleRange", typeof(Vector2), -1, 0uL));
		SetFieldValue(randomWantAngleRange);
	}

	public void SetAlwaysShowAllAvailableWants(bool alwaysShowAllAvailableWants)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AlwaysShowAllAvailableWants", typeof(bool), -1, 0uL));
		SetFieldValue(alwaysShowAllAvailableWants);
	}

	public WantsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
