using Setting;

public class TeleportToSpecialLotProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		character.Data.PositionBeforeSpecialLot = character.Data.Position;
		character.Data.Position = Settings.Get<SpecialLots>().LotPosition;
		PathfindingManager.Instance.Unstuck(character);
		return base.Process(outcome, data);
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Teleport character to special lot";
	}
}
