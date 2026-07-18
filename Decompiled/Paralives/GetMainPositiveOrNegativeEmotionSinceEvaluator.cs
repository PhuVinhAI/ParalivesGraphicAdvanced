using Setting;

public class GetMainPositiveOrNegativeEmotionSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Emotion == 0L || data.CharacterGUID == 0L)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		ulong mainEmotion = EmotionManager.Instance.GetMainEmotion(character);
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(mainEmotion);
		if (emotionByGUID == null || requirement.PositiveEmotion != emotionByGUID.IsPositiveEmotion)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		return (evaluatesTrue: true, progress: 1f);
	}
}
