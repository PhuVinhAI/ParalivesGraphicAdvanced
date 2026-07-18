using Setting;

public class EmotionsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (requirement.Emotion == 0L)
		{
			Emotion[] allEmotions = Settings.Get<Emotions>().AllEmotions;
			foreach (Emotion emotion in allEmotions)
			{
				int emotionValue = EmotionManager.Instance.GetEmotionValue(character, emotion.GUID);
				if (ComparaisonService.Compare(requirement.Rule, emotionValue, requirement.Value))
				{
					return true;
				}
			}
			return false;
		}
		int emotionValue2 = EmotionManager.Instance.GetEmotionValue(character, requirement.Emotion);
		return ComparaisonService.Compare(requirement.Rule, emotionValue2, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int emotionValue = EmotionManager.Instance.GetEmotionValue(character, requirement.Emotion);
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, emotionValue, requirement.Value), progress: (float)emotionValue / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Emotion == 0L)
		{
			return $"Emotion [Any] {requirement.Rule} {requirement.Value}";
		}
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
		if (emotionByGUID == null)
		{
			return $"Emotion [Null] {requirement.Rule} {requirement.Value}";
		}
		return $"Emotion [{emotionByGUID.DisplayName}] {requirement.Rule} {requirement.Value}";
	}
}
