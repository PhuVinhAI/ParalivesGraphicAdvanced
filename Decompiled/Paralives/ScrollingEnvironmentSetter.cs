using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ScrollingEnvironmentSetter : SetterBase
{
	public ScrollingEnvironmentSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<ScrollingEnvironment>();
		Type = typeof(ScrollingEnvironment);
	}

	public ScrollingEnvironmentUnitSetter AllScrollingEnvironment_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllScrollingEnvironment", typeof(ScrollingEnvironmentUnit[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllScrollingEnvironment", typeof(ScrollingEnvironmentUnit), index, guid));
		return new ScrollingEnvironmentUnitSetter
		{
			Setter = this
		};
	}

	public void AllScrollingEnvironment_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllScrollingEnvironment", typeof(ScrollingEnvironmentUnit[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllScrollingEnvironment_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllScrollingEnvironment", typeof(ScrollingEnvironmentUnit[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ScrollingEnvironmentSquenceSetter ScrollingEnvironmentSquences_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironmentSquences", typeof(ScrollingEnvironmentSquence[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironmentSquences", typeof(ScrollingEnvironmentSquence), index, guid));
		return new ScrollingEnvironmentSquenceSetter
		{
			Setter = this
		};
	}

	public void ScrollingEnvironmentSquences_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironmentSquences", typeof(ScrollingEnvironmentSquence[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ScrollingEnvironmentSquences_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironmentSquences", typeof(ScrollingEnvironmentSquence[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ItemSpawnGroupSetter ItemSpawnGroups_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSpawnGroups", typeof(ItemSpawnGroup[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSpawnGroups", typeof(ItemSpawnGroup), index, guid));
		return new ItemSpawnGroupSetter
		{
			Setter = this
		};
	}

	public void ItemSpawnGroups_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSpawnGroups", typeof(ItemSpawnGroup[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ItemSpawnGroups_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemSpawnGroups", typeof(ItemSpawnGroup[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetWidthToCover(float widthToCover)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("WidthToCover", typeof(float), -1, 0uL));
		SetFieldValue(widthToCover);
	}

	public void SetScrollingSpeed(float scrollingSpeed)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingSpeed", typeof(float), -1, 0uL));
		SetFieldValue(scrollingSpeed);
	}

	public void SetSpawnPosition(Vector3 spawnPosition)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SpawnPosition", typeof(Vector3), -1, 0uL));
		SetFieldValue(spawnPosition);
	}

	public void SetItemToSpawnPerFrame(int itemToSpawnPerFrame)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemToSpawnPerFrame", typeof(int), -1, 0uL));
		SetFieldValue(itemToSpawnPerFrame);
	}

	public void SetIntroScrollStart(float introScrollStart)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("IntroScrollStart", typeof(float), -1, 0uL));
		SetFieldValue(introScrollStart);
	}

	public ScrollingEnvironmentSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
