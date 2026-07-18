using System;
using System.Collections.Generic;
using Setting;

public class EmotionManager
{
	private static readonly Lazy<EmotionManager> lazy = new Lazy<EmotionManager>(() => new EmotionManager());

	public static EmotionManager Instance => lazy.Value;

	private EmotionManager()
	{
	}

	public int GetEmotionValue(AssetCharacter character, ulong emotionGUID)
	{
		if (character == null || character.Data.MaskedFromStatusEffects.ContainsKey(emotionGUID))
		{
			return 0;
		}
		return (int)(0f + StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.Emotion, emotionGUID, character).value);
	}

	public (int Value, bool ShouldMask, StatusEffectMaskingTypes MaskingType, ulong StatusEffectMasking) GetEmotionValueForUI(AssetCharacter character, ulong emotionGUID)
	{
		StatusEffectMaskingTypes item = StatusEffectMaskingTypes.DisableAndHide;
		ulong item2 = 0uL;
		bool item3 = false;
		if (character.Data.MaskedFromStatusEffects.ContainsKey(emotionGUID))
		{
			item = character.Data.MaskedFromStatusEffects[emotionGUID].Item1;
			item2 = character.Data.MaskedFromStatusEffects[emotionGUID].Item2;
			item3 = true;
		}
		return (Value: (int)(0f + StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.Emotion, emotionGUID, character).value), ShouldMask: item3, MaskingType: item, StatusEffectMasking: item2);
	}

	public int GetTotalEmotions(AssetCharacter character, bool positive)
	{
		Emotions emotions = Settings.Get<Emotions>();
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		int num = 0;
		Emotion[] allEmotions = emotions.AllEmotions;
		foreach (Emotion emotion in allEmotions)
		{
			if (emotion.IsPositiveEmotion == positive)
			{
				var (num2, flag, _, _) = GetEmotionValueForUI(character, emotion.GUID);
				if (!(num2 == 0 || flag))
				{
					num += num2;
				}
			}
		}
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
			if (statusEffectByGUID != null && statusEffectByGUID.EmotionDisplay != EmotionDisplays.NotDisplayed && statusEffectByGUID.EmotionDisplay == EmotionDisplays.DisplayedAsPositiveEmotion == positive && !character.Data.MaskedFromStatusEffects.ContainsKey(statusEffectSaveDatum.StatusEffectGUID))
			{
				num++;
			}
		}
		return num;
	}

	public ulong GetMainEmotion(AssetCharacter character)
	{
		List<(ulong, int, int)> sortedEmotions = GetSortedEmotions(character);
		if (sortedEmotions.Count == 0)
		{
			return 0uL;
		}
		return sortedEmotions[sortedEmotions.Count - 1].Item1;
	}

	public List<(ulong, int, int)> GetSortedEmotions(AssetCharacter character)
	{
		List<(ulong, int, int)> list = new List<(ulong, int, int)>();
		Emotions emotions = Settings.Get<Emotions>();
		int num = -1;
		Emotion[] allEmotions = emotions.AllEmotions;
		foreach (Emotion emotion in allEmotions)
		{
			(int Value, bool ShouldMask, StatusEffectMaskingTypes MaskingType, ulong StatusEffectMasking) emotionValueForUI = GetEmotionValueForUI(character, emotion.GUID);
			int item = emotionValueForUI.Value;
			bool item2 = emotionValueForUI.ShouldMask;
			StatusEffectMaskingTypes item3 = emotionValueForUI.MaskingType;
			num++;
			if (item != 0 && (!item2 || item3 != StatusEffectMaskingTypes.DisableAndHide))
			{
				list.Add((emotion.GUID, item, num));
			}
		}
		list.Sort(((ulong EmotionGUID, int Value, int Position) a, (ulong EmotionGUID, int Value, int Position) b) => (a.Value == b.Value) ? a.Position.CompareTo(b.Position) : a.Value.CompareTo(b.Value));
		return list;
	}

	public (int value, bool shouldMask, StatusEffectMaskingTypes maskRule, ulong statusEffectMasking, (float, string)[] effectsAndReasons) GetAllDataForBreakdownTooltip(Emotion emotion, AssetCharacter character)
	{
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		Together together = Settings.Get<Together>();
		StoryCards storyCards = Settings.Get<StoryCards>();
		(int Value, bool ShouldMask, StatusEffectMaskingTypes MaskingType, ulong StatusEffectMasking) emotionValueForUI = GetEmotionValueForUI(character, emotion.GUID);
		int item = emotionValueForUI.Value;
		bool item2 = emotionValueForUI.ShouldMask;
		StatusEffectMaskingTypes item3 = emotionValueForUI.MaskingType;
		ulong item4 = emotionValueForUI.StatusEffectMasking;
		List<StatusEffectReturnValues> statusEffectLogicsAndDurationsByEffectType = StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, emotion.GUID, character);
		(float, string)[] array;
		if (item2 && item3 == StatusEffectMaskingTypes.DisableAndGrayOut)
		{
			array = new(float, string)[1] { (0f, TranslationManager.Get("EmotionMaskedBy") + TranslationManager.Get("StatusEffect_" + statusEffects.GetStatusEffectByGUID(item4).DisplayName)) };
		}
		else
		{
			array = new(float, string)[statusEffectLogicsAndDurationsByEffectType.Count];
			for (int i = 0; i < statusEffectLogicsAndDurationsByEffectType.Count; i++)
			{
				StatusEffectReturnValues statusEffectReturnValues = statusEffectLogicsAndDurationsByEffectType[i];
				string text = "";
				if (statusEffectReturnValues.BrainLogic != 0L)
				{
					BrainTriggerAndLogic brainTriggerAndLogicByGUID = brainLogic.GetBrainTriggerAndLogicByGUID(statusEffectReturnValues.BrainLogic);
					if (brainTriggerAndLogicByGUID != null)
					{
						text += TranslationManager.Get("BrainLogic_" + brainTriggerAndLogicByGUID.DisplayName);
					}
				}
				if (statusEffectReturnValues.TogetherCard != 0L)
				{
					TogetherCard cardByGUID = together.GetCardByGUID(statusEffectReturnValues.TogetherCard);
					if (cardByGUID != null)
					{
						text += TranslationManager.Get("TogetherCard_" + cardByGUID.DisplayName);
					}
					AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(statusEffectReturnValues.OtherCharacter);
					if (characterByGUID != null)
					{
						text = text + " (" + characterByGUID.Data.FullName + ")";
					}
				}
				if (statusEffectReturnValues.StoryCard != 0L)
				{
					StoryCard storyCardByGUID = storyCards.GetStoryCardByGUID(statusEffectReturnValues.StoryCard);
					if (storyCardByGUID != null)
					{
						text = text + TranslationManager.Get("TooltipBreakdown_FromStorycard") + TranslationManager.Get("StoryCard_" + storyCardByGUID.DisplayName);
					}
				}
				if (statusEffectReturnValues.Duration > 0f)
				{
					text = text + " (" + TranslationManager.Get("TooltipBreakdown_TimeLeft", FormatService.GetTime(statusEffectReturnValues.Duration * 60f, showHoursIfZero: false)) + ")";
				}
				array[i] = (statusEffectReturnValues.Value, text);
			}
		}
		return (value: item, shouldMask: item2, maskRule: item3, statusEffectMasking: item4, effectsAndReasons: array);
	}
}
