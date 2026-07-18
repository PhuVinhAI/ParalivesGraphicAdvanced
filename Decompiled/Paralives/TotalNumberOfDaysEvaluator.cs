using UnityEngine;

public class TotalNumberOfDaysEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return ComparaisonService.Compare(requirement.Rule, Mathf.FloorToInt(ParaTime.GetTotalDayIndex(ParaTime.TotalMinutes)), requirement.Value);
	}
}
