using Setting;

public class LoadSpecialLotProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		SpecialLot specialLotByGUID = Settings.Get<SpecialLots>().GetSpecialLotByGUID(outcome.SpecialLot);
		SystemManager.Instance.RegisterMessage(new MessageLoadSpecialLot
		{
			LotGUID = specialLotByGUID.AssetLot,
			PlayerIndex = 0
		});
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "...";
		if (outcome.SpecialLot != 0L)
		{
			SpecialLot specialLotByGUID = Settings.Get<SpecialLots>().GetSpecialLotByGUID(outcome.SpecialLot);
			text = ((specialLotByGUID != null) ? specialLotByGUID.DisplayName : "NULL");
		}
		return "Load special lot " + text;
	}
}
