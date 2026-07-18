using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("DecalSectionGUID", "")]
public class EquipmentDecalSectionData
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Decals), "DecalSections", true)]
	public ulong DecalSectionGUID;

	[Tooltip("In absolute pixels on the UV map, starting at 0,0 in the lower-left corner")]
	public int2 DefaultPosition;

	public float DefaultScale = 1f;

	public float DefaultRotation;

	public bool2 DefaultFlip;
}
