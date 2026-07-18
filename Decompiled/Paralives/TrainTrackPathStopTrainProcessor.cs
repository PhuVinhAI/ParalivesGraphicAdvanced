public class TrainTrackPathStopTrainProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		TrainTrackManager.Instance.StopTrainMovement();
		return _normalResult;
	}
}
