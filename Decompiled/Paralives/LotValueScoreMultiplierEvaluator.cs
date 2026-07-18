public class LotValueScoreMultiplierEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		return (float)LotManager.Instance.GetLotValue(data.LotGUID) * requirement.Score;
	}
}
