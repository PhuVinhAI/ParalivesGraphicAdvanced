using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GainRandomSkillLevelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		Skills skills = Settings.Get<Skills>();
		List<ulong> list = new List<ulong>();
		if (outcome.AmongSkillsUsefulForOccupation)
		{
			Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, data.OccupationIndex);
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
		else
		{
			Skill[] allSkills = skills.AllSkills;
			foreach (Skill skill in allSkills)
			{
				list.Add(skill.GUID);
			}
		}
		List<(ulong, float)> list2 = new List<(ulong, float)>();
		foreach (ulong item in list)
		{
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, item);
			if (!outcome.AmongSkillsAlreadyPractised || characterSkillLevel != skills.DefaultLevel)
			{
				float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel);
				list2.Add((item, experienceNeededToLevelUp));
			}
		}
		if (list2.Count != 0)
		{
			int index = Random.Range(0, list2.Count - 1);
			(ulong, float) tuple = list2[index];
			SkillManager.Instance.IncrementCharacterSkillBurst(character, tuple.Item1, tuple.Item2);
		}
		return _normalResult;
	}
}
