using System.Collections.Generic;
using Setting;

public class UpdateItemsWithContextRequirements : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		ItemManager instance = ItemManager.Instance;
		ItemStateContextRequirementReferences itemStateContextRequirementReferences = Settings.Get<ItemStateContextRequirementReferences>();
		List<ItemObjectRoot> list = new List<ItemObjectRoot>();
		foreach (ItemObjectRoot item in instance.UpdateContextRequirementStateEffectComponent)
		{
			if (item == null || !item.isActiveAndEnabled)
			{
				list.Add(item);
				continue;
			}
			ItemStateEffectBasedOnContextRequirements component = item.GetComponent<ItemStateEffectBasedOnContextRequirements>();
			if (component == null || component.ItemEffectOnStateRules == null)
			{
				list.Add(item);
				continue;
			}
			foreach (ItemContextRequirementStateEffectRule itemEffectOnStateRule in component.ItemEffectOnStateRules)
			{
				if (itemEffectOnStateRule.ContextRequirement == 0L)
				{
					continue;
				}
				ItemStateContextRequirementReference requirementReferenceByGUID = itemStateContextRequirementReferences.GetRequirementReferenceByGUID(itemEffectOnStateRule.ContextRequirement);
				if (requirementReferenceByGUID == null || requirementReferenceByGUID.Requirements == null)
				{
					continue;
				}
				bool flag = true;
				ContextRequirement[] requirements = requirementReferenceByGUID.Requirements;
				foreach (ContextRequirement requirement in requirements)
				{
					if (!ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
					{
						ItemReference = item,
						ItemInstanceID = item.InstanceID,
						LotGUID = item.LotPlacedOnGUID
					}))
					{
						flag = false;
						break;
					}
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
			instance.UpdateContextRequirementStateEffectComponent.Remove(item2);
		}
	}
}
