namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class DeformationRangeLimiter
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModelGUID;

	public RangeLimiterReferencedDeformation[] RangeLimiterReferencedDeformations;
}
