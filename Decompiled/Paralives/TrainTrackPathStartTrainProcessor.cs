public class TrainTrackPathStartTrainProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		TrainTrackManager.Instance.StartTrainMovement();
		return _normalResult;
	}
}
