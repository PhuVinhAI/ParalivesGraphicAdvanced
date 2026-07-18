public class GiveOccupationUpgradePointsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		int[] occupationsIndexesFromTheRightOccupations = OccupationsManager.Instance.GetOccupationsIndexesFromTheRightOccupations(character, outcome.AffectedOccupation, data.OccupationIndex, outcome.AffectedOccupationRequirements);
		if (occupationsIndexesFromTheRightOccupations.Length == 0)
		{
			return _errorResult;
		}
		for (int i = 0; i < outcome.NumberOfPoints; i++)
		{
			int[] array = occupationsIndexesFromTheRightOccupations;
			foreach (int occupationIndex in array)
			{
				OccupationsManager.Instance.GrantOccupationUpgradeToCharacter(character, occupationIndex, forceUpgrade: true);
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return $"Give {outcome.NumberOfPoints} occupation upgrade points (from occupation {outcome.AffectedOccupation})";
	}
}
