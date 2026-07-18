using System.Collections.Generic;
using Setting;
using UnityEngine;

[ArrayItemNameBasedOnGUIDField("State", "")]
[ClassGUID("GUID", "DisplayName", "")]
public class ItemStateRule<T> where T : ItemStateSubRule
{
	[AlwaysHidden]
	public ulong GUID;

	public List<T> ItemSubRules = new List<T>();

	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong State;

	public GameObject GetTargetObject(ItemObjectRoot root, ulong TargetObjectGUID)
	{
		foreach (ItemObject child in root.GetChildren<ItemObject>())
		{
			if (child.GUID == TargetObjectGUID)
			{
				return child.gameObject;
			}
		}
		return root.gameObject;
	}

	public void Process(ItemObjectRoot root, ulong stateGUID, float value, ItemStateEvent stateEvent, bool fromLoad, bool dirtyLot)
	{
		foreach (T itemSubRule in ItemSubRules)
		{
			if (itemSubRule.StateEvent == stateEvent)
			{
				bool meetsRule = ComparaisonService.Compare(itemSubRule.ComparaisonThreshold, value, itemSubRule.Value);
				GameObject targetObject = GetTargetObject(root, itemSubRule.TargetObject);
				itemSubRule.Process(targetObject, meetsRule, stateGUID, fromLoad, dirtyLot);
			}
		}
	}
}
