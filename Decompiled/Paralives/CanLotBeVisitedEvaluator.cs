using Setting;

public class CanLotBeVisitedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.LotGUID == 0L)
		{
			if (data.ItemReference != null)
			{
				data.LotGUID = data.ItemReference.IsImpostorForLot;
			}
			if (data.LotGUID == 0L)
			{
				return false;
			}
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(data.LotGUID);
		if (lotByGUID == null)
		{
			return false;
		}
		return Settings.Get<LotTypes>().GetLotTypeByGUID(lotByGUID.Data.LotTypeGUID)?.CanBeVisitedByPlayer ?? false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Can lot be visited by player";
	}
}
