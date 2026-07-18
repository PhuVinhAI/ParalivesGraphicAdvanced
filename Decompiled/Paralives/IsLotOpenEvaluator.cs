using Setting;

public class IsLotOpenEvaluator : ContextEvaluator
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
		return Settings.Get<LotTypes>().GetLotTypeByGUID(lotByGUID.Data.LotTypeGUID)?.IsOpen() ?? false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Is lot open (during opening hours)";
	}
}
