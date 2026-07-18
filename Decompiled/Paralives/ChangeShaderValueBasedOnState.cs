using System.Collections.Generic;
using System.Text;

public class ChangeShaderValueBasedOnState : ComponentBasedOnState<ChangeShaderValueStateRule, ChangeShaderValueStateSubRule>
{
	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ChangeShaderValueBasedOnState:");
		if (ItemStateRules.Count <= 0)
		{
			return;
		}
		yaml.AppendLine(" ItemStateRules:");
		foreach (ChangeShaderValueStateRule itemStateRule in ItemStateRules)
		{
			yaml.AppendLine("  StateGUID:" + itemStateRule.State);
			if (itemStateRule.ItemSubRules.Count <= 0)
			{
				continue;
			}
			yaml.AppendLine("  ItemStateSubRules:");
			foreach (ChangeShaderValueStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				yaml.AppendLine("   ValueName:" + itemSubRule.ValueNameToChange);
				if (itemSubRule.UseCustomValue)
				{
					yaml.AppendLine("   UseCustomValue:" + itemSubRule.UseCustomValue);
				}
				if (itemSubRule.UseCustomValue)
				{
					yaml.AppendLine("   CustomValue:" + itemSubRule.CustomValue);
				}
				yaml.AppendLine("   TargetObject:" + itemSubRule.TargetObject);
				if (itemSubRule.StateEvent != ItemStateEvent.OnEnter)
				{
					yaml.AppendLine("   StateEvent:" + itemSubRule.StateEvent);
				}
				yaml.AppendLine("   ComparaisonThreshold:" + itemSubRule.ComparaisonThreshold);
				yaml.AppendLine("   Value:" + itemSubRule.Value);
			}
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		ChangeShaderValueStateRule changeShaderValueStateRule = null;
		ChangeShaderValueStateSubRule changeShaderValueStateSubRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  StateGUID")
			{
				changeShaderValueStateRule = new ChangeShaderValueStateRule();
				ItemStateRules.Add(changeShaderValueStateRule);
				Put(ref changeShaderValueStateRule.State);
			}
			if (!(text == "  ItemStateSubRules"))
			{
				continue;
			}
			do
			{
				i++;
				(text, base.Value) = lines[i];
				if (text == "   ValueName")
				{
					changeShaderValueStateSubRule = new ChangeShaderValueStateSubRule();
					Put(ref changeShaderValueStateSubRule.ValueNameToChange);
				}
				if (text == "   UseCustomValue")
				{
					Put(ref changeShaderValueStateSubRule.UseCustomValue);
				}
				if (text == "   CustomValue")
				{
					Put(ref changeShaderValueStateSubRule.CustomValue);
				}
				if (text == "   TargetObject")
				{
					Put(ref changeShaderValueStateSubRule.TargetObject);
				}
				if (text == "   StateEvent")
				{
					changeShaderValueStateSubRule.StateEvent = EnumService.Parse<ItemStateEvent>(base.Value);
				}
				if (text == "   ComparaisonThreshold")
				{
					changeShaderValueStateSubRule.ComparaisonThreshold = EnumService.Parse<ComparaisonOperator>(base.Value);
				}
				if (text == "   Value")
				{
					changeShaderValueStateRule.ItemSubRules.Add(changeShaderValueStateSubRule);
					Put(ref changeShaderValueStateSubRule.Value);
				}
			}
			while (text[2] == ' ' && i < lines.Count - 1);
			i--;
		}
	}
}
