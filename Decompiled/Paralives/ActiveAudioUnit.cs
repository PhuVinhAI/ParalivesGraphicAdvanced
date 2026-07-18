using Setting;
using UnityEngine;

public class ActiveAudioUnit
{
	public AudioUnitSolvingBranch RootBranch { get; private set; }

	public float StartTime { get; set; }

	public AudioChannel AudioChannel { get; set; }

	public int InstanceID { get; set; }

	public ItemObjectRoot Item { get; set; }

	public bool UsesItem { get; set; }

	public ulong InstanceGUID { get; set; }

	public ActiveAudioUnit(AudioUnit rootAudioUnitToPlay, Vector3 position, AudioSpatialization audioSpatialization, AudioUserActionData audioUserActionData, AudioChannel audioChannel, int instanceID, ItemObjectRoot item, ulong instanceGUID)
	{
		RootBranch = new AudioUnitSolvingBranch
		{
			AudioUnit = rootAudioUnitToPlay,
			Position = position,
			AudioSpatialization = audioSpatialization,
			UserData = audioUserActionData
		};
		StartTime = Time.unscaledTime;
		AudioChannel = audioChannel;
		InstanceID = instanceID;
		Item = item;
		UsesItem = item != null;
		InstanceGUID = instanceGUID;
	}
}
