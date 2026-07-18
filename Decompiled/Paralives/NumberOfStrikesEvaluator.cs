public class NumberOfStrikesEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		foreach (AssetCharacterOccupationData occupation in _assetManager.GetCharacter(data.CharacterGUID).Data.Occupations)
		{
			if (occupation.IsActive && ComparaisonService.Compare(requirement.Rule, occupation.NumberOfStrikes, requirement.Value))
			{
				return true;
			}
		}
		return false;
	}

	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return 0f;
		}
		return characterOccupationDataByIndex.NumberOfStrikes;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Number of strikes at one occupation {requirement.Rule} {requirement.Value}";
	}
}
