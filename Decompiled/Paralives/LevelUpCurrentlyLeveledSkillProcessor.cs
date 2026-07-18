using System.Collections.Generic;
using Setting;
using UnityEngine;

public class LevelUpCurrentlyLeveledSkillProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		List<ulong> currentlyLevelingSkills = SkillManager.Instance.GetCurrentlyLevelingSkills(characterByGUID);
		if (currentlyLevelingSkills.Count == 0)
		{
			return _normalResult;
		}
		List<ulong> list = new List<ulong>();
		foreach (ulong item in currentlyLevelingSkills)
		{
			if (Settings.Get<Skills>().GetSkillByGUID(item).ParentKnowledgeSkill != 0L || currentlyLevelingSkills.Count == 1)
			{
				list.Add(item);
			}
		}
		ulong skillGUID = list[Random.Range(0, list.Count)];
		float characterExperienceInCurrentLevel = SkillManager.Instance.GetCharacterExperienceInCurrentLevel(characterByGUID, skillGUID);
		int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(characterByGUID, skillGUID);
		float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel);
		SkillManager.Instance.IncrementCharacterSkillBurst(characterByGUID, skillGUID, experienceNeededToLevelUp - characterExperienceInCurrentLevel);
		if (ReturnOutcomeResults)
		{
			return new OutcomeResult
			{
				ResultType = OutcomeResultTypes.Normal,
				ResultData = new List<OutcomeResultData>
				{
					new OutcomeResultData
					{
						CharacterGUID = characterByGUID.GUID,
						ResultType = OutcomeResultDataTypes.SkillExperience,
						SkillGUID = skillGUID,
						SkillExperienceGained = experienceNeededToLevelUp - characterExperienceInCurrentLevel,
						SkillPreviousExperience = characterExperienceInCurrentLevel,
						SkillPreviousLevel = characterSkillLevel
					}
				}
			};
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Level up a currently leveled skill";
	}
}
