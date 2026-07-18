public class HasAnySkillWithPercentageExperienceValueToLevelUpEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		SkillManager instance = SkillManager.Instance;
		foreach (AssetCharacterSkillData skill in character.Data.Skills)
		{
			float experienceNeededToLevelUp = instance.GetExperienceNeededToLevelUp(skill.Level);
			if (skill.CurrentLevelExperience >= experienceNeededToLevelUp * requirement.Value)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Has any skill that have {requirement.Value * 100f}% of required experience to level";
	}
}
