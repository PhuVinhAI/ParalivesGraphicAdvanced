using Setting;

public class HasItemsInLotsMadeBySelfEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int num = 0;
		foreach (ItemObjectRoot itemsInOwnLot in ItemManager.Instance.GetItemsInOwnLots())
		{
			if (!(itemsInOwnLot == null) && !(itemsInOwnLot.gameObject == null) && itemsInOwnLot.gameObject.activeInHierarchy && itemsInOwnLot.CreatorGUID == data.CharacterGUID && itemsInOwnLot.CatalogueGUID == requirement.CatalogueItem)
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool, float) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		int num = 0;
		foreach (ItemObjectRoot itemsInOwnLot in ItemManager.Instance.GetItemsInOwnLots())
		{
			if (!(itemsInOwnLot == null) && !(itemsInOwnLot.gameObject == null) && itemsInOwnLot.gameObject.activeInHierarchy && itemsInOwnLot.CreatorGUID == data.CharacterGUID && itemsInOwnLot.CatalogueGUID == requirement.CatalogueItem)
			{
				num++;
			}
		}
		return (ComparaisonService.Compare(requirement.Rule, num, requirement.Value), (float)num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CatalogueItem == 0L)
		{
			return $"Has {requirement.Rule} {requirement.Value} item [...] in lots made by self";
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(requirement.CatalogueItem);
		if (itemByGUID == null)
		{
			return $"Has {requirement.Rule} {requirement.Value} items [NULL] in lots made by self";
		}
		return $"Has {requirement.Rule} {requirement.Value} items [{itemByGUID.DisplayName}] in lots made by self";
	}
}
