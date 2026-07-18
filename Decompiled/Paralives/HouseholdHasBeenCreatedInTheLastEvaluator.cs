public class HouseholdHasBeenCreatedInTheLastEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetHousehold assetHousehold = (AssetHousehold)AssetManager.Instance.GetAsset(data.HouseholdGUID);
		if (assetHousehold == null)
		{
			return false;
		}
		return ParaTime.TotalMinutes <= assetHousehold.Data.TimestampCreated + requirement.TimePeriodSinceInMinutes;
	}
}
