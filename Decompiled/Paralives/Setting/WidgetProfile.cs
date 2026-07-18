namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class WidgetProfile
{
	public ulong GUID;

	public bool IsVisible = true;

	public WidgetVisualData[] WidgetVisuals;
}
