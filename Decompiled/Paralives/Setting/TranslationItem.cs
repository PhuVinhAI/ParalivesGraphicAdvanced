namespace Setting;

[ClassGUID("GUID", "Key", "")]
public class TranslationItem
{
	public ulong GUID;

	public string Key;

	public string Value;

	public string InfoForTranslators;

	[AlwaysHidden]
	public string OriginalValue;

	public bool DoNotTranslate;

	public LocalizationState LocalizationState;
}
