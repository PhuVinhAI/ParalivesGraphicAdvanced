public class NumberOfChildrenInHouseholdScoreMultiplierEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		int num = 0;
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
			{
				if (_assetManager.GetCharacter(character).Data.Age < 18f)
				{
					num++;
				}
			}
		}
		return (float)num * requirement.Score;
	}
}
