using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ItemFinderRule
{
	public ulong GUID;

	public string DisplayName;

	[Tooltip("Rules the item will have to meet in order to be found for the action, the priority goes from first to last, if the first priority does not meet it will go to the next until there is one that meets or none")]
	public ItemFinderSubRule[] ItemFinderSubRules;

	[Tooltip("Whether to check if item has items on the ItemPlacementSlot. It will boxCast, with the size of the slot in the position of the slot, to check if it has items on it. It the item does not have a ItemPlacementSlot the check will fail")]
	public bool CheckItemsOnPlacementSlot;

	public bool UseGenericRequirements = true;

	public bool CanUseRecentlyUsedItems = true;

	[VisibilityBasedOnBoolField("CanUseRecentlyUsedItems", false)]
	public float Cooldown;

	[Header("Debug")]
	public Action DrawLinesOnAllItemsMatching;

	public Action PrintFoundObjects;
}
