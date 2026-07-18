using Setting;

public class HasGivenEmotionToCharacterEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Emotion == 0L || data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.OtherCharacterGUID);
		foreach (StatusEffectReturnValues item in StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, requirement.Emotion, character))
		{
			if (item.OtherCharacter == data.CharacterGUID)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "not set";
		if (requirement.Emotion != 0L)
		{
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
			text = ((emotionByGUID != null) ? emotionByGUID.DisplayName : "NULL");
		}
		return "Has emotion given [" + text + "] to character";
	}
}
