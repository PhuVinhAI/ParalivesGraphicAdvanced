using Setting;

public class MainEmotionIsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Emotion == 0L || data.CharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		ulong mainEmotion = EmotionManager.Instance.GetMainEmotion(character);
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(mainEmotion);
		if (emotionByGUID == null)
		{
			return false;
		}
		if (mainEmotion != requirement.Emotion)
		{
			if (requirement.Emotion == 0L)
			{
				return requirement.PositiveEmotion == emotionByGUID.IsPositiveEmotion;
			}
			return false;
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "not set";
		if (requirement.Emotion != 0L)
		{
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
			text = ((emotionByGUID != null) ? emotionByGUID.DisplayName : "NULL");
		}
		else
		{
			text = (requirement.PositiveEmotion ? "that is positive" : "that is negative");
		}
		return "Has Main Emotion [" + text + "]";
	}
}
