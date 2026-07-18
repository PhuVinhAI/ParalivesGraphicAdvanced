using System;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "CustomModGUID")]
public class PresetItem
{
	public ulong GUID;

	[AlwaysHidden]
	public ulong CustomModGUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModelGUID;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong CharacterCreatorTag;

	[AssetInspector(AssetType.Texture)]
	public ulong ThumbnailGUID;

	public SliderValue[] Sliders;

	[SettingItemReference(typeof(Equipment), "EquipmentItems", true)]
	public UlongAndGuid[] EquipmentsToEquip;

	[SettingItemReference(typeof(Preset), "Presets", true)]
	public UlongAndGuid[] OtherPresetsToActivate;

	[SettingItemReference(typeof(Genders), "AllGenders", true)]
	public ulong ChangesGender;

	public Action ApplyPreset;

	public Action UpdatePreset;

	public ulong SwatchToApply;
}
