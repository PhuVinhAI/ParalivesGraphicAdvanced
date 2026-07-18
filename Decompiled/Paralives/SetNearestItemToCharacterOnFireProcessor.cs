using System.Collections.Generic;
using UnityEngine;

public class SetNearestItemToCharacterOnFireProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		List<ItemObjectRoot> itemsInOwnLots = ItemManager.Instance.GetItemsInOwnLots();
		float num = float.PositiveInfinity;
		ItemObjectRoot itemObjectRoot = null;
		foreach (ItemObjectRoot item in itemsInOwnLots)
		{
			if (item.gameObject.activeInHierarchy)
			{
				float num2 = Vector3.Distance(item.transform.position, characterByGUID.Data.Position);
				if (num2 < num)
				{
					num = num2;
					itemObjectRoot = item;
				}
			}
		}
		if (itemObjectRoot == null)
		{
			return _errorResult;
		}
		FireManager.Instance.SetFireOnItem(itemObjectRoot);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Set nearest item to character on fire";
	}
}
