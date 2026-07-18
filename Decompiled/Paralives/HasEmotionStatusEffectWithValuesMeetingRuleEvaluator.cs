using Setting;

public class HasEmotionStatusEffectWithValuesMeetingRuleEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if ((requirement.Emotion == 0L && requirement.EmotionsInControl == EmotionsInControl.None) || data.CharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (requirement.EmotionsInControl == EmotionsInControl.None)
		{
			foreach (StatusEffectReturnValues item in StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, requirement.Emotion, character))
			{
				if (ComparaisonService.Compare(requirement.Rule, item.Value, requirement.Value))
				{
					return true;
				}
			}
		}
		else
		{
			Emotion[] allEmotions = Settings.Get<Emotions>().AllEmotions;
			foreach (Emotion emotion in allEmotions)
			{
				if (emotion.IsPositiveEmotion != (requirement.EmotionsInControl == EmotionsInControl.Positive))
				{
					continue;
				}
				foreach (StatusEffectReturnValues item2 in StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, emotion.GUID, character))
				{
					if (ComparaisonService.Compare(requirement.Rule, item2.Value, requirement.Value))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.EmotionsInControl != EmotionsInControl.None)
		{
			return $"Has any status effect for a [{requirement.EmotionsInControl}] emotion where the value is {requirement.Rule} {requirement.Value}";
		}
		if (requirement.Emotion == 0L)
		{
			return $"Has any status effect for emotion [...] where the value is {requirement.Rule} {requirement.Value}";
		}
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
		if (emotionByGUID == null)
		{
			return $"Has any status effect for emotion [NULL] where the value is {requirement.Rule} {requirement.Value}";
		}
		return $"Has any status effect for emotion [{emotionByGUID.DisplayName}] where the value is {requirement.Rule} {requirement.Value}";
	}
}
