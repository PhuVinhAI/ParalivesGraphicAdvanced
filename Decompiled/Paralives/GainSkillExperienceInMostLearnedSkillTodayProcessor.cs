using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GainSkillExperienceInMostLearnedSkillTodayProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.SkillExperienceGained == 0 || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		Skills skills = Settings.Get<Skills>();
		List<AssetCharacterMemoryLogSaveData> memoryLogSaveData = AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.MemoryLogSaveData;
		Dictionary<ulong, float> dictionary = new Dictionary<ulong, float>();
		ulong num = 0uL;
		float num2 = 0f;
		for (int num3 = memoryLogSaveData.Count - 1; num3 >= 0; num3--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = memoryLogSaveData[num3];
			if (assetCharacterMemoryLogSaveData.EndTime < ParaTime.TotalMinutes - 1440f)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill)
			{
				Skill skillByGUID = skills.GetSkillByGUID(assetCharacterMemoryLogSaveData.Data.SkillGUID);
				if (skillByGUID != null && skillByGUID.ParentKnowledgeSkill != 0L)
				{
					float num4 = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(assetCharacterMemoryLogSaveData.StartTime, ParaTime.TotalMinutes - 1440f);
					if (!dictionary.ContainsKey(assetCharacterMemoryLogSaveData.Data.SkillGUID))
					{
						dictionary.Add(assetCharacterMemoryLogSaveData.Data.SkillGUID, 0f);
					}
					dictionary[assetCharacterMemoryLogSaveData.Data.SkillGUID] += num4;
					if (dictionary[assetCharacterMemoryLogSaveData.Data.SkillGUID] > num2)
					{
						num = assetCharacterMemoryLogSaveData.Data.SkillGUID;
						num2 = dictionary[assetCharacterMemoryLogSaveData.Data.SkillGUID];
					}
				}
			}
		}
		if (num == 0L || num2 == 0f)
		{
			return _errorResult;
		}
		SkillManager.Instance.IncrementCharacterSkillBurst(AssetManager.Instance.GetCharacter(data.CharacterGUID), num, outcome.SkillExperienceGained);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return $"Gain {outcome.SkillExperienceGained} experience in most learned skill today";
	}
}
