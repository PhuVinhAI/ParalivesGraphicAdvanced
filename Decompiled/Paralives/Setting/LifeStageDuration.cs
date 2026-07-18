namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class LifeStageDuration
{
	public ulong GUID;

	[TranslatedText("LifeStageDuration_", "")]
	public string DisplayName;

	public float StageDurationInMinutesMultiplier;
}
