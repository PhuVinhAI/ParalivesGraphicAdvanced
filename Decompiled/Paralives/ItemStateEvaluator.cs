using Setting;

public class ItemStateEvaluator : ContextEvaluator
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
		return ComparaisonService.Compare(requirement.Rule, item.StateValues[requirement.ItemState], requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.ItemState == 0L)
		{
			return $"{requirement.ItemTarget} state [not defined] {requirement.Rule} {requirement.Value}";
		}
		ItemState stateByGUID = Settings.Get<ItemStates>().GetStateByGUID(requirement.ItemState);
		if (stateByGUID == null)
		{
			return $"{requirement.ItemTarget} state [null] {requirement.Rule} {requirement.Value}";
		}
		return $"{requirement.ItemTarget} state [{stateByGUID.DisplayName}] {requirement.Rule} {requirement.Value}";
	}
}
