public class SetScheduledOccupationProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ulong characterGUID = data.CharacterGUID;
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		OccupationsManager.Instance.SetScheduledOccupation(character);
		return _normalResult;
	}
}
