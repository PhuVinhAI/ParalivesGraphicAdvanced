using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GainSkillExperienceProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Skill == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (!SkillManager.Instance.IsSkillAppropriateForCharacter(character, outcome.Skill))
		{
			return _errorResult;
		}
		float num = outcome.SkillExperienceGained;
		if (outcome.PreventSkillLevelUp)
		{
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, outcome.Skill);
			float experienceNeededToLevelUp = SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel);
			float characterExperienceInCurrentLevel = SkillManager.Instance.GetCharacterExperienceInCurrentLevel(character, outcome.Skill);
			num = Mathf.Min(num, experienceNeededToLevelUp - characterExperienceInCurrentLevel - 1f);
			if (num <= 0f)
			{
				return _normalResult;
			}
		}
		var (skillPreviousLevel, skillPreviousExperience, skillExperienceGained) = SkillManager.Instance.IncrementCharacterSkillBurst(AssetManager.Instance.GetCharacter(data.CharacterGUID), outcome.Skill, num);
		if (ReturnOutcomeResults)
		{
			OutcomeResult result = new OutcomeResult
			{
				ResultType = OutcomeResultTypes.Normal
			};
			OutcomeResultData outcomeResultData = new OutcomeResultData();
			outcomeResultData.CharacterGUID = data.CharacterGUID;
			outcomeResultData.ResultType = OutcomeResultDataTypes.SkillExperience;
			outcomeResultData.SkillGUID = outcome.Skill;
			outcomeResultData.SkillExperienceGained = skillExperienceGained;
			outcomeResultData.SkillPreviousLevel = skillPreviousLevel;
			outcomeResultData.SkillPreviousExperience = skillPreviousExperience;
			result.ResultData = new List<OutcomeResultData> { outcomeResultData };
			return result;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = (outcome.PreventSkillLevelUp ? " (that cannot level you up)" : "");
		if (outcome.Skill == 0L)
		{
			return $"Give {outcome.SkillExperienceGained} experience to skill [No Skill Set]{text}";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(outcome.Skill);
		if (skillByGUID == null)
		{
			return $"Give {outcome.SkillExperienceGained} experience to skill [Null]{text}";
		}
		return $"Give {outcome.SkillExperienceGained} experience to skill {skillByGUID.DisplayName}{text}";
	}
}
