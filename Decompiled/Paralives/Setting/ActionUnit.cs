using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ActionUnit
{
	public ulong GUID;

	public string DisplayName;

	public ActionUnitType Type;

	[VisibilityBasedOnEnumField("Type", new int[] { 1, 2, 3, 5, 8 }, false, false)]
	public ActionUnitBackpack[] Items;

	[VisibilityBasedOnEnumField("Type", new int[] { 6, 7 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 7 }, false, false)]
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemStateSkinStepValue;

	[VisibilityBasedOnEnumField("Type", new int[] { 8 }, false, false)]
	public ContextRequirement[] SwitchRequirements;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	public AnimationLoopType LoopType;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[Tooltip("If false, when an interaction is cancel, this action will not be cancelled.")]
	public bool IsCancellable = true;

	[Header("Animation")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(Animations), "AllAnimations", true)]
	public ulong Animation;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[Tooltip("The animation posture that a character is in in while performing the action. Do not select a posture here if the action can be run no matter if the character is standing or sitting.")]
	[SettingItemReference(typeof(Actions), "AllPostures", true)]
	public ulong EnforcedPosture;

	[Header("Multitasking")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public bool SupportsMultitasking;

	[VisibilityBasedOnUndefinedUlongField("EnforcedPosture", true)]
	[SettingItemReference(typeof(Actions), "PostureGroupsForMultitaskingValidation", true)]
	[Tooltip("Do not select anything if the action can run in any posture.")]
	public ulong AllowedPostureForMultitasking;

	[VisibilityBasedOnBoolField("SupportsMultitasking", true)]
	public bool MainHandFullyOccupied;

	[VisibilityBasedOnBoolField("SupportsMultitasking", true)]
	public bool SecondHandFullyOccupied;

	[Header("Action Details")]
	[VisibilityBasedOnEnumField("Type", new int[] { 0, 5 }, false, false)]
	public ActionEndCondition EndCondition;

	[VisibilityBasedOnEnumField("EndCondition", new int[] { 1, 9 }, false, false)]
	[Minutes(true)]
	public float EndConditionFixedDurationInMinutes = 5f;

	[VisibilityBasedOnEnumField("EndCondition", new int[] { 10 }, false, false)]
	public float EndConditionRealtimeSeconds = 5f;

	[VisibilityBasedOnEnumField("EndCondition", 3, false, false)]
	[Tooltip("All requirements must be fulfilled to end the action.")]
	public ContextRequirement[] Requirements;

	[VisibilityBasedOnEnumField("EndCondition", 3, false, false)]
	[Minutes(false)]
	public float MinimumDurationInMinutes;

	[VisibilityBasedOnEnumField("EndCondition", 7, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong AudioContainerSkinTag;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	[Tooltip("If true, the animation will be reset from time to time to update with the conversation.")]
	public bool HasConversation;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[Tooltip("When the interaction is cancelled, and this action has at least done the prestart, perform this action.")]
	public ulong ActionOnCancelIfHasDoneOnPreStart;

	[Header("Carrying")]
	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	public CarryingCharacterItemType CarryingCharacterItemType = CarryingCharacterItemType.RequiresNoCharacter;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	[Tooltip("If true, the none-restricted character will use the InteractionOnCharacterRestrictedOn.")]
	public bool OnCharacterBeingRestrictedToItem;

	[Header("ItemFinder")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(ItemFinderRules), "Rules", true)]
	public ulong ItemFinderRule;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(ItemFinderRules), "SittingRules", true)]
	public ulong SittingItemFinderRule;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[Tooltip("If true, Use the chair connected to the targed item (e.g. chairs in front of computer, chair in front of eating table).")]
	public bool SitOnConnectedSitting;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[Tooltip("When we can't find an item with the ItemFinderRule, what should we do?")]
	public OnItemFinderNotFound OnItemFinderNotFound;

	[VisibilityBasedOnEnumField("OnItemFinderNotFound", new int[] { 3 }, false, false)]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong OverrideActionWhenItemNotFound;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public bool CanUseOtherItemThenTheOneTargetted = true;

	[Header("ItemSlotFinder")]
	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	[SettingItemReference(typeof(ItemSlots), "ItemSlotTypes", true)]
	public ulong RequiredSlotType;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	[VisibilityBasedOnUndefinedUlongField("RequiredSlotType", false)]
	public int MinimumAvailableSlotsRequired;

	[VisibilityBasedOnUndefinedUlongField("RequiredSlotType", false)]
	[Tooltip("All the slots must be free, if there is one that is not, regardless of the minimum required")]
	public bool AllSlotsMustBeAvailable;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public bool IgnoreLocatorAndSlotRules;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	public ulong ItemLocatorToLocomotionTo = 6996072453060391974uL;

	[VisibilityBasedOnUndefinedUlongField("ItemLocatorToLocomotionTo", true)]
	public bool OverrideDistanceForPathFindingToItem;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[VisibilityBasedOnBoolField("OverrideDistanceForPathFindingToItem", true)]
	public float DistanceForPathfindingToItem;

	[VisibilityBasedOnBoolField("IgnoreLocatorAndSlotRules", false)]
	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	public UlongAndGuid[] ExtraItemLocatorToLocomotionTo;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(ItemPlacementSlots), "Tags", true)]
	public ulong PlacementSlotTag;

	[VisibilityBasedOnUndefinedUlongField("ItemLocatorToLocomotionTo", true)]
	[Tooltip("The angle for the circle, by default 360 will do the whole circle, 180, will do a half-circle.")]
	public float CircleAngle = 360f;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public bool RaycastIgnoreAllItems;

	[VisibilityBasedOnBoolField("RaycastIgnoreAllItems", false)]
	[Tooltip("When validating a location they raycast will ignore the tags set here")]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] TagsToIgnoreLocatorRaycast;

	[Header("Locomotion")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[Tooltip("If true, the action will move the character to the interaction's target position.")]
	public bool HasLocomotion;

	[VisibilityBasedOnBoolField("HasLocomotion", true)]
	[Tooltip("What to do if the locomotion path fails.")]
	public OnLocomotionPathFailure OnLocomotionPathFailure;

	[Header("MoveToLocator")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	public ulong ItemLocatorToMoveTo;

	[VisibilityBasedOnUndefinedUlongField("ItemLocatorToMoveTo", false)]
	public float ItemLocatorToMoveToMoveSpeed;

	[VisibilityBasedOnUndefinedUlongField("ItemLocatorToMoveTo", false)]
	[Tooltip("If true, the locator will be picked from the targeted itemSlot. If false, the locator will be picked without any consideration for the itemSlot.")]
	public bool ItemLocatorToMoveToUseUsedItem;

	[VisibilityBasedOnUndefinedUlongField("ItemLocatorToMoveTo", false)]
	[Tooltip("Offset the targeted position by this amount. Positive values will move the character further away from the item locator.")]
	public float ItemLocatorToMoveToOffset;

	[Header("Outcomes")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public Outcome[] Outcomes;

	[Header("Success Rates")]
	[VisibilityBasedOnEnumField("Type", 4, false, false)]
	public float SuccessRateBaseLevel = 100f;

	[VisibilityBasedOnEnumField("Type", 4, false, false)]
	[SettingItemReference(typeof(SuccessRates), "AllSuccessRateModifierGroups", true)]
	public UlongAndGuid[] SuccessRateModifiers;

	[VisibilityBasedOnEnumField("Type", 4, false, false)]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong ActionSuccess;

	[VisibilityBasedOnEnumField("Type", 4, false, false)]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong ActionFailure;

	[Header("Social Activity")]
	[VisibilityBasedOnEnumField("Type", 5, false, false)]
	public SocialActivityType SocialActivityType;

	[VisibilityBasedOnEnumField("Type", 5, false, false)]
	public bool LeaveGroupIfCantFindTarget;

	[VisibilityBasedOnEnumField("Type", 5, false, false)]
	public bool HasToUseTheSameItem;

	[VisibilityBasedOnEnumField("Type", 5, false, false)]
	public ContextRequirement SkipWaitingPreActivityForCharacterCondition;

	[VisibilityBasedOnEnumField("SocialActivityType", 1, false, false)]
	[SettingItemReference(typeof(ItemFinderRules), "Rules", true)]
	public UlongAndGuid[] SocialActivityItemFinderRule;

	[VisibilityBasedOnEnumField("Type", 5, false, false)]
	public bool KeepSocialActivityWhenAlone;

	[Header("Social Cluster")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public SocialClusterType SocialClusterType;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(SocialClusters), "SocialClustersUnits", true)]
	public ulong SocialClusterRules;

	[Tooltip("Condition to start the action, will idle at position until the condition is met.")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public SocialClusterInPositionCondition SocialClusterInPositionCondition;

	[VisibilityBasedOnUndefinedUlongField("SocialClusterRules", false)]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[Tooltip("Condition to start the action, will idle at position until the condition is met.")]
	public float MinimumDistanceBetweenCharacters = 0.5f;

	[VisibilityBasedOnUndefinedUlongField("SocialClusterRules", false)]
	public bool IgnoreSocialClusterRuleForGroupOf1;

	[VisibilityBasedOnUndefinedUlongField("SocialClusterRules", false)]
	public bool CancelSocialClusterIfAnyoneLeave;

	[VisibilityBasedOnUndefinedUlongField("SocialClusterRules", false)]
	[Tooltip("If this is true, the action will not end until everyone in the social cluster is done.")]
	public bool WaitForEveryoneToBeDone;

	[VisibilityBasedOnUndefinedUlongField("SocialClusterRules", false)]
	[Tooltip("If true, the target character will turn to the first other character. If false, the target character won't turn.")]
	public bool SocialTargetCharacterMovesAndTurn = true;

	[VisibilityBasedOnUndefinedUlongField("SocialClusterRules", false)]
	public bool IgnoreTargetCharacterAsSocialTarget;

	[VisibilityBasedOnUndefinedUlongField("SocialClusterRules", false)]
	public bool IgnoreTargetItemAsSocialTarget;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public bool LeaveGroupOnStart;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;

	[Header("Debug")]
	public Action DrawLinesOnNearestFree;

	public Action DrawLinesOnAllItemsMatching;

	public Action DrawLinesOnAllSittingItemsMatching;

	public Action DrawGenericLocatorsOnSelectedItem;
}
