using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.AI;

public sealed class ItemFinderRuleManager
{
	public enum NavigateToFirstActionWithItemFinderResult
	{
		Found,
		NoActionFinderFound,
		Unsuported,
		NoFreeItemFound,
		ActionRequiresNoItemFinder
	}

	public struct ItemFinderParams(ulong itemFinderRule, AssetCharacter assetCharacter, ulong slotTypeGUID, ulong locatorTag, UlongAndGuid[] extraLocatorTags, bool ignoreSlotAndLocatorRules, float generatedLocatorDistanceAroundItem, float circleAngle, ulong placementSlotTag, bool checkItemOnPlacementSlot, UlongAndGuid[] tagsToIgnoreLocatorRaycast, bool raycastIgnoreAllItems, int mininumAvailableSlots, bool allSlotsMustBeAvailable, ItemFinderFunctionParam itemFinderFunctionParam)
	{
		public ulong ItemFinderRule = itemFinderRule;

		public AssetCharacter AssetCharacter = assetCharacter;

		public ulong SlotTypeGUID = slotTypeGUID;

		public ulong LocatorTag = locatorTag;

		public UlongAndGuid[] ExtraLocatorTags = extraLocatorTags;

		public bool IgnoreSlotAndLocatorRules = ignoreSlotAndLocatorRules;

		public float GeneratedLocatorDistanceAroundItem = generatedLocatorDistanceAroundItem;

		public float CircleAngle = circleAngle;

		public ulong PlacementSlotTag = placementSlotTag;

		public bool CheckItemOnPlacementSlot = checkItemOnPlacementSlot;

		public bool RaycastIgnoresAllItems = raycastIgnoreAllItems;

		public UlongAndGuid[] TagsToIgnoreLocatorRaycast = tagsToIgnoreLocatorRaycast;

		public int MininumAvailableSlots = mininumAvailableSlots;

		public bool AllSlotsMustBeAvailable = allSlotsMustBeAvailable;

		public ItemFinderFunctionParam ItemFinderFunctionParam = itemFinderFunctionParam;

		public void Deconstruct(out AssetCharacter assetCharacter, out ulong slotTypeGUID, out ulong locatorTag, out UlongAndGuid[] extraLocatorTags, out bool ignoreSlotAndLocatorRules, out float generatedLocatorDistanceAroundItem, out float circleAngle, out ulong placementSlotTag, out bool checkItemOnPlacementSlot, out UlongAndGuid[] tagsToIgnoreLocatorRaycast, out bool raycastIgnoreAllItems, out int mininumAvailableSlots, out bool allSlotsMustBeAvailable)
		{
			assetCharacter = AssetCharacter;
			slotTypeGUID = SlotTypeGUID;
			locatorTag = LocatorTag;
			extraLocatorTags = ExtraLocatorTags;
			ignoreSlotAndLocatorRules = IgnoreSlotAndLocatorRules;
			generatedLocatorDistanceAroundItem = GeneratedLocatorDistanceAroundItem;
			circleAngle = CircleAngle;
			placementSlotTag = PlacementSlotTag;
			checkItemOnPlacementSlot = CheckItemOnPlacementSlot;
			tagsToIgnoreLocatorRaycast = TagsToIgnoreLocatorRaycast;
			raycastIgnoreAllItems = RaycastIgnoresAllItems;
			mininumAvailableSlots = MininumAvailableSlots;
			allSlotsMustBeAvailable = AllSlotsMustBeAvailable;
		}

		public override string ToString()
		{
			string text = ((ExtraLocatorTags != null) ? string.Join(", ", ExtraLocatorTags.ToUlongArray()) : "null");
			string text2 = ((TagsToIgnoreLocatorRaycast != null) ? string.Join(", ", TagsToIgnoreLocatorRaycast.ToUlongArray()) : "null");
			return $"AssetCharacter: {AssetCharacter.Data.FullName}, SlotTypeGUID: {SlotTypeGUID}, LocatorTag: {LocatorTag}, ExtraLocatorTags: {text}, IgnoreSlotAndLocatorRules: {IgnoreSlotAndLocatorRules}, GeneratedLocatorDistanceAroundItem: {GeneratedLocatorDistanceAroundItem}, CircleAngle: {CircleAngle}, PlacementSlotTag: {PlacementSlotTag}, CheckItemOnPlacementSlot: {CheckItemOnPlacementSlot}, TagsToIgnoreLocatorRaycast: {text2}, MininumAvailableSlots: {MininumAvailableSlots}, AllSlotsMustBeAvailable: {AllSlotsMustBeAvailable}";
		}
	}

	public struct FindSittingItemFinderParams(AssetCharacter assetCharacter, ulong slotTypeGUID, ulong chairLocatorTag, UlongAndGuid[] chairExtraLocatorTags, ulong placementSlotTag, bool checkItemOnPlacementSlot, ulong chairSlotTypeGUID, SittingItemFinderRulePlacementSlotRule placementSlotRule, bool targetItemIsOnPlacementSlot)
	{
		public AssetCharacter AssetCharacter = assetCharacter;

