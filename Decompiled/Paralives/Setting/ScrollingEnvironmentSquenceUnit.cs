namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ScrollingEnvironmentSquenceUnit
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(ScrollingEnvironment), "AllScrollingEnvironment", true)]
	public ulong ScrollingEnvironmentUnit;

	public bool OverideFliped;

	[VisibilityBasedOnBoolField("OverideFliped", true)]
	public bool Fliped;
}
