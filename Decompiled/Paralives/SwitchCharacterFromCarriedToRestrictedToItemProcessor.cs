public class SwitchCharacterFromCarriedToRestrictedToItemProcessor : OutcomeProcessor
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
		CharacterManager.Instance.SwitchCharacterFromCarriedToRestrictToItemProcessor(character, character2, data.Interaction.UsedItem, outcome.ItemLocatorTagGUID);
		return _normalResult;
	}
}
