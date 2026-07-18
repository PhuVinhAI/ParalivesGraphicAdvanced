namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("Posture", "")]
public class PostureScoring
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Actions), "AllPostures", true)]
	public ulong Posture;

	public float Score;
}
