using Setting;

public class CopyStateFromInteractionToItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null || data.Interaction == null)
		{
			return _errorResult;
		}
		ulong state = outcome.ChangeStateEffect.State;
		float value = 0f;
		bool flag = false;
		foreach (var copiedItemState in data.Interaction.CopiedItemStates)
		{
			if (copiedItemState.Item1 == state)
			{
				value = copiedItemState.Item2;
				flag = true;
			}
		}
		if (!flag)
		{
			return _normalResult;
		}
		if (itemRoot.StateValues.ContainsKey(state))
		{
			ItemManager.Instance.ProcessStateEffectRule(itemRoot, new StateEffectRule
			{
				State = state,
				Value = value,
				StateEffect = StateRuleEffect.SetValue
			});
		}
		else
		{
			ItemManager.Instance.ProcessStateEffectRule(itemRoot, new StateEffectRule
			{
				State = state,
				Value = value,
				StateEffect = StateRuleEffect.AddState
			});
		}
		return _normalResult;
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
		return "Copy state [" + text + "] from interaction to item";
	}
}
