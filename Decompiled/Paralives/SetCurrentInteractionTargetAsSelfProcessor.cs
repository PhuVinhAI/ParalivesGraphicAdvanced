public class SetCurrentInteractionTargetAsSelfProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.Interaction == null)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		data.Interaction.TargetItem = ItemIDAndSlotOption.None;
		data.Interaction.ItemInstanceID = -1;
		data.Interaction.ClickedWorldPosition = characterByGUID.Data.Position;
		data.Interaction.Target.CharacterGUID = data.CharacterGUID;
		return _normalResult;
	}
}
