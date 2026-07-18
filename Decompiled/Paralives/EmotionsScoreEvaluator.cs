using Setting;

public class EmotionsScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int emotionValue = EmotionManager.Instance.GetEmotionValue(character, requirement.Emotion);
		float num = requirement.Score;
		if (num == 0f)
		{
			num = 1f;
		}
		return (float)emotionValue * num;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Emotion == 0L)
		{
			return $"Multiply [...] value by {requirement.Score}";
		}
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
		if (emotionByGUID == null)
		{
			return $"Multiply [Null] value by {requirement.Score}";
		}
		return $"Multiply [{emotionByGUID.DisplayName}] value by {requirement.Score}";
	}
}
