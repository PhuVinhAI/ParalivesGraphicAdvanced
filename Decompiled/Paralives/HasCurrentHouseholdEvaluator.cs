public class HasCurrentHouseholdEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return HouseholdManager.Instance.HasCurrentHousehold;
	}
}
