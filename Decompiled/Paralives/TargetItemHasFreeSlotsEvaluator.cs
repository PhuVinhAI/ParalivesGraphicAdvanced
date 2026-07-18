using UnityEngine;

public class TargetItemHasFreeSlotsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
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
		return !ItemSlotManager.Instance.GetNearestUsableItemSlot(new int[1] { item.InstanceID }, itemFinderParams).Failure;
	}
}
