using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.Animations;

public class UpdateItemsWithItemStateEffectBasedOnItemSize : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		ItemManager instance = ItemManager.Instance;
		List<ItemObjectRoot> list = new List<ItemObjectRoot>();
		foreach (ItemObjectRoot item in instance.UpdateItemsWithItemStateEffectBasedOnItemSize)
		{
			if (item == null || !item.isActiveAndEnabled)
			{
				list.Add(item);
				continue;
			}
			ItemStateEffectBasedOnItemSize component = item.GetComponent<ItemStateEffectBasedOnItemSize>();
			if (component == null || component.ItemEffectOnStateRules == null)
			{
				list.Add(item);
				continue;
			}
			Vector3 finalSize = item.CubeTransform.FinalSize;
			foreach (ItemStateEffectBasedOnItemSizeRule itemEffectOnStateRule in component.ItemEffectOnStateRules)
			{
				bool flag = false;
				if (itemEffectOnStateRule.Axis.HasFlag(Axis.X) && ComparaisonService.Compare(itemEffectOnStateRule.Rule, finalSize.x, itemEffectOnStateRule.ComparaisonValue))
				{
					flag = true;
				}
				if (itemEffectOnStateRule.Axis.HasFlag(Axis.Y) && ComparaisonService.Compare(itemEffectOnStateRule.Rule, finalSize.y, itemEffectOnStateRule.ComparaisonValue))
				{
					flag = true;
				}
				if (itemEffectOnStateRule.Axis.HasFlag(Axis.Z) && ComparaisonService.Compare(itemEffectOnStateRule.Rule, finalSize.z, itemEffectOnStateRule.ComparaisonValue))
				{
					flag = true;
				}
				if (flag)
				{
					if (!item.StateValues.ContainsKey(itemEffectOnStateRule.State) || item.StateValues[itemEffectOnStateRule.State] != itemEffectOnStateRule.Value)
					{
						instance.ProcessStateEffectRule(item, itemEffectOnStateRule);
					}
				}
				else if (!component.DoNotResetIfRequirementsAreFalse && item.StateValues.ContainsKey(itemEffectOnStateRule.State) && item.StateValues[itemEffectOnStateRule.State] != 0f)
				{
					instance.ProcessStateEffectRule(item, new StateEffectRule
					{
						State = itemEffectOnStateRule.State,
						StateEffect = StateRuleEffect.SetValue,
						Value = 0f
					});
				}
			}
		}
		foreach (ItemObjectRoot item2 in list)
		{
			instance.UpdateItemsWithItemStateEffectBasedOnItemSize.Remove(item2);
		}
	}
}
