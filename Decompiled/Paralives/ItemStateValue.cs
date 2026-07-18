using System;
using Setting;

[Serializable]
[ArrayItemNameBasedOnGUIDField("State", "")]
[ClassGUID("GUID", "DisplayName", "")]
public class ItemStateValue
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong State;

	public float DefaultValue;
}
