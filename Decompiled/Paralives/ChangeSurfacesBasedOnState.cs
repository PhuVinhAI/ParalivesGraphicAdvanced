using System.Collections.Generic;
using System.Text;
using Setting;

public class ChangeSurfacesBasedOnState : ComponentBasedOnState<ChangeSurfacesStateRule, ChangeSurfacesStateSubRule>
{
	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ChangeSurfacesBasedOnState:");
		if (ItemStateRules.Count <= 0)
		{
			return;
		}
		yaml.AppendLine(" ItemStateRules:");
		foreach (ChangeSurfacesStateRule itemStateRule in ItemStateRules)
		{
			yaml.AppendLine("  StateGUID:" + itemStateRule.State);
			if (itemStateRule.ItemSubRules.Count <= 0)
			{
				continue;
			}
			yaml.AppendLine("  ItemStateSubRules:");
			foreach (ChangeSurfacesStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				yaml.AppendLine("   Surfaces:");
				if (itemSubRule.Surfaces != null && itemSubRule.Surfaces.Count > 0)
				{
					foreach (ChangeSurfaceData surface in itemSubRule.Surfaces)
					{
						yaml.AppendLine("    Index:" + surface.Index);
						yaml.AppendLine("    Surface:" + surface.Surface);
					}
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
		ChangeSurfacesStateRule changeSurfacesStateRule = null;
		ChangeSurfacesStateSubRule changeSurfacesStateSubRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  StateGUID")
			{
				changeSurfacesStateRule = new ChangeSurfacesStateRule();
				ItemStateRules.Add(changeSurfacesStateRule);
				Put(ref changeSurfacesStateRule.State);
			}
			if (!(text == "  ItemStateSubRules"))
			{
				continue;
			}
			do
			{
				i++;
				(text, base.Value) = lines[i];
				if (text == "   Surfaces")
				{
					changeSurfacesStateSubRule = new ChangeSurfacesStateSubRule();
					ChangeSurfaceData changeSurfaceData = null;
					do
					{
						i++;
						(text, base.Value) = lines[i];
						if (text == "    Index")
						{
							changeSurfaceData = new ChangeSurfaceData();
							Put(ref changeSurfaceData.Index);
						}
						if (text == "    Surface")
						{
							Put(ref changeSurfaceData.Surface);
							changeSurfacesStateSubRule.Surfaces.Add(changeSurfaceData);
						}
					}
					while (text[3] == ' ' && i < lines.Count - 1);
					i--;
				}
				if (text == "   TargetObject")
				{
					Put(ref changeSurfacesStateSubRule.TargetObject);
				}
				if (text == "   StateEvent")
				{
					changeSurfacesStateSubRule.StateEvent = EnumService.Parse<ItemStateEvent>(base.Value);
				}
				if (text == "   ComparaisonThreshold")
				{
					changeSurfacesStateSubRule.ComparaisonThreshold = EnumService.Parse<ComparaisonOperator>(base.Value);
				}
				if (text == "   Value")
				{
					changeSurfacesStateRule.ItemSubRules.Add(changeSurfacesStateSubRule);
					Put(ref changeSurfacesStateSubRule.Value);
				}
				if (text == "   Skinnable")
				{
					Put(ref changeSurfacesStateSubRule.Skinnable);
				}
				if (changeSurfacesStateSubRule.Skinnable && text == "    SkinTagGUID")
				{
					Put(ref changeSurfacesStateSubRule.SkinTagGUID);
				}
			}
			while (text[2] == ' ' && i < lines.Count - 1);
			i--;
		}
	}

	public override void ProcessSkinProperty(SkinProperty property)
	{
		bool flag = false;
		foreach (ChangeSurfacesStateRule itemStateRule in ItemStateRules)
		{
			foreach (ChangeSurfacesStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				if (itemSubRule.Skinnable && itemSubRule.SkinTagGUID == property.Tag && property.Surfaces != null && property.Surfaces.Count > 0)
				{
					List<ChangeSurfaceData> list = new List<ChangeSurfaceData>();
					for (int i = 0; i < property.Surfaces.Count; i++)
					{
						list.Add(new ChangeSurfaceData
						{
							Index = i,
							Surface = property.Surfaces[i].Surface
						});
					}
					itemSubRule.Surfaces = list;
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
			ItemManager.Instance.DirtyStates.AddUnique((base.Item.Root, key, ItemStateEvent.OnEnter, 0f, true, false));
		}
	}
}
