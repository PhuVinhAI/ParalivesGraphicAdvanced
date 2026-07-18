using Setting;

public class CopyStateFromItemToInteractionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null || data.Interaction == null)
		{
			return _errorResult;
		}
		if (ItemManager.Instance.CopyStateFromItemToInteraction(outcome.ChangeStateEffect, data.Interaction, itemRoot))
		{
			return _normalResult;
		}
		return _errorResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "not set";
		if (outcome.ChangeStateEffect != null)
		{
			ulong state = outcome.ChangeStateEffect.State;
			ItemState stateByGUID = Settings.Get<ItemStates>().GetStateByGUID(state);
			text = ((stateByGUID != null) ? stateByGUID.DisplayName : "null");
		}
		return "Copy state [" + text + "] from item to interaction";
	}
}
