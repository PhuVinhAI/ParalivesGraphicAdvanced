using System.Collections.Generic;
using System.Text;
using Setting;

public class ChangeMeshBasedOnState : ComponentBasedOnState<ChangeMeshStateRule, ChangeMeshStateSubRule>
{
	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ChangeMeshBasedOnState:");
		if (ItemStateRules.Count <= 0)
		{
			return;
		}
		yaml.AppendLine(" ItemStateRules:");
		foreach (ChangeMeshStateRule itemStateRule in ItemStateRules)
		{
			yaml.AppendLine("  StateGUID:" + itemStateRule.State);
			if (itemStateRule.ItemSubRules.Count <= 0)
			{
				continue;
			}
			yaml.AppendLine("  ItemStateSubRules:");
			foreach (ChangeMeshStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				yaml.AppendLine("   AssetMesh:" + itemSubRule.AssetMesh);
				if (itemSubRule.DoNotRefreshPathfinding)
				{
					yaml.AppendLine("   DoNotRefreshPathfinding:" + itemSubRule.DoNotRefreshPathfinding);
				}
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
		ChangeMeshStateRule changeMeshStateRule = null;
		ChangeMeshStateSubRule changeMeshStateSubRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  StateGUID")
			{
				if (changeMeshStateRule != null)
				{
					ItemStateRules.Add(changeMeshStateRule);
				}
				changeMeshStateRule = new ChangeMeshStateRule();
				Put(ref changeMeshStateRule.State);
			}
			if (!(text == "  ItemStateSubRules"))
			{
				continue;
			}
			do
			{
				i++;
				(text, base.Value) = lines[i];
				if (text == "   AssetMesh")
				{
					changeMeshStateSubRule = new ChangeMeshStateSubRule();
					Put(ref changeMeshStateSubRule.AssetMesh);
				}
				if (text == "   DoNotRefreshPathfinding")
				{
					changeMeshStateSubRule.DoNotRefreshPathfinding = true;
				}
				if (text == "   TargetObject")
				{
					Put(ref changeMeshStateSubRule.TargetObject);
				}
				if (text == "   StateEvent")
				{
					changeMeshStateSubRule.StateEvent = EnumService.Parse<ItemStateEvent>(base.Value);
				}
				if (text == "   ComparaisonThreshold")
				{
					changeMeshStateSubRule.ComparaisonThreshold = EnumService.Parse<ComparaisonOperator>(base.Value);
				}
				if (text == "   Value")
				{
					changeMeshStateRule.ItemSubRules.Add(changeMeshStateSubRule);
					Put(ref changeMeshStateSubRule.Value);
				}
				if (text == "   Skinnable")
				{
					Put(ref changeMeshStateSubRule.Skinnable);
				}
				if (changeMeshStateSubRule.Skinnable && text == "    SkinTagGUID")
				{
					Put(ref changeMeshStateSubRule.SkinTagGUID);
				}
			}
			while (text[2] == ' ' && i < lines.Count - 1);
			i--;
		}
		ItemStateRules.Add(changeMeshStateRule);
	}

	public override void ProcessSkinProperty(SkinProperty property)
	{
		bool flag = false;
		foreach (ChangeMeshStateRule itemStateRule in ItemStateRules)
		{
			foreach (ChangeMeshStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				if (!itemSubRule.Skinnable || itemSubRule.SkinTagGUID != property.Tag)
				{
					continue;
				}
				if (property.SkinnedSteps != null && property.SkinnedSteps.Length != 0)
				{
					if ((float)property.SkinnedSteps.Length > itemSubRule.Value && property.SkinnedSteps[(int)itemSubRule.Value].Mesh != 0L)
					{
						itemSubRule.AssetMesh = property.SkinnedSteps[(int)itemSubRule.Value].Mesh;
						flag = true;
					}
				}
				else if (property.Mesh != 0L)
				{
					itemSubRule.AssetMesh = property.Mesh;
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (ulong key in base.Item.Root.StateValues.Keys)
		{
			ItemManager.Instance.DirtyStates.AddUnique((base.Item.Root, key, ItemStateEvent.OnEnter, 0f, true, true));
		}
	}
}
