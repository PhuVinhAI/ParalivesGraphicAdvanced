public class HasDueBillThatCantBePaidEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			if (currentPlayerHouseholdLot == null)
			{
				continue;
			}
			foreach (AssetBillData bill in currentPlayerHouseholdLot.Data.Bills)
			{
				if (bill.WasSent && !bill.WasPaid && bill.PaymentDueTimestamp > ParaTime.TotalMinutes && MoneyManager.Instance.Money + BillManager.Instance.GetBillAmount(bill.GUID) < 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Has due bill that can't be paid";
	}
}
