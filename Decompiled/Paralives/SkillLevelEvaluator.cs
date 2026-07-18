using Setting;

public class SkillLevelEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (requirement.Skill == 0L)
		{
			foreach (AssetCharacterSkillData skill in character.Data.Skills)
			{
				int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, skill.Skill);
				if (ComparaisonService.Compare(requirement.Rule, characterSkillLevel, requirement.Value))
				{
					return true;
				}
			}
			return false;
		}
		int characterSkillLevel2 = SkillManager.Instance.GetCharacterSkillLevel(character, requirement.Skill);
		return ComparaisonService.Compare(requirement.Rule, characterSkillLevel2, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (requirement.Skill == 0L)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, requirement.Skill);
		float item = (float)characterSkillLevel / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, characterSkillLevel, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Skill == 0L)
		{
			return $"Has ANY skill with level {requirement.Rule} {requirement.Value}";
		}
		Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
		if (skillByGUID == null)
		{
			return $"Skill [NULL] level {requirement.Rule} {requirement.Value}";
		}
		return $"Skill [{skillByGUID.DisplayName}] level {requirement.Rule} {requirement.Value}";
	}
}
