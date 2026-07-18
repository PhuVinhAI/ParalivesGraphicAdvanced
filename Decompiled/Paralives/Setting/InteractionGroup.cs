namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class InteractionGroup
{
	public ulong GUID;

	[TranslatedText("InteractionGroup_", "")]
	public string DisplayName;

	public bool DisplayNameIsSkinnable;

	public bool DisplayNameIsImpostorLotType;

	[VisibilityBasedOnBoolField("DisplayNameIsSkinnable", true)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinTagGUID;

	[Tooltip("If true, items will have an highligh effect when the mouse is over them.")]
	public bool ItemMouseOverHightlight = true;

	public InteractionGroupItem[] ChildrenInteractionAndGroups;

	public string TranslationKey => "InteractionGroup_" + DisplayName;
}
