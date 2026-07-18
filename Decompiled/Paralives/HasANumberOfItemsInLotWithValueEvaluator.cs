using System.Collections.Generic;

public class HasANumberOfItemsInLotWithValueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		List<ulong> ownedLots = HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots;
		int num = 0;
		foreach (ulong item in ownedLots)
		{
			foreach (ItemObjectRoot lotItem in LotManager.Instance.GetLotByGUID(item).LotItems)
			{
				if (ComparaisonService.Compare(requirement.Rule, lotItem.GetPrice(), requirement.Value))
				{
					num++;
				}
			}
		}
		return ComparaisonService.Compare(requirement.NumberOfItemsRule, num, requirement.NumberOfItemsValue);
	}

	public override (bool, float) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return (false, 0f);
		}
		List<ulong> ownedLots = HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots;
		int num = 0;
		foreach (ulong item3 in ownedLots)
		{
			foreach (ItemObjectRoot lotItem in LotManager.Instance.GetLotByGUID(item3).LotItems)
			{
				if (ComparaisonService.Compare(requirement.Rule, lotItem.GetPrice(), requirement.Value))
				{
					num++;
				}
			}
		}
		bool item = ComparaisonService.Compare(requirement.NumberOfItemsRule, num, requirement.NumberOfItemsValue);
		float item2 = (float)num / requirement.NumberOfItemsValue;
		return (item, item2);
	}
}
