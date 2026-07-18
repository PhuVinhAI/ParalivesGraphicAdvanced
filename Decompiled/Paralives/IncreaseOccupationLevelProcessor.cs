public class IncreaseOccupationLevelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		int[] occupationsIndexesFromTheRightOccupations = OccupationsManager.Instance.GetOccupationsIndexesFromTheRightOccupations(characterByGUID, outcome.AffectedOccupation, data.OccupationIndex, outcome.AffectedOccupationRequirements);
		if (occupationsIndexesFromTheRightOccupations.Length == 0)
		{
			return _errorResult;
		}
		int[] array = occupationsIndexesFromTheRightOccupations;
		foreach (int index in array)
		{
			OccupationsManager.Instance.GetCharacterOccupationDataByIndex(characterByGUID, index).Level += outcome.Increment;
		}
		characterByGUID.IsSaveDirty = true;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return $"Increase occupation rank (from {outcome.AffectedOccupation}) by {outcome.Increment} Levels";
	}
}
