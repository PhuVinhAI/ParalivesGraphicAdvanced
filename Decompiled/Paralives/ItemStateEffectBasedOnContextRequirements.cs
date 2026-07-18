using System.Collections.Generic;
using System.Text;
using Setting;

public class ItemStateEffectBasedOnContextRequirements : ItemObjectComponent
{
	public bool DoNotResetIfRequirementsAreFalse;

	public List<ItemContextRequirementStateEffectRule> ItemEffectOnStateRules = new List<ItemContextRequirementStateEffectRule>();

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemStateEffectBasedOnContextRequirements:");
		yaml.AppendLine(" DoNotResetIfRequirementsAreFalse:" + DoNotResetIfRequirementsAreFalse);
		yaml.AppendLine(" ItemEffectOnStateRules:");
		foreach (ItemContextRequirementStateEffectRule itemEffectOnStateRule in ItemEffectOnStateRules)
		{
			yaml.AppendLine("  RequirementReference:" + itemEffectOnStateRule.ContextRequirement);
			yaml.AppendLine("   StateGUID:" + itemEffectOnStateRule.State);
			yaml.AppendLine("   StateEffect:" + itemEffectOnStateRule.StateEffect);
			yaml.AppendLine("   Value:" + itemEffectOnStateRule.Value);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		ItemContextRequirementStateEffectRule itemContextRequirementStateEffectRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " DoNotResetIfRequirementsAreFalse")
			{
				Put(ref DoNotResetIfRequirementsAreFalse);
			}
			if (text == "  RequirementReference")
			{
				itemContextRequirementStateEffectRule = new ItemContextRequirementStateEffectRule();
				Put(ref itemContextRequirementStateEffectRule.ContextRequirement);
				ItemEffectOnStateRules.Add(itemContextRequirementStateEffectRule);
			}
			if (text == "   StateGUID")
			{
				Put(ref itemContextRequirementStateEffectRule.State);
			}
			if (text == "   StateEffect")
			{
				itemContextRequirementStateEffectRule.StateEffect = EnumService.Parse<StateRuleEffect>(base.Value);
			}
			if (text == "   Value")
			{
				Put(ref itemContextRequirementStateEffectRule.Value);
			}
		}
	}
}
