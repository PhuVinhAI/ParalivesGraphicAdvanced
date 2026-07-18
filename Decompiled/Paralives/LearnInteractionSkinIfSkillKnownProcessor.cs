using Setting;

public class LearnInteractionSkinIfSkillKnownProcessor : OutcomeProcessor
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
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(data.SkinGUID);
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
		if (character.Data.KnownSkins.Contains(data.SkinGUID))
		{
			return _errorResult;
		}
		if (Settings.Get<Skills>().GetSkillByGUID(outcome.Skill) == null)
		{
			return _errorResult;
		}
		if (!SkillManager.Instance.HasSkill(character, outcome.Skill))
		{
			return _errorResult;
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
		return "Learn interaction skin if skill [" + text + "] is known";
	}
}
