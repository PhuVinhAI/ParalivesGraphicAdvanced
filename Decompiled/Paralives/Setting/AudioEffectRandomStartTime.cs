namespace Setting;

public class AudioEffectRandomStartTime
{
	[Tooltip("This value is a ratio of the overall playback duration. Set both RandomStartTimeMin and RandomStartTimeMax to the same value if you don't want a random variation")]
	[Slider(0f, 1f)]
	[Round(2)]
	public float RandomStartTimeMin;

	[Tooltip("This value is a ratio of the overall playback duration. Set both RandomStartTimeMin and RandomStartTimeMax to the same value if you don't want a random variation")]
	[Slider(0f, 1f)]
	[Round(2)]
	public float RandomStartTimeMax = 0.2f;
}
