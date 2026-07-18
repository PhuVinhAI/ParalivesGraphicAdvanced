using Setting;

public class ItemHasStateEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.ItemState))
		{
			return false;
		}
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null || !item.StateValues.ContainsKey(requirement.ItemState))
		{
			return false;
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.ItemState == 0L)
		{
			return $"{requirement.ItemTarget} has state [not defined]";
		}
		ItemState stateByGUID = Settings.Get<ItemStates>().GetStateByGUID(requirement.ItemState);
		if (stateByGUID == null)
		{
			return $"{requirement.ItemTarget} has state [null]";
		}
		return $"{requirement.ItemTarget} has state [{stateByGUID.DisplayName}]";
	}
}
