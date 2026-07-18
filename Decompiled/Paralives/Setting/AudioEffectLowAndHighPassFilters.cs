namespace Setting;

public class AudioEffectLowAndHighPassFilters
{
	[Slider(10f, 22000f)]
	[Round(1)]
	public float LowPassCutoffFrenquency = 22000f;

	[Slider(1f, 10f)]
	[Round(2)]
	public float LowPassResonanceQ = 1f;

	[Slider(10f, 22000f)]
	[Round(1)]
	public float HighPassCutoffFrenquency = 10f;

	[Slider(1f, 10f)]
	[Round(2)]
	public float HighPassResonanceQ = 1f;
}
