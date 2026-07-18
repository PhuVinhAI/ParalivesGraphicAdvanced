public class ComparaisonService
{
	public static bool Compare(ComparaisonOperator comparaison, float value, float ruleValue)
	{
		switch (comparaison)
		{
		case ComparaisonOperator.LessThan:
			return value < ruleValue;
		case ComparaisonOperator.LessOrEqualThan:
			return value <= ruleValue;
		case ComparaisonOperator.GreaterThan:
			return value > ruleValue;
		case ComparaisonOperator.GreaterOrEqualThan:
			return value >= ruleValue;
		case ComparaisonOperator.Equal:
			return value == ruleValue;
		case ComparaisonOperator.InAbsoluteRange:
			if (value < ruleValue)
			{
				return value > ruleValue * -1f;
			}
			return false;
		default:
			return false;
		}
	}
}
