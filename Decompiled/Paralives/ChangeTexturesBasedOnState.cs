using System.Collections.Generic;
using System.Text;
using Setting;

public class ChangeTexturesBasedOnState : ComponentBasedOnState<ChangeTexturesStateRule, ChangeTexturesStateSubRule>
{
	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ChangeTexturesBasedOnState:");
		if (ItemStateRules.Count <= 0)
		{
			return;
		}
		yaml.AppendLine(" ItemStateRules:");
		foreach (ChangeTexturesStateRule itemStateRule in ItemStateRules)
		{
			yaml.AppendLine("  StateGUID:" + itemStateRule.State);
			if (itemStateRule.ItemSubRules.Count <= 0)
			{
				continue;
			}
			yaml.AppendLine("  ItemStateSubRules:");
			foreach (ChangeTexturesStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				yaml.AppendLine("   AssetDetailMap:" + itemSubRule.AssetDetailMap);
				yaml.AppendLine("   AssetDecalMap:" + itemSubRule.AssetDecalMap);
				yaml.AppendLine("   TargetObject:" + itemSubRule.TargetObject);
				if (itemSubRule.StateEvent != ItemStateEvent.OnEnter)
				{
					yaml.AppendLine("   StateEvent:" + itemSubRule.StateEvent);
				}
				yaml.AppendLine("   ComparaisonThreshold:" + itemSubRule.ComparaisonThreshold);
				yaml.AppendLine("   Value:" + itemSubRule.Value);
				if (itemSubRule.Skinnable)
				{
					yaml.AppendLine("   Skinnable:" + itemSubRule.Skinnable);
					yaml.AppendLine("    SkinTagGUID:" + itemSubRule.SkinTagGUID);
				}
			}
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		ChangeTexturesStateRule changeTexturesStateRule = null;
		ChangeTexturesStateSubRule changeTexturesStateSubRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  StateGUID")
			{
				changeTexturesStateRule = new ChangeTexturesStateRule();
				ItemStateRules.Add(changeTexturesStateRule);
				Put(ref changeTexturesStateRule.State);
			}
			if (!(text == "  ItemStateSubRules"))
			{
				continue;
			}
			do
			{
				i++;
				(text, base.Value) = lines[i];
				if (text == "   AssetDetailMap")
				{
					changeTexturesStateSubRule = new ChangeTexturesStateSubRule();
					Put(ref changeTexturesStateSubRule.AssetDetailMap);
				}
				if (text == "   AssetDecalMap")
				{
					Put(ref changeTexturesStateSubRule.AssetDecalMap);
				}
				if (text == "   StateEvent")
				{
					changeTexturesStateSubRule.StateEvent = EnumService.Parse<ItemStateEvent>(base.Value);
				}
				if (text == "   TargetObject")
				{
					Put(ref changeTexturesStateSubRule.TargetObject);
				}
				if (text == "   ComparaisonThreshold")
				{
					changeTexturesStateSubRule.ComparaisonThreshold = EnumService.Parse<ComparaisonOperator>(base.Value);
				}
				if (text == "   Value")
				{
					changeTexturesStateRule.ItemSubRules.Add(changeTexturesStateSubRule);
					Put(ref changeTexturesStateSubRule.Value);
				}
				if (text == "   Skinnable")
				{
					Put(ref changeTexturesStateSubRule.Skinnable);
				}
				if (changeTexturesStateSubRule.Skinnable && text == "    SkinTagGUID")
				{
					Put(ref changeTexturesStateSubRule.SkinTagGUID);
				}
			}
			while (text[2] == ' ' && i < lines.Count - 1);
			i--;
		}
	}

	public override void ProcessSkinProperty(SkinProperty property)
	{
		bool flag = false;
		foreach (ChangeTexturesStateRule itemStateRule in ItemStateRules)
		{
			foreach (ChangeTexturesStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				if (itemSubRule.Skinnable && itemSubRule.SkinTagGUID == property.Tag)
				{
					if (property.DetailMap != 0L)
					{
						itemSubRule.AssetDetailMap = property.DetailMap;
						flag = true;
					}
					if (property.DecalMap != 0L)
					{
						itemSubRule.AssetDetailMap = property.DecalMap;
						flag = true;
					}
				}
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (ulong key in base.Item.Root.StateValues.Keys)
		{
			ItemManager.Instance.DirtyStates.AddUnique((base.Item.Root, key, ItemStateEvent.OnEnter, 0f, true, false));
		}
	}
}
