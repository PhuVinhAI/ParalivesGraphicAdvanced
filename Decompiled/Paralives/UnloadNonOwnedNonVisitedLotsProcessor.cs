using System.Collections.Generic;

public class UnloadNonOwnedNonVisitedLotsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(data.ItemInstanceID);
		if (itemByInstanceID == null)
		{
			return _errorResult;
		}
		ulong isImpostorForLot = itemByInstanceID.IsImpostorForLot;
		if (SavedGameManager.Instance.VisitedLots.Contains(isImpostorForLot))
		{
			return _errorResult;
		}
		LotManager.Instance.ReplaceNonOwnedNonVisitedRealLotsWithImpostors(new List<ulong>());
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Unload non-owned, non-visited impostor lots";
	}
}