		public ulong SlotTypeGUID = slotTypeGUID;

		public bool CheckItemOnPlacementSlot = checkItemOnPlacementSlot;

		public ulong ChairLocatorTag = chairLocatorTag;

		public UlongAndGuid[] ChairExtraLocatorTags = chairExtraLocatorTags;

		public ulong PlacementSlotTag = placementSlotTag;

		public ulong ChairSlotTypeGUID = chairSlotTypeGUID;

		public SittingItemFinderRulePlacementSlotRule PlacementSlotRule = placementSlotRule;

		public bool TargetItemIsOnPlacementSlot = targetItemIsOnPlacementSlot;

		public ItemFinderParams ChairItemFinder => new ItemFinderParams
		{
			AssetCharacter = AssetCharacter,
			SlotTypeGUID = ChairSlotTypeGUID,
			LocatorTag = ChairLocatorTag,
			ExtraLocatorTags = ChairExtraLocatorTags,
			IgnoreSlotAndLocatorRules = false,
			GeneratedLocatorDistanceAroundItem = 0f,
			PlacementSlotTag = 0uL,
			CheckItemOnPlacementSlot = false
		};
	}

	[Flags]
	public enum ItemFinderFunctionParam
	{
		None = 0,
		ReturnOnFirstItemSlotFound = 1,
		ShuffleItems = 2,
		UseLongPath = 4
	}

	private static readonly Lazy<ItemFinderRuleManager> lazy = new Lazy<ItemFinderRuleManager>(() => new ItemFinderRuleManager());

	public static ItemFinderRuleManager Instance => lazy.Value;

	private ItemFinderRuleManager()
	{
	}

