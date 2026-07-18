namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimatedClothBone
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModel;

	public string BoneName;

	public float RotationReferenceAngle;

	public float RotationMaxAngle;

	public float RotationMaxSinSpeed;

	public float RotationMoveAttenuationSpeed;
}
