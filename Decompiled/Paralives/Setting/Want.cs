using System;
using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Want
{
	public ulong GUID;

	[TranslatedText("Want_", "")]
	public string DisplayName;

	public float4 DisplayNameParameters;

	[Header("Icons")]
	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	[Header("Data")]
	public WantTypes WantType;

	[VisibilityBasedOnEnumField("WantType", 0, false, false)]
	public WantTarget Target;

	[SettingItemReference(typeof(Wants), "AllChainQuestTags", true)]
	[VisibilityBasedOnEnumField("WantType", 0, false, false)]
	public ulong ChainQuestTag;

	[VisibilityBasedOnEnumField("WantType", 0, false, false)]
	public bool CanBeFailed;

	[VisibilityBasedOnBoolField("CanBeFailed", true)]
	public ContextRequirement FailRequirement;

	[VisibilityBasedOnEnumField("WantType", 3, false, false)]
	public bool OverrideCooldown;

	[VisibilityBasedOnBoolField("OverrideCooldown", true)]
	[Minutes(true)]
	[Tooltip("Used to prevent the same ability to be offered until the cooldown has passed")]
	public float UseCooldown = 60f;

	[Tooltip("If checked, this Reaction will share its cooldown with other reactions on the same brain logic")]
	[VisibilityBasedOnEnumField("WantType", 3, false, false)]
	public bool AbilityUsesBrainLogicCooldown;

	[Header("Want Fulfilment")]
	[Tooltip("Used if multiple requirements are added")]
	[VisibilityBasedOnEnumField("WantType", 3, false, true)]
	public ContextRequirement[] FulfillmentRequirements;

	[Tooltip("Used if multiple requirements are added")]
	[VisibilityBasedOnEnumField("WantType", 3, false, true)]
	public ConditionEvaluation RequirementsCondition;

	[VisibilityBasedOnEnumField("WantType", new int[] { 3, 2 }, false, false)]
	public Outcome[] OutcomesAfterFulfillment;

	[VisibilityBasedOnEnumField("WantType", 3, false, true)]
	[SettingItemReference(typeof(Wants), "AllWantPersonalityExperienceTiers", true)]
	public ulong PersonalityExperienceTier;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;

	[Header("Debug")]
	[Tooltip("Give this want to the selected character")]
	public Action ActionInjectToSelectedCharacter;
}
