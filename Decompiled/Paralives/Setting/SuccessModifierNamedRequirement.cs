namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SuccessModifierNamedRequirement
{
	public ulong GUID;

	[TranslatedText("SuccessModifier_", "")]
	public string DisplayName;

	public ContextRequirement Requirement;
}
