using UnityEngine;

namespace Setting;

public class CharacterCreatorCamera : SettingBase
{
	public CharacterCreatorCameraItem[] Items;

	public CharacterCreatorCameraItem DefaultCharacterCreatorCamera;

	[Header("Character rotation")]
	public float MouseRotateSpeed;

	public float DefaultYAngleAroundCharacter;

	public float MaxMouseRotateSpeed;

	[Header("Character is dizzy after too much rotation")]
	public float MinAngleTriggeringDizziness;

	public float TimeTriggeringDizziness;

	public float MinAngleTriggeringSpin;

	public float TimeTriggeringSpin;

	public float ThresholdSpeedForSpinning;

	[Header("Depth of field")]
	public float CloseFocusDistance;

	public float FarFocusDistance;

	public float CloseFocalLength;

	public float FarFocalLength;

	[Header("Height chart")]
	[SettingItemReference(typeof(BodySliders), "AllSliders", true)]
	public ulong HeightSliderGUID;

	public float HeightChartOffsetFromCharacter;

	public float HeightChartMaxHeight;

	public float HeightChartTextureRealHeight;

	public float HeightChartTextureWidth;

	public float HeightChartGraduationStep;

	public bool HeightChartGraduationStepTextVisible;

	public float HeightBoneOffsetFromHead;

	public Color HeightChartCurrentCharacterColor;

	public Color HeightChartHouseholdCharactersColor;

	public float HeightChartSpaceBetweenHeights;

	[Header("Lighting in the Character Creator")]
	public bool ForceTimeOfDayInTheCharacterCreator;

	[VisibilityBasedOnBoolField("ForceTimeOfDayInTheCharacterCreator", true)]
	[Minutes(false)]
	public float TimeOfDayInMinutes;

	public CharacterCreatorCameraItem GetCameraSettingsByModelID(ulong characterModelGUID)
	{
		CharacterCreatorCameraItem[] items = Items;
		foreach (CharacterCreatorCameraItem characterCreatorCameraItem in items)
		{
			if (characterCreatorCameraItem.CharacterModelGUID == characterModelGUID)
			{
				return characterCreatorCameraItem;
			}
		}
		return DefaultCharacterCreatorCamera;
	}

	public void AutozoomCharacterCreatorCamera(int playerIndex, ulong zoomRangeGUID, bool isCloseZoom)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		HybridCamera hybridCamera = hybridPlayer.HybridCamera;
		ulong currentCharacterModelGUID = AssetManager.Instance.GetCharacter(hybridPlayer.Player.GetSelectedCharacterGUID()).Data.CurrentCharacterModelGUID;
		CharacterCreatorCameraItem cameraSettingsByModelID = Settings.Get<CharacterCreatorCamera>().GetCameraSettingsByModelID(currentCharacterModelGUID);
		HybridCameraCharacterCreator characterCreatorCamera = hybridCamera.CharacterCreatorCamera;
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		float num = (characterCreatorCamera.CurrentDistance - cameraSettingsByModelID.CloseZoomDistance) / (cameraSettingsByModelID.FarZoomDistance - cameraSettingsByModelID.CloseZoomDistance);
		ZoomRange zoomRangeByGUID = characterCreatorTags.GetZoomRangeByGUID(zoomRangeGUID);
		if (zoomRangeByGUID != null && (num > zoomRangeByGUID.MaxZoomLevel || num < zoomRangeByGUID.MinZoomLevel))
		{
			if (isCloseZoom)
			{
				characterCreatorCamera.TargetDistance = cameraSettingsByModelID.CloseZoomDistance;
			}
			else
			{
				characterCreatorCamera.TargetDistance = cameraSettingsByModelID.FarZoomDistance;
			}
		}
	}

	public (bool editsInPlace, Vector3 specialLotPosition, float overridesAngle) GetEditInPlaceInfo(CharacterCreatorCameraItem cameraSetting)
	{
		if (LotManager.Instance.CurrentSpecialLot != null)
		{
			SpecialLots specialLots = Settings.Get<SpecialLots>();
			SpecialLot currentSpecialLotData = LotManager.Instance.GetCurrentSpecialLotData();
			if (currentSpecialLotData.OverridesEditInPlace)
			{
				return (editsInPlace: true, specialLotPosition: specialLots.LotPosition + currentSpecialLotData.CharacterEditionPositionOffset, overridesAngle: currentSpecialLotData.CharacterEditionAngle);
			}
		}
		return (editsInPlace: cameraSetting.EditCharacterInPlace, specialLotPosition: Vector3.zero, overridesAngle: DefaultYAngleAroundCharacter);
	}
}
