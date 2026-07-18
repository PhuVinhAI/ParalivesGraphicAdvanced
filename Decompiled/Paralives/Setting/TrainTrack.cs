namespace Setting;

public class TrainTrack : SettingBase
{
	public float TrackPointsPerMeters = 2f;

	public float TrainSpeedInMeters = 1f;

	[SettingItemReference(typeof(Items), "AllItems", true)]
	public UlongAndGuid[] TrainItems;

	public float TrainSlowDownDistance = 5f;

	public float TrainWaitTimeAtStation = 5f;
}
