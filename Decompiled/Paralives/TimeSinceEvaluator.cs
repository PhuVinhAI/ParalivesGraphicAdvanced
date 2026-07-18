public class TimeSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		float value = ParaTime.TotalMinutes - data.TimeSince;
		return ComparaisonService.Compare(requirement.Rule, value, requirement.MinutesValue);
	}

	public override (bool, float) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		float num = ParaTime.TotalMinutes - data.TimeSince;
		return (ComparaisonService.Compare(requirement.Rule, num, requirement.MinutesValue), num / requirement.MinutesValue);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Time Since (event) is {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.MinutesValue)}";
	}
}
