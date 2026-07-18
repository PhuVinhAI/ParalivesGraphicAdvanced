public class HouseholdHasAnyOccupationScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			if (_assetManager.GetCharacter(character).Data.Occupations.Count > 0)
			{
				return 0f;
			}
		}
		return requirement.Score;
	}
}
