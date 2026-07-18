public class OpenMuseumDonationProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		UIInventory uIInventory = UI.Get<UIInventory>(0);
		uIInventory.Show();
		uIInventory.InitDonation(isMuseum: true, 0uL);
		UI.Get<UIDonateToMuseum>(0).Show();
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Open museum donation UI";
	}
}
