public class DecrementStrikesProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		OccupationsManager.Instance.DecreaseNumberOfStrikes(character, data.OccupationIndex, outcome.Value);
		return _normalResult;
	}
}
