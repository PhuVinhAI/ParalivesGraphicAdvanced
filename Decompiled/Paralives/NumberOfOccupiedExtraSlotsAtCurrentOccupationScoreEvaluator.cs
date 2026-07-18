public class NumberOfOccupiedExtraSlotsAtCurrentOccupationScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		foreach (AssetCharacterOccupationData occupation in _assetManager.GetCharacter(data.CharacterGUID).Data.Occupations)
		{
			if (occupation.IsActive)
			{
				return occupation.Extras.Count;
			}
		}
		return 0f;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Number of active work extras at current occupations";
	}
}
