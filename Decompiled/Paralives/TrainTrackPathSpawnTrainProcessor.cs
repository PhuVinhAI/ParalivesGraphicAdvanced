public class TrainTrackPathSpawnTrainProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		TrainTrackManager.Instance.SpawnTrain();
		return _normalResult;
	}
}
