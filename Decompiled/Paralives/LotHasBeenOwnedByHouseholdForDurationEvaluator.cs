public class LotHasBeenOwnedByHouseholdForDurationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.LotGUID == 0L)
		{
			return false;
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(data.LotGUID);
		if (lotByGUID == null)
		{
			return false;
		}
		return ComparaisonService.Compare(requirement.Rule, ParaTime.TotalMinutes - lotByGUID.Data.TimePurchased, requirement.MinutesValue);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Lot has been owned by household for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.MinutesValue)}";
	}
}
