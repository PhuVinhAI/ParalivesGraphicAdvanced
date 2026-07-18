public class AddRandomOccupationExtraProcessor : OutcomeProcessor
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
		foreach (int num in array)
		{
			ulong randomOccupationExtra = OccupationsManager.Instance.GetRandomOccupationExtra(character, num);
			AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, num);
			OccupationsManager.Instance.AddOrLevelUpUnlockable(character, characterOccupationDataByIndex.Extras, randomOccupationExtra, num);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Add random extra";
	}
}
