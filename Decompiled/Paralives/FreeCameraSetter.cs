using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class FreeCameraSetter : SetterBase
{
	public ParaAnimationCurveSetter SpeedToDistanceAttenuationCurve
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("SpeedToDistanceAttenuationCurve", typeof(ParaAnimationCurve), -1, 0uL));
			return new ParaAnimationCurveSetter
			{
				Setter = this
			};
		}
	}

	public ParaAnimationCurveSetter MinLookAngleByDistance
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("MinLookAngleByDistance", typeof(ParaAnimationCurve), -1, 0uL));
			return new ParaAnimationCurveSetter
			{
				Setter = this
			};
		}
	}

	public FreeCameraSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<FreeCamera>();
		Type = typeof(FreeCamera);
	}

	public void SetLookTargetHeightInGame(float lookTargetHeightInGame)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LookTargetHeightInGame", typeof(float), -1, 0uL));
		SetFieldValue(lookTargetHeightInGame);
	}

	public void SetLookTargetYPositionChangeLerpSpeed(float lookTargetYPositionChangeLerpSpeed)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LookTargetYPositionChangeLerpSpeed", typeof(float), -1, 0uL));
		SetFieldValue(lookTargetYPositionChangeLerpSpeed);
	}

	public void SetMinZoomDistance(float minZoomDistance)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MinZoomDistance", typeof(float), -1, 0uL));
		SetFieldValue(minZoomDistance);
	}

	public void SetMaxZoomDistance(float maxZoomDistance)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaxZoomDistance", typeof(float), -1, 0uL));
		SetFieldValue(maxZoomDistance);
	}

	public void SetKeyboardRotateSpeed(float keyboardRotateSpeed)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("KeyboardRotateSpeed", typeof(float), -1, 0uL));
		SetFieldValue(keyboardRotateSpeed);
	}

	public void SetMouseRotateSpeed(Vector2 mouseRotateSpeed)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MouseRotateSpeed", typeof(Vector2), -1, 0uL));
		SetFieldValue(mouseRotateSpeed);
	}

	public void SetMouseRotateSensitivity(float mouseRotateSensitivity)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MouseRotateSensitivity", typeof(float), -1, 0uL));
		SetFieldValue(mouseRotateSensitivity);
	}

	public void SetCameraFollowTargetCharacterSpeed(float cameraFollowTargetCharacterSpeed)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CameraFollowTargetCharacterSpeed", typeof(float), -1, 0uL));
		SetFieldValue(cameraFollowTargetCharacterSpeed);
	}

	public void SetMoveSpeed(float moveSpeed)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MoveSpeed", typeof(float), -1, 0uL));
		SetFieldValue(moveSpeed);
	}

	public void SetZoomSpeed(float zoomSpeed)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ZoomSpeed", typeof(float), -1, 0uL));
		SetFieldValue(zoomSpeed);
	}

	public void SetZoomDampTimeInSeconds(float zoomDampTimeInSeconds)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ZoomDampTimeInSeconds", typeof(float), -1, 0uL));
		SetFieldValue(zoomDampTimeInSeconds);
	}

	public void SetFieldOfView(float fieldOfView)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FieldOfView", typeof(float), -1, 0uL));
		SetFieldValue(fieldOfView);
	}

	public void SetClampCameraToTerrainChunkBounds(bool clampCameraToTerrainChunkBounds)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ClampCameraToTerrainChunkBounds", typeof(bool), -1, 0uL));
		SetFieldValue(clampCameraToTerrainChunkBounds);
	}

	public void SetMoveCameraAtCurrentFloorHeight(bool moveCameraAtCurrentFloorHeight)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MoveCameraAtCurrentFloorHeight", typeof(bool), -1, 0uL));
		SetFieldValue(moveCameraAtCurrentFloorHeight);
	}

	public void SetIsOrthographic(bool isOrthographic)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("IsOrthographic", typeof(bool), -1, 0uL));
		SetFieldValue(isOrthographic);
	}

	public void SetOrthographicSize(float orthographicSize)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("OrthographicSize", typeof(float), -1, 0uL));
		SetFieldValue(orthographicSize);
	}

	public void SetHouseholdChangeZoom(float householdChangeZoom)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("HouseholdChangeZoom", typeof(float), -1, 0uL));
		SetFieldValue(householdChangeZoom);
	}

	public void SetExitTownMapWithoutUsingShortcut(float exitTownMapWithoutUsingShortcut)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExitTownMapWithoutUsingShortcut", typeof(float), -1, 0uL));
		SetFieldValue(exitTownMapWithoutUsingShortcut);
	}

	public void SetStartMinAngle(float startMinAngle)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("StartMinAngle", typeof(float), -1, 0uL));
		SetFieldValue(startMinAngle);
	}

	public void SetEndMinAngle(float endMinAngle)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EndMinAngle", typeof(float), -1, 0uL));
		SetFieldValue(endMinAngle);
	}

	public void SetMaxAngle(float maxAngle)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaxAngle", typeof(float), -1, 0uL));
		SetFieldValue(maxAngle);
	}

	public void SetExtraLookUpAnglesWhenZoomedIn(float extraLookUpAnglesWhenZoomedIn)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraLookUpAnglesWhenZoomedIn", typeof(float), -1, 0uL));
		SetFieldValue(extraLookUpAnglesWhenZoomedIn);
	}

	public void SetExtraLookUpAnglesDistance(float extraLookUpAnglesDistance)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExtraLookUpAnglesDistance", typeof(float), -1, 0uL));
		SetFieldValue(extraLookUpAnglesDistance);
	}

	public void SetLookTargetHeightPhotoMode(float lookTargetHeightPhotoMode)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LookTargetHeightPhotoMode", typeof(float), -1, 0uL));
		SetFieldValue(lookTargetHeightPhotoMode);
	}

	public void SetZoomSpeedPhotoMode(float zoomSpeedPhotoMode)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ZoomSpeedPhotoMode", typeof(float), -1, 0uL));
		SetFieldValue(zoomSpeedPhotoMode);
	}

	public void SetStartMinAnglePhotoMode(float startMinAnglePhotoMode)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("StartMinAnglePhotoMode", typeof(float), -1, 0uL));
		SetFieldValue(startMinAnglePhotoMode);
	}

	public void SetEndMinAnglePhotoMode(float endMinAnglePhotoMode)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EndMinAnglePhotoMode", typeof(float), -1, 0uL));
		SetFieldValue(endMinAnglePhotoMode);
	}

	public void SetMaxAnglePhotoMode(float maxAnglePhotoMode)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaxAnglePhotoMode", typeof(float), -1, 0uL));
		SetFieldValue(maxAnglePhotoMode);
	}

	public void SetLookTargetHeightPrefabEditing(float lookTargetHeightPrefabEditing)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LookTargetHeightPrefabEditing", typeof(float), -1, 0uL));
		SetFieldValue(lookTargetHeightPrefabEditing);
	}

	public void SetEnableItemFading(bool enableItemFading)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableItemFading", typeof(bool), -1, 0uL));
		SetFieldValue(enableItemFading);
	}

	public void SetDistandeToFadeInOwnedLot(float distandeToFadeInOwnedLot)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DistandeToFadeInOwnedLot", typeof(float), -1, 0uL));
		SetFieldValue(distandeToFadeInOwnedLot);
	}

	public void SetDistandeToFadeOutsideOwnedLot(float distandeToFadeOutsideOwnedLot)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DistandeToFadeOutsideOwnedLot", typeof(float), -1, 0uL));
		SetFieldValue(distandeToFadeOutsideOwnedLot);
	}

	public void SetFadeOutDuration(float fadeOutDuration)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FadeOutDuration", typeof(float), -1, 0uL));
		SetFieldValue(fadeOutDuration);
	}

	public void SetFadeInDuration(float fadeInDuration)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FadeInDuration", typeof(float), -1, 0uL));
		SetFieldValue(fadeInDuration);
	}

	public void SetFadeOutDelay(float fadeOutDelay)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FadeOutDelay", typeof(float), -1, 0uL));
		SetFieldValue(fadeOutDelay);
	}

	public void SetFadeBackInDelay(float fadeBackInDelay)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FadeBackInDelay", typeof(float), -1, 0uL));
		SetFieldValue(fadeBackInDelay);
	}

	public ItemTagFadingSettingsSetter ItemTagAffectedByFading_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemTagAffectedByFading", typeof(ItemTagFadingSettings[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemTagAffectedByFading", typeof(ItemTagFadingSettings), index, guid));
		return new ItemTagFadingSettingsSetter
		{
			Setter = this
		};
	}

	public void ItemTagAffectedByFading_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemTagAffectedByFading", typeof(ItemTagFadingSettings[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ItemTagAffectedByFading_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ItemTagAffectedByFading", typeof(ItemTagFadingSettings[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetAudioWhenFadingOutTrees(ulong audioWhenFadingOutTrees)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AudioWhenFadingOutTrees", typeof(ulong), -1, 0uL));
		SetFieldValue(audioWhenFadingOutTrees);
	}

	public void SetMaxDistanceForClickThreshold(float maxDistanceForClickThreshold)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MaxDistanceForClickThreshold", typeof(float), -1, 0uL));
		SetFieldValue(maxDistanceForClickThreshold);
	}

	public void SetZoomRatioClampForTrainIntro(float2 zoomRatioClampForTrainIntro)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ZoomRatioClampForTrainIntro", typeof(float2), -1, 0uL));
		SetFieldValue(zoomRatioClampForTrainIntro);
	}

	public void SetZoomRatioClampForBuyLotMode(float2 zoomRatioClampForBuyLotMode)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ZoomRatioClampForBuyLotMode", typeof(float2), -1, 0uL));
		SetFieldValue(zoomRatioClampForBuyLotMode);
	}

	public FreeCameraSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
