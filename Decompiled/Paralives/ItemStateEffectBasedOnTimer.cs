using System.Collections.Generic;
using System.Text;
using Setting;

public class ItemStateEffectBasedOnTimer : ItemObjectComponent
{
	public ItemTimerStateEffectRule ItemEffectOnStateRule = new ItemTimerStateEffectRule();

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemStateEffectBasedOnTimer:");
		yaml.AppendLine("  Timer:" + ItemEffectOnStateRule.Timer);
		if (ItemEffectOnStateRule.Reset)
		{
			yaml.AppendLine("  Reset:" + ItemEffectOnStateRule.Reset);
		}
		if (ItemEffectOnStateRule.Reset)
		{
			yaml.AppendLine("  EndValue:" + ItemEffectOnStateRule.EndValue);
		}
		if (ItemEffectOnStateRule.Reset)
		{
			yaml.AppendLine("  RemoveOnEndValue:" + ItemEffectOnStateRule.RemoveOnEndValue);
		}
		yaml.AppendLine("  Timer:" + ItemEffectOnStateRule.Timer);
		yaml.AppendLine("  StateGUID:" + ItemEffectOnStateRule.State);
		yaml.AppendLine("  StateEffect:" + ItemEffectOnStateRule.StateEffect);
		yaml.AppendLine("  Value:" + ItemEffectOnStateRule.Value);
		if (Skinnable)
		{
			yaml.AppendLine(" Skinnable:" + Skinnable);
			if (SkinTagGUID != 0L)
			{
				yaml.AppendLine("  SkinTagGUID: " + SkinTagGUID);
			}
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  Timer")
			{
				Put(ref ItemEffectOnStateRule.Timer);
			}
			if (text == "  Reset")
			{
				Put(ref ItemEffectOnStateRule.Reset);
			}
			if (text == "  EndValue")
			{
				Put(ref ItemEffectOnStateRule.EndValue);
			}
			if (text == "  RemoveOnEndValue")
			{
				Put(ref ItemEffectOnStateRule.RemoveOnEndValue);
			}
			if (text == "  StateGUID")
			{
				Put(ref ItemEffectOnStateRule.State);
			}
			if (text == "  StateEffect")
			{
				ItemEffectOnStateRule.StateEffect = EnumService.Parse<StateRuleEffect>(base.Value);
			}
			if (text == "  Value")
			{
				Put(ref ItemEffectOnStateRule.Value);
			}
			if (text == " Skinnable")
			{
				Put(ref Skinnable);
			}
			if (Skinnable && text == "  SkinTagGUID")
			{
				Put(ref SkinTagGUID);
			}
		}
	}

	public override void ProcessSkinProperty(SkinProperty property)
	{
		if (Skinnable && SkinTagGUID == property.Tag && property.FloatValue != 0f)
		{
			base.Item.Root.Timer = property.FloatValue;
		}
	}
}
