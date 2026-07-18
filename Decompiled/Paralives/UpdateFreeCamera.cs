using System;
using Setting;
using UnityEngine;

public class UpdateFreeCamera : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!player.IsUsingFreeCamera || (player.PlayerActionBlockedByUIWindow && !StoryboardManager.Instance.IsCurrentlyPlayingStoryboards) || !TerrainManager.Instance.Inited)
		{
			CursorManager.Instance.MouseLockedInPlace = false;
			return;
		}
		bool flag = player.State == GameStates.Photo || player.State == GameStates.PrefabEditor || (StoryboardManager.Instance.IsCurrentlyEditingAStoryboard && StoryboardManager.Instance.IsFreeCameraActive);
		bool inSpecialLot = LotManager.Instance.CurrentSpecialLot != null;
		FreeCamera cameraSettings = Settings.Get<FreeCamera>();
		GeneralOptions generalOptionsSettings = Settings.Get<GeneralOptions>();
		Astronomy astronomy = Settings.Get<Astronomy>();
		InputManager inputManager = InputManager.Instance;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		HybridCamera hybridCamera = hybridPlayer.HybridCamera;
		HybridCameraFree freeCamera = hybridCamera.FreeCamera;
		Transform cameraContainer = freeCamera.CameraContainer;
		Transform lookTarget = freeCamera.LookTarget;
		bool currentlyPlayingStoryboardLocksCameraMovement = StoryboardManager.Instance.CurrentlyPlayingStoryboardLocksCameraMovement;
		Transform cameraTransform = hybridCamera.FreeCamera.CameraTransform;
		bool isUsingGamePad = hybridPlayer.IsUsingGamePad;
		float lookTargetHeight = cameraSettings.LookTargetHeightInGame;
		if (player.State == GameStates.PrefabEditor)
		{
			lookTargetHeight = cameraSettings.LookTargetHeightPrefabEditing;
		}
		else if (player.State == GameStates.Photo)
		{
			lookTargetHeight = cameraSettings.LookTargetHeightPhotoMode;
		}
		UIForm orNull = UI.GetOrNull<UIForm>(player.PlayerIndex);
		if ((orNull != null && orNull.IsVisible) || hybridPlayer.HasInputFieldFocused)
		{
			return;
		}
		bool flag2 = inputManager.IsPointerOverUI(player.PlayerIndex);
		float num = (0f - hybridPlayer.MouseDelta.x) * cameraSettings.MouseRotateSpeed.x * (generalOptionsSettings.CameraRotateSensitivity * 0.01f) * (generalOptionsSettings.InvertCameraRotateX ? (-1f) : 1f);
		float num2 = hybridPlayer.MouseDelta.y * cameraSettings.MouseRotateSpeed.y * (generalOptionsSettings.CameraRotateSensitivity * 0.01f) * (generalOptionsSettings.InvertCameraRotateY ? (-1f) : 1f);
		bool flag3 = !freeCamera.IsMouseDraggingView && !isUsingGamePad;
		if (player.FreezeCameraMovement || flag3 || currentlyPlayingStoryboardLocksCameraMovement)
		{
			num = 0f;
			num2 = 0f;
		}
		if (hybridPlayer.ButtonRightClick.Down && !flag2)
		{
			player.IsMouseRotatingTheCamera = true;
		}
		else if (!hybridPlayer.ButtonRightClick.Pressed)
		{
			player.IsMouseRotatingTheCamera = false;
		}
		freeCamera.IsMouseDraggingView = player.IsMouseRotatingTheCamera;
		if (player.MouseAndKeyboardOwner && CursorManager.Instance.MouseLockedInPlace != freeCamera.IsMouseDraggingView)
		{
			CursorManager.Instance.MouseLockedInPlace = freeCamera.IsMouseDraggingView;
		}
		if (hybridPlayer.ButtonMiddleClick.Up)
		{
			freeCamera.MouseDragStartPosition = default(Vector3);
			freeCamera.MouseDragStartLookTargetHeight = default(Vector3);
		}
		else if (hybridPlayer.ButtonMiddleClick.Down)
		{
			freeCamera.MouseDragStartPosition = inputManager.GetCursorPosition(player.PlayerIndex);
			freeCamera.MouseDragStartLookTargetHeight = new Vector3(0f, lookTarget.position.y - lookTargetHeight);
		}
		float time = (freeCamera.Distance - cameraSettings.MinZoomDistance) / (cameraSettings.MaxZoomDistance - cameraSettings.MinZoomDistance);
		float speedAttenuation = cameraSettings.SpeedToDistanceAttenuationCurve.Evaluate(time);
		float num3 = (0f - hybridPlayer.Zoom.Value) * (flag ? cameraSettings.ZoomSpeedPhotoMode : cameraSettings.ZoomSpeed) * speedAttenuation * (generalOptionsSettings.CameraZoomSensitivity * 0.01f);
		if (flag2 || currentlyPlayingStoryboardLocksCameraMovement)
		{
			num3 = 0f;
		}
		freeCamera.TargetDistance = Mathf.Clamp(freeCamera.TargetDistance + num3, cameraSettings.MinZoomDistance, cameraSettings.MaxZoomDistance);
		if (!currentlyPlayingStoryboardLocksCameraMovement)
		{
			ClampDistance();
		}
		freeCamera.Distance = Mathf.SmoothDamp(freeCamera.Distance, freeCamera.TargetDistance, ref freeCamera.TargetDistanceSpeed, cameraSettings.ZoomDampTimeInSeconds, float.PositiveInfinity, Time.unscaledDeltaTime);
		float num4 = Mathf.InverseLerp(cameraSettings.MinZoomDistance, cameraSettings.MaxZoomDistance, freeCamera.TargetDistance);
		player.AudioSystemCameraZoomRatio = num4;
		player.AudioSystemCameraZoomDistance = freeCamera.Distance;
		bool playerMovedTheCamera = false;
		bool isCameraFollowingATargetCharacter = player.CameraCurrentCharacterFollowTarget != 0;
		if (!currentlyPlayingStoryboardLocksCameraMovement)
		{
			MoveCamera();
		}
		if (!currentlyPlayingStoryboardLocksCameraMovement)
		{
			ClampCamera();
		}
		float b = ((player.CameraLookTargetRaycastedPlatform != null && player.AudioSystemCameraZoomDistance < 4f) ? 1f : 0f);
		player.AudioSystemCameraIsInsideHouse = Mathf.Lerp(player.AudioSystemCameraIsInsideHouse, b, Time.unscaledDeltaTime * 2f);
		if (!currentlyPlayingStoryboardLocksCameraMovement)
		{
			MoveCameraHeight();
		}
		if (isCameraFollowingATargetCharacter)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(player.CameraCurrentCharacterFollowTarget);
			if (characterByGUID != null)
			{
				Vector3 b2 = characterByGUID.Data.Position + new Vector3(0f, lookTargetHeight, 0f);
				lookTarget.position = Vector3.Lerp(lookTarget.position, b2, Time.unscaledDeltaTime * cameraSettings.CameraFollowTargetCharacterSpeed);
				if (characterByGUID.Data.IsOnTerrain)
				{
					PlayerManager.Instance.SetPlayerCameraLayer(player, 0, 0uL);
				}
				else if ((bool)characterByGUID.Data.OnZoneWallObject)
				{
					PlayerManager.Instance.SetPlayerCameraLayer(player, characterByGUID.Data.OnZoneWallObject.Layer, characterByGUID.Data.OnZoneWallObject.LotPlacedOnGUID);
				}
			}
			if (characterByGUID == null || playerMovedTheCamera)
			{
				player.CameraCurrentCharacterFollowTarget = 0uL;
			}
		}
		float num5 = (flag ? cameraSettings.StartMinAnglePhotoMode : cameraSettings.StartMinAngle);
		float num6 = (flag ? cameraSettings.EndMinAnglePhotoMode : cameraSettings.EndMinAngle);
		if (freeCamera.CurrentExtraLookUpRatio >= 0f)
		{
			freeCamera.XAngleRatio = Mathf.Clamp(freeCamera.XAngleRatio + num2, 0f, 1f);
		}
		float num7 = cameraSettings.MinLookAngleByDistance.Evaluate(time) * (num6 - num5);
		float num8 = num5 + num7;
		float num9 = (flag ? cameraSettings.MaxAnglePhotoMode : cameraSettings.MaxAngle);
		float num10 = num8 + freeCamera.XAngleRatio * (num9 - num8);
		float num11 = Mathf.Sin((float)Math.PI / 180f * num10) * freeCamera.Distance;
		float num12 = Mathf.Cos((float)Math.PI / 180f * num10) * freeCamera.Distance;
		Vector3 position = lookTarget.position - lookTarget.forward * num12 + lookTarget.up * num11;
		(bool, float) inBoundsAndHeightAtWorldPosition = TerrainManager.Instance.GetInBoundsAndHeightAtWorldPosition(cameraContainer.position);
		if (inBoundsAndHeightAtWorldPosition.Item1 && position.y < inBoundsAndHeightAtWorldPosition.Item2)
		{
			position.y = inBoundsAndHeightAtWorldPosition.Item2 + cameraSettings.LookTargetHeightInGame;
		}
		cameraContainer.position = position;
		float num13 = num - hybridPlayer.Pivot.SmoothValue * cameraSettings.KeyboardRotateSpeed * Time.unscaledDeltaTime * (generalOptionsSettings.CameraRotateSensitivity * 0.01f) * (generalOptionsSettings.InvertCameraRotateX ? (-1f) : 1f);
		lookTarget.localEulerAngles = new Vector3(0f, lookTarget.localEulerAngles.y + num13, 0f);
		cameraTransform.transform.LookAt(lookTarget);
		float min = (flag ? 0f : (Mathf.Clamp(freeCamera.Distance / cameraSettings.ExtraLookUpAnglesDistance, 0f, 1f) - 1f));
		if (freeCamera.XAngleRatio <= 0f && !flag)
		{
			freeCamera.CurrentExtraLookUpRatio += num2 * (Mathf.Abs(num6 - num5) / cameraSettings.ExtraLookUpAnglesWhenZoomedIn);
		}
		freeCamera.CurrentExtraLookUpRatio = Mathf.Clamp(freeCamera.CurrentExtraLookUpRatio, min, 0f);
		cameraTransform.localEulerAngles += new Vector3(freeCamera.CurrentExtraLookUpRatio * cameraSettings.ExtraLookUpAnglesWhenZoomedIn, 0f, 0f);
		hybridCamera.FreeCamera.CurrentFieldOfView = cameraSettings.FieldOfView;
		RenderSettings.fogDensity = (StoryboardManager.Instance.CurrentlyPlayingStoryboardOverridesFogIntensity ? StoryboardManager.Instance.CurrentlyPlayingStoryboardFogIntensity : Mathf.Lerp(astronomy.NearZoomDistanceFogDensity, astronomy.FarZoomDistanceFogDensity, num4));
		player.AudioSystemCameraPositionX = lookTarget.position.x;
		player.AudioSystemCameraPositionZ = lookTarget.position.z;
		void ClampCamera()
		{
			if (cameraSettings.ClampCameraToTerrainChunkBounds)
			{
				if (inSpecialLot)
				{
					float lotCameraPadding = Settings.Get<SpecialLots>().LotCameraPadding;
					Vector3 position2 = lookTarget.position;
					float num14 = float.PositiveInfinity;
					float num15 = float.NegativeInfinity;
					float num16 = float.PositiveInfinity;
					float num17 = float.NegativeInfinity;
					foreach (NodeObject lotNode in NodeManager.Instance.GetLotNodes(LotManager.Instance.CurrentSpecialLot.GUID))
					{
						if (lotNode.Position.x < num14)
						{
							num14 = lotNode.Position.x;
						}
						if (lotNode.Position.x > num15)
						{
							num15 = lotNode.Position.x;
						}
						if (lotNode.Position.z < num16)
						{
							num16 = lotNode.Position.z;
						}
						if (lotNode.Position.z > num17)
						{
							num17 = lotNode.Position.z;
						}
					}
					position2.x = Mathf.Clamp(position2.x, num14 - lotCameraPadding, num15 + lotCameraPadding);
					position2.z = Mathf.Clamp(position2.z, num16 - lotCameraPadding, num17 + lotCameraPadding);
					lookTarget.position = position2;
				}
				else if (!isCameraFollowingATargetCharacter)
				{
					_ = TerrainManager.Instance.Chunks.HeightMapsPointSpacing;
					Vector3 position3 = lookTarget.position;
					Bounds terrainBounds = TerrainManager.Instance.Chunks.TerrainBounds;
					position3.x = Mathf.Clamp(position3.x, terrainBounds.min.x, terrainBounds.max.x);
					position3.z = Mathf.Clamp(position3.z, terrainBounds.min.z, terrainBounds.max.z);
					lookTarget.position = position3;
				}
			}
		}
		void ClampDistance()
		{
			if (player.IsInIntro)
			{
				float min2 = Mathf.Lerp(cameraSettings.MinZoomDistance, cameraSettings.MaxZoomDistance, cameraSettings.ZoomRatioClampForTrainIntro.x);
				float max = Mathf.Lerp(cameraSettings.MinZoomDistance, cameraSettings.MaxZoomDistance, cameraSettings.ZoomRatioClampForTrainIntro.y);
				freeCamera.TargetDistance = Mathf.Clamp(freeCamera.TargetDistance, min2, max);
			}
			else if (HouseholdManager.Instance.HasCurrentHousehold && (HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold || HouseholdManager.Instance.CurrentHousehold.JustCameOutOfTheIntro))
			{
				float min3 = Mathf.Lerp(cameraSettings.MinZoomDistance, cameraSettings.MaxZoomDistance, cameraSettings.ZoomRatioClampForBuyLotMode.x);
				float max2 = Mathf.Lerp(cameraSettings.MinZoomDistance, cameraSettings.MaxZoomDistance, cameraSettings.ZoomRatioClampForBuyLotMode.y);
				freeCamera.TargetDistance = Mathf.Clamp(freeCamera.TargetDistance, min3, max2);
			}
		}
		void MoveCamera()
		{
			if (freeCamera.MouseDragStartPosition != default(Vector3))
			{
				Vector3 cursorPosition = inputManager.GetCursorPosition(player.PlayerIndex);
				Vector3 vector = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, freeCamera.MouseDragStartPosition, freeCamera.MouseDragStartLookTargetHeight, 0uL) - PlaneCastService.GetXZPlanePosition(player.PlayerIndex, cursorPosition, freeCamera.MouseDragStartLookTargetHeight, 0uL);
				if (!isCameraFollowingATargetCharacter)
				{
					lookTarget.position += vector;
				}
				freeCamera.MouseDragStartPosition = cursorPosition;
				freeCamera.MouseDragStartLookTargetHeight = new Vector3(0f, lookTarget.position.y - lookTargetHeight);
				playerMovedTheCamera |= vector != Vector3.zero;
			}
			else if (!player.FreezeCameraMovement && !InputManager.ControlOrCommand)
			{
				Vector2 vector2 = (isUsingGamePad ? hybridPlayer.CameraMovement.Value : hybridPlayer.CameraMovement.SmoothValue);
				if (generalOptionsSettings.EnableCameraEdgeScrolling && !Application.isEditor && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
				{
					float num14 = (float)Screen.height * 0.01f;
					Vector2 zero = Vector2.zero;
					if (Input.mousePosition.x > (float)Screen.width - num14)
					{
						zero.x = 1f;
					}
					else if (Input.mousePosition.x < num14)
					{
						zero.x = -1f;
					}
					if (Input.mousePosition.y > (float)Screen.height - num14)
					{
						zero.y = 1f;
					}
					else if (Input.mousePosition.y < num14)
					{
						zero.y = -1f;
					}
					if (Input.mousePosition.y > (float)Screen.height || Input.mousePosition.y < 0f || Input.mousePosition.x > (float)Screen.width || Input.mousePosition.x < 0f)
					{
						zero.x = 0f;
						zero.y = 0f;
					}
					freeCamera.CurrentEdgeScrollingMovement = Vector2.Lerp(freeCamera.CurrentEdgeScrollingMovement, zero, Time.unscaledDeltaTime * 10f);
					vector2 += freeCamera.CurrentEdgeScrollingMovement;
				}
				float num15 = vector2.x * Time.unscaledDeltaTime * cameraSettings.MoveSpeed * speedAttenuation * (generalOptionsSettings.CameraMoveSensitivity * 0.01f);
				float num16 = vector2.y * Time.unscaledDeltaTime * cameraSettings.MoveSpeed * speedAttenuation * (generalOptionsSettings.CameraMoveSensitivity * 0.01f);
				Vector3 translation = new Vector3(num15, 0f, num16);
				if (!isCameraFollowingATargetCharacter)
				{
					lookTarget.Translate(translation, Space.Self);
				}
				playerMovedTheCamera |= num15 != 0f;
				playerMovedTheCamera |= num16 != 0f;
			}
		}
		void MoveCameraHeight()
		{
			if (!(!cameraSettings.MoveCameraAtCurrentFloorHeight || isCameraFollowingATargetCharacter))
			{
				float y = lookTarget.position.y;
				float num14 = player.CameraLookTargetRaycastedYPosition + lookTargetHeight;
				float heightAtWorldPosition = TerrainManager.Instance.GetHeightAtWorldPosition(lookTarget.position);
				if (num14 < heightAtWorldPosition || player.IsMovingLot)
				{
					num14 = heightAtWorldPosition;
				}
				if (inSpecialLot)
				{
					SpecialLot currentSpecialLotData = LotManager.Instance.GetCurrentSpecialLotData();
					num14 = Settings.Get<SpecialLots>().LotPosition.y + currentSpecialLotData.LookTargetHeight + lookTargetHeight;
				}
				float y2 = Mathf.Lerp(y, num14, Time.unscaledDeltaTime * cameraSettings.LookTargetYPositionChangeLerpSpeed);
				lookTarget.position = new Vector3(lookTarget.position.x, y2, lookTarget.position.z);
			}
		}
	}
}
