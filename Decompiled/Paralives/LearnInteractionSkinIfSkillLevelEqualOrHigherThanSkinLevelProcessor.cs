using Setting;

public class LearnInteractionSkinIfSkillLevelEqualOrHigherThanSkinLevelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.SkinGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		if (character.Data.KnownSkins.Contains(data.SkinGUID))
		{
			return _errorResult;
		}
		Skins skins = Settings.Get<Skins>();
		Skin skinByGUID = skins.GetSkinByGUID(data.SkinGUID);
		if (skinByGUID == null)
		{
			return _errorResult;
		}
		if (skinByGUID.ParentSkins != null)
		{
			UlongAndGuid[] parentSkins = skinByGUID.ParentSkins;
			foreach (UlongAndGuid ulongAndGuid in parentSkins)
			{
				if (character.Data.KnownSkins.Contains(ulongAndGuid))
				{
					return _errorResult;
				}
			}
		}
		SkinProperty property = skinByGUID.GetProperty(outcome.SkinSkillRequirementProperty);
		if (property == null)
		{
			return _errorResult;
		}
		if (SkillManager.Instance.GetCharacterSkillLevel(character, outcome.Skill) < property.SkillLevelRequirement)
		{
			return _errorResult;
		}
		foreach (ulong knownSkin in character.Data.KnownSkins)
		{
			Skin skinByGUID2 = skins.GetSkinByGUID(knownSkin);
			if (skinByGUID2 == null || skinByGUID2.ParentSkins == null)
			{
				continue;
			}
			UlongAndGuid[] parentSkins = skinByGUID2.ParentSkins;
			for (int i = 0; i < parentSkins.Length; i++)
			{
				if (parentSkins[i] == data.SkinGUID)
				{
					return _errorResult;
				}
			}
		}
		character.Data.KnownSkins.Add(data.SkinGUID);
		NotificationData notificationData = new NotificationData
		{
			NotificationGUID = outcome.Notification
		};
		ulong[] characterGUIDs = new ulong[1] { data.CharacterGUID };
		notificationData.CharacterGUIDs = characterGUIDs;
		notificationData.SkinTypeGUID = outcome.ItemSkinType;
		notificationData.SkinGUID = data.SkinGUID;
		NotificationManager.Instance.ShowNotification(notificationData);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "...";
		if (outcome.Skill != 0L)
		{
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(outcome.Skill);
			text = ((skillByGUID != null) ? skillByGUID.DisplayName : "NULL");
		}
		return "Learn interaction skin if skill [" + text + "] level is equal or higher than the skin's level";
	}
}
