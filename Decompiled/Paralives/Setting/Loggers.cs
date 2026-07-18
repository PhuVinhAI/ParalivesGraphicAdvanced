using UnityEngine;

namespace Setting;

public class Loggers : SettingBase
{
	[Header("Settings")]
	[Tooltip("If enabled, removes color/style tags from logged messages. Useful for log parsers that do not support rich text.")]
	public bool RemoveColorStyleTags;

	[Header("Character Filters (Additive)")]
	[Dangerous(true, 0f)]
	public bool LogForSelectedCharacter;

	[Dangerous(true, 0f)]
	public bool LogForHouseholdCharacter;

	[Dangerous(true, 0f)]
	public bool LogForNPCCharacter;

	[Dangerous(true, 0f)]
	public bool LogForVisitorCharacter;

	[Header("Action and Interaction")]
	[Dangerous(true, 0f)]
	public bool LogCharacterActions;

	[Dangerous(true, 0f)]
	public bool LogInteractionManager;

	[Dangerous(true, 0f)]
	public bool LogCharacterInteractions;

	[Dangerous(true, 0f)]
	public bool LogCharacterLocomotion;

	[Dangerous(true, 0f)]
	public bool LogCharacterCarrying;

	[Header("Pathfinding")]
	[Dangerous(true, 0f)]
	public bool LogPathfindingManager;

	[Header("Social Groups")]
	[Dangerous(true, 0f)]
	public bool LogSocialGroups;

	[Dangerous(true, 0f)]
	public bool LogSocialGroupActivities;

	[Dangerous(true, 0f)]
	public bool LogSocialGroupManager;

	[Dangerous(true, 0f)]
	public bool LogSocialClusterManager;

	[Header("Items")]
	[Dangerous(true, 0f)]
	public bool LogItemSlotManager;

	[Dangerous(true, 0f)]
	public bool LogItemFinderRuleManager;

	[Dangerous(true, 0f)]
	public bool LogItemLocatorManager;

	[Header("Autonomy")]
	[Dangerous(true, 0f)]
	public bool LogAutonomyManager;

	[Dangerous(true, 0f)]
	public bool LogCharacterAutonomyUpdates;

	[Dangerous(true, 0f)]
	public bool LogTownAutonomyUpdates;

	[Dangerous(true, 0f)]
	public bool LogCharacterTownAutonomyWalkUpdates;

	[Header("Logic")]
	[Dangerous(true, 0f)]
	public bool LogOutcomeManager;

	[Dangerous(true, 0f)]
	public bool LogBrainLogicManager;

	[Dangerous(true, 0f)]
	public bool LogTogetherCards;

	[Dangerous(true, 0f)]
	public bool LogStoryCardManager;

	[Header("Animations")]
	[Dangerous(true, 0f)]
	public bool LogCharacterAnimations;

	[Dangerous(true, 0f)]
	public bool LogAnimationMaskManager;

	[Dangerous(true, 0f)]
	public bool LogCharacterAnimator;

	[Dangerous(true, 0f)]
	public bool LogProceduralAnimator;

	[Header("Genetics")]
	[Dangerous(true, 0f)]
	public bool LogGeneticsManager;

	[Dangerous(true, 0f)]
	public bool LogGenome;

	[Header("UI")]
	[Dangerous(true, 0f)]
	public bool LogUIInspectorComponentVisual;

	[Header("Other")]
	[Dangerous(true, 0f)]
	public bool LogScrollingEnvironmentManager;

	[Dangerous(true, 0f)]
	public bool LogCharacterBedDeformation;

	[Dangerous(true, 0f)]
	public bool LogBedDeformationManager;

	[Dangerous(true, 0f)]
	public bool LogCharacterPositionRotationAndVisibility;

	[Dangerous(true, 0f)]
	public bool LogUpdateCharacterVisualLoaded;

	[Dangerous(true, 0f)]
	public bool LogSuccessRateManager;

	[Dangerous(true, 0f)]
	public bool LogUpdateLotItemLayers;

	[Dangerous(true, 0f)]
	public bool LogSystemsProfiler;

	[Dangerous(true, 0f)]
	public bool LogCalendarEvents;

	[Dangerous(true, 0f)]
	public bool LogGameLoadingManager;
}
