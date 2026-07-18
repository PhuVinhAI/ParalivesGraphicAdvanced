public class RealTimePlaytimeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		float secondsPlayedTotal = SavedGameManager.Instance.CurrentSavedGame.AssetSavedGameStats.Data.SecondsPlayedTotal;
		return ComparaisonService.Compare(requirement.Rule, secondsPlayedTotal, requirement.MinutesValue);
	}
}
