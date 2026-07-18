using Setting;

public class IncreaseItemDirtinessProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemManager instance = ItemManager.Instance;
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		ItemDirtiness itemDirtiness = Settings.Get<ItemDirtiness>();
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemRoot.CatalogueGUID);
		if (itemByGUID.DirtinessSpeedTier == 0L)
		{
			return _normalResult;
		}
		float value = itemDirtiness.BaseDirtinessIncrement * itemDirtiness.GetSpeedTierByGUID(itemByGUID.DirtinessSpeedTier).MultiplierSpeed;
		ulong itemStateDirty = Settings.Get<ItemStates>().ItemStateDirty;
		if (!itemRoot.StateValues.ContainsKey(itemStateDirty))
		{
			instance.ProcessStateEffectRule(itemRoot, new ItemEffects
			{
				Duration = 0f,
				State = itemStateDirty,
				StateEffect = StateRuleEffect.AddState,
				Value = value
			});
		}
		else if (itemRoot.StateValues[itemStateDirty] >= 1f)
		{
			itemRoot.StateValues[itemStateDirty] = 1f;
		}
		else
		{
			instance.ProcessStateEffectRule(itemRoot, new ItemEffects
			{
				Duration = 0f,
				State = itemStateDirty,
				StateEffect = StateRuleEffect.AddValue,
				Value = value
			});
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Increase item dirtiness";
	}
}
