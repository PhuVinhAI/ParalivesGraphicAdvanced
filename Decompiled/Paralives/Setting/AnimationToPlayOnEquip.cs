using System;

namespace Setting;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class AnimationToPlayOnEquip
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong CharacterRequirements;

	public ContextRequirement[] Requirements;

	[AssetInspector(AssetType.Animation)]
	public ulong AnimationToPlay;
}
