using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class OutcomeProcessor
{
	protected OutcomeResult _errorResult = new OutcomeResult
	{
		ResultType = OutcomeResultTypes.Error
	};

	protected OutcomeResult _normalResult = new OutcomeResult
	{
		ResultType = OutcomeResultTypes.Normal
	};

	public bool ReturnOutcomeResults;

	public virtual OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		return _errorResult;
	}

	public virtual string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Type: " + outcome.Type;
	}

	public ItemObjectRoot GetItemRoot(Outcome outcome, OutcomeData data)
	{
		int itemInstanceID = data.ItemInstanceID;
		switch (outcome.ItemTarget)
		{
		case ItemTargetType.CreatedItem:
			itemInstanceID = ((data.Interaction == null || data.Interaction.ItemCreatedInstanceID == 0) ? ItemManager.Instance.GetCreatedItemInstanceIDFromInteraction(data.CharacterGUID) : data.Interaction.ItemCreatedInstanceID);
			break;
		case ItemTargetType.ItemOnTargetedItemPlacementSlot:
			return InteractionManager.Instance.GetItemOnTargetedItemPlacementSlot(data.Interaction, outcome.ItemPlacementSlotsTypeGUID);
		case ItemTargetType.ClickedItem:
			itemInstanceID = data.ItemInstanceID;
			break;
		case ItemTargetType.AnimationItemAtIndex0:
		{
			Dictionary<(ulong, ulong), GameObject> animationItemsDictionnary = ItemManager.Instance.GetAnimationItemsDictionnary(data.CharacterGUID);
			if (animationItemsDictionnary == null || animationItemsDictionnary.Count == 0)
			{
				return null;
			}
			return animationItemsDictionnary.ElementAt(0).Value.GetComponent<ItemObjectRoot>();
		}
		case ItemTargetType.AnimationItemAtIndex1:
		{
			Dictionary<(ulong, ulong), GameObject> animationItemsDictionnary = ItemManager.Instance.GetAnimationItemsDictionnary(data.CharacterGUID);
			if (animationItemsDictionnary == null || animationItemsDictionnary.Count < 2)
			{
				return null;
			}
			return animationItemsDictionnary.ElementAt(1).Value.GetComponent<ItemObjectRoot>();
		}
		case ItemTargetType.CarriedItem:
		{
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
			if (characterByGUID2 == null || characterByGUID2.Data.CarriedItemInstanceID < 0)
			{
				return null;
			}
			itemInstanceID = characterByGUID2.Data.CarriedItemInstanceID;
			break;
		}
		case ItemTargetType.RestrictingItem:
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
			if (characterByGUID == null || !characterByGUID.Data.RestrictedOnItem.IsSome(out var value))
			{
				return null;
			}
			itemInstanceID = value.ItemInstanceID;
			break;
		}
		}
		return ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
	}
}
