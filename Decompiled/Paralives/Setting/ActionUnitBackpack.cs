namespace Setting;

[ArrayItemNameBasedOnGUIDField("ActionUnit", "")]
[ClassGUID("GUID", "DisplayName", "")]
public class ActionUnitBackpack
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong ActionUnit;
}
