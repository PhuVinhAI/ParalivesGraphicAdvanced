using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CensoredEffectBoneGroup
{
	public ulong GUID;

	[TranslatedText("CensoredEffectRegion_", "")]
	public string DisplayName;

	public bool Enabled = true;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModel;

	public BonesToCover[] BonesToCoverUp;

	public Vector2 ScaleMultiplier = Vector2.one;

	public float OffsetTowardsCamera;

	[Tooltip("Example: Type the name of the root bone of the character here so that smaller characters will have a scaled down effect")]
	public string NameOfTheBoneToScaleWith;
}
