public class ItemHasInteractionGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot itemObjectRoot = data.ItemReference;
		if (itemObjectRoot == null)
		{
			itemObjectRoot = ItemManager.Instance.GetItemByInstanceID(data.ItemInstanceID);
			if (itemObjectRoot == null)
			{
				return false;
			}
		}
		return InteractionManager.Instance.GetItemInteractionGroup(itemObjectRoot) != null;
	}
}
