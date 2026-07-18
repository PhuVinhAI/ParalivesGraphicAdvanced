public class LoadImpostorLotProcessor : OutcomeProcessor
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
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(isImpostorForLot);
		if (lotByGUID == null)
		{
			return _errorResult;
		}
		LotManager.Instance.ReplaceImpostorWithRealLot(lotByGUID, fromVisit: true);
		PlayerManager.Instance.SetPlayerCameraLayer(PlayerManager.Instance.HybridPlayer1.Player, lotByGUID.Data.LayerOffset, isImpostorForLot);
		BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		BuildModeRefreshManager.ShouldRefreshAllZonesForHouseholdChange = true;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Load impostor lot";
	}
}
