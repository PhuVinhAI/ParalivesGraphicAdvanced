using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class ItemSlotManager
{
	public struct SittingItemSlotResult(int targetItemInstanceID, ItemIDAndSlot targetItemIDAndSlot, ItemIDAndSlot chairIDAndSlot)
	{
		public int TargetItemInstanceID = targetItemInstanceID;

		public ItemIDAndSlot TargetItemIDAndSlot = targetItemIDAndSlot;

		public ItemIDAndSlot ChairIDAndSlot = chairIDAndSlot;

		public override readonly string ToString()
		{
			return $"TargetItemInstanceID: {TargetItemInstanceID}, TargetItemIDAndSlot: {TargetItemIDAndSlot}, ChairIDAndSlot: {ChairIDAndSlot}";
		}
	}

	public Dictionary<int, ItemObjectRoot> ItemsWithSlots = new Dictionary<int, ItemObjectRoot>();

	private static ItemSlotManager _instance;

	private List<ItemObjectSlot> _emptyList = new List<ItemObjectSlot>();

	public static ItemSlotManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ItemSlotManager();
			}
			return _instance;
		}
	}

	public void TryAddItemToSlotList(ItemObjectRoot root)
	{
		if (root.GetChildren<ItemObjectSlot>().Count != 0 && !ItemsWithSlots.ContainsKey(root.InstanceID))
		{
			ItemsWithSlots.Add(root.InstanceID, root);
		}
	}

	public void TryRemoveItemFromSlotList(ItemObjectRoot root)
	{
		if (ItemsWithSlots.ContainsKey(root.InstanceID))
		{
			ItemsWithSlots.Remove(root.InstanceID);
		}
	}

	public List<ItemIDAndSlot> GetCharacterCurrentUsedItemSlots(ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character == null)
		{
			return new List<ItemIDAndSlot>();
		}
		return GetCharacterCurrentUsedItemSlots(character);
	}

	public List<ItemIDAndSlot> GetCharacterCurrentUsedItemSlots(AssetCharacter character)
	{
		List<ItemIDAndSlot> list = new List<ItemIDAndSlot>();
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.State == AssetCharacterDataInteractionState.Running && item.UsedItem.IsSome(out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public bool IsSlotOccupiedOrBlocked(ulong slotGUID, int itemInstanceID)
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				if (item.State == AssetCharacterDataInteractionState.Running && item.ItemInstanceID == itemInstanceID && item.UsedItem.IsSome(out var value) && value.ItemInstanceID == itemInstanceID && value.ItemSlotGUID.Contains(slotGUID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsSlotOccupiedOrBlockedOrTargeted(ulong slotGUID, int itemInstanceID, bool checkPendingInteractions = false, IEnumerable<ulong> ignoredCharacters = null, LogStringBuilder logBuilder = null)
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (ignoredCharacters != null && ignoredCharacters.Contains(character.GUID))
			{
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsgGood($">Character {character.GUID} is ignored.", 86, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				if (logBuilder == null)
				{
					Logger<ItemSlotManager>.GetLogger()?.LogItemSlot(itemInstanceID, slotGUID, $"Character {character.GUID} is ignored", "IsSlotOccupiedOrBlockedOrTargeted", 88, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
				}
				continue;
			}
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				bool num;
				if (!checkPendingInteractions)
				{
					num = item.State != AssetCharacterDataInteractionState.Running;
				}
				else
				{
					if (item.State == AssetCharacterDataInteractionState.Running)
					{
						goto IL_00e7;
					}
					num = item.State != AssetCharacterDataInteractionState.Pending;
				}
				if (num)
				{
					continue;
				}
				goto IL_00e7;
				IL_00e7:
				if (item.ItemInstanceID != itemInstanceID)
				{
					continue;
				}
				if (item.UsedItem.IsSome(out var value) && value.ItemInstanceID == itemInstanceID && value.ItemSlotGUID.Contains(slotGUID))
				{
					logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsgError("->Slot is used by character " + character.Data.FirstName, 99, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
					if (logBuilder == null)
					{
						Logger<ItemSlotManager>.GetLogger()?.LogItemSlot(itemInstanceID, slotGUID, "Slot is used by character " + character.Data.FirstName, "IsSlotOccupiedOrBlockedOrTargeted", 101, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
					}
					return true;
				}
				if (item.TargetItem.IsSome(out var value2) && value2.ItemInstanceID == itemInstanceID && value2.ItemSlotGUID.Contains(slotGUID))
				{
					logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsgError("->Slot is targeted by character " + character.Data.FirstName, 106, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
					if (logBuilder == null)
					{
						Logger<ItemSlotManager>.GetLogger()?.LogItemSlot(itemInstanceID, slotGUID, "Slot is targeted by character " + character.Data.FirstName, "IsSlotOccupiedOrBlockedOrTargeted", 108, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
					}
					return true;
				}
			}
		}
		logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsgGood($"->Slot is free when checked with checkPendingInteractions: {checkPendingInteractions}</color>", 113, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
		if (logBuilder == null)
		{
			Logger<ItemSlotManager>.GetLogger()?.LogItemSlot(itemInstanceID, slotGUID, $"<color=#449944>Slot is free when checked with checkPendingInteractions: {checkPendingInteractions}</color>", "IsSlotOccupiedOrBlockedOrTargeted", 115, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
		}
		return false;
	}

	public bool HasAnyFreeSlotOfType(int itemInstanceID, ulong slotType, bool checkPendingInteractions = false, IEnumerable<ulong> ignoredCharacters = null, LogStringBuilder logStringBuilder = null)
	{
		ulong genericSlotGUID = Settings.Get<ItemSlots>().GenericSlotGUID;
		logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg(string.Format("Checking if item {0} has any free slot of type {1} with checkPendingInteractions: {2} and ignoredCharacters: {3}", itemInstanceID, slotType, checkPendingInteractions, (ignoredCharacters != null) ? string.Join(", ", ignoredCharacters.Select((ulong x) => x.ToString()).ToArray()) : "null"), 122, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
		if (slotType == genericSlotGUID)
		{
			logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-> Checking for generic slot type, any slot type is valid", 126, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			return !IsItemTargettedByAnyCharacter(itemInstanceID, logStringBuilder?.ForSubFunction());
		}
		if (!ItemsWithSlots.ContainsKey(itemInstanceID))
		{
			logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsgError("->Item has no slots", 132, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			Logger<ItemSlotManager>.GetLogger()?.LogItemSlot(itemInstanceID, slotType, "Item has no slots types", "HasAnyFreeSlotOfType", 133, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
			return false;
		}
		ItemObjectRoot itemObjectRoot = ItemsWithSlots[itemInstanceID];
		if (itemObjectRoot.SlotsAreIllegal)
		{
			logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsgError("->Item has illegal slots, any slot is considered occupied", 140, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			return false;
		}
		foreach (ItemObjectSlot child in itemObjectRoot.GetChildren<ItemObjectSlot>())
		{
			if (child.SlotType == slotType && child.gameObject.activeInHierarchy && !IsSlotOccupiedOrBlockedOrTargeted(child.GUID, itemInstanceID, checkPendingInteractions, ignoredCharacters, logStringBuilder?.ForSubFunction()))
			{
				logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsgGood($"->Found free slot with GUID {child.GUID}", 154, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				return true;
			}
		}
		logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsgError($"->No free slot found of type {slotType} found", 159, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
		return false;
	}

	public ulong GetCharacterAtSlot(ulong slotGUID, int itemInstanceID)
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				if (item.State == AssetCharacterDataInteractionState.Running && item.ItemInstanceID == itemInstanceID && item.UsedItem.IsSome(out var value) && value.ItemSlotGUID.Contains(slotGUID))
				{
					return character.GUID;
				}
			}
		}
		return 0uL;
	}

	public List<ItemObjectSlot> GetActiveItemObjectSlots(int itemInstanceID)
	{
		ItemObjectRoot value = null;
		if (!ItemsWithSlots.TryGetValue(itemInstanceID, out value))
		{
			return _emptyList;
		}
		if (value.SlotsAreIllegal)
		{
			return _emptyList;
		}
		List<ItemObjectSlot> list = new List<ItemObjectSlot>();
		foreach (ItemObjectSlot child in value.GetChildren<ItemObjectSlot>())
		{
			if (child.gameObject.activeInHierarchy)
			{
				list.Add(child);
			}
		}
		return list;
	}

	public ItemObjectSlot GetItemObjectSlotByGUID(int itemInstanceID, ulong slotGUID)
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
		if (itemByInstanceID == null)
		{
			return null;
		}
		foreach (ItemObjectSlot child in itemByInstanceID.GetChildren<ItemObjectSlot>())
		{
			if (child.GUID == slotGUID)
			{
				return child;
			}
		}
		return null;
	}

	public bool IsSlotTargettedByOtherCharacters(ulong slotGUID, int itemInstanceID)
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				if (item.State == AssetCharacterDataInteractionState.Running && item.ItemInstanceID == itemInstanceID && item.TargetItem.IsSome(out var value) && value.ItemSlotGUID.Contains(slotGUID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsItemTargettedByOtherCharacters(AssetCharacter character, int itemInstanceID)
	{
		foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
		{
			if (character.GUID == character2.GUID)
			{
				continue;
			}
			foreach (AssetCharacterDataInteraction item in character2.Data.CurrentInteractionsInQueue)
			{
				if (item.State == AssetCharacterDataInteractionState.Running && item.TargetItem.IsSome(out var value) && value.ItemInstanceID == itemInstanceID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsItemTargettedByAnyCharacter(int itemInstanceID, LogStringBuilder logStringBuilder = null)
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				if (item.State == AssetCharacterDataInteractionState.Running && item.TargetItem.IsSome(out var value))
				{
					if (value.ItemInstanceID == itemInstanceID)
					{
						logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-> Item is targeted by character " + character.Data.FirstName, 259, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
						return true;
					}
					ItemObjectSlot itemObjectSlotByGUID = GetItemObjectSlotByGUID(value.ItemInstanceID, value.ItemSlotGUID.FirstOrDefault());
					if (itemObjectSlotByGUID == null)
					{
						return false;
					}
					ItemObjectPlacementSlot componentInChildren = itemObjectSlotByGUID.GetComponentInChildren<ItemObjectPlacementSlot>();
					if (componentInChildren != null && componentInChildren.ItemOnInstanceID == itemInstanceID)
					{
						logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-> Item is targeted by character " + character.Data.FirstName + " via placement slot", 270, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
						return true;
					}
				}
			}
		}
		logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-> Item is not targeted by any character", 278, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
		return false;
	}

	public (bool, List<ulong>) GetOtherBlockedSlots(ItemObjectSlot targettedSlot, ItemAdditionalSlotRules rule)
	{
		ItemRepeated component;
		bool num = targettedSlot.TryGetComponent<ItemRepeated>(out component);
		ItemObjectSlot[] array = null;
		array = ((!num) ? targettedSlot.transform.parent.GetComponentsInChildren<ItemObjectSlot>() : component.ParentRepeatedObject.GetComponentsInChildren<ItemObjectSlot>());
		List<ItemObjectSlot> list = new List<ItemObjectSlot>();
		ItemObjectSlot[] array2 = array;
		foreach (ItemObjectSlot itemObjectSlot in array2)
		{
			if (itemObjectSlot.SlotType == targettedSlot.SlotType)
			{
				list.Add(itemObjectSlot);
			}
		}
		list.Sort((ItemObjectSlot a, ItemObjectSlot b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex()));
		int num2 = -1;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			if (list[num3] == targettedSlot)
			{
				num2 = num3;
			}
		}
		List<ItemObjectSlot> list2 = new List<ItemObjectSlot>();
		array2 = array;
		foreach (ItemObjectSlot itemObjectSlot2 in array2)
		{
			if (itemObjectSlot2.SlotType == rule.SlotType)
			{
				list2.Add(itemObjectSlot2);
			}
		}
		List<int> list3 = new List<int>();
		if (rule.NeedsContiguousSlots)
		{
			for (int num4 = num2; num4 < num2 + rule.NbContiguousSlotsRequired; num4++)
			{
				list3.Add(num4);
			}
		}
		List<ItemObjectSlot> list4 = new List<ItemObjectSlot>();
		list2.Sort((ItemObjectSlot a, ItemObjectSlot b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex()));
		int num5 = 0;
		foreach (ItemObjectSlot item in list2)
		{
			if (IsSlotOccupiedOrBlocked(item.GUID, item.Item.Root.InstanceID))
			{
				if (rule.NeedsAllSlotsToBeFree)
				{
					return (false, null);
				}
			}
			else if (rule.NeedsContiguousSlots)
			{
				if (list3.Contains(num5))
				{
					list4.Add(item);
					list3.Remove(num5);
				}
			}
			else
			{
				list4.Add(item);
			}
			num5++;
		}
		if (rule.NeedsContiguousSlots && list3.Count > 0)
		{
			return (false, null);
		}
		List<ulong> list5 = new List<ulong>();
		foreach (ItemObjectSlot item2 in list4)
		{
			list5.Add(item2.GUID);
		}
		return (true, list5);
	}

	public List<ulong> GetAllSlots(int itemInstanceID, ulong slotType)
	{
		if (!ItemsWithSlots.ContainsKey(itemInstanceID))
		{
			return null;
		}
		List<ulong> list = new List<ulong>();
		ItemObjectRoot itemObjectRoot = ItemsWithSlots[itemInstanceID];
		if (itemObjectRoot.SlotsAreIllegal)
		{
			return null;
		}
		foreach (ItemObjectSlot child in itemObjectRoot.GetChildren<ItemObjectSlot>())
		{
			if (child.SlotType == slotType && child.gameObject.activeInHierarchy)
			{
				list.Add(child.GUID);
			}
		}
		return list;
	}

	public Result<List<ItemIDAndSlot>> GetFreeItemSlotsAndLocators(ItemFinderRuleManager.ItemFinderParams itemFinderParams, int itemInstanceID, LogStringBuilder logBuilder = null)
	{
		ItemFinderRuleManager.ItemFinderParams itemFinderParams2 = itemFinderParams;
		itemFinderParams2.Deconstruct(out var assetCharacter, out var slotTypeGUID, out var locatorTag, out var extraLocatorTags, out var ignoreSlotAndLocatorRules, out var generatedLocatorDistanceAroundItem, out var circleAngle, out var placementSlotTag, out var checkItemOnPlacementSlot, out var tagsToIgnoreLocatorRaycast, out var raycastIgnoreAllItems, out var mininumAvailableSlots, out var allSlotsMustBeAvailable);
		AssetCharacter assetCharacter2 = assetCharacter;
		ulong num = slotTypeGUID;
		ulong num2 = locatorTag;
		UlongAndGuid[] extraLocatorTags2 = extraLocatorTags;
		bool flag = ignoreSlotAndLocatorRules;
		float generatedLocatorDistanceAroundItem2 = generatedLocatorDistanceAroundItem;
		float circleAngle2 = circleAngle;
		ulong placementSlotTag2 = placementSlotTag;
		bool checkItemOnPlacementSlot2 = checkItemOnPlacementSlot;
		UlongAndGuid[] tagsToIgnoreLocatorRaycast2 = tagsToIgnoreLocatorRaycast;
		bool raycastIgnoreAllItems2 = raycastIgnoreAllItems;
		int num3 = mininumAvailableSlots;
		bool flag2 = allSlotsMustBeAvailable;
		List<ItemIDAndSlot> list = new List<ItemIDAndSlot>();
		string text = "";
		float characterHeight = assetCharacter2.Visual.Data.CharacterHeight;
		ulong currentCharacterModelGUID = assetCharacter2.Data.CurrentCharacterModelGUID;
		ulong genericSlotGUID = Settings.Get<ItemSlots>().GenericSlotGUID;
		if (num != genericSlotGUID && !flag)
		{
			if (!ItemsWithSlots.ContainsKey(itemInstanceID))
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
				if (itemByInstanceID != null && itemByInstanceID.ItemPlacedOn != null && itemByInstanceID.PlacementSlotPlacedOn != 0L && itemByInstanceID.ItemPlacedOn.ItemPlacementSlots.ContainsKey(itemByInstanceID.PlacementSlotPlacedOn))
				{
					return GetFreeItemSlotsAndLocators(itemFinderParams, itemByInstanceID.ItemPlacedOn.InstanceID, logBuilder);
				}
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("Item has no slots", 396, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				return Result<List<ItemIDAndSlot>>.Fail("Item has no slots");
			}
			logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("Item has slots", 400, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			if (num == 0L)
			{
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-><color=#aa0000>Item has slots but no slot type specified, cannot find any slot</color>", 403, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				return Result<List<ItemIDAndSlot>>.Fail("No slot type unsupported on item with slots");
			}
			ItemObjectRoot itemObjectRoot = ItemsWithSlots[itemInstanceID];
			if (itemObjectRoot.SlotsAreIllegal)
			{
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-><color=#aa0000>Item has illegal slots, cannot find any slot</color>", 410, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			}
			ItemSlotType slotByGUID = Settings.Get<ItemSlots>().GetSlotByGUID(num);
			List<UnityEngine.Object> children = itemObjectRoot.GetChildren<ItemObjectSlot>();
			int num4 = 0;
			int num5 = 0;
			foreach (ItemObjectSlot item in children)
			{
				if (!IsSlotValid(num, placementSlotTag2, checkItemOnPlacementSlot2, itemObjectRoot, slotByGUID, item, requiresItemPlacementSlotEmpty: true, logBuilder))
				{
					if (item.SlotType == num)
					{
						num4++;
					}
					continue;
				}
				num5++;
				foreach (var (itemObjectLocator, locatorData) in GetValidLocator(itemObjectRoot, item.Locators, item.GUID, num, num2, extraLocatorTags2, characterHeight, currentCharacterModelGUID))
				{
					list.Add(new ItemIDAndSlot(itemInstanceID, itemObjectLocator.SlotGUID, locatorData.Position, locatorData.Rotation.eulerAngles.y, itemObjectLocator.Tag));
				}
			}
			if (num3 > num5)
			{
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"-><color=#aa0000>Only {num5} valid slots found but minimum required is {num3}</color>", 436, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				return Result<List<ItemIDAndSlot>>.Fail($"There are {num5} when the minimum slot required are {num3}");
			}
			if (flag2 && num4 > 0)
			{
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"-><color=#aa0000>All slots must be valid but there are {num4} invalid slots</color>", 441, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				return Result<List<ItemIDAndSlot>>.Fail($"All slot must be available and there are {num4} invalid slots");
			}
		}
		else
		{
			logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("Item has no slots, trying to find unparented locators or ignoring slots and locators", 447, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			ItemObjectRoot itemByInstanceID2 = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
			if (itemByInstanceID2 == null)
			{
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-><color=#aa0000>Item not found</color>", 452, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				return Result<List<ItemIDAndSlot>>.Fail("Item Not Found");
			}
			if (IsItemTargettedByOtherCharacters(assetCharacter2, itemInstanceID))
			{
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-><color=#aa0000>Item is targetted by other characters and generic slot type is requested, cannot use item</color>", 458, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				return Result<List<ItemIDAndSlot>>.Fail("Item targeted not available");
			}
			List<ItemObjectLocator> list2 = ((!(itemByInstanceID2.ItemPlacedOn != null) || itemByInstanceID2.PlacementSlotPlacedOn == 0L) ? ItemLocatorManager.Instance.GetItemObjectLocatorsWithoutParentSlot(itemByInstanceID2, num2) : ItemLocatorManager.Instance.GetItemObjectLocatorsOfItemOn(itemByInstanceID2, num, num2));
			if (list2.Count > 0 && !flag)
			{
				foreach (var (itemObjectLocator2, locatorData2) in GetValidLocator(itemByInstanceID2, list2, 0uL, num, num2, extraLocatorTags2, characterHeight, currentCharacterModelGUID))
				{
					list.Add(new ItemIDAndSlot(itemInstanceID, itemObjectLocator2.SlotGUID, locatorData2.Position, locatorData2.Rotation.eulerAngles.y, itemObjectLocator2.Tag));
				}
			}
			else
			{
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("Using the points around item", 476, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				FindValidGenericLocators(itemByInstanceID2, generatedLocatorDistanceAroundItem2, circleAngle2, tagsToIgnoreLocatorRaycast2, raycastIgnoreAllItems2, list);
				if (list.Count == 0)
				{
					logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-><color=#aa0000>Could not find any valid position around item</color>", 482, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
					text = "Could not find any valid position around item";
				}
			}
		}
		if (list.Count == 0)
		{
			if (text != "")
			{
				logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-><color=#aa0000>" + text + "</color>", 492, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				return Result<List<ItemIDAndSlot>>.Fail(text);
			}
			logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("-><color=#aa0000>No valid slot or locator found for item</color>", 495, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			return Result<List<ItemIDAndSlot>>.Fail("No valid position");
		}
		return list;
	}

	public void FindValidGenericLocators(ItemObjectRoot item, float generatedLocatorDistanceAroundItem, float circleAngle, UlongAndGuid[] tagsToIgnoreLocatorRaycast, bool raycastIgnoreAllItems, List<ItemIDAndSlot> toReturn, bool drawGizmos = false)
	{
		float num = 360f / Mathf.Clamp(Settings.Get<CharacterLocomotion>().SamplesRadiusCountForItem, 0f, 360f);
		circleAngle = Mathf.Clamp(circleAngle, 0f, 359f);
		float num2 = circleAngle / 2f;
		for (float num3 = 0f - num2; num3 <= num2; num3 += num)
		{
			float f = (num3 + 90f) * ((float)Math.PI / 180f);
			Vector3 vector = item.transform.rotation * new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * generatedLocatorDistanceAroundItem;
			Vector3 vector2 = item.transform.position + vector;
			(float yPosition, bool OnTerrain) bestYPosition = ItemManager.GetBestYPosition(item);
			float item2 = bestYPosition.yPosition;
			bool item3 = bestYPosition.OnTerrain;
			vector2.y = item2;
			if (item3)
			{
				vector2.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector2);
			}
			ItemObjectRoot bestFloorPositionRecursive = ItemManager.GetBestFloorPositionRecursive(item);
			if (!PathfindingManager.Instance.IsItemPathableToPosition(bestFloorPositionRecursive, vector2, checkItemOnItem: true, tagsToIgnoreLocatorRaycast, raycastIgnoreAllItems))
			{
				if (drawGizmos)
				{
					GizmosManager.Instance.DrawLineFromPointToVectorUp(vector2, 5f, Color.red);
				}
				continue;
			}
			if (drawGizmos)
			{
				GizmosManager.Instance.DrawLineFromPointToVectorUp(vector2, 5f, Color.green);
			}
			Vector3 normalized = (item.transform.position - vector2).normalized;
			toReturn.Add(new ItemIDAndSlot(item.InstanceID, 0uL, vector2, Quaternion.LookRotation(normalized).eulerAngles.y, 0uL));
		}
	}

	public Result<ItemIDAndSlot> GetNearestUsableItemSlot(IEnumerable<int> items, ItemFinderRuleManager.ItemFinderParams itemFinderParams)
	{
		LogStringBuilder logStringBuilder = null;
		if (Settings.Get<Loggers>().LogItemSlotManager)
		{
			logStringBuilder = new LogStringBuilder();
		}
		ItemSlotManager instance = Instance;
		float num = float.MaxValue;
		ItemIDAndSlot value = ItemIDAndSlot.Invalid;
		Vector3 position = itemFinderParams.AssetCharacter.Data.Position;
		int genericNavmeshAreaMaskUsable = PathfindingManager.GetGenericNavmeshAreaMaskUsable();
		List<int> list = items.ToList();
		if (itemFinderParams.ItemFinderFunctionParam.HasFlag(ItemFinderRuleManager.ItemFinderFunctionParam.ShuffleItems))
		{
			list.Shuffle();
		}
		if (logStringBuilder != null)
		{
			logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"Finding nearest usable item slot for character {itemFinderParams.AssetCharacter.Data.FullName} at position {position} with slot type {Settings.Get<ItemSlots>().GetSlotDisplayName(itemFinderParams.SlotTypeGUID)} and locator tag {Settings.Get<ItemLocators>().GetLocatorDisplayName(itemFinderParams.LocatorTag)} among {list.Count} items, checkPlacementOn : {itemFinderParams.CheckItemOnPlacementSlot}", 562, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
		}
		foreach (int item in list)
		{
			if (item == -1)
			{
				logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"Skipping invalid item with instanceID {item} ...", 568, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				continue;
			}
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(item);
			logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg(string.Format("Checking item {0} with instanceID {1} ...", (itemByInstanceID != null) ? itemByInstanceID.name : "Unknown", item), 573, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Get free item slots and locators", "GetNearestUsableItemSlot", 575, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
			Result<List<ItemIDAndSlot>> freeItemSlotsAndLocators = instance.GetFreeItemSlotsAndLocators(itemFinderParams, item, logStringBuilder?.ForSubFunction());
			UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
			if (!freeItemSlotsAndLocators.IsSuccess(out var value2))
			{
				logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("  <color=#aa0000>Could not find any free slot or locator for item, reason : " + freeItemSlotsAndLocators.Error + "</color>", 581, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				continue;
			}
			foreach (ItemIDAndSlot item2 in value2)
			{
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.Start("Check path from character to item slot candidate", "GetNearestUsableItemSlot", 588, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
				Option<float> navmeshDistanceFromTo = PathfindingManager.GetNavmeshDistanceFromTo((position: position, targetPosition: item2.LocatorPosition, areaMask: genericNavmeshAreaMaskUsable, useLongPath: itemFinderParams.ItemFinderFunctionParam.HasFlag(ItemFinderRuleManager.ItemFinderFunctionParam.UseLongPath)));
				UpdateCharacterAutonomy.AutonomyUpdateProfiler?.StopOneLevel();
				if (!navmeshDistanceFromTo.IsSome(out var value3))
				{
					logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"  <color=#aa0000>Could not find path to slot candidate at position {item2.LocatorPosition}</color>", 593, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				}
				else
				{
					if (!(value3 < num))
					{
						continue;
					}
					logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"  <color=#449944>Found a new nearest item slot candidate at position {item2.LocatorPosition} with distance {value3}</color>", 600, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
					num = value3;
					value = item2;
					if (itemFinderParams.ItemFinderFunctionParam.HasFlag(ItemFinderRuleManager.ItemFinderFunctionParam.ReturnOnFirstItemSlotFound))
					{
						if (logStringBuilder != null)
						{
							Logger<ItemSlotManager>.GetLogger()?.LogMsg(logStringBuilder.ToString(), "GetNearestUsableItemSlot", 608, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
						}
						return Result<ItemIDAndSlot>.Ok(value);
					}
				}
			}
		}
		if (value.IsInvalid)
		{
			string slotDisplayName = Settings.Get<ItemSlots>().GetSlotDisplayName(itemFinderParams.SlotTypeGUID);
			string locatorDisplayName = Settings.Get<ItemLocators>().GetLocatorDisplayName(itemFinderParams.LocatorTag);
			Logger<ItemSlotManager>.GetLogger()?.LogCharacterItemSlotType(itemFinderParams.AssetCharacter, itemFinderParams.SlotTypeGUID, -1, "<color=#aa0000>No item slot found for character with slot type " + slotDisplayName + " and locator tag " + locatorDisplayName + "</color>", "GetNearestUsableItemSlot", 623, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
			if (logStringBuilder != null)
			{
				Logger<ItemSlotManager>.GetLogger()?.LogMsg(logStringBuilder.ToString(), "GetNearestUsableItemSlot", 625, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
			}
			return Result<ItemIDAndSlot>.Fail(TranslationManager.Get("UIProfileError_NoItemSlotFoundForCharacterAtSlotWithLocatorTag", itemFinderParams.AssetCharacter.Data.FullName, slotDisplayName, locatorDisplayName));
		}
		Logger<ItemSlotManager>.GetLogger()?.LogCharacterItemSlotType(itemFinderParams.AssetCharacter, itemFinderParams.SlotTypeGUID, value.ItemInstanceID, string.Format("Nearest item slot found for character with slot {0} at distance {1}", string.Join(", ", value.ItemSlotGUID), num), "GetNearestUsableItemSlot", 630, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
		if (logStringBuilder != null)
		{
			Logger<ItemSlotManager>.GetLogger()?.LogMsg(logStringBuilder.ToString(), "GetNearestUsableItemSlot", 633, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
		}
		return Result<ItemIDAndSlot>.Ok(value);
	}

	public Result<List<SittingItemSlotResult>> GetFreeSittingAndItemSlotsAndLocators(ItemFinderRuleManager.FindSittingItemFinderParams parameters, int itemInstanceID, ulong itemSlotGUID)
	{
		LogStringBuilder logStringBuilder = null;
		if (Settings.Get<Loggers>().LogItemSlotManager)
		{
			logStringBuilder = new LogStringBuilder();
		}
		List<SittingItemSlotResult> list = new List<SittingItemSlotResult>();
		if (parameters.SlotTypeGUID == 0L)
		{
			return Result<List<SittingItemSlotResult>>.Fail("!! No slot type unsupported on item with slots !!");
		}
		if (!ItemsWithSlots.ContainsKey(itemInstanceID))
		{
			return Result<List<SittingItemSlotResult>>.Fail("!! Item has no item slots !!");
		}
		ItemObjectRoot itemObjectRoot = ItemsWithSlots[itemInstanceID];
		if (itemObjectRoot.SlotsAreIllegal)
		{
			return Result<List<SittingItemSlotResult>>.Fail("Slots are illegal");
		}
		logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("Looking for sitting slots on item " + itemObjectRoot.name + " with SlotType " + Settings.Get<ItemSlots>().GetSlotDisplayName(parameters.SlotTypeGUID), 655, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
		ItemSlotType slotByGUID = Settings.Get<ItemSlots>().GetSlotByGUID(parameters.SlotTypeGUID);
		foreach (ItemObjectSlot child in itemObjectRoot.GetChildren<ItemObjectSlot>())
		{
			if (itemSlotGUID != 0 && child.GUID != itemSlotGUID)
			{
				continue;
			}
			logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"Checking Slot {child.GUID} ...", 665, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			bool requiresItemPlacementSlotEmpty = parameters.PlacementSlotRule == SittingItemFinderRulePlacementSlotRule.RequireEmptyPlacementSlot;
			if (!IsSlotValid(parameters.SlotTypeGUID, parameters.PlacementSlotTag, parameters.CheckItemOnPlacementSlot, itemObjectRoot, slotByGUID, child, requiresItemPlacementSlotEmpty, logStringBuilder?.ForSubFunction()))
			{
				continue;
			}
			ItemObjectChairSlot componentInChildren = child.GetComponentInChildren<ItemObjectChairSlot>();
			if (componentInChildren == null)
			{
				logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("\t-><color=#aa0000>Slot has no ItemObjectChairSlot component.</color>", 677, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				continue;
			}
			if (componentInChildren.ItemInSlotInstanceID < 0)
			{
				logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("\t-><color=#aa0000>Slot has no chair item instance ID.</color>", 683, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				continue;
			}
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(componentInChildren.ItemInSlotInstanceID);
			if (itemByInstanceID == null)
			{
				logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"\t-><color=#aa0000>Chair item instance ID {componentInChildren.ItemInSlotInstanceID} not found.</color>", 690, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				continue;
			}
			logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"\tFound chair item {itemByInstanceID.name} with instance ID {itemByInstanceID.InstanceID} in slot.", 698, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			Result<List<ItemIDAndSlot>> freeItemSlotsAndLocators = GetFreeItemSlotsAndLocators(parameters.ChairItemFinder, itemByInstanceID.InstanceID);
			if (freeItemSlotsAndLocators.IsSuccess(out var value))
			{
				logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"\t-><color=#449944>Found {value.Count} free chair locators.</color>", 704, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
				foreach (ItemIDAndSlot item in value)
				{
					list.Add(new SittingItemSlotResult(itemInstanceID, new ItemIDAndSlot(itemInstanceID, child.GUID, Vector3.zero, 0f, 0uL), item));
				}
			}
			else
			{
				logStringBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("\t-><color=#aa0000>Could not find free chair locators: " + freeItemSlotsAndLocators.Error + "</color>", 712, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			}
		}
		Logger<ItemSlotManager>.GetLogger()?.LogItem(itemInstanceID, logStringBuilder.ToString(), "GetFreeSittingAndItemSlotsAndLocators", 720, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
		if (list.Count == 0)
		{
			return Result<List<SittingItemSlotResult>>.Fail("No valid position");
		}
		return list;
	}

	private bool IsSlotValid(ulong slotTypeGUID, ulong placementSlotTag, bool checkItemOnPlacementSlot, ItemObjectRoot item, ItemSlotType slotData, ItemObjectSlot slot, bool requiresItemPlacementSlotEmpty, LogStringBuilder logBuilder = null)
	{
		logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"Checking if slot {slot.GUID} is valid for item {item.name} with slotTypeGUID {Settings.Get<ItemSlots>().GetSlotDisplayName(slotTypeGUID)} and placementSlotTag \"{Settings.Get<ItemPlacementSlots>().GetSlotDisplayName(placementSlotTag)}\"", 730, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
		if (slotTypeGUID != 0L && slot.SlotType != slotTypeGUID)
		{
			string slotDisplayName = Settings.Get<ItemSlots>().GetSlotDisplayName(slotTypeGUID);
			logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("\t-><color=#aa2222>Slot is of type " + Settings.Get<ItemSlots>().GetSlotDisplayName(slot.SlotType) + " instead of required type " + slotDisplayName + ".</color>", 734, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			if (logBuilder == null)
			{
				Logger<ItemSlotManager>.GetLogger()?.LogItemSlot(item.InstanceID, slotData.GUID, "<color=#aa0000>Slot invalid because not of type " + slotDisplayName + ".</color>", "IsSlotValid", 736, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
			}
			return false;
		}
		if (!slot.gameObject.activeInHierarchy)
		{
			logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("\t-><color=#aa2222>Slot is not active in hierarchy.</color>", 741, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			return false;
		}
		if (checkItemOnPlacementSlot && item.GetValidPlacementSlot(placementSlotTag, slot.GUID, requiresItemPlacementSlotEmpty, logBuilder?.ForSubFunction()) == null)
		{
			logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg($"\t-><color=#aa2222>Slot invalid because it has no valid placement slot for tag {placementSlotTag}.</color>", 750, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			if (logBuilder == null)
			{
				Logger<ItemSlotManager>.GetLogger()?.LogItemSlot(item.InstanceID, slotData.GUID, $"<color=#aa0000>Slot invalid because it has no valid placement slot for tag {placementSlotTag}.</color>", "IsSlotValid", 752, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
			}
			return false;
		}
		bool flag = IsSlotOccupiedOrBlockedOrTargeted(slot.GUID, slot.Item.Root.InstanceID, checkPendingInteractions: true, null, logBuilder?.ForSubFunction());
		if (slotData.AdditionalSlotRules != null)
		{
			ItemAdditionalSlotRules[] additionalSlotRules = slotData.AdditionalSlotRules;
			foreach (ItemAdditionalSlotRules rule in additionalSlotRules)
			{
				if (!GetOtherBlockedSlots(slot, rule).Item1)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("\t-><color=#aa2222>Slot invalid because it is occupied, blocked, or targeted.</color>", 771, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
			if (logBuilder == null)
			{
				Logger<ItemSlotManager>.GetLogger()?.LogItemSlot(item.InstanceID, slotData.GUID, "<color=#aa0000>Slot invalid because it is occupied, blocked, or targeted.</color>", "IsSlotValid", 773, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
			}
			return false;
		}
		logBuilder?.AppendLine(Logger<ItemSlotManager>.GetUrledMsg("\t-><color=#449944>Slot valid.</color>", 777, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs"));
		return true;
	}

	private static List<(ItemObjectLocator, LocatorData)> GetValidLocator(ItemObjectRoot item, List<ItemObjectLocator> locators, ulong slotGUID, ulong slotTypeGUID, ulong locatorTag, UlongAndGuid[] extraLocatorTags, float characterHeight, ulong characterModel)
	{
		List<(ItemObjectLocator, LocatorData)> list = new List<(ItemObjectLocator, LocatorData)>();
		foreach (ItemObjectLocator locator in locators)
		{
			LocatorData locatorData = ItemLocatorManager.GetLocatorData(locator, characterHeight, characterModel);
			if (locator.IsLocatorValid(item, locatorTag, slotGUID, slotTypeGUID, locatorData))
			{
				list.Add((locator, locatorData));
				Logger<ItemSlotManager>.GetLogger()?.LogItem(item.InstanceID, "Adding locator " + locator.name + ".", "GetValidLocator", 792, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
			}
		}
		if (list.Count > 0)
		{
			return list;
		}
		if (extraLocatorTags != null && extraLocatorTags.Length != 0)
		{
			foreach (ItemObjectLocator locator2 in locators)
			{
				foreach (UlongAndGuid ulongAndGuid in extraLocatorTags)
				{
					LocatorData locatorData2 = ItemLocatorManager.GetLocatorData(locator2, characterHeight, characterModel);
					if (locator2.IsLocatorValid(item, ulongAndGuid, slotGUID, slotTypeGUID, locatorData2))
					{
						Logger<ItemSlotManager>.GetLogger()?.LogItem(item.InstanceID, "Adding extraLocator " + locator2.name + ".", "GetValidLocator", 807, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\ItemSlotManager.cs");
						list.Add((locator2, locatorData2));
						break;
					}
				}
			}
		}
		return list;
	}
}
