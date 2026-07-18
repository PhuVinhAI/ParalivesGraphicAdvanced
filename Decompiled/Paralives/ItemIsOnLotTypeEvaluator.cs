using Setting;

public class ItemIsOnLotTypeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		return LotManager.Instance.GetLotByGUID(item.LotPlacedOnGUID).Data.LotTypeGUID == requirement.LotType;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(requirement.LotType);
		string text = ((requirement.LotType == 0L) ? "[TYPE]" : ((lotTypeByGUID != null) ? lotTypeByGUID.DisplayName : "[NULL]"));
		return "Item is on lot type " + text;
	}
}
