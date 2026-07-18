using System.Collections.Generic;
using Setting;

public class UpdatePlayerBills : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (ParaTime.IsPaused || !HouseholdManager.Instance.HasCurrentHousehold || !HouseholdManager.Instance.HasAtLeastOneLot || !Settings.Get<Bills>().EnableBills)
		{
			return;
		}
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			if (currentPlayerHouseholdLot != null)
			{
				if (BillManager.Instance.GetMostRecentBillInLot(currentPlayerHouseholdLot).InvoicedTimestamp <= ParaTime.TotalMinutes)
				{
					BillManager.Instance.InvoiceBill(currentPlayerHouseholdLot);
				}
				BillManager.Instance.OutageToLot(currentPlayerHouseholdLot, HasUpdaidBill(currentPlayerHouseholdLot.Data.Bills));
			}
		}
	}

	private bool HasUpdaidBill(List<AssetBillData> bills)
	{
		foreach (AssetBillData bill in bills)
		{
			if (bill.WasSent && !bill.WasPaid && bill.PaymentDueTimestamp <= ParaTime.TotalMinutes)
			{
				return true;
			}
		}
		return false;
	}
}
