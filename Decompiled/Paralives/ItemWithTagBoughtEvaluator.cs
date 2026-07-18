using Setting;

public class ItemWithTagBoughtEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
		if (itemByGUID == null || itemByGUID.Tag == null || itemByGUID.Tag.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < itemByGUID.Tag.Length; i++)
		{
			if (itemByGUID.Tag[i] == requirement.CatalogueItemTag)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CatalogueItemTag == 0L)
		{
			return "Has bought item with tag [...]";
		}
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
		if (tagByGUID == null)
		{
			return "Has bought item with tag [null]";
		}
		return "Has bought item with tag " + tagByGUID.DisplayName;
	}
}
