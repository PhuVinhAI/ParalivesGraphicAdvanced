namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CollectibleCategory
{
	public ulong GUID;

	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationCollected;
}
