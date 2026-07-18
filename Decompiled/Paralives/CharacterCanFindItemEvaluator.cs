using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CharacterCanFindItemEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		ItemFinderRuleManager.ItemFinderParams itemFinderParams = new ItemFinderRuleManager.ItemFinderParams
		{
			AssetCharacter = characterByGUID,
			SlotTypeGUID = requirement.ItemSlotType,
			LocatorTag = requirement.LocatorTag,
			ExtraLocatorTags = null,
			IgnoreSlotAndLocatorRules = false,
			MininumAvailableSlots = Mathf.RoundToInt(requirement.Value),
			AllSlotsMustBeAvailable = requirement.AllSlotMustBeAvailable,
			ItemFinderFunctionParam = ItemFinderRuleManager.ItemFinderFunctionParam.ReturnOnFirstItemSlotFound
		};
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(itemFinderParams.AssetCharacter);
		List<int> list = new List<int>();
		ItemFinderRule itemRuleByGUID = Settings.Get<ItemFinderRules>().GetItemRuleByGUID(requirement.ItemFinderRule);
		if (itemRuleByGUID != null && itemRuleByGUID.ItemFinderSubRules != null)
		{
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotForCharacter);
			if (lotByGUID == null)
			{
				return false;
			}
			ItemFinderRuleManager.Instance.GetItemsMatchingItemFinderRuleInLot(itemRuleByGUID, lotByGUID, list);
		}
		return list.Count > 0;
	}
}
