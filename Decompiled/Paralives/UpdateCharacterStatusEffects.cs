using Setting;

public class UpdateCharacterStatusEffects : ParaSystemBase
{
	public override void LateUpdate()
	{
		if (ParaTime.IsPaused || PlayerManager.Instance.Players[0].IsInIntro)
		{
			return;
		}
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.IsDummy || character.DoNotLoadVisual || character.Data.IsDeadOrTakenAway)
			{
				continue;
			}
			character.Data.MaskedFromStatusEffects.Clear();
			for (int num = character.Data.StatusEffectSaveData.Count - 1; num >= 0; num--)
			{
				AssetCharacterStatusEffectSaveData assetCharacterStatusEffectSaveData = character.Data.StatusEffectSaveData[num];
				if (assetCharacterStatusEffectSaveData != null)
				{
					bool flag = false;
					if (character.IsInHousehold)
					{
						StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(assetCharacterStatusEffectSaveData.StatusEffectGUID);
						bool flag2 = false;
						if (statusEffectByGUID != null && statusEffectByGUID.Effects != null)
						{
							for (int i = 0; i < statusEffectByGUID.Effects.Length; i++)
							{
								StatusEffectEffect statusEffectEffect = statusEffectByGUID.Effects[i];
								if (statusEffectEffect.EffectType == StatusEffectEffectTypes.MaskStatusEffect)
								{
									Mask(character, statusEffectEffect.StatusEffectGUID, statusEffectEffect.MaskingType, assetCharacterStatusEffectSaveData.StatusEffectGUID);
								}
								if (statusEffectEffect.EffectType == StatusEffectEffectTypes.MaskEmotion)
								{
									Mask(character, statusEffectEffect.EmotionGUID, statusEffectEffect.MaskingType, assetCharacterStatusEffectSaveData.StatusEffectGUID);
								}
								if (statusEffectEffect.EffectType == StatusEffectEffectTypes.MaskNeed)
								{
									Mask(character, statusEffectEffect.NeedGUID, statusEffectEffect.MaskingType, assetCharacterStatusEffectSaveData.StatusEffectGUID);
								}
								if (statusEffectEffect.EffectType == StatusEffectEffectTypes.Emotion)
								{
									flag2 = true;
								}
							}
						}
						if (character.Data.CurrentOccupationIndex != -1 && flag2)
						{
							flag = true;
						}
					}
					MemoryManager.Instance.WriteMemory(character, MemoryLogType.HasStatusEffect, new MemoryData
					{
						StatusEffectGUID = assetCharacterStatusEffectSaveData.StatusEffectGUID,
						BrainLogicGUID = assetCharacterStatusEffectSaveData.BrainLogicWhoGaveIt
					});
					if (!flag)
					{
						assetCharacterStatusEffectSaveData.RemainingTimeInMinutes -= ParaTime.DeltaMinute;
					}
					if (assetCharacterStatusEffectSaveData.RemainingTimeInMinutes <= 0f)
					{
						if (assetCharacterStatusEffectSaveData.RemoveNextFrame)
						{
							character.Data.StatusEffectSaveData.RemoveAt(num);
						}
						else
						{
							assetCharacterStatusEffectSaveData.RemoveNextFrame = true;
						}
					}
				}
			}
		}
	}

	private void Mask(AssetCharacter character, ulong maskedGUID, StatusEffectMaskingTypes maskingType, ulong statusEffectGUID)
	{
		if (!character.Data.MaskedFromStatusEffects.ContainsKey(maskedGUID))
		{
			character.Data.MaskedFromStatusEffects.Add(maskedGUID, (maskingType, statusEffectGUID));
		}
		else if (maskingType == StatusEffectMaskingTypes.DisableAndHide && character.Data.MaskedFromStatusEffects[maskedGUID].Item1 == StatusEffectMaskingTypes.DisableAndGrayOut)
		{
			character.Data.MaskedFromStatusEffects[maskedGUID] = (StatusEffectMaskingTypes.DisableAndHide, statusEffectGUID);
		}
	}
}
