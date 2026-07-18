using UnityEngine;

public class ModuloOfMinutesEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return (float)Mathf.RoundToInt(ParaTime.MinutesOfDay) % requirement.Value == 0f;
	}
}
