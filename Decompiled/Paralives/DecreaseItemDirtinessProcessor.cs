using Setting;

public class DecreaseItemDirtinessProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemManager instance = ItemManager.Instance;
		ItemObjectRoot itemByInstanceID = instance.GetItemByInstanceID(data.ItemInstanceID);
		if (itemByInstanceID == null)
		{
			return _errorResult;
		}
		ulong itemStateDirty = Settings.Get<ItemStates>().ItemStateDirty;
		if (!itemByInstanceID.StateValues.ContainsKey(itemStateDirty))
		{
			return _normalResult;
		}
		if (itemByInstanceID.StateValues[itemStateDirty] > 0f)
		{
			if (outcome.Timing == ActionTiming.During || outcome.ItemDirtinessLogic == ActionTiming.During)
			{
				float num = 1f / (outcome.Duration / ParaTime.DeltaTime);
				instance.ProcessStateEffectRule(itemByInstanceID, new ItemEffects
				{
					Duration = 0f,
					State = itemStateDirty,
					StateEffect = StateRuleEffect.AddValue,
					Value = 0f - num
				});
				if (itemByInstanceID.StateValues[itemStateDirty] <= 0f)
				{
					itemByInstanceID.StateValues[itemStateDirty] = 0f;
				}
				itemByInstanceID.CanSetAlphaDirty = true;
			}
			else
			{
				instance.ProcessStateEffectRule(itemByInstanceID, new ItemEffects
				{
					Duration = 0f,
					State = itemStateDirty,
					StateEffect = StateRuleEffect.RemoveState
				});
				itemByInstanceID.CanSetAlphaDirty = false;
			}
		}
		foreach (ItemMeshReference child in itemByInstanceID.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.AddUnique(child);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Timing == ActionTiming.During)
		{
			return "Decrease item dirtiness over " + FormatService.GetElapsedTimeFromMinutes(outcome.Duration);
		}
		return "Decrease item dirtiness";
	}
}
