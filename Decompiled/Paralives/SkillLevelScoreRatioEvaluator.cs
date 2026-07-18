using Setting;

public class SkillLevelScoreRatioEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Skill))
		{
			return 0f;
		}
		int maxLevel = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill).MaxLevel;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		return (float)SkillManager.Instance.GetCharacterSkillLevel(character, requirement.Skill) / (float)maxLevel * requirement.Score;
	}
}
