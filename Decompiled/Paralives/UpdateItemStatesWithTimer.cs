using System.Collections.Generic;

public class UpdateItemStatesWithTimer : ParaSystemBase
{
	public override void Update()
	{
		List<ItemObjectRoot> list = new List<ItemObjectRoot>();
		ItemManager instance = ItemManager.Instance;
		foreach (ItemObjectRoot item in instance.UpdateTimerStateEffectComponent)
		{
			if (item == null || !item.isActiveAndEnabled)
			{
				list.Add(item);
				continue;
			}
			ItemStateEffectBasedOnTimer component = item.GetComponent<ItemStateEffectBasedOnTimer>();
			if (component == null || component.ItemEffectOnStateRule == null)
			{
				list.Add(item);
				continue;
			}
			ItemTimerStateEffectRule itemEffectOnStateRule = component.ItemEffectOnStateRule;
			if (!item.StateValues.ContainsKey(itemEffectOnStateRule.State) || (item.StateValues[itemEffectOnStateRule.State] == itemEffectOnStateRule.EndValue && !itemEffectOnStateRule.RemoveOnEndValue))
			{
				continue;
			}
			item.Timer -= ParaTime.DeltaMinute;
			if (!(item.Timer <= 0f))
			{
				continue;
			}
			instance.ProcessStateEffectRule(item, itemEffectOnStateRule);
			if (!itemEffectOnStateRule.Reset)
			{
				item.Timer = -1f;
				list.Add(item);
				continue;
			}
			item.Timer = itemEffectOnStateRule.Timer;
			if (item.StateValues[itemEffectOnStateRule.State] == itemEffectOnStateRule.EndValue && itemEffectOnStateRule.RemoveOnEndValue)
			{
				item.Timer = -1f;
				list.Add(item);
			}
		}
		foreach (ItemObjectRoot item2 in list)
		{
			instance.UpdateTimerStateEffectComponent.Remove(item2);
		}
	}
}
