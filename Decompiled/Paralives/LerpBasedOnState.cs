using System.Collections.Generic;
using System.Text;
using Paralives.UIAnimations;
using UnityEngine;

public class LerpBasedOnState : ComponentBasedOnState<LerpStateRule, LerpStateSubRule>
{
	private void Start()
	{
		RefreshDefaultPosition();
	}

	public void RefreshDefaultPosition()
	{
		foreach (LerpStateRule itemStateRule in ItemStateRules)
		{
			foreach (LerpStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				ItemObjectRoot root = base.Item.Root;
				ItemCubeTransform cubeTransform = root.CubeTransform;
				ItemObject[] componentsInChildren = root.transform.GetComponentsInChildren<ItemObject>();
				foreach (ItemObject itemObject in componentsInChildren)
				{
					if (itemObject.GUID == itemSubRule.TargetObject)
					{
						cubeTransform = itemObject.CubeTransform;
					}
				}
				if (!(cubeTransform == null))
				{
					switch (itemSubRule.TransformType)
					{
					case TransformType.Position:
						itemSubRule.DefaultTransform = cubeTransform.LocalPosition;
						break;
					case TransformType.Rotation:
						itemSubRule.DefaultTransform = cubeTransform.LocalRotation;
						break;
					case TransformType.Scale:
						itemSubRule.DefaultTransform = cubeTransform.LocalScale;
						break;
					}
				}
			}
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("LerpBasedOnState:");
		if (ItemStateRules.Count <= 0)
		{
			return;
		}
		yaml.AppendLine(" ItemStateRules:");
		foreach (LerpStateRule itemStateRule in ItemStateRules)
		{
			yaml.AppendLine("  StateGUID:" + itemStateRule.State);
			if (itemStateRule.ItemSubRules.Count <= 0)
			{
				continue;
			}
			yaml.AppendLine("  ItemStateSubRules:");
			foreach (LerpStateSubRule itemSubRule in itemStateRule.ItemSubRules)
			{
				yaml.AppendLine("   TransformType:" + itemSubRule.TransformType);
				if (itemSubRule.TargetTransform != default(Vector3))
				{
					yaml.AppendLine("   TargetTransform:" + itemSubRule.TargetTransform.ToString("F4"));
				}
				if (itemSubRule.DisableOnDefault)
				{
					yaml.AppendLine("   DisableOnDefault:" + itemSubRule.DisableOnDefault);
				}
				if (itemSubRule.UseAsInterval)
				{
					yaml.AppendLine("   UseAsInterval:" + itemSubRule.UseAsInterval);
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
				if (itemSubRule.DefaultTransform != default(Vector3))
				{
					yaml.AppendLine("   DefaultTransform:" + itemSubRule.DefaultTransform.ToString("F4"));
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
		LerpStateRule lerpStateRule = null;
		LerpStateSubRule lerpStateSubRule = null;
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == "  StateGUID")
			{
				lerpStateRule = new LerpStateRule();
				ItemStateRules.Add(lerpStateRule);
				Put(ref lerpStateRule.State);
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
					lerpStateSubRule = new LerpStateSubRule();
					lerpStateSubRule.TransformType = EnumService.Parse<TransformType>(base.Value);
				}
				if (text == "   TargetTransform")
				{
					Put(ref lerpStateSubRule.TargetTransform);
				}
				if (text == "   DisableOnDefault")
				{
					Put(ref lerpStateSubRule.DisableOnDefault);
				}
				if (text == "   UseAsInterval")
				{
					Put(ref lerpStateSubRule.UseAsInterval);
				}
				if (text == "   InDuration")
				{
					Put(ref lerpStateSubRule.InDuration);
				}
				if (text == "   InEaseType")
				{
					lerpStateSubRule.InEaseType = EnumService.Parse<AnimationEasing.EaseType>(base.Value);
				}
				if (text == "   OutDuration")
				{
					Put(ref lerpStateSubRule.OutDuration);
				}
				if (text == "   OutEaseType")
				{
					lerpStateSubRule.OutEaseType = EnumService.Parse<AnimationEasing.EaseType>(base.Value);
				}
				if (text == "   DefaultTransform")
				{
					lerpStateSubRule.DefaultTransform = AssetPrefabUtils.Parse<Vector3>(base.Value);
				}
				if (text == "   TargetObject")
				{
					Put(ref lerpStateSubRule.TargetObject);
				}
				if (text == "   StateEvent")
				{
					lerpStateSubRule.StateEvent = EnumService.Parse<ItemStateEvent>(base.Value);
				}
				if (text == "   ComparaisonThreshold")
				{
					lerpStateSubRule.ComparaisonThreshold = EnumService.Parse<ComparaisonOperator>(base.Value);
				}
				if (text == "   Value")
				{
					lerpStateRule.ItemSubRules.Add(lerpStateSubRule);
					Put(ref lerpStateSubRule.Value);
				}
			}
			while (text[2] == ' ' && i < lines.Count - 1);
			i--;
		}
	}
}
