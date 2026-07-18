public class IncrementStrikesProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		int[] occupationsIndexesFromTheRightOccupations = OccupationsManager.Instance.GetOccupationsIndexesFromTheRightOccupations(character, outcome.AffectedOccupation, data.OccupationIndex, outcome.AffectedOccupationRequirements);
		if (occupationsIndexesFromTheRightOccupations.Length == 0)
		{
			return _errorResult;
		}
		int[] array = occupationsIndexesFromTheRightOccupations;
		foreach (int occupationIndex in array)
		{
			OccupationsManager.Instance.IncrementNumberOfStrikes(character, occupationIndex, outcome.Increment);
		}
		return _normalResult;
	}
}
