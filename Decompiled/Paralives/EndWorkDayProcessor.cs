public class EndWorkDayProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (OccupationsManager.Instance.GetOccupationByIndex(character, character.Data.CurrentOccupationIndex) == null)
		{
			return _errorResult;
		}
		OccupationsManager.Instance.EndWorkDay(character, character.Data.CurrentOccupationIndex);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "End work day";
	}
}
