namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationOutcome
{
	[AlwaysHidden]
	public ulong GUID;

	[Slider(0f, 100f)]
	[Round(0)]
	public float StartTimePercentage;

	[Slider(0f, 100f)]
	[Round(0)]
	public float EndTimePercentage;

	public ActionTiming Timing;

	public Outcome Outcome;
}
