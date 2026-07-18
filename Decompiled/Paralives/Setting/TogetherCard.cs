using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class TogetherCard
{
	public ulong GUID;

	[TranslatedText("TogetherCard_", "")]
	public string DisplayName;

	public TogetherCardType CardType;

	[VisibilityBasedOnEnumField("CardType", 2, false, false)]
	[SettingItemReference(typeof(Together), "AllTogetherCards", true)]
	public ulong VariantOfCard;

	[Header("Mechanics")]
	public ContextRequirement[] RequirementsForPickingThisCard;

	[SettingItemReference(typeof(Together), "AllReferencedRequirements", true)]
	public UlongAndGuid[] ReferencedRequirements;

	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public ulong CanBeUsedByLifestage;

	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public ulong CanAffectLifestage;

	[VisibilityBasedOnEnumField("CardType", 4, false, false)]
	[SettingItemReference(typeof(Together), "AllTogetherCards", true)]
	public UlongAndGuid[] Replies;

	[Tooltip("If true, this card will ALWAYS appear if it meets requirements ignoring weights.")]
	public bool ForceAppearing;

	[VisibilityBasedOnBoolField("ForceAppearing", false)]
	[SettingItemReference(typeof(Together), "AllCardWeights", true)]
	public ulong CardWeight;

	[VisibilityBasedOnEnumField("CardType", 0, false, false)]
	public bool CanBeOfferedToManyCharactersAtATime;

	public bool OverridesCooldown;

	[Minutes(true)]
	[VisibilityBasedOnBoolField("OverridesCooldown", true)]
	public float OverridenCooldown;

	[VisibilityBasedOnEnumField("CardType", 5, false, true)]
	public BrainLogicLine[] OutcomesLogic;

	[VisibilityBasedOnEnumField("CardType", 5, false, true)]
	[SettingItemReference(typeof(Together), "AllReferencedOutcomes", true)]
	public UlongAndGuid[] ReferencedOutcomes;

	public bool IgnoreGlobalOutcomes;

	[Header("Success chance")]
	public bool HasSuccessChance;

	[VisibilityBasedOnBoolField("HasSuccessChance", true)]
	[SettingItemReference(typeof(SuccessRates), "AllSuccessRates", true)]
	public ulong SuccessChance;

	[VisibilityBasedOnBoolField("HasSuccessChance", true)]
	[SettingItemReference(typeof(SuccessRates), "AllSuccessRateModifierGroups", true)]
	public UlongAndGuid[] SuccessChanceModifiers;

	[Tooltip("Used for the UISuccessChanceWheel")]
	[VisibilityBasedOnBoolField("HasSuccessChance", true)]
	public bool IsImportant;

	[Header("Character conversation")]
	[SettingItemReference(typeof(Together), "ConversationTags", true)]
	public ulong OverrideConversationTag;

	[VisibilityBasedOnBoolField("HasSuccessChance", true)]
	[SettingItemReference(typeof(Together), "ConversationTags", true)]
	public ulong OverrideConversationTagIfFailed;

	[Header("Data injection")]
	[Tooltip("If true, the card will use EvaluateSkin evaluators and keep a reference to one skin provided from its requirements, this is not compatible with targetted cards")]
	public bool InjectSkinIntoCard;

	[Tooltip("If true and the card is an initiative, the card will inject a random request that can be offered by that NPC into its data and this will be used as displayname and injected into AddGoal outcomes. If the card is not an initiative it will inject the first request a character can complete with someone in their current group")]
	public bool InjectRequestIntoCard;

	[Header("Targetting")]
	[VisibilityBasedOnBoolField("InjectSkinIntoCard", false)]
	public bool TargetsAnotherCharacter;

	[Tooltip("If this is checked, the card picking algorithm will check for the first RequirementsMustBeTrueForAtLeastOneGroupPair requirement in the card's requirements and use that to pick a random valid character pair")]
	[VisibilityBasedOnEnumField("CardType", 1, false, false)]
	public bool TargetsRandomPairOfCharactersMeetingRequirements;

	[Header("Category")]
	[SettingItemReference(typeof(Together), "AllCategories", true)]
	public ulong Category;

	[Header("Audio")]
	public bool OverrideDefaultCardPickedAudio;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	[VisibilityBasedOnBoolField("OverrideDefaultCardPickedAudio", true)]
	public ulong CardPickedAudio;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;
}
