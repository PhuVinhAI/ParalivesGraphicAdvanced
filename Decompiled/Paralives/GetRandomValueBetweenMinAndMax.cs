using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GetRandomValueBetweenMinAndMax : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (requirement.RandomSeedType != PickSeedType.PureRandom)
		{
			Random.InitState(_assetManager.GetCharacter(data.CharacterGUID).Data.GetRandomSeed(requirement.RandomSeedType));
		}
		float num = requirement.RandomValueMin;
		float num2 = requirement.RandomValueMax;
		if (requirement.RandomValueMinIsDynamic)
		{
			num = ContextEvaluationManager.Instance.EvaluateFloat(requirement.RandomValueMinDynamicRequirement, data);
		}
		if (requirement.RandomValueMaxIsDynamic)
		{
			num2 = ContextEvaluationManager.Instance.EvaluateFloat(requirement.RandomValueMaxDynamicRequirement, data);
		}
		float num3 = Random.Range(num, num2);
		if (requirement.RandomValueWeighted)
		{
			List<float> list = new List<float>();
			for (float num4 = num; num4 <= num2; num4 += 1f)
			{
				for (float num5 = num2 - num4 + num; num5 >= num; num5 -= 1f)
				{
					list.Add(num4);
				}
			}
			num3 = list[Random.Range(0, list.Count)];
		}
		Random.InitState(ParaTime.DateTimeNowTicks);
		if (requirement.RoundToInt)
		{
			num3 = Mathf.RoundToInt(num3);
		}
		return num3;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return base.GetControlPanelDisplayName(requirement);
	}
}
