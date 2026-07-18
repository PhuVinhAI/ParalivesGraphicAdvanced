public class NumberOfCharactersWithAutonomyTagsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int num = 0;
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsDummy && !character.IsInHousehold && AutonomyManager.Instance.CharacterHasAtLeastOneAutonomyTag(character, requirement.AutonomyTags))
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Number of characters with tags must be {requirement.Rule} {requirement.Value}";
	}
}
