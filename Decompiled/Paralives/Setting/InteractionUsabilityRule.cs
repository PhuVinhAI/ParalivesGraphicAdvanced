namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class InteractionUsabilityRule
{
	[AlwaysHidden]
	public ulong GUID;

	public ContextRequirement Requirement;

	public HowToDisplayIfNotMet DisplayRule;

	[TranslatedText("InteractionUsabilityRuleTooltip_", "")]
	[VisibilityBasedOnEnumField("DisplayRule", 1, false, false)]
	public string GreyedOutTooltip;

	[Tooltip("If true, the requirements will be looped to find various type of 'cost' requirements (such as money or energy) and this will be shown on the interaction")]
	public bool ShowCostFromRequirements;

	[Tooltip("If true, the requirements will be looped to find a 'status effect' requirement and take the remaining duration on the select character as a cooldown, this will be shown on the interaction")]
	public bool ShowCooldownFromRequirements;
}
