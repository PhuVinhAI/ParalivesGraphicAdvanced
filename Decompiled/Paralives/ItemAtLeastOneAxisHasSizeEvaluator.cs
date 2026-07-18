using UnityEngine;
using UnityEngine.Animations;

public class ItemAtLeastOneAxisHasSizeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		Vector3 finalSize = item.CubeTransform.FinalSize;
		if (requirement.Axis.HasFlag(Axis.X) && ComparaisonService.Compare(requirement.Rule, finalSize.x, requirement.Value))
		{
			return true;
		}
		if (requirement.Axis.HasFlag(Axis.Y) && ComparaisonService.Compare(requirement.Rule, finalSize.y, requirement.Value))
		{
			return true;
		}
		if (requirement.Axis.HasFlag(Axis.Z) && ComparaisonService.Compare(requirement.Rule, finalSize.z, requirement.Value))
		{
			return true;
		}
		return false;
	}
}
