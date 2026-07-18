using System.Collections.Generic;
using System.Text;
using Setting;

public class PlayAudioBasedOnState : ComponentBasedOnState<PlayAudioStateRule, PlayAudioStateSubRule>
{
	public Dictionary<ulong, ulong> AudiosPlaying { get; set; } = new Dictionary<ulong, ulong>();

	public Dictionary<ulong, ItemAudioTimerData> AudiosWithTimer { get; set; } = new Dictionary<ulong, ItemAudioTimerData>();

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("PlayAudioBasedOnState:");
		if (ItemStateRules.Count <= 0)
		{
			return;
		}
		yaml.AppendLine(" ItemStateRules:");
		foreach (PlayAudioStateRule itemStateRule in ItemStateRules)
		{
			yaml.AppendLine("  StateGUID:" + itemStateRule.State);
			if (itemStateRule.ItemSubRules.Count <= 0)
			{
				continue;
			}
			yaml.AppendLine("  ItemStateSubRules:");
			foreach (PlayAudioStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				yaml.AppendLine("   AudioToPlay:" + itemSubRule.AudioToPlay);
				if (itemSubRule.Delay != 0f)
				{
					yaml.AppendLine("   Delay:" + itemSubRule.Delay);
				}
				if (itemSubRule.TargetObject != 0L)
				{
					yaml.AppendLine("   TargetObject:" + itemSubRule.TargetObject);
				}
				if (itemSubRule.StateEvent != ItemStateEvent.OnEnter)
				{
					yaml.AppendLine("   StateEvent:" + itemSubRule.StateEvent);
				}
				if (itemSubRule.ComparaisonThreshold != ComparaisonOperator.LessThan)
				{
					yaml.AppendLine("   ComparaisonThreshold:" + itemSubRule.ComparaisonThreshold);
				}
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
		PlayAudioStateRule playAudioStateRule = null;
		PlayAudioStateSubRule playAudioStateSubRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  StateGUID")
			{
				playAudioStateRule = new PlayAudioStateRule();
				ItemStateRules.Add(playAudioStateRule);
				Put(ref playAudioStateRule.State);
			}
			if (!(text == "  ItemStateSubRules"))
			{
				continue;
			}
			do
			{
				i++;
				(text, base.Value) = lines[i];
				if (text == "   AudioToPlay")
				{
					playAudioStateSubRule = new PlayAudioStateSubRule();
					Put(ref playAudioStateSubRule.AudioToPlay);
				}
				if (text == "   Delay")
				{
					Put(ref playAudioStateSubRule.Delay);
				}
				if (text == "   TargetObject")
				{
					Put(ref playAudioStateSubRule.TargetObject);
				}
				if (text == "   StateEvent")
				{
					playAudioStateSubRule.StateEvent = EnumService.Parse<ItemStateEvent>(base.Value);
				}
				if (text == "   ComparaisonThreshold")
				{
					playAudioStateSubRule.ComparaisonThreshold = EnumService.Parse<ComparaisonOperator>(base.Value);
				}
				if (text == "   Value")
				{
					playAudioStateRule.ItemSubRules.Add(playAudioStateSubRule);
					Put(ref playAudioStateSubRule.Value);
				}
				if (text == "   Skinnable")
				{
					Put(ref playAudioStateSubRule.Skinnable);
				}
				if (playAudioStateSubRule.Skinnable && text == "    SkinTagGUID")
				{
					Put(ref playAudioStateSubRule.SkinTagGUID);
				}
			}
			while (text[2] == ' ' && i < lines.Count - 1);
			i--;
		}
	}

	public override void ProcessSkinProperty(SkinProperty property)
	{
		bool flag = false;
		foreach (PlayAudioStateRule itemStateRule in ItemStateRules)
		{
			foreach (PlayAudioStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				if (!itemSubRule.Skinnable || itemSubRule.SkinTagGUID != property.Tag)
				{
					continue;
				}
				if (property.SkinnedSteps != null)
				{
					if ((float)property.SkinnedSteps.Length > itemSubRule.Value && property.SkinnedSteps[(int)itemSubRule.Value].AudioToPlay != 0L)
					{
						itemSubRule.AudioToPlay = property.SkinnedSteps[(int)itemSubRule.Value].AudioToPlay;
						flag = true;
					}
				}
				else
				{
					itemSubRule.AudioToPlay = property.AudioToPlay;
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
			ItemManager.Instance.DirtyStates.AddUnique((base.Item.Root, key, ItemStateEvent.OnEnter, 0f, false, false));
		}
	}
}
