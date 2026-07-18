public class OccupationHasSpecificEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Occupation))
		{
			return false;
		}
		foreach (AssetCharacterOccupationData occupation in _assetManager.GetCharacter(data.CharacterGUID).Data.Occupations)
		{
			if (occupation.Occupation != requirement.Occupation || !requirement.OnlyCheckActiveOccupations || occupation.IsActive)
			{
				return true;
			}
		}
		return false;
	}
}
