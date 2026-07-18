public class SetDoneDroppingCharacterProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(data.OtherCharacterGUID);
		if (character == null || character2 == null)
		{
			return _errorResult;
		}
		return _normalResult;
	}
}
