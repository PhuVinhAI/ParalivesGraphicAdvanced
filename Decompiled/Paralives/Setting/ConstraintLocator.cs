using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ConstraintLocator
{
	[AlwaysHidden]
	public ulong GUID;

	public ConstraintLocatorType Type;

	[VisibilityBasedOnEnumField("Type", new int[] { 1 }, false, false)]
	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	public ulong CharacterLocatorGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 0 }, false, false)]
	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	public ulong ItemLocatorGUID;

	[VisibilityBasedOnEnumField("Type", new int[] { 2 }, false, false)]
	public string ConstraintName;

	[VisibilityBasedOnEnumField("Type", new int[] { 4 }, false, false)]
	public float3 Position;

	[VisibilityBasedOnEnumField("Type", new int[] { 4 }, false, false)]
	public float3 Rotation;

	public ulong GetCharacterOrItemLocatorGUID()
	{
		if (Type == ConstraintLocatorType.ItemLocatorGUID)
		{
			return ItemLocatorGUID;
		}
		if (Type == ConstraintLocatorType.CharacterLocatorGUID)
		{
			return CharacterLocatorGUID;
		}
		return 0uL;
	}
}
