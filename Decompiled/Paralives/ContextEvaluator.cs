using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ContextEvaluator
{
	protected AssetManager _assetManager;

	protected NeedManager _needManager;

	public bool MustFlag;

	public ContextEvaluator()
	{
		_assetManager = AssetManager.Instance;
		_needManager = NeedManager.Instance;
	}

	public bool ControlPanelDataProvided(ulong value)
	{
		if (value == 0L)
		{
			return false;
		}
		return true;
	}

	public virtual bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return false;
	}

	public virtual string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Type: " + requirement.Type;
	}

	public virtual float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		bool flag = Evaluate(requirement, data);
		if (requirement.MustBeTrue)
		{
			if (!flag)
			{
				return 0f;
			}
			return requirement.Score;
		}
		if (!flag)
		{
			return requirement.Score;
		}
		return 0f;
	}

	public virtual (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		bool num = Evaluate(requirement, data);
		return (evaluatesTrue: num, progress: num ? 1f : 0f);
	}

	public virtual (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		return (evaluatesTrue: Evaluate(requirement, data), characters: new List<ulong>(), hasEvaluatedCharacters: false);
	}

	public virtual (bool evaluatesTrue, ulong skinGUID) EvaluateSkin(ContextRequirement requirement, ContextData data)
	{
		return (evaluatesTrue: Evaluate(requirement, data), skinGUID: 0uL);
	}

	public ItemObjectRoot GetItem(ContextData data, ContextRequirement requirement)
	{
		if (data.ItemReference != null)
		{
			return data.ItemReference;
		}
		int num = data.ItemInstanceID;
		switch (requirement.ItemTarget)
		{
		case ItemTargetType.CreatedItem:
		{
			AssetCharacter character2 = _assetManager.GetCharacter(data.CharacterGUID);
			List<AssetCharacterDataInteraction> currentInteractionsInQueue = character2.Data.CurrentInteractionsInQueue;
			for (int i = 0; i < currentInteractionsInQueue.Count; i++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[i];
				if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction.IsActionPerformedVisually)
				{
					num = assetCharacterDataInteraction.ItemCreatedInstanceID;
				}
			}
			if (character2.Data.LastItemCreatedInstanceID != -1)
			{
				num = character2.Data.LastItemCreatedInstanceID;
			}
			break;
		}
		case ItemTargetType.ItemOnTargetedItemPlacementSlot:
		{
			AssetCharacter character2 = _assetManager.GetCharacter(data.CharacterGUID);
			List<AssetCharacterDataInteraction> currentInteractionsInQueue = character2.Data.CurrentInteractionsInQueue;
			for (int j = 0; j < currentInteractionsInQueue.Count; j++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction2 = currentInteractionsInQueue[j];
				if (assetCharacterDataInteraction2.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction2.IsActionPerformedVisually)
				{
					ItemObjectRoot itemOnTargetedItemPlacementSlot = InteractionManager.Instance.GetItemOnTargetedItemPlacementSlot(assetCharacterDataInteraction2, 0uL);
					if (itemOnTargetedItemPlacementSlot != null)
					{
						return itemOnTargetedItemPlacementSlot;
					}
				}
			}
			return null;
		}
		case ItemTargetType.ClickedItem:
			num = data.ItemInstanceID;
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
			AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
			if (character.Data.CarriedItemInstanceID != 0)
			{
				num = character.Data.CarriedItemInstanceID;
			}
			break;
		}
		default:
			Debug.LogError("Undefined ItemTargetType in ContextEvaluator: " + requirement.ItemTarget);
			break;
		}
		if (num != 0)
		{
			return ItemManager.Instance.GetItemByInstanceID(num);
		}
		return null;
	}
}
