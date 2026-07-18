public class ClearNPCDestinationAndLotInfoProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		CharacterManager.Instance.ResetTownAutonomy(characterByGUID);
		return _normalResult;
	}
}
