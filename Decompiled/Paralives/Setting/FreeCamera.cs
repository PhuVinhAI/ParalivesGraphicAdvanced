using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class FreeCamera : SettingBase
{
	[Header("Pan and Zoom")]
	public float LookTargetHeightInGame;

	public float LookTargetYPositionChangeLerpSpeed;

	public float MinZoomDistance;

	[Dangerous(false, 80f)]
	public float MaxZoomDistance;

	public float KeyboardRotateSpeed;

	public Vector2 MouseRotateSpeed;

	public float MouseRotateSensitivity;

	public float CameraFollowTargetCharacterSpeed;

	public float MoveSpeed;

	public float ZoomSpeed;

	public float ZoomDampTimeInSeconds;

	public ParaAnimationCurve SpeedToDistanceAttenuationCurve;

	public float FieldOfView = 60f;

	public bool ClampCameraToTerrainChunkBounds = true;

	public bool MoveCameraAtCurrentFloorHeight = true;

	[Dangerous(true, 0f)]
	public bool IsOrthographic;

	[VisibilityBasedOnBoolField("IsOrthographic", true)]
	public float OrthographicSize = 5f;

	public float HouseholdChangeZoom = 0.3f;

	[Tooltip("Used to zoom in the camera whenever the player zooms out with the scroll wheel but closes the map with M")]
	public float ExitTownMapWithoutUsingShortcut = 0.2f;

	[Header("X Angle")]
	public float StartMinAngle;

	public float EndMinAngle;

	public float MaxAngle;

	public ParaAnimationCurve MinLookAngleByDistance;

	public float ExtraLookUpAnglesWhenZoomedIn;

	public float ExtraLookUpAnglesDistance;

	[Header("Photo Mode")]
	public float LookTargetHeightPhotoMode;

	public float ZoomSpeedPhotoMode;

	public float StartMinAnglePhotoMode;

	public float EndMinAnglePhotoMode;

	public float MaxAnglePhotoMode;

	[Header("Prefab Editing")]
	public float LookTargetHeightPrefabEditing;

	[Header("Item Fading")]
	public ItemFadingPresets[] ItemFadingPresets;

	public ItemTagFadingSettings[] ItemTagAffectedByFading;

	[Tooltip("If the cursor is moved more than this distance between a MouseDown and a MouseUp, it won't count")]
	public float MaxDistanceForClickThreshold = 25f;

	[Header("Zoom Clamps For Specific States")]
	public float2 ZoomRatioClampForTrainIntro = new float2(0f, 0.5f);

	public float2 ZoomRatioClampForBuyLotMode = new float2(0.5f, 1f);

	public ItemTagFadingSettings GetItemTagFadingSettings(UlongAndGuid[] tagsGUID)
	{
		foreach (UlongAndGuid ulongAndGuid in tagsGUID)
		{
			ItemTagFadingSettings itemTagFadingSettings = GetItemTagFadingSettings(ulongAndGuid);
			if (itemTagFadingSettings != null)
			{
				return itemTagFadingSettings;
			}
		}
		return null;
	}

	public ItemTagFadingSettings GetItemTagFadingSettings(ulong tagGUID)
	{
		ItemTagFadingSettings[] itemTagAffectedByFading = ItemTagAffectedByFading;
		foreach (ItemTagFadingSettings itemTagFadingSettings in itemTagAffectedByFading)
		{
			if (itemTagFadingSettings.TagGUID == tagGUID)
			{
				return itemTagFadingSettings;
			}
		}
		return null;
	}

	public ItemFadingPresets GetItemFadingPresetsByGuid(ulong itemFadingGUID)
	{
		ItemFadingPresets[] itemFadingPresets = ItemFadingPresets;
		foreach (ItemFadingPresets itemFadingPresets2 in itemFadingPresets)
		{
			if (itemFadingPresets2.GUID == itemFadingGUID)
			{
				return itemFadingPresets2;
			}
		}
		return null;
	}
}
