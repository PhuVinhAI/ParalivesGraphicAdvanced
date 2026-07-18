using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ConsumeRandomEmotionStatusEffectProcessor : OutcomeProcessor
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
		List<AssetCharacterStatusEffectSaveData> list = new List<AssetCharacterStatusEffectSaveData>();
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
				if (statusEffectEffect.EffectType == StatusEffectEffectTypes.Emotion && ((outcome.EmotionType == EmotionsInControl.None && outcome.Emotion == 0L) || outcome.Emotion == statusEffectEffect.EmotionGUID || outcome.EmotionType == EmotionsInControl.Positive == emotions.GetEmotionByGUID(statusEffectEffect.EmotionGUID).IsPositiveEmotion))
				{
					float value = statusEffectEffect.Value;
					if ((outcome.ConsumeEmotionHasRules && ComparaisonService.Compare(outcome.ConsumeEmotionRule, value, outcome.ConsumeEmotionRuleValue)) || (!outcome.ConsumeEmotionHasRules && value > 0f))
					{
						list.Add(statusEffectSaveDatum);
					}
					break;
				}
			}
		}
		if (list.Count > 0)
		{
			int index = Random.Range(0, list.Count);
			list[index].Active = false;
			if (outcome.FloatingTextProfile != 0L)
			{
				string text = TranslationManager.Get("StatusEffect_" + statusEffects.GetStatusEffectByGUID(list[index].StatusEffectGUID).DisplayName);
				BrainTriggerAndLogic brainTriggerAndLogicByGUID = Settings.Get<BrainLogic>().GetBrainTriggerAndLogicByGUID(list[index].BrainLogicWhoGaveIt);
				if (brainTriggerAndLogicByGUID != null)
				{
					text = TranslationManager.Get("BrainLogic_" + brainTriggerAndLogicByGUID.DisplayName);
				}
				UI.Get<UIFloatingText>().ShowAtCenterOfScreen(outcome.FloatingTextProfile, TranslationManager.Get(outcome.FloatingTextTranslationKey, text));
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "";
		text = ((outcome.EmotionType != EmotionsInControl.None) ? $"Consume a random status effect that give a {outcome.EmotionType} emotion" : "Consume a random status effect that gives an emotion");
		if (outcome.ConsumeEmotionHasRules)
		{
			text += $" with value {outcome.ConsumeEmotionRule} {outcome.ConsumeEmotionRuleValue}";
		}
		return text;
	}
}
