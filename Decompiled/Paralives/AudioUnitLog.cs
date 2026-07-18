using System.Collections.Generic;

public class AudioUnitLog
{
	public int InstanceID;

	public ulong AudioUnitGUID;

	public float StartTime;

	public float EndTime;

	public List<AudioSoundLog> Sounds = new List<AudioSoundLog>();
}
