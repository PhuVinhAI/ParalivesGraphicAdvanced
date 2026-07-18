using Setting;
using UnityEngine;

public class HasGivenEmotionToNumberOfCharacterInGroupWithTogetherCardEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupManager.Instance.GetCurrentSocialGroup(character));
		if (socialGroupByGUID == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (!(assetCharacterMemoryLogSaveData.StartTime < Mathf.Max(data.TimeSince, socialGroupByGUID.TimestampCreated)) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.TogetherCardChosen && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.Data.TogetherCardUserGUID == character.GUID)
			{
				foreach (ulong item in socialGroupByGUID.CharactersInGroup)
				{
					if (item == character.GUID)
					{
						continue;
					}
					foreach (StatusEffectReturnValues item2 in StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.Emotion, requirement.Emotion, CharacterManager.Instance.GetCharacterByGUID(item)))
					{
						if (item2.TogetherCardGroup == socialGroupByGUID.GUID && item2.OtherCharacter == data.CharacterGUID && item2.Value >= 1f && item2.TogetherCard == assetCharacterMemoryLogSaveData.Data.TogetherCardGUID)
						{
							num += 1f;
							break;
						}
					}
				}
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Emotion == 0L)
		{
			return $"Character has give [EMOTION] on {requirement.Rule} {requirement.Value} characters in groups";
		}
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(requirement.Emotion);
		if (emotionByGUID == null)
		{
			return $"Character has give [NULL] on {requirement.Rule} {requirement.Value} characters in groups";
		}
		return $"Character has give {emotionByGUID.DisplayName} on {requirement.Rule} {requirement.Value} characters in groups";
	}
}
