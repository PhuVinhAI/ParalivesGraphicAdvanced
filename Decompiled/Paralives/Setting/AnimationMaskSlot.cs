using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationMaskSlot
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModel;

	public EnumAndGuid<AvatarMaskBodyPart>[] AvatarMaskBodyParts;

	public AnimationMaskBone[] AnimationMaskBones;
}
