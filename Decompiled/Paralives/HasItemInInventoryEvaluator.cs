using Setting;

public class HasItemInInventoryEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		return InventoryManager.Instance.HasItemInInventory(requirement.CatalogueItem, 0uL);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "any item";
		if (requirement.CatalogueItem != 0L)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(requirement.CatalogueItem);
			text = ((itemByGUID != null) ? itemByGUID.DisplayName : "Null");
		}
		return "Has item [" + text + "] in inventory";
	}
}
