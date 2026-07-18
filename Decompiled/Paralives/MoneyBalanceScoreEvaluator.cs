public class MoneyBalanceScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return 0f;
		}
		return MoneyManager.Instance.Money;
	}
}
