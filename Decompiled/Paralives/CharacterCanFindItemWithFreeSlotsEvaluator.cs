using UnityEngine;

public class CharacterCanFindItemWithFreeSlotsEvaluator : ContextEvaluator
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
		if (!ItemFinderRuleManager.Instance.FindNearestPathableAndFreeItemSlot(requirement.ItemFinderRule, itemFinderParams).IsSuccess(out var _))
		{
			return false;
		}
		return true;
	}
}
