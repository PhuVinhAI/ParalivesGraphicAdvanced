using Setting;

public class IsInSpecialLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (LotManager.Instance.CurrentSpecialLot == null)
		{
			return false;
		}
		if (requirement.SpecialLot == 0L)
		{
			return true;
		}
		return LotManager.Instance.GetCurrentSpecialLotData().GUID == requirement.SpecialLot;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.SpecialLot == 0L)
		{
			return "Is in ANY special lot";
		}
		SpecialLot specialLotByGUID = Settings.Get<SpecialLots>().GetSpecialLotByGUID(requirement.SpecialLot);
		if (specialLotByGUID == null)
		{
			return "Is in [null] special lot";
		}
		return "Is in special lot: " + specialLotByGUID.DisplayName;
	}
}
