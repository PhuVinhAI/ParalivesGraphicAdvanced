using System;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PresetResetter
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong CharacterCreatorTag;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModel;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public UlongAndGuid[] SlidersToReset;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] TagsOfEquipmentsToUnequip;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] TagsToIgnore;

	public Action CreateNewPresetFromSelectedCharacter;

	public Action ApplyReset;

	public void CallbackNewPresetName(int field, string name)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID());
		PresetManager.Instance.CreateNewPresetFromResetter(this, character, name);
	}
}
