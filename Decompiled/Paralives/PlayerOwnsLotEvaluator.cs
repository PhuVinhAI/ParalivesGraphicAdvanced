using System.Collections.Generic;

public class PlayerOwnsLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.LotGUID == 0L || !HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		List<ulong> ownedLots = HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots;
		if (ownedLots == null || ownedLots.Count == 0)
		{
			return false;
		}
		return ownedLots.Contains(data.LotGUID);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Player owns lot";
	}
}
