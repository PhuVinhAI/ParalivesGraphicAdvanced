using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SittingItemFinderRule
{
	public ulong GUID;

	public string DisplayName;

	[Tooltip("The ItemFinderRule that defines the items that the sitting item is attached to.")]
	[SettingItemReference(typeof(ItemFinderRules), "Rules", true)]
	public ulong TargetItemFinderRule;

	public SittingItemFinderRulePlacementSlotRule PlacementSlotRule;

	public bool TargetItemIsOnPlacementSlot;

	[Tooltip("The ItemSlotType that defines the type of slot used for sitting.")]
	[SettingItemReference(typeof(ItemSlots), "ItemSlotTypes", true)]
	public ulong ItemSlotTypeForSitting;

	[Header("Debug")]
	public Action DrawLinesOnAllItemsMatching;
}
