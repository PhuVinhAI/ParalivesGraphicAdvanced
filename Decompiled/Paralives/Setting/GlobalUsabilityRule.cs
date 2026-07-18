namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class GlobalUsabilityRule
{
	[AlwaysHidden]
	public ulong GUID;

	public string DisplayName;

	public InteractionUsabilityRule Rule;
}
