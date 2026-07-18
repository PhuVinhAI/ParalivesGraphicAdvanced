namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class NotificationLocalizationParameter
{
	[AlwaysHidden]
	public ulong GUID;

	public NotificationLocalizationProperty Property;

	[VisibilityBasedOnEnumField("Property", new int[] { 0, 1, 5, 4 }, false, false)]
	public int CharacterIndex;
}
