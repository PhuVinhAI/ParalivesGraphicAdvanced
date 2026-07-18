using Setting;

public class HasGivenEmotionToOtherCharacterWithTogetherCardInCurrentGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Emotion == 0L || data.CharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.OtherCharacterGUID);
		if (data.SocialGroupGUID == 0L)
		{
			data.SocialGroupGUID = SocialGroupManager.Instance.GetCurrentSocialGroup(character);
		}
		float num = 0f;
		foreach (StatusEffectReturnValues item in StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, requirement.Emotion, character))
		{
			if (item.TogetherCardGroup == data.SocialGroupGUID && item.OtherCharacter == data.CharacterGUID)
			{
				num += item.Value;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string arg = "not set";
		if (requirement.Emotion != 0L)
		{
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
			arg = ((emotionByGUID != null) ? emotionByGUID.DisplayName : "NULL");
		}
		return $"Has given emotion [{arg}] with together card to other character with value {requirement.Rule}{requirement.Value}";
	}
}
