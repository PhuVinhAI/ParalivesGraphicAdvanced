using Setting;

public class HasItemWithTagInLotsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
		{
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(ownedLot);
			if (lotByGUID == null)
			{
				continue;
			}
			if (!lotByGUID.ItemsByTag.ContainsKey(requirement.CatalogueItemTag))
			{
				return false;
			}
			foreach (ItemObjectRoot item in lotByGUID.ItemsByTag[requirement.CatalogueItemTag])
			{
				if (!(item == null) && item.isActiveAndEnabled)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CatalogueItemTag == 0L)
		{
			return "Has item with tag [...] in lots";
		}
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
		if (tagByGUID == null)
		{
			return "Has item with tag [null] in lots";
		}
		return "Has item " + tagByGUID.DisplayName + " in lots";
	}
}
