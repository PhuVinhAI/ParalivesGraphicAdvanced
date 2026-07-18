using Setting;

public class ChangeItemStateProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.ItemTarget == ItemTargetType.ClickedItem && data.ItemInstanceID == 0)
		{
			return _errorResult;
		}
		if (outcome.ChangeStateEffect == null)
		{
			return _errorResult;
		}
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		if (data.Timing != ActionTiming.During)
		{
			ItemManager.Instance.ProcessStateEffectRule(itemRoot, outcome.ChangeStateEffect, dirtyLot: true, outcome.ChangeStateEffect.Instant);
		}
		else
		{
			ItemManager.Instance.ProcessUpdateStateEffectRule(itemRoot, outcome.ChangeStateEffect);
		}
		if (outcome.AlsoUpdateInteraction)
		{
			if (ItemManager.Instance.CopyStateFromItemToInteraction(outcome.ChangeStateEffect, data.Interaction, itemRoot))
			{
				return _normalResult;
			}
			return _errorResult;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.ChangeStateEffect == null)
		{
			return "Change item state: [Not set]";
		}
		ItemState stateByGUID = Settings.Get<ItemStates>().GetStateByGUID(outcome.ChangeStateEffect.State);
		if (stateByGUID == null)
		{
			return "Change item state: [null]";
		}
		return $"Change item state: {stateByGUID.DisplayName} {outcome.ChangeStateEffect.StateEffect} {outcome.ChangeStateEffect.Value}";
	}
}
