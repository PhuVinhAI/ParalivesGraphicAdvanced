using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public sealed class StatusEffectManager
{
	private static readonly Lazy<StatusEffectManager> lazy = new Lazy<StatusEffectManager>(() => new StatusEffectManager());

	public Dictionary<ulong, StatusEffect> StatusEffects = new Dictionary<ulong, StatusEffect>();

	public Dictionary<StatusEffectEffectTypes, Dictionary<ulong, StatusEffect>> StatusEffectsByEffectTypes = new Dictionary<StatusEffectEffectTypes, Dictionary<ulong, StatusEffect>>();

	public float TogetherCardMultiplier;

	public Together TogetherCardsSetting;

	public static StatusEffectManager Instance => lazy.Value;

	public AssetCharacterStatusEffectSaveData AddStatusEffectToCharacter(AssetCharacter character, ulong statusEffectGUID, AddStatusEffectData data)
	{
		if (!StatusEffects.ContainsKey(statusEffectGUID))
		{
			return new AssetCharacterStatusEffectSaveData();
		}
		StatusEffect statusEffect = StatusEffects[statusEffectGUID];
		if (statusEffect == null)
		{
			return new AssetCharacterStatusEffectSaveData();
		}
		float remainingTimeInMinutes = 0f;
		if (data.OverrideDuration != -1f)
		{
			remainingTimeInMinutes = data.OverrideDuration;
		}
		else if (statusEffect.HasSpecificDuration)
		{
			remainingTimeInMinutes = ((!statusEffect.UsesTogetherCardInterval) ? statusEffect.DurationInMinutes : (TogetherCardsSetting.TimeToFillTheTogetherBar * TogetherCardMultiplier));
		}
		AssetCharacterStatusEffectSaveData statusEffectOnCharacter;
		if (!statusEffect.Stackable)
		{
			statusEffectOnCharacter = GetStatusEffectOnCharacter(character, statusEffectGUID, data);
			if (statusEffectOnCharacter != null)
			{
				statusEffectOnCharacter.RemainingTimeInMinutes = remainingTimeInMinutes;
				statusEffectOnCharacter.RemoveNextFrame = false;
				statusEffectOnCharacter.CharacterWhoGaveIt = data.OtherCharacter;
				statusEffectOnCharacter.HasOverrideValue = data.HasValueOverride;
				statusEffectOnCharacter.OverrideValue = data.ValueOverride;
				return statusEffectOnCharacter;
			}
		}
		statusEffectOnCharacter = new AssetCharacterStatusEffectSaveData
		{
			StatusEffectGUID = statusEffectGUID,
			BrainLogicWhoGaveIt = data.BrainLogic,
			TogetherCardWhoGaveIt = data.TogetherCard,
			CharacterWhoGaveIt = data.OtherCharacter,
			TogetherCardSocialGroup = data.SocialGroup,
			StorycardWhoGaveIt = data.StoryCard,
			RemainingTimeInMinutes = remainingTimeInMinutes,
			HasOverrideValue = data.HasValueOverride,
			OverrideValue = data.ValueOverride,
			OccupationIndex = data.OccupationIndex
		};
		character.Data.StatusEffectSaveData.Add(statusEffectOnCharacter);
		return statusEffectOnCharacter;
	}

	public AssetCharacterStatusEffectSaveData GetStatusEffectOnCharacter(AssetCharacter character, ulong statusEffectGUID, AddStatusEffectData data, bool force = false)
	{
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (statusEffectSaveDatum.StatusEffectGUID == statusEffectGUID)
			{
				if (force)
				{
					return statusEffectSaveDatum;
				}
				bool flag = false;
				if (data.BrainLogic != 0L && statusEffectSaveDatum.BrainLogicWhoGaveIt == data.BrainLogic)
				{
					flag = true;
				}
				if (data.TogetherCard != 0L && statusEffectSaveDatum.TogetherCardWhoGaveIt == data.TogetherCard)
				{
					flag = true;
				}
				if (flag && data.OccupationIndex != -1 && statusEffectSaveDatum.OccupationIndex != data.OccupationIndex)
				{
					flag = false;
				}
				if (flag)
				{
					return statusEffectSaveDatum;
				}
			}
		}
		return null;
	}

	public void RemoveStatusEffectFromCharacter(AssetCharacter character, ulong statusEffectGUID)
	{
		for (int num = character.Data.StatusEffectSaveData.Count - 1; num >= 0; num--)
		{
			if (character.Data.StatusEffectSaveData[num].StatusEffectGUID == statusEffectGUID)
			{
				character.Data.StatusEffectSaveData.RemoveAt(num);
			}
		}
	}

	public (bool foundStatus, float value) GetStatusEffectValueForEffectType(StatusEffectEffectTypes effectType, ulong dataToCheck, AssetCharacter character)
	{
		float num = 0f;
		if (effectType == StatusEffectEffectTypes.NeedReplenishSpeedMultiplier || effectType == StatusEffectEffectTypes.FlexibleActionSpeedMultiplier)
		{
			num = 1f;
		}
		List<StatusEffectReturnValues> statusEffectLogicsAndDurationsByEffectType = GetStatusEffectLogicsAndDurationsByEffectType(effectType, dataToCheck, character);
		bool flag = false;
		foreach (StatusEffectReturnValues item in statusEffectLogicsAndDurationsByEffectType)
		{
			num = AddStatusValue(num, effectType, flag, item.Value);
			flag = true;
		}
		return (foundStatus: flag, value: num);
	}

	public Dictionary<ulong, float> GetAllStatusEffectsForType(StatusEffectEffectTypes effectType, AssetCharacter character)
	{
		Dictionary<ulong, float> dictionary = new Dictionary<ulong, float>();
		foreach (StatusEffectReturnValues item in GetStatusEffectLogicsAndDurationsByEffectType(effectType, 0uL, character, returnAll: true))
		{
			if (!dictionary.ContainsKey(item.AffectedData))
			{
				dictionary.Add(item.AffectedData, 0f);
			}
			dictionary[item.AffectedData] += item.Value;
		}
		return dictionary;
	}

	public List<StatusEffectReturnValues> GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes effectType, ulong dataToCheck, AssetCharacter character, bool returnAll = false)
	{
		List<StatusEffectReturnValues> list = new List<StatusEffectReturnValues>();
		if (!StatusEffectsByEffectTypes.ContainsKey(effectType) || character == null || character.Data == null)
		{
			return list;
		}
		List<AssetCharacterStatusEffectSaveData> statusEffectSaveData = character.Data.StatusEffectSaveData;
		for (int i = 0; i < statusEffectSaveData.Count; i++)
		{
			AssetCharacterStatusEffectSaveData assetCharacterStatusEffectSaveData = statusEffectSaveData[i];
			if (assetCharacterStatusEffectSaveData == null || !assetCharacterStatusEffectSaveData.Active || !StatusEffectsByEffectTypes[effectType].ContainsKey(assetCharacterStatusEffectSaveData.StatusEffectGUID))
			{
				continue;
			}
			StatusEffect statusEffect = StatusEffectsByEffectTypes[effectType][assetCharacterStatusEffectSaveData.StatusEffectGUID];
			if (statusEffect == null || statusEffect.Effects == null || statusEffect.Effects.Length == 0 || character.Data.MaskedFromStatusEffects.ContainsKey(statusEffect.GUID))
			{
				continue;
			}
			StatusEffectEffect[] effects = statusEffect.Effects;
			foreach (StatusEffectEffect statusEffectEffect in effects)
			{
				if (statusEffectEffect.EffectType == effectType)
				{
					ulong affectedData = GetAffectedData(statusEffectSaveData[i], statusEffectEffect);
					if (affectedData == 0L || affectedData == dataToCheck || returnAll)
					{
						list.Add(new StatusEffectReturnValues
						{
							StatusEffect = assetCharacterStatusEffectSaveData.StatusEffectGUID,
							AffectedData = affectedData,
							BrainLogic = assetCharacterStatusEffectSaveData.BrainLogicWhoGaveIt,
							TogetherCard = assetCharacterStatusEffectSaveData.TogetherCardWhoGaveIt,
							OtherCharacter = assetCharacterStatusEffectSaveData.CharacterWhoGaveIt,
							TogetherCardGroup = assetCharacterStatusEffectSaveData.TogetherCardSocialGroup,
							StoryCard = assetCharacterStatusEffectSaveData.StorycardWhoGaveIt,
							Duration = assetCharacterStatusEffectSaveData.RemainingTimeInMinutes,
							Value = GetValueForType(statusEffectSaveData[i], statusEffectEffect, character, dataToCheck)
						});
					}
				}
			}
		}
		return list;
	}

	public ulong GetAffectedData(AssetCharacterStatusEffectSaveData data, StatusEffectEffect effect)
	{
		switch (effect.EffectType)
		{
		case StatusEffectEffectTypes.Aura:
			return effect.Aura;
		case StatusEffectEffectTypes.BaseStatChange:
		case StatusEffectEffectTypes.BaseStatMinCapChange:
		case StatusEffectEffectTypes.BaseStatMaxCapChange:
			return effect.PersonalityTraitGUID;
		case StatusEffectEffectTypes.ChangeBodySlider:
			return effect.BodySliderToChange;
		case StatusEffectEffectTypes.IsLearningSkill:
		case StatusEffectEffectTypes.SkillLearningSpeed:
		case StatusEffectEffectTypes.SkillLearningSpeedOverride:
		case StatusEffectEffectTypes.CurrentSkillLevelModifier:
		case StatusEffectEffectTypes.SkillSlowLearningSpeed:
		case StatusEffectEffectTypes.SkillSlowLearningSpeedOverride:
		case StatusEffectEffectTypes.IsSlowLearningSkill:
		case StatusEffectEffectTypes.SkillLearningSpeedMultiplier:
			if (data.SkillGUID != 0L)
			{
				return data.SkillGUID;
			}
			return effect.SkillGUID;
		case StatusEffectEffectTypes.Emotion:
		case StatusEffectEffectTypes.EmotionFromTogetherCardBonus:
			return effect.EmotionGUID;
		case StatusEffectEffectTypes.NeedReplenishSpeedChangeInUnitsPerHour:
		case StatusEffectEffectTypes.NeedCapChange:
		case StatusEffectEffectTypes.NeedReplenishSpeedMultiplier:
		case StatusEffectEffectTypes.ActivateNeed:
		case StatusEffectEffectTypes.NeedValueOverride:
			return effect.NeedGUID;
		default:
			return 0uL;
		}
	}

	public float GetValueForType(AssetCharacterStatusEffectSaveData data, StatusEffectEffect effect, AssetCharacter character, ulong dataToCheck)
	{
		if (data.HasOverrideValue)
		{
			return data.OverrideValue;
		}
		if (effect.EffectType == StatusEffectEffectTypes.ChangeBodySlider)
		{
			return effect.SliderRatioIncrementPerHour;
		}
		if (effect.EffectType == StatusEffectEffectTypes.SkillLearningSpeed || effect.EffectType == StatusEffectEffectTypes.SkillSlowLearningSpeed)
		{
			if (!effect.BasedOnVariable)
			{
				return effect.Value;
			}
			return ContextEvaluationManager.Instance.EvaluateFloat(effect.ContextVariable, new ContextData
			{
				CharacterGUID = character.GUID,
				OccupationIndex = data.OccupationIndex
			}) * effect.Multiplier;
		}
		if (effect.EffectType == StatusEffectEffectTypes.Emotion && data.CharacterWhoGaveIt != 0L)
		{
			(bool, float) statusEffectValueForEffectType = GetStatusEffectValueForEffectType(StatusEffectEffectTypes.EmotionFromTogetherCardBonus, dataToCheck, CharacterManager.Instance.GetCharacterByGUID(data.CharacterWhoGaveIt));
			if (statusEffectValueForEffectType.Item1)
			{
				return effect.Value + statusEffectValueForEffectType.Item2;
			}
		}
		return effect.Value;
	}

	public bool HasStatusEffect(ulong statusEffectGUID, AssetCharacter character)
	{
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (statusEffectSaveDatum.StatusEffectGUID == statusEffectGUID)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasStatusEffectFromBrainLogic(ulong statusEffectGUID, ulong brainLogicGUID, AssetCharacter character)
	{
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (statusEffectSaveDatum.StatusEffectGUID == statusEffectGUID && statusEffectSaveDatum.BrainLogicWhoGaveIt == brainLogicGUID)
			{
				return true;
			}
		}
		return false;
	}

	public float AddStatusValue(float toReturn, StatusEffectEffectTypes effectType, bool foundOne, float statusValue)
	{
		switch (effectType)
		{
		case StatusEffectEffectTypes.SkillLearningSpeedOverride:
		case StatusEffectEffectTypes.NeedValueOverride:
			toReturn = Mathf.Min(foundOne ? toReturn : statusValue, statusValue);
			break;
		case StatusEffectEffectTypes.NeedReplenishSpeedMultiplier:
		case StatusEffectEffectTypes.FlexibleActionSpeedMultiplier:
			toReturn *= statusValue;
			break;
		default:
			toReturn += statusValue;
			break;
		}
		return toReturn;
	}
}
