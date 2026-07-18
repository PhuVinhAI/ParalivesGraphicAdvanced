using System;
using Setting;
using UnityEngine;

public sealed class NeedManager
{
	private static readonly Lazy<NeedManager> lazy = new Lazy<NeedManager>(() => new NeedManager());

	public const int NPC_NEED_VALUE = 10;

	public static NeedManager Instance => lazy.Value;

	public Needs Setting { get; set; }

	public AssetCharacterNeedSaveData GetNeedData(ulong needGUID, AssetCharacterData data)
	{
		foreach (AssetCharacterNeedSaveData needSaveDatum in data.NeedSaveData)
		{
			if (needSaveDatum.NeedGUID == needGUID)
			{
				return needSaveDatum;
			}
		}
		Need needByGUID = Setting.GetNeedByGUID(needGUID);
		if (needByGUID == null)
		{
			return null;
		}
		AssetCharacterNeedSaveData assetCharacterNeedSaveData = new AssetCharacterNeedSaveData
		{
			NeedGUID = needGUID,
			Value = needByGUID.DefaultValue
		};
		data.NeedSaveData.Add(assetCharacterNeedSaveData);
		return assetCharacterNeedSaveData;
	}

	public bool IsNeedWarning(ulong needGUID, AssetCharacter character)
	{
		if (!character.IsInHousehold)
		{
			return false;
		}
		if (!IsNeedActive(needGUID, character))
		{
			return false;
		}
		return GetNeedValue(needGUID, character) <= (float)Setting.WarningTreshold;
	}

	public bool IsNeedCritical(ulong needGUID, AssetCharacter character)
	{
		if (!character.IsInHousehold)
		{
			return false;
		}
		if (!IsNeedActive(needGUID, character))
		{
			return false;
		}
		return GetNeedValue(needGUID, character) <= (float)Setting.CriticalTreshold;
	}

	public bool IsNeedFatal(ulong needGUID, AssetCharacter character)
	{
		if (!character.IsInHousehold)
		{
			return false;
		}
		if (!IsNeedActive(needGUID, character))
		{
			return false;
		}
		return GetNeedValue(needGUID, character) <= 0f;
	}

