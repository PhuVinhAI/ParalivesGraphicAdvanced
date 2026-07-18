using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ActionChainingAutonomy
{
	public ulong GUID;

	public string DisplayName;

	[Header("Trigger")]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong TriggeringActionGUID;

	public ContextRequirement[] ContextRequirements;

	[Header("Outcome")]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong ActionToInject;

	public ActionChainingAutonomyTargetItem InteractionTargetItem;

	[Tooltip("If true, the posture will not be changed to standing at the end of the triggeringAction, and the injecting action should be able to switch from the current posture to the required one.")]
	public bool SkipTriggeringActionPostureChange;

	[Tooltip("If true, when the triggering action is a social interaction with social group and cluster rules, those rules will be ignored when forming the social group cluster for the autonomy interaction")]
	public bool SkipSocialClusters = true;
}
