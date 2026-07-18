public class UpdateTrainTrack : ParaSystemBase
{
	public override void Update()
	{
		if (SavedGameManager.Instance.HasLoadedSavedGame && HouseholdManager.Instance.HasCurrentHousehold)
		{
			TrainTrackManager instance = TrainTrackManager.Instance;
			if (instance.IsRunning)
			{
				instance.UpdateTrainPosition();
			}
		}
	}
}
