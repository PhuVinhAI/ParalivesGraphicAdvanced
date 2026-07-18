namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AutonomyRule
{
	public ulong GUID;

	public string DisplayName;

	public ContextRequirement[] ContextRequirements;

	public InteractionToInject InteractionToInject;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong Notification;

	public ShowNotificationForAutonomy NotificationForNPCAppears;

	public ShowNotificationForAutonomy NotificationForHouseholdCharacterAppears;
}
