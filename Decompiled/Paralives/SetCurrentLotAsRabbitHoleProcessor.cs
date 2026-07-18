public class SetCurrentLotAsRabbitHoleProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		characterByGUID.Data.CurrentRabbitHole = CharacterManager.Instance.GetLotForCharacter(characterByGUID, canCheckLastFrequentedLot: false);
		characterByGUID.IsSaveDirty = true;
		return _normalResult;
	}
}
