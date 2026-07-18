using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Autonomy : SettingBase
{
	[Dangerous(false, 0f)]
	public bool EnableAutonomy;

	[Dangerous(false, 0f)]
	public bool EnableForcedAutonomy = true;

	[Dangerous(false, 0f)]
	public bool EnableIdleAutonomy = true;

	[Dangerous(false, 0f)]
	public bool EnableTownAutonomy;

	[Header("Autonomous actions to perform when context requirements are met")]
	public ForcedAutonomyRule[] AutonomyRules;

	[Header("Autonomous actions to perform when the character is idling")]
	public ScoreBasedIdleAutonomyRule[] ScoreBasedIdleAutonomyRules;

	[Tooltip("Cooldown before doing another autonomous action, in Para minutes")]
	public float IdleCooldownTime;

	public int NumberOfBestAutonomyRulesToRandomizeFrom = 3;

	[Header("Autonomy Tags for NPCs")]
	public AutonomyTag[] AutonomyTags;

	[SettingItemReference(typeof(Autonomy), "AutonomyTags", true)]
	public ulong WorkAutonomyTags;

	[Header("Town Autonomy")]
	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	public TownAutonomyRule[] TownAutonomyRules;

	[Minutes(false)]
	[Tooltip("Cooldown before determining town autonomy for a NPC in Para Minutes")]
	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	public float TownAutonomyWaitTime = 10f;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	public ulong TownAutonomyBaseRequirement;

	[SettingItemReference(typeof(Autonomy), "TownAutonomyRules", true)]
	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	public ulong TownAutonomyTakeWalkRule;

	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	[SettingItemReference(typeof(Autonomy), "TownAutonomyRules", true)]
	public ulong TownAutonomyGoToFakeHomeRule = 6002059859260488050uL;

	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	public float NPCsOnAWalkCapacity = 40f;

	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	public int TownAutonomyPickFromTopChoices = 2;

	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	public float TownAutonomyWalkSpeed = 2f;

	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong TownAutonomyWalkInteraction = 6154493702141508290uL;

	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	public float TownAutonomyWalkSpeedFastMultiplier = 20f;

	[VisibilityBasedOnBoolField("EnableTownAutonomy", true)]
	public float TownAutonomyWalkSpeedSlowMultiplier = 0.1f;

	[Header("Action chaining autonomy")]
	public ActionChainingAutonomy[] ActionChainingAutonomies;

	public AutonomyTag GetAutonomyTagByGUID(ulong tagGUID)
	{
		AutonomyTag[] autonomyTags = AutonomyTags;
		foreach (AutonomyTag autonomyTag in autonomyTags)
		{
			if (autonomyTag.GUID == tagGUID)
			{
				return autonomyTag;
			}
		}
		return null;
	}

	public TownAutonomyRule GetTownAutonomyRuleByGUID(ulong ruleGUID)
	{
		TownAutonomyRule[] townAutonomyRules = TownAutonomyRules;
		foreach (TownAutonomyRule townAutonomyRule in townAutonomyRules)
		{
			if (townAutonomyRule.GUID == ruleGUID)
			{
				return townAutonomyRule;
			}
		}
		return null;
	}
}
