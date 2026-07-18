namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class LocatorTagOverride
{
	[AlwaysHidden]
	public ulong GUID;

	public ConstraintLocator OriginalLocator;

	public ConstraintLocator OverrideLocator;
}
