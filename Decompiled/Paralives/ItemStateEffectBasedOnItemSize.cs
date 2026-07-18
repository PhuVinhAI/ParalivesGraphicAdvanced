using System.Collections.Generic;
using System.Text;
using Setting;
using UnityEngine.Animations;

public class ItemStateEffectBasedOnItemSize : ItemObjectComponent
{
	public bool DoNotResetIfRequirementsAreFalse;

	public List<ItemStateEffectBasedOnItemSizeRule> ItemEffectOnStateRules = new List<ItemStateEffectBasedOnItemSizeRule>();

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemStateEffectBasedOnItemSize:");
		yaml.AppendLine(" DoNotResetIfRequirementsAreFalse:" + DoNotResetIfRequirementsAreFalse);
		yaml.AppendLine(" ItemEffectOnStateRules:");
		foreach (ItemStateEffectBasedOnItemSizeRule itemEffectOnStateRule in ItemEffectOnStateRules)
		{
			yaml.AppendLine("  ItemStateEffectBasedOnItemSizeRule:");
			yaml.AppendLine("   StateGUID:" + itemEffectOnStateRule.State);
			yaml.AppendLine("   StateEffect:" + itemEffectOnStateRule.StateEffect);
			yaml.AppendLine("   Value:" + itemEffectOnStateRule.Value);
			yaml.AppendLine("   Rule:" + itemEffectOnStateRule.Rule);
			yaml.AppendLine("   ComparaisonValue:" + itemEffectOnStateRule.ComparaisonValue);
			yaml.AppendLine("   Axis:" + itemEffectOnStateRule.Axis);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		ItemStateEffectBasedOnItemSizeRule itemStateEffectBasedOnItemSizeRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " DoNotResetIfRequirementsAreFalse")
			{
				Put(ref DoNotResetIfRequirementsAreFalse);
			}
			if (text == "  ItemStateEffectBasedOnItemSizeRule")
			{
				itemStateEffectBasedOnItemSizeRule = new ItemStateEffectBasedOnItemSizeRule();
				ItemEffectOnStateRules.Add(itemStateEffectBasedOnItemSizeRule);
			}
			if (text == "   StateGUID")
			{
				Put(ref itemStateEffectBasedOnItemSizeRule.State);
			}
			if (text == "   StateEffect")
			{
				itemStateEffectBasedOnItemSizeRule.StateEffect = EnumService.Parse<StateRuleEffect>(base.Value);
			}
			if (text == "   Rule")
			{
				itemStateEffectBasedOnItemSizeRule.Rule = EnumService.Parse<ComparaisonOperator>(base.Value);
			}
			if (text == "   ComparaisonValue")
			{
				Put(ref itemStateEffectBasedOnItemSizeRule.ComparaisonValue);
			}
			if (text == "   Value")
			{
				Put(ref itemStateEffectBasedOnItemSizeRule.Value);
			}
			if (text == "   Axis")
			{
				itemStateEffectBasedOnItemSizeRule.Axis = EnumService.Parse<Axis>(base.Value);
			}
		}
	}
}
