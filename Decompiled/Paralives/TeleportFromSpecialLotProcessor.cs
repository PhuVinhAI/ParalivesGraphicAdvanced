public class TeleportFromSpecialLotProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		character.Data.Position = character.Data.PositionBeforeSpecialLot;
		return base.Process(outcome, data);
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Teleport character from special lot";
	}
}
