using UnityEngine;

public class ItemHasFastTravelDestinationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		return item.FastTravelDestination != Vector3.zero;
	}
}
