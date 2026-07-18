public class ItemHasOutfitOnMannequinEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		if (!item.TryGetComponent<ItemObjectMannequin>(out var component))
		{
			return false;
		}
		return component.CurrentOutfitGUID != 0;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Item has an outfit on mannequin";
	}
}
