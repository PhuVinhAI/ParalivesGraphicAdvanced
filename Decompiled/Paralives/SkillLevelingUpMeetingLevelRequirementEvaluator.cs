using System.Collections.Generic;
using Setting;

public class SkillLevelingUpMeetingLevelRequirementEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		List<ulong> currentlyLevelingSkills = SkillManager.Instance.GetCurrentlyLevelingSkills(character);
		if (currentlyLevelingSkills.Count == 0)
		{
			return false;
		}
		foreach (ulong item in currentlyLevelingSkills)
		{
			if (requirement.Skill == 0L || item == requirement.Skill)
			{
				int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, item);
				if (ComparaisonService.Compare(requirement.Rule, characterSkillLevel, requirement.Value))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Skill == 0L)
		{
			return $"Skill [any] currently leveling up with level {requirement.Rule} {requirement.Value}";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
		if (skillByGUID == null)
		{
			return $"Skill [NULL] currently leveling up with level {requirement.Rule} {requirement.Value}";
		}
		return $"Skill [{skillByGUID.DisplayName}] currently leveling up with level {requirement.Rule} {requirement.Value}";
	}
}
