public class StopCarryingCharacterProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(character.Data.CarryingCharacterGUID);
		if (character2 == null)
		{
			return _errorResult;
		}
		character2.Data.CarriedByCharacterGUID = 0uL;
		if (character != null)
		{
			character.Data.CarryingCharacterGUID = 0uL;
		}
		character2.Data.CarriedState = CharacterCarriedStates.None;
		return _normalResult;
	}
}
