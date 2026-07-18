public class TrainTrackPathSetPositionNormalizedProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		TrainTrackManager.Instance.SetNormalizedPosition(outcome.NormalizedPosition);
		return _normalResult;
	}
}
