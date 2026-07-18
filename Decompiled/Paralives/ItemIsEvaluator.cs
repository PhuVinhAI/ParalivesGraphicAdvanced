using Setting;

public class ItemIsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null && requirement.CatalogueItem == 0L)
		{
			return true;
		}
		if (item == null)
		{
			return false;
		}
		if (requirement.CatalogueItem != 0L && item.CatalogueGUID == requirement.CatalogueItem)
		{
			return true;
		}
		if (Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID).Tag.Contains(requirement.CatalogueItemTag))
		{
			return true;
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = ((Settings.Get<Items>().GetItemByGUID(requirement.CatalogueItem) == null) ? ((requirement.CatalogueItem == 0L) ? "[ITEM]" : "[NULL]") : Settings.Get<Items>().GetItemByGUID(requirement.CatalogueItem)?.DisplayName);
		return "Item is " + text;
	}
}
