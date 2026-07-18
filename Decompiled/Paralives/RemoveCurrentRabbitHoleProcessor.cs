public class RemoveCurrentRabbitHoleProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		characterByGUID.Data.CurrentRabbitHole = 0uL;
		characterByGUID.IsSaveDirty = true;
		return _normalResult;
	}
}
