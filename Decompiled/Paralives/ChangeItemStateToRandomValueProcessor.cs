using System;
using Setting;
using UnityEngine;

public class ChangeItemStateToRandomValueProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		ItemEffects changeStateEffect = outcome.ChangeStateEffect;
		float num = itemRoot.StateValues[changeStateEffect.State];
		if (changeStateEffect.Value > (float)outcome.Value)
		{
			int num2 = 0;
			do
			{
				num = ((!outcome.WholeNumberOnly) ? UnityEngine.Random.Range(outcome.Value, changeStateEffect.Value) : ((float)UnityEngine.Random.Range(Mathf.RoundToInt(outcome.Value), Mathf.RoundToInt(changeStateEffect.Value) + 1)));
			}
			while (num2++ < 13 && num == itemRoot.StateValues[changeStateEffect.State]);
		}
		ItemEffects itemEffects = changeStateEffect.Copy();
		itemEffects.Value = num;
		ItemManager.Instance.ProcessUpdateStateEffectRule(itemRoot, itemEffects);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.ChangeStateEffect == null)
		{
			return "Change item state to Random [Not set]";
		}
		ItemState stateByGUID = Settings.Get<ItemStates>().GetStateByGUID(outcome.ChangeStateEffect.State);
		if (stateByGUID == null)
		{
			return $"Change item state: [null] to random value between {outcome.Value} and {outcome.ChangeStateEffect.Value}";
		}
		return $"Change item state: {stateByGUID.DisplayName} to random value between {outcome.Value} and {outcome.ChangeStateEffect.Value}";
	}
}
