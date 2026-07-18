using System.Collections.Generic;
using System.Text;

public class EnableGameObjectBasedOnState : ComponentBasedOnState<EnableGameObjectStateRule, EnableGameObjectStateSubRule>
{
	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("EnableGameObjectBasedOnState:");
		if (ItemStateRules.Count <= 0)
		{
			return;
		}
		yaml.AppendLine(" ItemStateRules:");
		foreach (EnableGameObjectStateRule itemStateRule in ItemStateRules)
		{
			yaml.AppendLine("  StateGUID:" + itemStateRule.State);
			if (itemStateRule.ItemSubRules.Count <= 0)
			{
				continue;
			}
			yaml.AppendLine("  ItemStateSubRules:");
			foreach (EnableGameObjectStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				yaml.AppendLine("   TargetObject:" + itemSubRule.TargetObject);
				if (itemSubRule.DoNotRefreshPathfinding)
				{
					yaml.AppendLine("   DoNotRefreshPathfinding:" + itemSubRule.DoNotRefreshPathfinding);
				}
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
		EnableGameObjectStateRule enableGameObjectStateRule = null;
		EnableGameObjectStateSubRule enableGameObjectStateSubRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  StateGUID")
			{
				enableGameObjectStateRule = new EnableGameObjectStateRule();
				ItemStateRules.Add(enableGameObjectStateRule);
				Put(ref enableGameObjectStateRule.State);
			}
			if (!(text == "  ItemStateSubRules"))
			{
				continue;
			}
			do
			{
				i++;
				(text, base.Value) = lines[i];
				if (text == "   DoNotRefreshPathfinding")
				{
					enableGameObjectStateSubRule.DoNotRefreshPathfinding = true;
				}
				if (text == "   TargetObject")
				{
					enableGameObjectStateSubRule = new EnableGameObjectStateSubRule();
					Put(ref enableGameObjectStateSubRule.TargetObject);
				}
				if (text == "   StateEvent")
				{
					enableGameObjectStateSubRule.StateEvent = EnumService.Parse<ItemStateEvent>(base.Value);
				}
				if (text == "   ComparaisonThreshold")
				{
					enableGameObjectStateSubRule.ComparaisonThreshold = EnumService.Parse<ComparaisonOperator>(base.Value);
				}
				if (text == "   Value")
				{
					enableGameObjectStateRule.ItemSubRules.Add(enableGameObjectStateSubRule);
					Put(ref enableGameObjectStateSubRule.Value);
				}
			}
			while (text[2] == ' ' && i < lines.Count - 1);
			i--;
		}
	}
}
