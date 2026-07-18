public class IsInCurrentHousehold : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold == null)
		{
			return false;
		}
		foreach (ulong character in currentHousehold.Data.Characters)
		{
			if (character == data.CharacterGUID)
			{
				return true;
			}
		}
		return false;
	}
}
