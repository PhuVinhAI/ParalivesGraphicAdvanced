public class HasUnsentBillEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			if (currentPlayerHouseholdLot != null)
			{
				return BillManager.Instance.GetInvoicedNonSentBill(currentPlayerHouseholdLot) != null;
			}
		}
		return false;
	}
}
