public class ZoomToLotProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetLot assetLot = null;
		assetLot = ((outcome.LotTypeToZoom != 0L) ? LotManager.Instance.GetFirstLotFromLotType(outcome.LotTypeToZoom) : ((outcome.CompanyLotToZoom == 0L) ? LotManager.Instance.GetLotByGUID(outcome.LotGUIDToZoom) : LotManager.Instance.GetLotFromCompany(outcome.CompanyLotToZoom)));
		if (assetLot == null)
		{
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(outcome.LotGUIDToZoom);
			if (lotPerimeterZoneObjectByGUID != null && lotPerimeterZoneObjectByGUID.IsUsingProxyPremadeLot)
			{
				assetLot = LotManager.Instance.GetLotByGUID(lotPerimeterZoneObjectByGUID.ProxyPremadeLotGUID);
			}
		}
		if (assetLot == null)
		{
			return _errorResult;
		}
		LotManager.Instance.ZoomToMiddleOfLot(assetLot, data.PlayerIndex);
		UINewspaper uINewspaper = UI.Get<UINewspaper>(data.PlayerIndex);
		if (uINewspaper.IsVisible)
		{
			uINewspaper.Hide();
		}
		return _normalResult;
	}
}
