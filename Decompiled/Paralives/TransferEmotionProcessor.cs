using Setting;

public class TransferEmotionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(data.OtherCharacterGUID);
		float num = 0f;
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
				if (statusEffectEffect.EffectType == StatusEffectEffectTypes.Emotion && outcome.Emotion == statusEffectEffect.EmotionGUID)
				{
					num += statusEffectEffect.Value;
					statusEffectSaveDatum.Active = false;
				}
			}
		}
		if (num > 0f)
		{
			float overrideDuration = (outcome.StatusEffectHasOverrideDuration ? outcome.StatusEffectOverrideDuration : (-1f));
			StatusEffectManager.Instance.AddStatusEffectToCharacter(character2, outcome.StatusEffectGUID, new AddStatusEffectData
			{
				BrainLogic = data.BrainLogicGUID,
				HasValueOverride = true,
				ValueOverride = num,
				OverrideDuration = overrideDuration,
				StoryCard = data.StoryCardGUID
			});
			return _normalResult;
		}
		return _errorResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(outcome.Emotion);
		StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(outcome.StatusEffectGUID);
		string text = "none set";
		string text2 = "none set";
		if (emotionByGUID != null)
		{
			text = emotionByGUID.DisplayName;
		}
		if (statusEffectByGUID != null)
		{
			text2 = statusEffectByGUID.DisplayName;
		}
		return "Transfer emotion [" + text + "] to Target Character via status effect [" + text2 + "]";
	}
}
