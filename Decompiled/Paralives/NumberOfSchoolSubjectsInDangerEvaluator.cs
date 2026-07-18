public class NumberOfSchoolSubjectsInDangerEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		int num = 0;
		foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
		{
			if (occupationExpertise.Level <= 1)
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Number of school subjects in danger {requirement.Rule} {requirement.Value}";
	}
}
