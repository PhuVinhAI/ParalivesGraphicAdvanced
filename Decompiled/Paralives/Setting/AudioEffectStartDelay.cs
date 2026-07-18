namespace Setting;

public class AudioEffectStartDelay
{
	[Tooltip("Set both RandomDelayMin and RandomDelayMax to the same value if you don't want a random variation for the delay")]
	public float RandomDelayMin;

	[Tooltip("Set both RandomDelayMin and RandomDelayMax to the same value if you don't want a random variation for the delay")]
	public float RandomDelayMax = 1f;
}
