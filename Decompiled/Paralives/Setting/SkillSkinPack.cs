namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SkillSkinPack
{
	public ulong GUID;

	public string DisplayName;

	public ContextRequirement[] Requirements;

	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public UlongAndGuid[] SkinList;
}
