using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GainLevelInRandomSkillLowerThanOtherCharacterLeveledInDurationProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(data.OtherCharacterGUID);
		if (character2 == null)
		{
			return _errorResult;
		}
		List<ulong> list = new List<ulong>();
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill)
			{
				if (assetCharacterMemoryLogSaveData.EndTime < ParaTime.TotalMinutes - outcome.MinutesValue)
				{
					break;
				}
				if (!list.Contains(assetCharacterMemoryLogSaveData.Data.SkillGUID))
				{
					list.Add(assetCharacterMemoryLogSaveData.Data.SkillGUID);
				}
			}
		}
		if (list.Count == 0)
		{
			return _errorResult;
		}
		List<ulong> list2 = new List<ulong>();
		foreach (ulong item in list)
		{
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, item);
			if (SkillManager.Instance.GetCharacterSkillLevel(character2, item) > characterSkillLevel)
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 0)
		{
			return _errorResult;
		}
		ulong skillGUID = list2[Random.Range(0, list2.Count)];
		int characterSkillLevel2 = SkillManager.Instance.GetCharacterSkillLevel(character, skillGUID);
		float characterExperienceInCurrentLevel = SkillManager.Instance.GetCharacterExperienceInCurrentLevel(character, skillGUID);
		float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel2);
		SkillManager.Instance.IncrementCharacterSkillBurst(character, skillGUID, experienceNeededToLevelUp - characterExperienceInCurrentLevel);
		if (ReturnOutcomeResults)
		{
			return new OutcomeResult
			{
				ResultType = OutcomeResultTypes.Normal,
				ResultData = new List<OutcomeResultData>
				{
					new OutcomeResultData
					{
						CharacterGUID = character.GUID,
						ResultType = OutcomeResultDataTypes.SkillExperience,
						SkillGUID = skillGUID,
						SkillExperienceGained = experienceNeededToLevelUp - characterExperienceInCurrentLevel,
						SkillPreviousExperience = characterExperienceInCurrentLevel,
						SkillPreviousLevel = characterSkillLevel2
					}
				}
			};
		}
		return _normalResult;
	}
}