	public void AddToItemByTagList(ItemObjectRoot itemRoot)
	{
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemRoot.CatalogueGUID);
		if (itemByGUID == null || !(AssetManager.Instance.GetAsset(itemRoot.LotPlacedOnGUID) is AssetLot assetLot) || itemByGUID.Tag == null)
		{
			return;
		}
		UlongAndGuid[] tag = itemByGUID.Tag;
		foreach (UlongAndGuid ulongAndGuid in tag)
		{
			if (!(ulongAndGuid == 0uL))
			{
				if (assetLot.ItemsByTag.ContainsKey(ulongAndGuid))
				{
					assetLot.ItemsByTag[ulongAndGuid].Add(itemRoot);
					continue;
				}
				assetLot.ItemsByTag.Add(ulongAndGuid, new List<ItemObjectRoot> { itemRoot });
			}
		}
	}

	public static (NavigateToFirstActionWithItemFinderResult result, ActionUnit actionUnit) NavigateToFirstActionWithItemFinder(ActionUnit actionUnit, ulong skinGUID, ContextData actionContextDataForRequirements, int depthRemaining = 10)
	{
		if (depthRemaining <= 0)
		{
			return (result: NavigateToFirstActionWithItemFinderResult.NoActionFinderFound, actionUnit: null);
		}
		Actions actions = Settings.Get<Actions>();
		switch (actionUnit.Type)
		{
		case ActionUnitType.Single:
			if (actionUnit.ItemFinderRule != 0L)
			{
				return (result: NavigateToFirstActionWithItemFinderResult.Found, actionUnit: actionUnit);
			}
			if (actionUnit.RequiredSlotType != 0L)
			{
				return (result: NavigateToFirstActionWithItemFinderResult.Unsuported, actionUnit: null);
			}
			return (result: NavigateToFirstActionWithItemFinderResult.Found, actionUnit: null);
		case ActionUnitType.Skinned:
		{
			SkinProperty property = Settings.Get<Skins>().GetSkinByGUID(skinGUID).GetProperty(actionUnit.SkinTag);
			if (property == null)
			{
				return (result: NavigateToFirstActionWithItemFinderResult.Unsuported, actionUnit: null);
			}
			for (int k = 0; k < property.SkinnedSteps.Length; k++)
			{
				(NavigateToFirstActionWithItemFinderResult, ActionUnit) result4 = NavigateToFirstActionWithItemFinder(actions.GetActionByGUID(property.SkinnedSteps[k].ActionUnit), skinGUID, actionContextDataForRequirements, --depthRemaining);
				if (result4.Item1 != NavigateToFirstActionWithItemFinderResult.NoActionFinderFound)
				{
					return result4;
				}
			}
			return (result: NavigateToFirstActionWithItemFinderResult.Unsuported, actionUnit: null);
		}
		case ActionUnitType.Sequence:
		{
			ActionUnitBackpack[] items = actionUnit.Items;
			foreach (ActionUnitBackpack actionUnitBackpack in items)
			{
				(NavigateToFirstActionWithItemFinderResult, ActionUnit) result2 = NavigateToFirstActionWithItemFinder(actions.GetActionByGUID(actionUnitBackpack.ActionUnit), skinGUID, actionContextDataForRequirements, --depthRemaining);
				if (result2.Item1 != NavigateToFirstActionWithItemFinderResult.NoActionFinderFound)
				{
					return result2;
				}
			}
			break;
		}
		case ActionUnitType.SocialGroupActivity:
			switch (actionUnit.SocialActivityType)
			{
			case SocialActivityType.Performer:
				return NavigateToFirstActionWithItemFinder(actions.GetActionByGUID(actionUnit.Items[0].ActionUnit), skinGUID, actionContextDataForRequirements, --depthRemaining);
			case SocialActivityType.Default:
			{
				ActionUnitBackpack[] items = actionUnit.Items;
				foreach (ActionUnitBackpack actionUnitBackpack2 in items)
				{
					(NavigateToFirstActionWithItemFinderResult, ActionUnit) result3 = NavigateToFirstActionWithItemFinder(actions.GetActionByGUID(actionUnitBackpack2.ActionUnit), skinGUID, actionContextDataForRequirements, depthRemaining - 1);
					if (result3.Item1 == NavigateToFirstActionWithItemFinderResult.Found)
					{
						return result3;
					}
				}
				break;
			}
			}
			return (result: NavigateToFirstActionWithItemFinderResult.Unsuported, actionUnit: null);
		case ActionUnitType.SwitchOnContextRequirement:
		{
			for (int i = 0; i < actionUnit.SwitchRequirements.Length; i++)
			{
				if (ContextEvaluationManager.Instance.Evaluate(actionUnit.SwitchRequirements[i], actionContextDataForRequirements))
				{
					(NavigateToFirstActionWithItemFinderResult, ActionUnit) result = NavigateToFirstActionWithItemFinder(actions.GetActionByGUID(actionUnit.Items[i].ActionUnit), skinGUID, actionContextDataForRequirements, --depthRemaining);
					if (result.Item1 != NavigateToFirstActionWithItemFinderResult.NoActionFinderFound)
					{
						return result;
					}
				}
			}
			return (result: NavigateToFirstActionWithItemFinderResult.Unsuported, actionUnit: null);
		}
		}
		Debug.LogError($"{actionUnit.DisplayName} - {actionUnit.Type}");
		return (result: NavigateToFirstActionWithItemFinderResult.NoActionFinderFound, actionUnit: null);
	}

	public Result<ItemSlotManager.SittingItemSlotResult> GetNearestUsableSittingItemSlot(IEnumerable<int> items, FindSittingItemFinderParams parameters)
	{
		ItemSlotManager.SittingItemSlotResult value = default(ItemSlotManager.SittingItemSlotResult);
		float num = float.MaxValue;
		Vector3 position = parameters.AssetCharacter.Data.Position;
		int num2 = -1;
		foreach (int item in items)
		{
			if (!ItemSlotManager.Instance.GetFreeSittingAndItemSlotsAndLocators(parameters, item, 0uL).IsSuccess(out var value2))
			{
				continue;
			}
			foreach (ItemSlotManager.SittingItemSlotResult item2 in value2)
			{
				float sqrMagnitude = (position - item2.ChairIDAndSlot.LocatorPosition).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					value = item2;
					num2 = item;
				}
			}
		}
		if (num2 == -1)
		{
			return Result<ItemSlotManager.SittingItemSlotResult>.Fail("No valid position found");
		}
		return Result<ItemSlotManager.SittingItemSlotResult>.Ok(value);
	}

	public Result<ItemSlotManager.SittingItemSlotResult> GetUsableConnectedSittingForItem(int itemInstanceID, FindSittingItemFinderParams parameters)
	{
		LogStringBuilder logStringBuilder = null;
		if (Settings.Get<Loggers>().LogItemFinderRuleManager)
		{
			logStringBuilder = new LogStringBuilder();
		}
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
		logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsg($"Getting connected sitting slot for item {itemInstanceID} at position {itemByInstanceID.transform.position}", 180, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
		ItemObjectPlacementSlot itemObjectPlacementSlotOfItemPlacedOn = ItemManager.Instance.GetItemObjectPlacementSlotOfItemPlacedOn(itemInstanceID);
		if (itemObjectPlacementSlotOfItemPlacedOn == null || itemObjectPlacementSlotOfItemPlacedOn.ChairSlotLinked == null || itemObjectPlacementSlotOfItemPlacedOn.ChairSlotLinked.ItemInSlotInstanceID < 0)
		{
			logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError($"No connected sitting slot found for item {itemInstanceID}.", 185, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
			if (logStringBuilder != null)
			{
				Logger<ItemFinderRuleManager>.GetLogger()?.LogCharacter(parameters.AssetCharacter, logStringBuilder.ToString(), "GetUsableConnectedSittingForItem", 187, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
			}
			return Result<ItemSlotManager.SittingItemSlotResult>.Fail("No connected sitting slot found");
		}
		ItemObjectSlot componentInParent = itemObjectPlacementSlotOfItemPlacedOn.GetComponentInParent<ItemObjectSlot>();
		if (componentInParent == null)
		{
			logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError($"Item {itemInstanceID} is not on a valid placement slot with an item slot component.", 194, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
			if (logStringBuilder != null)
			{
				Logger<ItemFinderRuleManager>.GetLogger()?.LogCharacter(parameters.AssetCharacter, logStringBuilder.ToString(), "GetUsableConnectedSittingForItem", 196, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
			}
			return Result<ItemSlotManager.SittingItemSlotResult>.Fail("No item slot found on item");
		}
		float num = float.MaxValue;
		Vector3 position = parameters.AssetCharacter.Data.Position;
		ItemSlotManager.SittingItemSlotResult sittingItemSlotResult = default(ItemSlotManager.SittingItemSlotResult);
		Result<List<ItemSlotManager.SittingItemSlotResult>> freeSittingAndItemSlotsAndLocators = ItemSlotManager.Instance.GetFreeSittingAndItemSlotsAndLocators(parameters, componentInParent.Item.Root.InstanceID, componentInParent.GUID);
		if (freeSittingAndItemSlotsAndLocators.IsSuccess(out var value))
		{
			foreach (ItemSlotManager.SittingItemSlotResult item in value)
			{
				float sqrMagnitude = (position - item.ChairIDAndSlot.LocatorPosition).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					sittingItemSlotResult = item;
				}
			}
			logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgGood($"Nearest connected sitting slot found at distance {Math.Sqrt(num)} with {sittingItemSlotResult}", 219, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
			if (logStringBuilder != null)
			{
				Logger<ItemFinderRuleManager>.GetLogger()?.LogCharacter(parameters.AssetCharacter, logStringBuilder.ToString(), "GetUsableConnectedSittingForItem", 222, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
			}
			return Result<ItemSlotManager.SittingItemSlotResult>.Ok(sittingItemSlotResult);
		}
		logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError($"No valid sitting slot found connected to item {itemInstanceID}.", 227, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
		if (logStringBuilder != null)
		{
			Logger<ItemFinderRuleManager>.GetLogger()?.LogCharacter(parameters.AssetCharacter, logStringBuilder.ToString(), "GetUsableConnectedSittingForItem", 229, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
		}
		return Result<ItemSlotManager.SittingItemSlotResult>.Fail("No valid position found because " + freeSittingAndItemSlotsAndLocators.Error);
	}

	public Result<ItemIDAndSlot> FindNearestPathableAndFreeItemSlotOfFirstItemFinderAction(ActionUnit action, AssetCharacter assetCharacter, ulong skinTypeGUID = 0uL)
	{
		ContextData actionContextDataForRequirements = new ContextData
		{
			CharacterGUID = assetCharacter.GUID,
			OtherCharacterGUID = 0uL,
			ItemInstanceID = -1
		};
		var (navigateToFirstActionWithItemFinderResult, actionUnit) = NavigateToFirstActionWithItemFinder(action, skinTypeGUID, actionContextDataForRequirements);
		if (navigateToFirstActionWithItemFinderResult != NavigateToFirstActionWithItemFinderResult.Found)
		{
			return Result<ItemIDAndSlot>.Fail("No item finder rule found for action " + action.DisplayName);
		}
		if (actionUnit == null)
		{
			return Result<ItemIDAndSlot>.Fail("Action is done without item finder rule " + action.DisplayName);
		}
		float generatedLocatorDistanceAroundItem = (actionUnit.OverrideDistanceForPathFindingToItem ? actionUnit.DistanceForPathfindingToItem : Settings.Get<CharacterLocomotion>().DistanceForPathFindingToItem);
		ItemFinderParams itemFinderParams = new ItemFinderParams
		{
			AssetCharacter = assetCharacter,
			SlotTypeGUID = actionUnit.RequiredSlotType,
			LocatorTag = actionUnit.ItemLocatorToMoveTo,
			ExtraLocatorTags = actionUnit.ExtraItemLocatorToLocomotionTo,
			IgnoreSlotAndLocatorRules = actionUnit.IgnoreLocatorAndSlotRules,
			GeneratedLocatorDistanceAroundItem = generatedLocatorDistanceAroundItem,
			CircleAngle = actionUnit.CircleAngle,
			PlacementSlotTag = actionUnit.PlacementSlotTag,
			CheckItemOnPlacementSlot = (actionUnit.PlacementSlotTag != 0),
			MininumAvailableSlots = actionUnit.MinimumAvailableSlotsRequired,
			AllSlotsMustBeAvailable = actionUnit.AllSlotsMustBeAvailable
		};
		return FindNearestPathableAndFreeItemSlot(actionUnit.ItemFinderRule, itemFinderParams);
	}

	public (NavigateToFirstActionWithItemFinderResult, ItemIDAndSlot) FindNearestPathableAndFreeItemSlotOfFirstItemFinderActionOnLotPlease(ActionUnit action, AssetCharacter assetCharacter, ulong skinTypeGUID, ulong lotGUID)
	{
		ContextData actionContextDataForRequirements = new ContextData
		{
			CharacterGUID = assetCharacter.GUID,
			OtherCharacterGUID = 0uL,
			ItemInstanceID = -1,
			LotGUID = lotGUID
		};
		var (navigateToFirstActionWithItemFinderResult, actionUnit) = NavigateToFirstActionWithItemFinder(action, skinTypeGUID, actionContextDataForRequirements);
		if (navigateToFirstActionWithItemFinderResult != NavigateToFirstActionWithItemFinderResult.Found)
		{
			return (navigateToFirstActionWithItemFinderResult, ItemIDAndSlot.Invalid);
		}
		if (actionUnit == null)
		{
			return (NavigateToFirstActionWithItemFinderResult.ActionRequiresNoItemFinder, ItemIDAndSlot.Invalid);
		}
		float generatedLocatorDistanceAroundItem = (actionUnit.OverrideDistanceForPathFindingToItem ? actionUnit.DistanceForPathfindingToItem : Settings.Get<CharacterLocomotion>().DistanceForPathFindingToItem);
		ItemFinderParams itemFinderParams = new ItemFinderParams
		{
			AssetCharacter = assetCharacter,
			SlotTypeGUID = actionUnit.RequiredSlotType,
			LocatorTag = actionUnit.ItemLocatorToMoveTo,
			ExtraLocatorTags = actionUnit.ExtraItemLocatorToLocomotionTo,
			IgnoreSlotAndLocatorRules = actionUnit.IgnoreLocatorAndSlotRules,
			GeneratedLocatorDistanceAroundItem = generatedLocatorDistanceAroundItem,
			CircleAngle = actionUnit.CircleAngle,
			PlacementSlotTag = action.PlacementSlotTag,
			CheckItemOnPlacementSlot = (action.PlacementSlotTag != 0),
			MininumAvailableSlots = actionUnit.MinimumAvailableSlotsRequired,
			AllSlotsMustBeAvailable = actionUnit.AllSlotsMustBeAvailable
		};
		if (FindNearestPathableAndFreeItemSlotOnLot(actionUnit.ItemFinderRule, lotGUID, itemFinderParams).IsSuccess(out var value))
		{
			return (NavigateToFirstActionWithItemFinderResult.Found, value);
		}
		return (NavigateToFirstActionWithItemFinderResult.NoFreeItemFound, ItemIDAndSlot.Invalid);
	}

	public (ItemFinderParams, NavigateToFirstActionWithItemFinderResult) CreateItemFinderParams(ActionUnit action, AssetCharacter assetCharacter, ulong skinTypeGUID, ItemFinderFunctionParam itemFinderFunctionParam)
	{
		ContextData actionContextDataForRequirements = new ContextData
		{
			CharacterGUID = assetCharacter.GUID,
			OtherCharacterGUID = 0uL,
			ItemInstanceID = -1
		};
		var (navigateToFirstActionWithItemFinderResult, actionUnit) = NavigateToFirstActionWithItemFinder(action, skinTypeGUID, actionContextDataForRequirements);
		if (navigateToFirstActionWithItemFinderResult != NavigateToFirstActionWithItemFinderResult.Found)
		{
			return (default(ItemFinderParams), navigateToFirstActionWithItemFinderResult);
		}
		if (actionUnit == null)
		{
			return (default(ItemFinderParams), NavigateToFirstActionWithItemFinderResult.ActionRequiresNoItemFinder);
		}
		float num = (actionUnit.OverrideDistanceForPathFindingToItem ? actionUnit.DistanceForPathfindingToItem : Settings.Get<CharacterLocomotion>().DistanceForPathFindingToItem);
		return (new ItemFinderParams(actionUnit.ItemFinderRule, assetCharacter, actionUnit.RequiredSlotType, actionUnit.ItemLocatorToMoveTo, actionUnit.ExtraItemLocatorToLocomotionTo, actionUnit.IgnoreLocatorAndSlotRules, num, action.CircleAngle, action.PlacementSlotTag, action.PlacementSlotTag != 0, mininumAvailableSlots: action.MinimumAvailableSlotsRequired, tagsToIgnoreLocatorRaycast: actionUnit.TagsToIgnoreLocatorRaycast, raycastIgnoreAllItems: action.RaycastIgnoreAllItems, allSlotsMustBeAvailable: action.AllSlotsMustBeAvailable, itemFinderFunctionParam: itemFinderFunctionParam), NavigateToFirstActionWithItemFinderResult.Found);
	}

	public (NavigateToFirstActionWithItemFinderResult, ItemIDAndSlot) FindNearestPathableAndFreeItemSlotOfFirstItemFinderActionPlease(ActionUnit action, AssetCharacter assetCharacter, ulong skinTypeGUID, ItemFinderFunctionParam itemFinderFunctionParam)
	{
		var (itemFinderParams, navigateToFirstActionWithItemFinderResult) = CreateItemFinderParams(action, assetCharacter, skinTypeGUID, itemFinderFunctionParam);
		if (navigateToFirstActionWithItemFinderResult != NavigateToFirstActionWithItemFinderResult.Found)
		{
			return (navigateToFirstActionWithItemFinderResult, ItemIDAndSlot.Invalid);
		}
		if (FindNearestPathableAndFreeItemSlot(itemFinderParams.ItemFinderRule, itemFinderParams).IsSuccess(out var value))
		{
			return (NavigateToFirstActionWithItemFinderResult.Found, value);
		}
		return (NavigateToFirstActionWithItemFinderResult.NoFreeItemFound, ItemIDAndSlot.Invalid);
	}

	public Result<ItemIDAndSlot> FindNearestPathableAndFreeItemSlot(ulong itemFinderRule, ItemFinderParams itemFinderParams)
	{
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(itemFinderParams.AssetCharacter);
		if (lotForCharacter == 0L)
		{
			Result<ItemIDAndSlot>.Fail("Target lot null for character " + itemFinderParams.AssetCharacter.Data.FullName);
		}
		return FindNearestPathableAndFreeItemSlotOnLot(itemFinderRule, lotForCharacter, itemFinderParams);
	}

	public Result<ItemIDAndSlot> FindNearestPathableAndFreeItemSlotOnLot(ulong itemFinderRule, ulong targetLot, ItemFinderParams itemFinderParams)
	{
		List<int> list = new List<int>();
		ItemFinderRule itemRuleByGUID = Settings.Get<ItemFinderRules>().GetItemRuleByGUID(itemFinderRule);
		if (itemRuleByGUID != null && itemRuleByGUID.ItemFinderSubRules != null)
		{
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(targetLot);
			if (lotByGUID == null)
			{
				Logger<ItemFinderRuleManager>.GetLogger()?.LogMsg($"Lot null for lot GUID {targetLot}.", "FindNearestPathableAndFreeItemSlotOnLot", 366, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
				return Result<ItemIDAndSlot>.Fail($"Lot null for lot GUID {targetLot}");
			}
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Get items matching item finder rule in lot", "FindNearestPathableAndFreeItemSlotOnLot", 360, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
			GetItemsMatchingItemFinderRuleInLot(itemRuleByGUID, lotByGUID, list);
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
			Logger<ItemFinderRuleManager>.GetLogger()?.LogMsg($"Found {list.Count} items for rule {itemRuleByGUID.DisplayName} on lot {targetLot}.", "FindNearestPathableAndFreeItemSlotOnLot", 369, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
		}
		UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Get nearest usable item slot", "FindNearestPathableAndFreeItemSlotOnLot", 371, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
		Result<ItemIDAndSlot> nearestUsableItemSlot = ItemSlotManager.Instance.GetNearestUsableItemSlot(list, itemFinderParams);
		CodeProfiler autonomyUpdateProfiler = UpdateCharacterAutonomy.AutonomyUpdateProfiler;
		if (autonomyUpdateProfiler != null)
		{
			autonomyUpdateProfiler.StopOneLevel();
			return nearestUsableItemSlot;
		}
		return nearestUsableItemSlot;
	}

	public Result<ItemSlotManager.SittingItemSlotResult> FindNearestPathableAndFreeSittingItemSlot(FindSittingItemFinderParams findSittingItemFinderParams, ulong targetItemFinderRule)
	{
		LogStringBuilder logStringBuilder = null;
		if (Settings.Get<Loggers>().LogItemFinderRuleManager)
		{
			logStringBuilder = new LogStringBuilder();
		}
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(findSittingItemFinderParams.AssetCharacter);
		if (lotForCharacter == 0L)
		{
			return Result<ItemSlotManager.SittingItemSlotResult>.Fail("Target lot null for character " + findSittingItemFinderParams.AssetCharacter.Data.FullName);
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotForCharacter);
		List<int> list = new List<int>();
		ItemFinderRule itemRuleByGUID = Settings.Get<ItemFinderRules>().GetItemRuleByGUID(targetItemFinderRule);
		if (itemRuleByGUID != null && itemRuleByGUID.ItemFinderSubRules != null)
		{
			GetItemsMatchingItemFinderRuleInLot(itemRuleByGUID, lotByGUID, list, logStringBuilder?.ForSubFunction());
		}
		logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsg($"Total items found matching sitting item finder rule: {list.Count}", 395, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
		Result<ItemSlotManager.SittingItemSlotResult> nearestUsableSittingItemSlot = GetNearestUsableSittingItemSlot(list, findSittingItemFinderParams);
		if (logStringBuilder != null)
		{
			logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsg(nearestUsableSittingItemSlot.IsSuccess(out var value) ? $"Nearest sitting item slot found: {value}" : "No usable sitting item slot found", 401, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
			Logger<ItemFinderRuleManager>.GetLogger()?.LogMsg(logStringBuilder.ToString(), "FindNearestPathableAndFreeSittingItemSlot", 402, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
		}
		return nearestUsableSittingItemSlot;
	}

	public int FindNearestPathableAndFreeItemInstanceID(ActionUnit action, AssetCharacter assetCharacter)
	{
		if (FindNearestPathableAndFreeItemSlotOfFirstItemFinderAction(action, assetCharacter, 0uL).IsSuccess(out var value))
		{
			return value.ItemInstanceID;
		}
		return -1;
	}

	public void GetItemsMatchingItemFinderRuleInLot(ItemFinderRule rule, AssetLot lot, List<int> itemsFound, LogStringBuilder paramLogBuilder = null)
	{
		LogStringBuilder logStringBuilder = paramLogBuilder;
		if (Settings.Get<Loggers>().LogItemFinderRuleManager)
		{
			logStringBuilder = new LogStringBuilder();
		}
		logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsg("Getting items matching item finder rule " + rule.DisplayName, 423, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
		if (lot == null)
		{
			logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError("Lot is null", 427, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
			return;
		}
		Items items = Settings.Get<Items>();
		List<int> list = new List<int>();
		if (!rule.CanUseRecentlyUsedItems)
		{
			List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
			if (selectedCharactersGUID.Count > 0)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharactersGUID[0]);
				for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
				{
					AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
					if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Interaction)
					{
						if (!list.Contains(assetCharacterMemoryLogSaveData.Data.ItemInstanceID) && ItemManager.Instance.GetItemByInstanceID(assetCharacterMemoryLogSaveData.Data.ItemInstanceID) != null)
						{
							list.Add(assetCharacterMemoryLogSaveData.Data.ItemInstanceID);
						}
						if (assetCharacterMemoryLogSaveData.StartTime < ParaTime.TotalMinutes - rule.Cooldown)
						{
							break;
						}
					}
				}
			}
		}
		ItemFinderSubRule[] itemFinderSubRules = rule.ItemFinderSubRules;
		foreach (ItemFinderSubRule itemFinderSubRule in itemFinderSubRules)
		{
			List<ItemObjectRoot> list2 = lot.LotItems;
			if (itemFinderSubRule.MustHaveTag != 0L && lot.ItemsByTag.ContainsKey(itemFinderSubRule.MustHaveTag))
			{
				list2 = lot.ItemsByTag[itemFinderSubRule.MustHaveTag];
			}
			UpdateCharacterAutonomy.TotalCheckedItemsForAutonomyRules += list2.Count;
			foreach (ItemObjectRoot item in list2)
			{
				if (item == null || !item.gameObject.activeInHierarchy || itemsFound.Contains(item.InstanceID))
				{
					continue;
				}
				if (list.Contains(item.InstanceID))
				{
					logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError("Item " + item.name + " is in forbidden items list", 476, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
					continue;
				}
				UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.Start("CompareGenericStateList", "GetItemsMatchingItemFinderRuleInLot", 480, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
				if (rule.UseGenericRequirements && !CompareGenericStateList(item))
				{
					logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError("Item " + item.name + " doesn't match generic requirements", 483, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
					continue;
				}
				UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.StopOneLevel();
				CatalogueItem itemByGUID = items.GetItemByGUID(item.CatalogueGUID);
				UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.Start("CompareTags", "GetItemsMatchingItemFinderRuleInLot", 491, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
				if (!CompareTags(itemFinderSubRule.MustHaveTag, itemFinderSubRule.ExtraMustHaveTags.ToUlongArray(), itemByGUID.Tag))
				{
					logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError("Item " + item.name + " doesn't match tags requirements", 494, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
					continue;
				}
				UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.StopOneLevel();
				UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.Start("CheckRequirements", "GetItemsMatchingItemFinderRuleInLot", 501, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
				if (!CheckRequirements(itemFinderSubRule.Requirements, item))
				{
					UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
					logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError("Item " + item.name + " doesn't match requirements", 505, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
				}
				else
				{
					UpdateCharacterAutonomy.AutonomyItemFinderRuleProfiler?.StopOneLevel();
					logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgGood("Item " + item.name + " matches item finder rule", 510, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
					itemsFound.Add(item.InstanceID);
				}
			}
		}
		if (paramLogBuilder == null && logStringBuilder != null)
		{
			Logger<ItemFinderRuleManager>.GetLogger()?.LogMsg(logStringBuilder.ToString(), "GetItemsMatchingItemFinderRuleInLot", 516, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
		}
	}

	public List<int> GetItemsMatchingSittingItemFinderRule(ulong sittingItemFinderRule, IEnumerable<ulong> lots)
	{
		SittingItemFinderRule sittingRuleByGUID = Settings.Get<ItemFinderRules>().GetSittingRuleByGUID(sittingItemFinderRule);
		if (sittingRuleByGUID == null)
		{
			return new List<int>();
		}
		ItemFinderRule itemRuleByGUID = Settings.Get<ItemFinderRules>().GetItemRuleByGUID(sittingRuleByGUID.TargetItemFinderRule);
		if (itemRuleByGUID == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (ulong lot2 in lots)
		{
			AssetLot lot = AssetManager.Instance.GetAsset(lot2) as AssetLot;
			GetItemsMatchingItemFinderRuleInLot(itemRuleByGUID, lot, list);
		}
		return list;
	}

	public List<int> GetItemsMatchingItemFinderRule(ulong itemFinderRule, IEnumerable<ulong> lots)
	{
		ItemFinderRule itemRuleByGUID = Settings.Get<ItemFinderRules>().GetItemRuleByGUID(itemFinderRule);
		if (itemRuleByGUID == null || itemRuleByGUID.ItemFinderSubRules == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (ulong lot2 in lots)
		{
			AssetLot lot = AssetManager.Instance.GetAsset(lot2) as AssetLot;
			GetItemsMatchingItemFinderRuleInLot(itemRuleByGUID, lot, list);
		}
		return list;
	}

	public bool CanPathfindTo(AssetCharacter characterAsset, int itemInstanceId, ulong ItemLocatorToLocomotionTo)
	{
		if (ItemLocatorToLocomotionTo == 0L)
		{
			return true;
		}
		List<LocatorData> list = ItemLocatorManager.Instance.GetItemLocatorsByTag(itemInstanceId, ItemLocatorToLocomotionTo, characterModel: characterAsset.Data.CurrentCharacterModelGUID, characterHeight: characterAsset.Visual.Data.CharacterHeight, slotTypeGUID: 0uL);
		if (list != null && list.Count > 0)
		{
			Vector3 position = list[0].Position;
			position.y = characterAsset.Data.Position.y;
			NavMeshPath navMeshPath = new NavMeshPath();
			int characterNavmeshAreaMaskUsable = PathfindingManager.GetCharacterNavmeshAreaMaskUsable(characterAsset);
			NavMesh.CalculatePath(characterAsset.Data.Position, position, characterNavmeshAreaMaskUsable, navMeshPath);
			return navMeshPath.status == NavMeshPathStatus.PathComplete;
		}
		return false;
	}

	public bool ItemMatchAnyItemFinderSubrules(int itemInstanceID, ulong itemFinderRule, LogStringBuilder logStringBuilder = null)
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
		ItemFinderRule itemRuleByGUID = Settings.Get<ItemFinderRules>().GetItemRuleByGUID(itemFinderRule);
		if (itemByInstanceID == null || itemRuleByGUID == null)
		{
			logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError($"->Item or rule is null (itemInstanceID: {itemInstanceID}, itemFinderRule: {itemFinderRule})", 582, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
			return false;
		}
		return ItemMatchAnyItemFinderSubrules(itemRuleByGUID, itemByInstanceID, logStringBuilder);
	}

	public bool ItemMatchAnyItemFinderSubrules(ItemFinderRule rule, ItemObjectRoot rootItem, LogStringBuilder logStringBuilder = null)
	{
		if (rule.UseGenericRequirements && !CompareGenericStateList(rootItem))
		{
			logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError("->Item " + rootItem.name + " doesn't match generic requirements", 593, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
			Logger<ItemFinderRuleManager>.GetLogger()?.LogItemFinderRule(rootItem, rule, "Generic state list failed", "ItemMatchAnyItemFinderSubrules", 594, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
			return false;
		}
		if (rule.ItemFinderSubRules == null)
		{
			logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError("->Item " + rootItem.name + " doesn't have any sub rule to check", 600, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
			Logger<ItemFinderRuleManager>.GetLogger()?.LogItemFinderRule(rootItem, rule, "Item finder rule is null", "ItemMatchAnyItemFinderSubrules", 601, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs");
			return false;
		}
		ItemFinderSubRule[] itemFinderSubRules = rule.ItemFinderSubRules;
		foreach (ItemFinderSubRule subRule in itemFinderSubRules)
		{
			if (ItemMatchItemFinderSubRule(subRule, rootItem))
			{
				logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgGood("->Item " + rootItem.name + " matches item finder rule", 609, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
				return true;
			}
		}
		logStringBuilder?.AppendLine(Logger<ItemFinderRuleManager>.GetUrledMsgError("->Item " + rootItem.name + " doesn't match any of the sub rules", 614, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ItemFinderRuleManager.cs"));
		return false;
	}

	private bool ItemMatchItemFinderSubRule(ItemFinderSubRule subRule, ItemObjectRoot rootItem)
	{
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(rootItem.CatalogueGUID);
		if (CompareTags(subRule.MustHaveTag, subRule.ExtraMustHaveTags.ToUlongArray(), itemByGUID.Tag) && CheckRequirements(subRule.Requirements, rootItem))
		{
			return true;
		}
		return false;
	}

	private bool CompareTags(ulong mustHaveRuleTag, ulong[] extraRuleTags, UlongAndGuid[] catalogueTags)
	{
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		if (mustHaveRuleTag != 0L && !buildModeCatalogTags.CompareTagToTags(mustHaveRuleTag, catalogueTags))
		{
			return false;
		}
		if (extraRuleTags != null && extraRuleTags.Length != 0)
		{
			bool flag = false;
			foreach (ulong num in extraRuleTags)
			{
				if (num != 0L && buildModeCatalogTags.CompareTagToTags(num, catalogueTags))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckRequirements(ContextRequirement[] requirements, ItemObjectRoot rootItem)
	{
		if (requirements == null || requirements.Length == 0)
		{
			return true;
		}
		foreach (ContextRequirement requirement in requirements)
		{
			if (!ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
			{
				ItemReference = rootItem
			}))
			{
				return false;
			}
		}
		return true;
	}

	private bool CompareGenericStateList(ItemObjectRoot rootItem)
	{
		ContextRequirement[] genericRequirements = Settings.Get<ItemFinderRules>().GenericRequirements;
		foreach (ContextRequirement requirement in genericRequirements)
		{
			if (!ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
			{
				ItemReference = rootItem
			}))
			{
				return false;
			}
		}
		return true;
	}
}
