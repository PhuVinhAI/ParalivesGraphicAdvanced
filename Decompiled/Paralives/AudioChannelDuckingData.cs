using System.Collections.Generic;

public class AudioChannelDuckingData
{
	public float CurrentDuckingVolumeChange;

	public List<(ulong uniqueSourceID, int frameIndexWhenPushed, float volumeChange)> DuckingSources = new List<(ulong, int, float)>();
}
