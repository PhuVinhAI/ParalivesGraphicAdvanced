using Setting;

public class ItemIsCollectibleEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		ulong catalogueGUID = item.CatalogueGUID;
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(catalogueGUID);
		ulong fromCollection = requirement.FromCollection;
		if (fromCollection != 0L)
		{
			return itemByGUID.CollectibleCollection == fromCollection;
		}
		return itemByGUID.CollectibleCollection != 0;
	}
}
