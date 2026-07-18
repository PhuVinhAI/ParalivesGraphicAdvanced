using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GainRandomSkillExperienceProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.SkillExperienceGained == 0 || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		Skills skills = Settings.Get<Skills>();
		List<ulong> list = new List<ulong>();
		if (outcome.AmongSkillsUsefulForOccupation)
		{
			Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, data.OccupationIndex);
			if (occupationByIndex == null)
			{
				return _errorResult;
			}
			if (occupationByIndex.UsefulSkills != null)
			{
				UsefulSkill[] usefulSkills = occupationByIndex.UsefulSkills;
				foreach (UsefulSkill usefulSkill in usefulSkills)
				{
					if (!list.Contains(usefulSkill.Skill))
					{
						list.Add(usefulSkill.Skill);
					}
				}
			}
		}
		else if (outcome.AmongSkillsWorkedOnToday)
		{
			List<AssetCharacterMemoryLogSaveData> memoryLogSaveData = character.Data.MemoryLogSaveData;
			for (int num = memoryLogSaveData.Count - 1; num >= 0; num--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = memoryLogSaveData[num];
				if (assetCharacterMemoryLogSaveData.EndTime < ParaTime.TotalMinutes - 1440f)
				{
					break;
				}
				if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill && !list.Contains(assetCharacterMemoryLogSaveData.Data.SkillGUID))
				{
					list.Add(assetCharacterMemoryLogSaveData.Data.SkillGUID);
				}
			}
		}
		else
		{
			Skill[] allSkills = skills.AllSkills;
			foreach (Skill skill in allSkills)
			{
				list.Add(skill.GUID);
			}
		}
		List<ulong> list2 = new List<ulong>();
		foreach (ulong item in list)
		{
			if (!outcome.AmongSkillsAlreadyPractised || SkillManager.Instance.HasSkill(character, item))
			{
				list2.Add(item);
			}
		}
		if (list2.Count != 0)
		{
			int index = Random.Range(0, list2.Count - 1);
			ulong skillGUID = list2[index];
			int num2 = outcome.SkillExperienceGained;
			if (outcome.BasedOnVariable)
			{
				num2 *= Mathf.RoundToInt(ContextEvaluationManager.Instance.EvaluateFloat(outcome.VariableRequirement, new ContextData
				{
					CharacterGUID = data.CharacterGUID
				}) * outcome.Multiplier);
			}
			SkillManager.Instance.IncrementCharacterSkillBurst(character, skillGUID, num2);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "";
		string arg = "";
		if (outcome.BasedOnVariable)
		{
			arg = " (based on a variable)";
		}
		if (outcome.AmongSkillsUsefulForOccupation)
		{
			text += "among skills useful for occupation ";
		}
		if (outcome.AmongSkillsWorkedOnToday)
		{
			text += "among skills worked on today ";
		}
		else if (outcome.AmongSkillsAlreadyPractised)
		{
			text += "among practised skills ";
		}
		return $"Gain {outcome.SkillExperienceGained} skill experience {text}{arg}";
	}
}
