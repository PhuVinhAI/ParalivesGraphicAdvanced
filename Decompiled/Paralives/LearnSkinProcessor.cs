using Setting;

public class LearnSkinProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.SkinGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null || character.Data.KnownSkins.Contains(data.SkinGUID))
		{
			return _errorResult;
		}
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(data.SkinGUID);
		character.Data.KnownSkins.Add(data.SkinGUID);
		NotificationData notificationData = new NotificationData
		{
			NotificationGUID = outcome.Notification
		};
		ulong[] characterGUIDs = new ulong[1] { data.CharacterGUID };
		notificationData.CharacterGUIDs = characterGUIDs;
		notificationData.SkinTypeGUID = skinByGUID.SkinType;
		notificationData.SkinGUID = data.SkinGUID;
		NotificationManager.Instance.ShowNotification(notificationData);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Character learns skin";
	}
}
