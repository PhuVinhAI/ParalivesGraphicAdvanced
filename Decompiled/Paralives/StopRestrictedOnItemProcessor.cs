public class StopRestrictedOnItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		character.Data.RestrictedOnItem = ItemIDAndSlotOption.None;
		return _normalResult;
	}
}
