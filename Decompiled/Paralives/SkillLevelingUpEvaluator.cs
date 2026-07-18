using System.Collections.Generic;
using Setting;

public class SkillLevelingUpEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		List<ulong> currentlyLevelingSkills = SkillManager.Instance.GetCurrentlyLevelingSkills(character);
		if (currentlyLevelingSkills.Count == 0)
		{
			return false;
		}
		Skills skills = Settings.Get<Skills>();
		foreach (ulong item in currentlyLevelingSkills)
		{
			if ((requirement.Skill != 0L && item != requirement.Skill) || (requirement.IgnoreKnowledgeSkills && skills.GetSkillByGUID(item).ParentKnowledgeSkill == 0L))
			{
				continue;
			}
			if (requirement.WithLevelRequirement)
			{
				int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, item);
				if (!ComparaisonService.Compare(requirement.SkillLevelingRequirementRule, characterSkillLevel, requirement.SkillLevelingRequirementValue))
				{
					continue;
				}
			}
			return true;
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "";
		if (requirement.WithLevelRequirement)
		{
			text = $" with level {requirement.SkillLevelingRequirementRule} {requirement.SkillLevelingRequirementValue}";
		}
		if (requirement.Skill == 0L)
		{
			string text2 = "";
			if (requirement.IgnoreKnowledgeSkills)
			{
				text2 = " (Ignoring Knowledge Skills)";
			}
			return "Skill [any] currently leveling up" + text2 + text;
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
		if (skillByGUID == null)
		{
			return "Skill [NULL] currently leveling up" + text;
		}
		return "Skill [" + skillByGUID.DisplayName + "] currently leveling up" + text;
	}
}