	public float GetNeedValue(ulong needGUID, AssetCharacter character)
	{
		if (character == null)
		{
			return 0f;
		}
		AssetCharacterNeedSaveData needData = GetNeedData(needGUID, character.Data);
		if (needData == null)
		{
			return 0f;
		}
		if (!character.IsInHousehold)
		{
			return 10f;
		}
		if (!IsNeedActive(needGUID, character))
		{
			return 0f;
		}
		if (character.Data.MaskedFromStatusEffects.ContainsKey(needGUID))
		{
			return GetNeedCap(needGUID, character);
		}
		(bool, float) statusEffectValueForEffectType = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.NeedValueOverride, needGUID, character);
		if (statusEffectValueForEffectType.Item1)
		{
			return statusEffectValueForEffectType.Item2;
		}
		return needData.Value;
	}

	public (float Value, bool ShouldMask, StatusEffectMaskingTypes MaskingType, ulong StatusEffectMasking) GetNeedValueForUI(ulong needGUID, AssetCharacter character)
	{
		StatusEffectMaskingTypes item = StatusEffectMaskingTypes.DisableAndHide;
		bool item2 = false;
		ulong item3 = 0uL;
		float needValue = GetNeedValue(needGUID, character);
		if (character.Data.MaskedFromStatusEffects.ContainsKey(needGUID))
		{
			item = character.Data.MaskedFromStatusEffects[needGUID].Item1;
			item3 = character.Data.MaskedFromStatusEffects[needGUID].Item2;
			item2 = true;
		}
		return (Value: needValue, ShouldMask: item2, MaskingType: item, StatusEffectMasking: item3);
	}

	public void ChangeNeedByValue(ulong needGUID, AssetCharacter character, float amount)
	{
		if (character.IsInHousehold)
		{
			AssetCharacterNeedSaveData needData = GetNeedData(needGUID, character.Data);
			if (needData != null && IsNeedActive(needGUID, character))
			{
				needData.Value = Mathf.Clamp(needData.Value + amount, 0f, GetNeedCap(needGUID, character));
				character.IsSaveDirty = true;
			}
		}
	}

	public void SetNeedToValue(ulong needGUID, AssetCharacter character, float value, bool force = false)
	{
		if (character.IsInHousehold)
		{
			AssetCharacterNeedSaveData needData = GetNeedData(needGUID, character.Data);
			if (needData != null && (IsNeedActive(needGUID, character) || force))
			{
				needData.Value = Mathf.Clamp(value, 0f, GetNeedCap(needGUID, character));
				character.IsSaveDirty = true;
			}
		}
	}

	public void ForceReliefNeed(ulong needGUID, AssetCharacter character)
	{
		AssetCharacterNeedSaveData needData = GetNeedData(needGUID, character.Data);
		if (needData != null)
		{
			float needCap = GetNeedCap(needGUID, character);
			needData.Value = needCap;
			needData.DecayValue = 0f;
			character.IsSaveDirty = true;
		}
	}

	public void StartDecayNeed(ulong needGUID, AssetCharacter character, float decayValue)
	{
		if (character.IsInHousehold && !ParaTime.IsPaused && !PlayerManager.Instance.HybridPlayer1.Player.IsInIntro && Setting.EnableNeedsFeature && !character.Data.MaskedFromStatusEffects.ContainsKey(needGUID))
		{
			AssetCharacterNeedSaveData needData = GetNeedData(needGUID, character.Data);
			if (needData != null && IsNeedActive(needGUID, character))
			{
				needData.DecayValue += decayValue;
			}
		}
	}

	public void ReliefNeed(ulong needGUID, AssetCharacter character)
	{
		Need needByGUID = Setting.GetNeedByGUID(needGUID);
		if (needByGUID != null)
		{
			float num = needByGUID.BaseReplenishSpeedInUnitsPerHour + StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.NeedReplenishSpeedChangeInUnitsPerHour, needGUID, character).value;
			float item = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.NeedReplenishSpeedMultiplier, needGUID, character).value;
			ChangeNeedByValue(needGUID, character, num * item / 60f * ParaTime.DeltaMinute);
			GetNeedData(needGUID, character.Data).RelievingThisFrame = true;
		}
	}

	public float GetNeedCap(ulong needGUID, AssetCharacter character)
	{
		if (!character.IsInHousehold)
		{
			return 10f;
		}
		Need needByGUID = Setting.GetNeedByGUID(needGUID);
		if (needByGUID == null)
		{
			return 0f;
		}
		return needByGUID.MaxCap + Mathf.RoundToInt(StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.NeedCapChange, needGUID, character).value);
	}

	public bool HasAtLeastOneCriticalOrFatalNeed(AssetCharacter character)
	{
		if (!character.IsInHousehold)
		{
			return false;
		}
		foreach (AssetCharacterNeedSaveData needSaveDatum in character.Data.NeedSaveData)
		{
			Need needByGUID = Setting.GetNeedByGUID(needSaveDatum.NeedGUID);
			if (needByGUID != null && needByGUID.ActivatedByDefault && GetNeedValue(needSaveDatum.NeedGUID, character) <= 0f)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRelieving(ulong needGUID, AssetCharacter character)
	{
		if (!character.IsInHousehold)
		{
			return false;
		}
		return GetNeedData(needGUID, character.Data)?.RelievingThisFrame ?? false;
	}

	public bool IsNeedActive(Need need, AssetCharacter character)
	{
		if (need == null)
		{
			return false;
		}
		if (need.ActivatedByDefault)
		{
			return true;
		}
		return StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.ActivateNeed, need.GUID, character).Count > 0;
	}

	public bool IsNeedActive(ulong needGUID, AssetCharacter character)
	{
		Need needByGUID = Setting.GetNeedByGUID(needGUID);
		if (needByGUID == null)
		{
			return false;
		}
		return IsNeedActive(needByGUID, character);
	}

	public string GetNeedDescription(Need need, AssetCharacter character)
	{
		if (need.AlternatePresentations == null || need.AlternatePresentations.Length == 0)
		{
			return TranslationManager.Get(need.Description);
		}
		NeedAlternatePresentation[] alternatePresentations = need.AlternatePresentations;
		foreach (NeedAlternatePresentation needAlternatePresentation in alternatePresentations)
		{
			if (needAlternatePresentation.CharacterRequirement != 0L && CharacterManager.Instance.CharacterHasCharacterRequirement(character.GUID, needAlternatePresentation.CharacterRequirement))
			{
				return TranslationManager.Get("NeedDescription_Alternate_" + needAlternatePresentation.DisplayName);
			}
		}
		return TranslationManager.Get(need.Description);
	}

	public ulong GetNeedIcon(Need need, AssetCharacter character)
	{
		if (need.AlternatePresentations == null || need.AlternatePresentations.Length == 0)
		{
			return need.Icon;
		}
		NeedAlternatePresentation[] alternatePresentations = need.AlternatePresentations;
		foreach (NeedAlternatePresentation needAlternatePresentation in alternatePresentations)
		{
			if (needAlternatePresentation.CharacterRequirement != 0L && needAlternatePresentation.AlternateIcon != 0L && CharacterManager.Instance.CharacterHasCharacterRequirement(character.GUID, needAlternatePresentation.CharacterRequirement))
			{
				return needAlternatePresentation.AlternateIcon;
			}
		}
		return need.Icon;
	}
}
