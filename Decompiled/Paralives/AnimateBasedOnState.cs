using System.Collections.Generic;
using System.Text;
using Paralives.UIAnimations;
using UnityEngine;

public class AnimateBasedOnState : ComponentBasedOnState<AnimateStateRule, AnimateStateSubRule>
{
	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("AnimateBasedOnState:");
		if (ItemStateRules.Count <= 0)
		{
			return;
		}
		yaml.AppendLine(" ItemStateRules:");
		foreach (AnimateStateRule itemStateRule in ItemStateRules)
		{
			yaml.AppendLine("  StateGUID:" + itemStateRule.State);
			if (itemStateRule.ItemSubRules.Count <= 0)
			{
				continue;
			}
			yaml.AppendLine("  ItemStateSubRules:");
			foreach (AnimateStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				yaml.AppendLine("   TransformType:" + itemSubRule.TransformType);
				if (itemSubRule.TransformAnimationSpeed != default(Vector3))
				{
					Vector3 transformAnimationSpeed = itemSubRule.TransformAnimationSpeed;
					yaml.AppendLine("   AnimationSpeed:" + transformAnimationSpeed.ToString());
				}
				yaml.AppendLine("   InDuration:" + itemSubRule.InDuration);
				if (itemSubRule.InEaseType != AnimationEasing.EaseType.linear)
				{
					yaml.AppendLine("   InEaseType:" + itemSubRule.InEaseType);
				}
				yaml.AppendLine("   OutDuration:" + itemSubRule.OutDuration);
				if (itemSubRule.OutEaseType != AnimationEasing.EaseType.linear)
				{
					yaml.AppendLine("   OutEaseType:" + itemSubRule.OutEaseType);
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
		AnimateStateRule animateStateRule = null;
		AnimateStateSubRule animateStateSubRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  StateGUID")
			{
				animateStateRule = new AnimateStateRule();
				ItemStateRules.Add(animateStateRule);
				Put(ref animateStateRule.State);
			}
			if (!(text == "  ItemStateSubRules"))
			{
				continue;
			}
			do
			{
				i++;
				(text, base.Value) = lines[i];
				if (text == "   TransformType")
				{
					animateStateSubRule = new AnimateStateSubRule();
					animateStateSubRule.TransformType = EnumService.Parse<TransformType>(base.Value);
				}
				if (text == "   AnimationSpeed")
				{
					Put(ref animateStateSubRule.TransformAnimationSpeed);
				}
				if (text == "   InDuration")
				{
					Put(ref animateStateSubRule.InDuration);
				}
				if (text == "   InEaseType")
				{
					animateStateSubRule.InEaseType = EnumService.Parse<AnimationEasing.EaseType>(base.Value);
				}
				if (text == "   OutDuration")
				{
					Put(ref animateStateSubRule.OutDuration);
				}
				if (text == "   OutEaseType")
				{
					animateStateSubRule.OutEaseType = EnumService.Parse<AnimationEasing.EaseType>(base.Value);
				}
				if (text == "   TargetObject")
				{
					Put(ref animateStateSubRule.TargetObject);
				}
				if (text == "   StateEvent")
				{
					animateStateSubRule.StateEvent = EnumService.Parse<ItemStateEvent>(base.Value);
				}
				if (text == "   ComparaisonThreshold")
				{
					animateStateSubRule.ComparaisonThreshold = EnumService.Parse<ComparaisonOperator>(base.Value);
				}
				if (text == "   Value")
				{
					animateStateRule.ItemSubRules.Add(animateStateSubRule);
					Put(ref animateStateSubRule.Value);
				}
			}
			while (text[2] == ' ' && i < lines.Count - 1);
			i--;
		}
	}
}
