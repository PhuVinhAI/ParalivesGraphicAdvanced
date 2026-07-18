namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class MeasurementUnit
{
	public ulong GUID;

	[TranslatedText("Settings_MeasurementUnit_Name_", "")]
	public string DisplayName;

	[TranslatedText("Settings_MeasurementUnit_MeasurementName_", "")]
	public string MeasurementName;

	[TranslatedText("Settings_MeasurementUnit_ShortName_", "")]
	public string ShortName;

	public float MetricMultiplier;

	public bool UseAlternateDecimalNotation;

	[VisibilityBasedOnBoolField("UseAlternateDecimalNotation", true)]
	public float AlternateDecimalNotationBase;

	[VisibilityBasedOnBoolField("UseAlternateDecimalNotation", true)]
	public string AlternateDecimalNotationName;
}
