using Setting;

public class LearnSpecificSkinWihtoutSkillRequirementProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		if (character.Data.KnownSkins.Contains(outcome.InteractionSkinGUID))
		{
			return _normalResult;
		}
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(outcome.InteractionSkinGUID);
		character.Data.KnownSkins.Add(outcome.InteractionSkinGUID);
		NotificationData notificationData = new NotificationData
		{
			NotificationGUID = outcome.Notification
		};
		ulong[] characterGUIDs = new ulong[1] { data.CharacterGUID };
		notificationData.CharacterGUIDs = characterGUIDs;
		notificationData.SkinTypeGUID = skinByGUID.SkinType;
		notificationData.SkinGUID = outcome.InteractionSkinGUID;
		NotificationManager.Instance.ShowNotification(notificationData);
		return _normalResult;
	}
}
