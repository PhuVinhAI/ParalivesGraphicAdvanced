public class DayOfWeekEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return ComparaisonService.Compare(requirement.Rule, ParaTime.DayOfWeek, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Day of week {requirement.Rule} {TranslationManager.Get($"DayOfWeek_{requirement.Value}")}";
	}
}
