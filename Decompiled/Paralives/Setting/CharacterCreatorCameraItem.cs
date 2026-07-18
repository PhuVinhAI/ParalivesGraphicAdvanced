using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("CharacterModelGUID", "")]
public class CharacterCreatorCameraItem
{
	public ulong GUID;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModelGUID;

	public bool EditCharacterInPlace;

	[SettingItemReference(typeof(SpecialLots), "Lots", true)]
	public ulong EditionSpecialLot;

	[Header("Far")]
	public float FarXAngle;

	public float FarZoomDistance;

	public float FarHeight;

	public float FarFieldOfView = 60f;

	[Header("Close")]
	public float CloseXAngle;

	public float CloseZoomDistance;

	public float CloseBoneOffset;

	public float CloseFieldOfView = 60f;

	[Header("Zoom Input")]
	public float ZoomSpeed;

	public float ZoomDampTimeInSeconds;

	[Slider(0f, 1f)]
	[Round(2)]
	public float ZoomRatioThresholdForMouseFollow;
}
