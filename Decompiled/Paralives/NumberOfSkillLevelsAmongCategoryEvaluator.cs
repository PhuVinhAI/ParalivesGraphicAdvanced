using Setting;

public class NumberOfSkillLevelsAmongCategoryEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Skills skills = Settings.Get<Skills>();
		Skill skillByGUID = skills.GetSkillByGUID(requirement.Skill);
		if (character.Data.Skills == null || skillByGUID == null)
		{
			return 0f;
		}
		int num = 0;
		foreach (AssetCharacterSkillData skill in character.Data.Skills)
		{
			if (skills.GetSkillByGUID(skill.Skill).ParentKnowledgeSkill == requirement.Skill)
			{
				num += skill.Level;
			}
		}
		return num;
	}
}
