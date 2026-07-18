using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class TownAutonomyRule
{
	public bool Enabled = true;

	public ulong GUID;

	public string DisplayName;

	[Tooltip("If true, this rule exists as a reference (kind of sub-rules) for other rules and won't be used as-is")]
	public bool IsReference;

	[VisibilityBasedOnBoolField("IsReference", false)]
	[SettingItemReference(typeof(LotTypes), "AllLotTypes", true)]
	public UlongAndGuid[] TargetLotTypes;

	[VisibilityBasedOnBoolField("IsReference", false)]
	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong CharacterRequirement;

	public int BaseScore;

	public TownAutonomyScoredRule[] ScoredRules;

	[VisibilityBasedOnBoolField("IsReference", false)]
	[SettingItemReference(typeof(Autonomy), "TownAutonomyRules", true)]
	public UlongAndGuid[] ScoreRuleReferences;

	[VisibilityBasedOnBoolField("IsReference", false)]
	[SettingItemReference(typeof(CalendarEvents), "AllCalendarEvents", true)]
	public ulong RequiredCalendarEvent;

	[VisibilityBasedOnBoolField("IsReference", false)]
	[SettingItemReference(typeof(Autonomy), "AutonomyTags", true)]
	public UlongAndGuid[] IdleAutonomyTags;

	[VisibilityBasedOnBoolField("IsReference", false)]
	public bool MakesNPCGoFast;

	[VisibilityBasedOnBoolField("IsReference", false)]
	public bool SlowAtLastWaypoint;

	[VisibilityBasedOnBoolField("IsReference", false)]
	[Minutes(false)]
	public float StayDurationMin;

	[VisibilityBasedOnBoolField("IsReference", false)]
	[Minutes(false)]
	public float StayDurationMax;

	[VisibilityBasedOnBoolField("IsReference", false)]
	public bool DurationIsBasedOnWorkSchedule;

	[VisibilityBasedOnBoolField("IsReference", false)]
	public bool DurationIsWhileLotLoadedAndOpen;

	[VisibilityBasedOnBoolField("IsReference", false)]
	public bool DurationIsBasedOnRequirement;

	[VisibilityBasedOnBoolField("DurationIsBasedOnRequirement", true)]
	public ContextRequirement RequirementForDuration;

	[VisibilityBasedOnBoolField("IsReference", false)]
	[Minutes(true)]
	public float Cooldown;

	[VisibilityBasedOnBoolField("IsReference", false)]
	[Tooltip("If true, this rule will be checked every time and cancel everything else to run itself if met")]
	public bool MustRunIfNotAlreadyRunning;

	[VisibilityBasedOnBoolField("IsReference", false)]
	public bool TargetLotFrontSegment;

	[VisibilityBasedOnBoolField("IsReference", false)]
	public TownAutonomyOutcome[] Outcomes;

	[Header("Outfits")]
	[SettingItemReference(typeof(CharacterOutfits), "OutfitTypes", true)]
	public ulong OutfitType;

	[VisibilityBasedOnUndefinedUlongField("OutfitType", true)]
	[AssetInspector(AssetType.Outfit, ShowEditButton = true)]
	public ulong SpecificOutfit;

	[Header("Special rule settings")]
	public bool IsGoingToFakeHome;
}
