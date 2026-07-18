using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIEmotions2 : UIContainer
{
	[Header("Emotion List")]
	public UIList EmotionList;

	public HorizontalLayoutGroup Layout;

	public float EmotionSpacingWhenNotHovered;

	public float EmotionSpacingWhenHovered;

	[Header("Vertical Needs")]
	public UINeedsList VerticalNeeds;

	[Header("Tutorial")]
	public UIContainer Overlay;

	private int _previousNbEmotions;

	private ulong _previousCharacter;

	private bool _isHovered;

	private List<(ulong EmotionGUID, int Value, int Position)> _emotionValues = new List<(ulong, int, int)>();

	private void Update()
	{
		Player player = PlayerManager.Instance.Players[0];
		Overlay.IsVisible = EmotionsTutorialManager.Instance.IsInTutorial;
		Emotions emotions = Settings.Get<Emotions>();
		_emotionValues.Clear();
		UIOfferedWants orNull = UI.GetOrNull<UIOfferedWants>(0);
		float num = EmotionSpacingWhenNotHovered;
		if (!base.IsVisible)
		{
			Layout.spacing = num;
			return;
		}
		if (_isHovered || (orNull != null && orNull.IsVisible))
		{
			num = EmotionSpacingWhenHovered;
		}
		Layout.spacing = Mathf.Lerp(Layout.spacing, num, Time.unscaledDeltaTime * emotions.EmotionSpacingAnimationSpeed);
		List<ulong> selectedCharactersGUID = player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			return;
		}
		ulong num2 = selectedCharactersGUID[0];
		if (_previousCharacter != num2)
		{
			Layout.spacing = -66f;
			_previousCharacter = num2;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(num2);
		if (character == null || character.Data == null)
		{
			return;
		}
		bool hasWants = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character).HasWants;
		BrainLogic brainSetting = Settings.Get<BrainLogic>();
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		Wants wants = Settings.Get<Wants>();
		_emotionValues = EmotionManager.Instance.GetSortedEmotions(character);
		int num3 = 0;
		int num4 = 0;
		bool flag = false;
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
			if (statusEffectByGUID != null && statusEffectByGUID.EmotionDisplay != EmotionDisplays.NotDisplayed)
			{
				if (statusEffectByGUID.IsShownAsMainEmotion)
				{
					flag = true;
				}
				else if (CreateStatusEffectItem(character, statusEffectSaveDatum, num3, statusEffectByGUID, statusEffects, brainSetting, orNull))
				{
					num3++;
					num4++;
				}
			}
		}
		foreach (var emotionValue in _emotionValues)
		{
			Emotion emotionByGUID = emotions.GetEmotionByGUID(emotionValue.EmotionGUID);
			(int value, bool shouldMask, StatusEffectMaskingTypes maskRule, ulong statusEffectMasking, (float, string)[] effectsAndReasons) allDataForBreakdownTooltip = EmotionManager.Instance.GetAllDataForBreakdownTooltip(emotionByGUID, character);
			int item = allDataForBreakdownTooltip.value;
			bool item2 = allDataForBreakdownTooltip.shouldMask;
			StatusEffectMaskingTypes item3 = allDataForBreakdownTooltip.maskRule;
			(float, string)[] item4 = allDataForBreakdownTooltip.effectsAndReasons;
			List<StatusEffectReturnValues> statusEffectLogicsAndDurationsByEffectType = StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, emotionByGUID.GUID, character);
			List<AssetCharacterOfferedWant> list = new List<AssetCharacterOfferedWant>();
			if (hasWants)
			{
				for (int i = 0; i < statusEffectLogicsAndDurationsByEffectType.Count; i++)
				{
					StatusEffectReturnValues statusEffectReturnValues = statusEffectLogicsAndDurationsByEffectType[i];
					foreach (AssetCharacterOfferedWant offeredWant in character.Data.OfferedWants)
					{
						if (offeredWant.BrainLogicGUID == statusEffectReturnValues.BrainLogic && wants.GetWantByGUID(offeredWant.WantGUID).WantType != WantTypes.Reaction)
						{
							list.AddUnique(offeredWant);
						}
					}
				}
				foreach (AssetCharacterOfferedWant offeredWant2 in character.Data.OfferedWants)
				{
					if (offeredWant2.EmotionGUID == emotionByGUID.GUID)
					{
						list.AddUnique(offeredWant2);
					}
				}
			}
			UIEmotionsItem2 orReplaceItemAtIndex = EmotionList.GetOrReplaceItemAtIndex<UIEmotionsItem2>(num3);
			bool main = !flag && num3 - num4 == _emotionValues.Count - 1;
			bool greyedOut = item2 && item3 == StatusEffectMaskingTypes.DisableAndGrayOut;
			orReplaceItemAtIndex.InitEmotion(this, item4, emotionByGUID, item, main, greyedOut, list, character);
			float alpha = 1f;
			if (orNull != null && orNull.IsVisible)
			{
				alpha = ((orNull.EmotionRect == orReplaceItemAtIndex.Rect) ? 1f : 0f);
			}
			orReplaceItemAtIndex.CanvasGroup.alpha = alpha;
			num3++;
		}
		if (flag)
		{
			foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum2 in character.Data.StatusEffectSaveData)
			{
				StatusEffect statusEffectByGUID2 = statusEffects.GetStatusEffectByGUID(statusEffectSaveDatum2.StatusEffectGUID);
				if (statusEffectByGUID2 != null && statusEffectByGUID2.IsShownAsMainEmotion && CreateStatusEffectItem(character, statusEffectSaveDatum2, num3, statusEffectByGUID2, statusEffects, brainSetting, orNull, isMainEmotion: true))
				{
					num3++;
				}
			}
		}
		EmotionList.DeactivateAndPoolAllItemsAtIndexAndAfter(num3);
		VerticalNeeds.NeedList.gameObject.SetActive(!EmotionsTutorialManager.Instance.IsInTutorial);
		if (!EmotionsTutorialManager.Instance.IsInTutorial)
		{
			VerticalNeeds.UpdateNeeds(vertical: true);
		}
		if (_previousNbEmotions != num3)
		{
			_previousNbEmotions = num3;
			LayoutRebuilder.ForceRebuildLayoutImmediate(UI.Get<UIThoughts>(0).VerticalLayoutRectTransform);
		}
	}

	private bool CreateStatusEffectItem(AssetCharacter character, AssetCharacterStatusEffectSaveData statusEffect, int emotionIndex, StatusEffect statusData, StatusEffects statusEffectSetting, BrainLogic brainSetting, UIOfferedWants uiOfferedWants, bool isMainEmotion = false)
	{
		bool flag = false;
		StatusEffectMaskingTypes statusEffectMaskingTypes = StatusEffectMaskingTypes.DisableAndHide;
		ulong gUID = 0uL;
		if (character.Data.MaskedFromStatusEffects.ContainsKey(statusEffect.StatusEffectGUID))
		{
			flag = true;
			statusEffectMaskingTypes = character.Data.MaskedFromStatusEffects[statusEffect.StatusEffectGUID].Item1;
			gUID = character.Data.MaskedFromStatusEffects[statusEffect.StatusEffectGUID].Item2;
		}
		if (flag && statusEffectMaskingTypes == StatusEffectMaskingTypes.DisableAndHide)
		{
			return false;
		}
		UIEmotionsItem2 orReplaceItemAtIndex = EmotionList.GetOrReplaceItemAtIndex<UIEmotionsItem2>(emotionIndex);
		string text = TranslationManager.Get("StatusEffect_" + statusData.DisplayName);
		if (statusData.Description != 0L)
		{
			text = text + "\n\n" + TranslationManager.Get(statusData.Description);
		}
		if (statusEffect.SkillGUID != 0L)
		{
			text = text.Replace("{SkillName}", Settings.Get<Skills>().GetSkillByGUID(statusEffect.SkillGUID).DisplayName);
		}
		if (flag && statusEffectMaskingTypes == StatusEffectMaskingTypes.DisableAndGrayOut)
		{
			text = text + "\n\nMasked by:\n" + statusEffectSetting.GetStatusEffectByGUID(gUID).DisplayName;
		}
		else
		{
			BrainTriggerAndLogic brainTriggerAndLogicByGUID = brainSetting.GetBrainTriggerAndLogicByGUID(statusEffect.BrainLogicWhoGaveIt);
			if (brainTriggerAndLogicByGUID != null)
			{
				text = text + "\n\n" + TranslationManager.Get("BrainLogic_" + brainTriggerAndLogicByGUID.DisplayName);
			}
			if (statusEffect.RemainingTimeInMinutes > 0f)
			{
				text = text + "\n\n" + TranslationManager.Get("TooltipBreakdown_TimeLeft", FormatService.GetTime(statusEffect.RemainingTimeInMinutes * 60f, showHoursIfZero: false));
			}
		}
		bool greyedOut = flag && statusEffectMaskingTypes == StatusEffectMaskingTypes.DisableAndGrayOut;
		orReplaceItemAtIndex.InitStatusEffect(this, text, statusData, greyedOut, isMainEmotion);
		float alpha = 1f;
		if (uiOfferedWants != null && uiOfferedWants.IsVisible)
		{
			alpha = ((uiOfferedWants.EmotionRect == orReplaceItemAtIndex.Rect) ? 1f : 0f);
		}
		orReplaceItemAtIndex.CanvasGroup.alpha = alpha;
		return true;
	}

	public void HoverCards(bool isHovered)
	{
		_isHovered = isHovered;
	}
}
