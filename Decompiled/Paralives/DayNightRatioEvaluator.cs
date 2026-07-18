public class DayNightRatioEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return ComparaisonService.Compare(requirement.Rule, ParaTime.DayNightRatio, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Value >= 1f)
		{
			return "Is Day";
		}
		if (requirement.Value <= 0f)
		{
			return "Is Night";
		}
		return "Is transitioning";
	}
}
