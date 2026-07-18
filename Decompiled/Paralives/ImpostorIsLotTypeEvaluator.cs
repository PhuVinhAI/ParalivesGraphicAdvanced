using Setting;

public class ImpostorIsLotTypeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.ItemReference == null)
		{
			return false;
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(data.ItemReference.IsImpostorForLot);
		if (lotByGUID == null || lotByGUID.Data == null)
		{
			return false;
		}
		return lotByGUID.Data.LotTypeGUID == requirement.LotType;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(requirement.LotType);
		string text = ((requirement.LotType == 0L) ? "[LOTTYPE]" : ((lotTypeByGUID != null) ? lotTypeByGUID.DisplayName : "[NULL]"));
		return "Impostor lot is of type " + text;
	}
}
