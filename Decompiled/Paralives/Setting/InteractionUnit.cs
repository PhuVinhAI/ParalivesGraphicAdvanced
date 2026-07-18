using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class InteractionUnit
{
	public ulong GUID;

	[TranslatedText("Interaction_", "")]
	public string DisplayName;

	public bool DisplayNameIsSkinnable;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong CharacterRequirement;

	[VisibilityBasedOnBoolField("DisplayNameIsSkinnable", true)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinTagGUID;

	[AssetInspector(AssetType.Texture)]
	public ulong InteractionMenuIcon;

	[AssetInspector(AssetType.Texture)]
	public ulong InteractionQueueIcon;

	[Tooltip("The action to execute when the player will click on this interaction. Leave empty if this is just a container for children interactions.")]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong ActionGUID;

	public bool InteractionIsSkinned;

	[VisibilityBasedOnBoolField("InteractionIsSkinned", true)]
	public SkinnedInteractionTypes SkinnedInteractionType;

	[VisibilityBasedOnEnumField("SkinnedInteractionType", 0, false, false)]
	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong ItemSkinGUID;

	[VisibilityBasedOnEnumField("SkinnedInteractionType", new int[] { 1, 2, 3, 4 }, false, false)]
	[SettingItemReference(typeof(Skins), "SkinTypes", true)]
	public ulong ItemSkinType;

	[VisibilityBasedOnEnumField("SkinnedInteractionType", 3, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinSkillRequirementProperty;

	public bool InteractionUsesItemFromInventory;

	public bool ForceInteractionDoneSolo;

	[Tooltip("If true, the the interaction will be added to all group members even if it's done targetting one character.")]
	public bool InjectToAllEvenIfTargetted;

	[Tooltip("If true, the interaction is run instantly. If false, the interaction is added to the interaction queue.")]
	public bool IsInstant;

	[VisibilityBasedOnBoolField("IsInstant", true)]
	[Tooltip("If false, the interaction is done by all characters in the group. If true, the interaction is done by only one character in the group.")]
	public bool InstantIsDoneByOnlyOneCharacter = true;

	[SettingItemReference(typeof(CharacterOutfits), "OutfitTypes", true)]
	public ulong OutfitType;

	[Header("Interaction Usability")]
	[SettingItemReference(typeof(Interactions), "GlobalUsabilityRules", true)]
	public UlongAndGuid[] GlobalUsabilityRulesToIgnore;

	[Tooltip("All rules that most be true for the interaction to be usable. If empty, all rules are ignored.")]
	public InteractionUsabilityRule[] InteractionUsabilityRules;

	public bool CanPerformIfNeedsAreCritical;

	[SettingItemReference(typeof(SocialGroups), "SocialGroupRules", true)]
	public ulong SocialGroupRule;

	[Tooltip("Which character have to check the requirements for the interaction at the moment of starting it. If the requirements are not met at that moment, the interaction won't be started.")]
	public RequirementChecks StartingRequirementChecks = RequirementChecks.OnAllCharactersInvolved;

	[Tooltip("Which character have to check the requirements for the interaction while it's running. If the requirements are not met anymore while the interaction is running, they will cancel the interaction.")]
	public RequirementChecks RunningRequirementChecks = RequirementChecks.OnAllCharactersInvolved;

	public bool OverrideHangoutInteraction;

	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	[VisibilityBasedOnBoolField("OverrideHangoutInteraction", true)]
	[Tooltip("If this is set, this interaction will be used instead of the default hangout interaction when the character has no more interaction in a Social Group.")]
	public ulong HangoutInteraction;

	[VisibilityBasedOnBoolField("OverrideHangoutInteraction", true)]
	public bool OnlyOverrideWithTwoCharactersInGroup;

	[Header("Canceling of interaction")]
	[Tooltip("Player can cancel this interaction by clicking on it in the interaction queue UI.")]
	public bool IsPlayerCancellable = true;

	[Tooltip("If true, forced autonomy rules that are of type AfterCurrentActionOrCancelCurrentActionIfCancellable will cancel it. Useful for infinite or very long interactions")]
	public bool IsCancellableByForcedAutonomy;

	[VisibilityBasedOnBoolField("IsPlayerCancellable", false)]
	[TranslatedText("Interaction_NonCancellableReason_", "DisplayName")]
	public ulong ErrorNotCancellable;

	[Tooltip("If this interaction be automatically cancelled if another interaction is added to the queue.")]
	public bool CancelledByPendingInteractions;

	[Tooltip("Only these specific interactions are able to cancel the interaction, if empty all interactions can cancel the interaction")]
	[VisibilityBasedOnBoolField("CancelledByPendingInteractions", true)]
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public UlongAndGuid[] PendingInteractionsThatCanCancel;

	[Tooltip("Some interactions might not have a CharacterRequirement for the target character (i.e. an adult bathing a toddler only checks the Adult part of the interaction via CharacterRequirements), this can be used so")]
	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong OtherCharacterRequirement;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;

	public string TranslationKey => "Interaction_" + DisplayName;
}
