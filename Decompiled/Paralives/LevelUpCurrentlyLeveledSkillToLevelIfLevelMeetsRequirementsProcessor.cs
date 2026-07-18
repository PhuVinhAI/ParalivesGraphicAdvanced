using System.Collections.Generic;

public class LevelUpCurrentlyLeveledSkillToLevelIfLevelMeetsRequirementsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		List<ulong> currentlyLevelingSkills = SkillManager.Instance.GetCurrentlyLevelingSkills(characterByGUID);
		if (currentlyLevelingSkills.Count == 0)
		{
			return _normalResult;
		}
		foreach (ulong item in currentlyLevelingSkills)
		{
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(characterByGUID, item);
			if (ComparaisonService.Compare(outcome.SkillLevelRule, characterSkillLevel, outcome.SkillLevelValue))
			{
				float characterExperienceInCurrentLevel = SkillManager.Instance.GetCharacterExperienceInCurrentLevel(characterByGUID, item);
				float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(outcome.SkillLevelToSet);
				SkillManager.Instance.IncrementCharacterSkillBurst(characterByGUID, item, experienceNeededToLevelUp - characterExperienceInCurrentLevel);
				return _normalResult;
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return $"Level up a currently leveled skill to level {outcome.SkillLevelToSet} if its level is {outcome.SkillLevelRule} {outcome.SkillLevelValue}";
	}
}
