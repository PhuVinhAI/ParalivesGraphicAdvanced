using Setting;

public class IncreaseItemBrokennessProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemManager instance = ItemManager.Instance;
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		ItemBrokenness itemBrokenness = Settings.Get<ItemBrokenness>();
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemRoot.CatalogueGUID);
		if (itemByGUID.BreakingSpeedTier == 0L)
		{
			return _normalResult;
		}
		float value = itemBrokenness.BaseBreakingIncrement * itemBrokenness.GetSpeedTierByGUID(itemByGUID.BreakingSpeedTier).MultiplierSpeed;
		ulong itemStateBroken = Settings.Get<ItemStates>().ItemStateBroken;
		if (!itemRoot.StateValues.ContainsKey(itemStateBroken))
		{
			instance.ProcessStateEffectRule(itemRoot, new ItemEffects
			{
				Duration = 0f,
				State = itemStateBroken,
				StateEffect = StateRuleEffect.AddState,
				Value = value
			});
		}
		else
		{
			instance.ProcessStateEffectRule(itemRoot, new ItemEffects
			{
				Duration = 0f,
				State = itemStateBroken,
				StateEffect = StateRuleEffect.AddValue,
				Value = value
			});
			if (itemRoot.IsBroken)
			{
				itemRoot.StateValues[itemStateBroken] = 1f;
				instance.CheckBrokenessOfItem(itemRoot);
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Increase item broknenness";
	}
}
