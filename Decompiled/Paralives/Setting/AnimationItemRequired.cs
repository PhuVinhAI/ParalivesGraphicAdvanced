using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnFieldNameValue("CatalogueSource", true)]
public class AnimationItemRequired
{
	[AlwaysHidden]
	public ulong GUID;

	[Slider(0f, 100f)]
	[Round(0)]
	public float TimeRequiredStart;

	[Slider(0f, 100f)]
	[Round(0)]
	public float TimeRequiredEnd = 100f;

	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	public ulong BodyLocatorGUID;

	public bool ScaleItemToFitCharacterHeight;

	public AnimationItemCatalogueSource CatalogueSource;

	[VisibilityBasedOnEnumField("CatalogueSource", 0, false, false)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemCatalogueGUID;

	public bool TakeSwatchFromUsedItem;

	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	public ulong SkinToInjectItem;

	public Vector3 OffsetTowardCharacterRotation = Vector3.zero;

	public Vector3 AngleOffset;
}
