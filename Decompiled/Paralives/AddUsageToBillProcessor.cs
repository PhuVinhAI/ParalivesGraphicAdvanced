using Setting;

public class AddUsageToBillProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold || !HouseholdManager.Instance.HasAtLeastOneLot)
		{
			return _errorResult;
		}
		BillableElement billableElementByGUID = Settings.Get<Bills>().GetBillableElementByGUID(outcome.BillableElement);
		BillManager.Instance.AddFlatUsageToBill(HouseholdManager.Instance.CurrentPlayerHouseholdLots[0], billableElementByGUID, outcome.UsageAmount);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string arg = "[not set]";
		if (outcome.BillableElement != 0L)
		{
			BillableElement billableElementByGUID = Settings.Get<Bills>().GetBillableElementByGUID(outcome.BillableElement);
			arg = ((billableElementByGUID != null) ? billableElementByGUID.DisplayName : "[null]");
		}
		return $"Add {outcome.UsageAmount} usage to bill element {arg}";
	}
}
