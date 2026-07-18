using Setting;

public class ShowNotificationProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		NotificationData notificationData = new NotificationData
		{
			NotificationGUID = outcome.Notification
		};
		if (data.CharacterGUID != 0L)
		{
			ulong[] characterGUIDs = ((data.OtherCharacterGUID != 0L) ? new ulong[2] { data.CharacterGUID, data.OtherCharacterGUID } : new ulong[1] { data.CharacterGUID });
			notificationData.CharacterGUIDs = characterGUIDs;
		}
		notificationData.SkillGUID = outcome.Skill;
		if (data.Interaction != null)
		{
			notificationData.SkinGUID = data.Interaction.SkinGUID;
		}
		notificationData.OccupationGUID = outcome.Occupation;
		NotificationManager.Instance.ShowNotification(notificationData, outcome.IgnoreNonHouseholdCharacters);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Notification == 0L)
		{
			return "Show notification: [Not set]";
		}
		Notification notificationByGUID = Settings.Get<Notifications>().GetNotificationByGUID(outcome.Notification);
		if (notificationByGUID == null)
		{
			return "Show notification: [Null]";
		}
		return "Show notification: " + notificationByGUID.DisplayName;
	}
}
