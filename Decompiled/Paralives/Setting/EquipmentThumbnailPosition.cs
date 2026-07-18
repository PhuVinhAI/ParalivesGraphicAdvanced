using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class EquipmentThumbnailPosition
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] SectionTags;

	public float3 LocalPosition;

	public float3 LocalEulerAngle;
}
