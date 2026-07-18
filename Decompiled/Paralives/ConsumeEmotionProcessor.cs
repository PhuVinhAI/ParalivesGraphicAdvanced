using Setting;

public class ConsumeEmotionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		Emotions emotions = Settings.Get<Emotions>();
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (!statusEffectSaveDatum.Active)
			{
				continue;
			}
			StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
			if (statusEffectByGUID == null || statusEffectByGUID.Effects == null || statusEffectByGUID.Effects.Length == 0)
			{
				continue;
			}
			StatusEffectEffect[] effects = statusEffectByGUID.Effects;
			foreach (StatusEffectEffect statusEffectEffect in effects)
			{
				if (statusEffectEffect.EffectType == StatusEffectEffectTypes.Emotion && (outcome.EmotionType != EmotionsInControl.None || outcome.Emotion == statusEffectEffect.EmotionGUID) && (outcome.EmotionType != EmotionsInControl.Positive || emotions.GetEmotionByGUID(statusEffectEffect.EmotionGUID).IsPositiveEmotion) && (outcome.EmotionType != EmotionsInControl.Negative || !emotions.GetEmotionByGUID(statusEffectEffect.EmotionGUID).IsPositiveEmotion))
				{
					float num = statusEffectEffect.Value;
					if (statusEffectSaveDatum.HasOverrideValue)
					{
						num = statusEffectSaveDatum.OverrideValue;
					}
					if ((outcome.ConsumeEmotionHasRules && ComparaisonService.Compare(outcome.ConsumeEmotionRule, num, outcome.ConsumeEmotionRuleValue)) || (!outcome.ConsumeEmotionHasRules && num > 0f))
					{
						statusEffectSaveDatum.Active = false;
					}
					break;
				}
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "";
		if (outcome.EmotionType == EmotionsInControl.None)
		{
			if (outcome.Emotion == 0L)
			{
				text = "Consume emotion [...]";
			}
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(outcome.Emotion);
			text = ((emotionByGUID != null) ? ("Consume emotion [" + emotionByGUID.DisplayName + "]") : "Consume emotion [NULL]");
		}
		else
		{
			text = $"Consume {outcome.EmotionType} emotions";
		}
		if (outcome.ConsumeEmotionHasRules)
		{
			text += $" with value {outcome.ConsumeEmotionRule} {outcome.ConsumeEmotionRuleValue}";
		}
		return text;
	}
}
