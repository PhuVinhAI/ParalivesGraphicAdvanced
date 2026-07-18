using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Actions : SettingBase
{
	[Header("Actions")]
	[GenerateDuplicationAPI("")]
	public ActionUnit[] AllActions;

	[Header("Postures")]
	[IgnoreGenerateSettingAPI]
	public Posture[] AllPostures;

	[IgnoreGenerateSettingAPI]
	public PostureTransition[] AllPostureTransitions;

	[IgnoreGenerateSettingAPI]
	public PostureGroupForMultitaskingValidation[] PostureGroupsForMultitaskingValidation;

	[IgnoreGenerateSettingAPI]
	public DefaultPosture[] DefaultPostures;

	[Tooltip("The action that will be performed when the character is in a hangout and no other action is specified.")]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[IgnoreGenerateSettingAPI]
	public ulong DefaultHangoutAction;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[IgnoreGenerateSettingAPI]
	public ulong DefaultLocomotionAction;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[IgnoreGenerateSettingAPI]
	public ulong ChangeOutfitTransitionAction;

	[Header("Debug")]
	[Tooltip("When activated, mouse hovering the interactions in the interaction queue will show why an interaction is or is not compatible for multitasking.")]
	[IgnoreGenerateSettingAPI]
	public Action ToggleMultitaskingCompatibilityReport;

	public ActionUnit GetActionByGUID(ulong GUID)
	{
		ActionUnit[] allActions = AllActions;
		foreach (ActionUnit actionUnit in allActions)
		{
			if (actionUnit.GUID == GUID)
			{
				return actionUnit;
			}
		}
		return null;
	}

	public bool IsDefaultStandingPosture(ulong postureGUID)
	{
		if (postureGUID == 0L)
		{
			return true;
		}
		DefaultPosture[] defaultPostures = DefaultPostures;
		for (int i = 0; i < defaultPostures.Length; i++)
		{
			if (defaultPostures[i].Posture == postureGUID)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsDefaultStandingPosture(ulong postureGUID, ulong characterGUID)
	{
		if (postureGUID == 0L)
		{
			Debug.LogError("PostureGUID is 0, this should not happen");
		}
		DefaultPosture[] defaultPostures = DefaultPostures;
		foreach (DefaultPosture defaultPosture in defaultPostures)
		{
			if (defaultPosture.Posture == postureGUID && CharacterManager.Instance.CharacterHasCharacterRequirement(characterGUID, defaultPosture.CharacterRequirement))
			{
				return true;
			}
		}
		return false;
	}

	public ulong GetDefaultPostureForCharacter(ulong characterGUID)
	{
		DefaultPosture[] defaultPostures = DefaultPostures;
		foreach (DefaultPosture defaultPosture in defaultPostures)
		{
			if (CharacterManager.Instance.CharacterHasCharacterRequirement(characterGUID, defaultPosture.CharacterRequirement))
			{
				return defaultPosture.Posture;
			}
		}
		return 0uL;
	}

	public Posture GetPostureByGUID(ulong postureGUID)
	{
		Posture[] allPostures = AllPostures;
		foreach (Posture posture in allPostures)
		{
			if (posture.GUID == postureGUID)
			{
				return posture;
			}
		}
		return null;
	}

	public override void Start()
	{
		SetCallbacks();
		ToggleMultitaskingCompatibilityReport = delegate
		{
			bool showMultitaskingDebugToolTipInInteractionQueue = InteractionManager.Instance.ShowMultitaskingDebugToolTipInInteractionQueue;
			showMultitaskingDebugToolTipInInteractionQueue = !showMultitaskingDebugToolTipInInteractionQueue;
			InteractionManager.Instance.ShowMultitaskingDebugToolTipInInteractionQueue = showMultitaskingDebugToolTipInInteractionQueue;
			UI.Get<UIPrompt>().ShowOk("UIPrompt_MultitaskingDebugging", showMultitaskingDebugToolTipInInteractionQueue ? "UIPrompt_MultitaskingDebuggingActiveMessage" : "UIPrompt_MultitaskingDebuggingInactiveMessage", null, 0uL);
		};
	}

	public override void UpdateWhenDirty()
	{
		SetCallbacks();
	}

	private void SetCallbacks()
	{
		ActionUnit[] allActions = AllActions;
		foreach (ActionUnit action in allActions)
		{
			action.ActionDuplicate = delegate
			{
				ActionUnitDuplicator.Duplicate(action);
				UIInspector[] array = UnityEngine.Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
			};
			action.DrawLinesOnAllItemsMatching = delegate
			{
				DrawLinesOnAllItemsMatching(action);
			};
			action.DrawLinesOnAllSittingItemsMatching = delegate
			{
				DrawLinesOnAllSittingItemsMatching(action);
			};
			action.DrawLinesOnNearestFree = delegate
			{
				DrawLinesOnNearestFree(action);
			};
			action.DrawGenericLocatorsOnSelectedItem = delegate
			{
				DrawGenericLocatorsOnSelectedItem(action);
			};
		}
	}

	private void DrawGenericLocatorsOnSelectedItem(ActionUnit action)
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Debug.LogError("Select an item.");
			return;
		}
		List<ItemIDAndSlot> list = new List<ItemIDAndSlot>();
		ItemSlotManager.Instance.FindValidGenericLocators(itemObjectRoot, action.DistanceForPathfindingToItem, action.CircleAngle, action.TagsToIgnoreLocatorRaycast, action.RaycastIgnoreAllItems, list, drawGizmos: true);
		Debug.Log($"Found {list.Count} valid locators for item {itemObjectRoot.name} with action {action.DisplayName}.");
	}

	private void DrawLinesOnAllSittingItemsMatching(ActionUnit action)
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != 1)
		{
			Debug.LogError("Select one character to use this feature.");
			return;
		}
		ItemSlotManager instance = ItemSlotManager.Instance;
		ContextData actionContextDataForRequirements = new ContextData
		{
			CharacterGUID = selectedCharactersGUID[0],
			OtherCharacterGUID = 0uL,
			ItemInstanceID = -1
		};
		var (navigateToFirstActionWithItemFinderResult, actionUnit) = ItemFinderRuleManager.NavigateToFirstActionWithItemFinder(action, 0uL, actionContextDataForRequirements);
		if (navigateToFirstActionWithItemFinderResult != ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Found)
		{
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharactersGUID[0]);
		List<ulong> lots = LotManager.Instance.Lots.Select((AssetLot x) => x.GUID).ToList();
		List<int> itemsMatchingSittingItemFinderRule = ItemFinderRuleManager.Instance.GetItemsMatchingSittingItemFinderRule(actionUnit.SittingItemFinderRule, lots);
		SittingItemFinderRule sittingRuleByGUID = Settings.Get<ItemFinderRules>().GetSittingRuleByGUID(actionUnit.SittingItemFinderRule);
		if (sittingRuleByGUID == null)
		{
			Debug.LogError($"Sitting ItemFinderRule with GUID {actionUnit.SittingItemFinderRule} not found.");
			return;
		}
		foreach (int item in itemsMatchingSittingItemFinderRule)
		{
			ItemFinderRuleManager.FindSittingItemFinderParams parameters = new ItemFinderRuleManager.FindSittingItemFinderParams(characterByGUID, actionUnit.RequiredSlotType, actionUnit.ItemLocatorToLocomotionTo, actionUnit.ExtraItemLocatorToLocomotionTo, actionUnit.PlacementSlotTag, actionUnit.PlacementSlotTag != 0, sittingRuleByGUID.ItemSlotTypeForSitting, sittingRuleByGUID.PlacementSlotRule, sittingRuleByGUID.TargetItemIsOnPlacementSlot);
			if (!instance.GetFreeSittingAndItemSlotsAndLocators(parameters, item, 0uL).IsSuccess(out var value))
			{
				continue;
			}
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(item);
			foreach (ItemSlotManager.SittingItemSlotResult item2 in value)
			{
				_ = item2;
				GizmosManager.Instance.DrawLine(itemByInstanceID.transform.position, itemByInstanceID.transform.position + Vector3.up * 2f, 4f, Color.green);
			}
		}
	}

	private void DrawLinesOnNearestFree(ActionUnit action)
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != 1)
		{
			Debug.LogError("Select one character to use this feature.");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharactersGUID[0]);
		var (navigateToFirstActionWithItemFinderResult, itemIDAndSlot) = ItemFinderRuleManager.Instance.FindNearestPathableAndFreeItemSlotOfFirstItemFinderActionPlease(action, characterByGUID, 0uL, ItemFinderRuleManager.ItemFinderFunctionParam.None);
		switch (navigateToFirstActionWithItemFinderResult)
		{
		case ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.NoFreeItemFound:
			Debug.Log("There is no free items found for action Action " + action.DisplayName + ".");
			break;
		case ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.ActionRequiresNoItemFinder:
			Debug.Log("Action " + action.DisplayName + " does not require item finder.");
			GizmosManager.Instance.DrawLine(characterByGUID.Data.Position, characterByGUID.Data.Position + Vector3.up * 2f, 4f, Color.green);
			break;
		default:
			Debug.LogError($"Unexpected result {navigateToFirstActionWithItemFinderResult} for action {action.DisplayName}.");
			break;
		case ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Found:
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemIDAndSlot.ItemInstanceID);
			GizmosManager.Instance.DrawLine(itemByInstanceID.transform.position, itemByInstanceID.transform.position + Vector3.up * 2f, 4f, Color.green);
			GizmosManager.Instance.DrawLine(itemIDAndSlot.LocatorPosition, itemIDAndSlot.LocatorPosition + Vector3.up * 2f, 4f, Color.yellow);
			break;
		}
		}
	}

	private void DrawLinesOnAllItemsMatching(ActionUnit action)
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != 1)
		{
			Debug.LogError("Select one character to use this feature.");
			return;
		}
		ItemSlotManager instance = ItemSlotManager.Instance;
		ContextData actionContextDataForRequirements = new ContextData
		{
			CharacterGUID = selectedCharactersGUID[0],
			OtherCharacterGUID = 0uL,
			ItemInstanceID = -1
		};
		var (navigateToFirstActionWithItemFinderResult, actionUnit) = ItemFinderRuleManager.NavigateToFirstActionWithItemFinder(action, 0uL, actionContextDataForRequirements);
		if (navigateToFirstActionWithItemFinderResult != ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Found)
		{
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharactersGUID[0]);
		List<ulong> lots = LotManager.Instance.Lots.Select((AssetLot x) => x.GUID).ToList();
		List<int> itemsMatchingItemFinderRule = ItemFinderRuleManager.Instance.GetItemsMatchingItemFinderRule(actionUnit.ItemFinderRule, lots);
		ItemFinderRuleManager.ItemFinderParams itemFinderParams = new ItemFinderRuleManager.ItemFinderParams(generatedLocatorDistanceAroundItem: actionUnit.OverrideDistanceForPathFindingToItem ? actionUnit.DistanceForPathfindingToItem : Settings.Get<CharacterLocomotion>().DistanceForPathFindingToItem, itemFinderRule: actionUnit.ItemFinderRule, assetCharacter: characterByGUID, slotTypeGUID: actionUnit.RequiredSlotType, locatorTag: actionUnit.ItemLocatorToLocomotionTo, extraLocatorTags: actionUnit.ExtraItemLocatorToLocomotionTo, ignoreSlotAndLocatorRules: actionUnit.IgnoreLocatorAndSlotRules, circleAngle: actionUnit.CircleAngle, placementSlotTag: actionUnit.PlacementSlotTag, checkItemOnPlacementSlot: actionUnit.PlacementSlotTag != 0, tagsToIgnoreLocatorRaycast: actionUnit.TagsToIgnoreLocatorRaycast, raycastIgnoreAllItems: actionUnit.RaycastIgnoreAllItems, mininumAvailableSlots: 0, allSlotsMustBeAvailable: false, itemFinderFunctionParam: ItemFinderRuleManager.ItemFinderFunctionParam.None);
		foreach (int item in itemsMatchingItemFinderRule)
		{
			if (!instance.GetFreeItemSlotsAndLocators(itemFinderParams, item).IsSuccess(out var value))
			{
				continue;
			}
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(item);
			foreach (ItemIDAndSlot item2 in value)
			{
				GizmosManager.Instance.DrawLine(itemByInstanceID.transform.position, itemByInstanceID.transform.position + Vector3.up * 2f, 4f, Color.green);
				GizmosManager.Instance.DrawLine(item2.LocatorPosition, item2.LocatorPosition + Vector3.up * 2f, 4f, Color.yellow);
			}
		}
	}
}
