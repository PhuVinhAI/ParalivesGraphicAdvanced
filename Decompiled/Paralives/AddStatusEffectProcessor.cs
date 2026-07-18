using System.Collections.Generic;
using Setting;

public class AddStatusEffectProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.StatusEffectGUID == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		float num = -9999f;
		ulong socialGroupGUID = 0uL;
		SocialGroup socialGroup = character.SocialGroup;
		if (socialGroup != null)
		{
			socialGroupGUID = socialGroup.GUID;
		}
		if (outcome.BasedOnVariable && outcome.VariableRequirement != null)
		{
			num = ContextEvaluationManager.Instance.EvaluateFloat(outcome.VariableRequirement, new ContextData
			{
				CharacterGUID = data.CharacterGUID,
				SocialGroupGUID = socialGroupGUID
			}) * outcome.Multiplier;
		}
		float overrideDuration = (outcome.StatusEffectHasOverrideDuration ? outcome.StatusEffectOverrideDuration : (-1f));
		int occupationIndex = data.OccupationIndex;
		if (data.Memory != null)
		{
			_ = data.Memory.OccupationGUID;
			occupationIndex = data.Memory.OccupationIndex;
		}
		AssetCharacterStatusEffectSaveData assetCharacterStatusEffectSaveData = StatusEffectManager.Instance.AddStatusEffectToCharacter(character, outcome.StatusEffectGUID, new AddStatusEffectData
		{
			BrainLogic = data.BrainLogicGUID,
			TogetherCard = data.TogetherCardGUID,
			SocialGroup = data.SocialGroupGUID,
			OtherCharacter = data.OtherCharacterGUID,
			HasValueOverride = outcome.BasedOnVariable,
			ValueOverride = num,
			OverrideDuration = overrideDuration,
			OccupationIndex = occupationIndex,
			StoryCard = data.StoryCardGUID
		});
		if (data.Memory != null)
		{
			assetCharacterStatusEffectSaveData.OccupationGUID = data.Memory.OccupationGUID;
			assetCharacterStatusEffectSaveData.OccupationIndex = data.Memory.OccupationIndex;
			assetCharacterStatusEffectSaveData.CharacterWhoGaveIt = data.Memory.OtherCharacterGUID;
		}
		assetCharacterStatusEffectSaveData.OccupationUnlockableWhoGaveIt = data.OccupationUnlockable;
		if (ReturnOutcomeResults)
		{
			OutcomeResult result = new OutcomeResult
			{
				ResultType = OutcomeResultTypes.Normal,
				ResultData = new List<OutcomeResultData>()
			};
			StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(outcome.StatusEffectGUID);
			if (statusEffectByGUID != null && statusEffectByGUID.Effects != null)
			{
				StatusEffectEffect[] effects = statusEffectByGUID.Effects;
				foreach (StatusEffectEffect statusEffectEffect in effects)
				{
					if (statusEffectEffect.EffectType != StatusEffectEffectTypes.Emotion)
					{
						continue;
					}
					float num2 = ((num != -9999f) ? num : statusEffectEffect.Value);
					if (data.OtherCharacterGUID != 0L)
					{
						(bool, float) statusEffectValueForEffectType = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.EmotionFromTogetherCardBonus, statusEffectEffect.EmotionGUID, CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID));
						if (statusEffectValueForEffectType.Item1)
						{
							num2 += statusEffectValueForEffectType.Item2;
						}
					}
					result.ResultData.Add(new OutcomeResultData
					{
						ResultType = OutcomeResultDataTypes.Emotion,
						CharacterGUID = data.CharacterGUID,
						EmotionGUID = statusEffectEffect.EmotionGUID,
						EmotionValue = num2
					});
				}
			}
			if (outcome.ShowStatusEffectAdded)
			{
				result.ResultData.Add(new OutcomeResultData
				{
					ResultType = OutcomeResultDataTypes.StatusEffect,
					CharacterGUID = data.CharacterGUID,
					StatusEffectGUID = outcome.StatusEffectGUID
				});
			}
			return result;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.StatusEffectGUID == 0L)
		{
			return "Add Status Effect [No Status Effect Set]";
		}
		StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(outcome.StatusEffectGUID);
		if (statusEffectByGUID == null)
		{
			return "Add Status Effect [Null]";
		}
		return "Add Status Effect " + statusEffectByGUID.DisplayName;
	}
}
