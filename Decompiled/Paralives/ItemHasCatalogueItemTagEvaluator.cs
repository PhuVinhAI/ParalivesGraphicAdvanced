using Setting;

public class ItemHasCatalogueItemTagEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		if (requirement.CatalogueItemTag == 0L)
		{
			return false;
		}
		return Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID)?.Tag.Contains(requirement.CatalogueItemTag) ?? false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
		string text = ((tagByGUID != null) ? tagByGUID.DisplayName : ((requirement.CatalogueItemTag == 0L) ? "[TAG]" : "[NULL]"));
		return "Item has tag " + text;
	}
}
