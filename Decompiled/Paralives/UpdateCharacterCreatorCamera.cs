using GameSettings;
using Setting;
using UnityEngine;

public class UpdateCharacterCreatorCamera : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		GameSettings.CharacterCreatorCamera characterCreatorCamera = Settings.Instance.CharacterCreatorCamera;
		Setting.CharacterCreatorCamera characterCreatorCamera2 = Settings.Get<Setting.CharacterCreatorCamera>();
		GeneralOptions generalOptions = Settings.Get<GeneralOptions>();
		int playerIndex = player.PlayerIndex;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		HybridCamera hybridCamera = hybridPlayer.HybridCamera;
		HybridCameraCharacterCreator characterCreatorCamera3 = hybridCamera.CharacterCreatorCamera;
		Transform lookTarget = characterCreatorCamera3.LookTarget;
		if (!player.IsUsingCharacterCreatorCamera)
		{
			lookTarget.transform.position = hybridPlayer.DefaultCharacterCreatorLookTargetPosition.position;
		}
		else
		{
			if (player.PlayerActionBlockedByUIWindow)
			{
				return;
			}
			Transform rotatorContainerTransform = characterCreatorCamera3.RotatorContainerTransform;
			Transform cameraTransform = characterCreatorCamera3.CameraTransform;
			bool isUsingGamePad = hybridPlayer.IsUsingGamePad;
			ulong selectedCharacterGUID = hybridPlayer.Player.GetSelectedCharacterGUID();
			AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
			if (character == null || CharacterManager.Instance.GetCharacterCreatorVisual(selectedCharacterGUID) == null)
			{
				return;
			}
			_ = character.Visual;
			ulong currentCharacterModelGUID = character.Data.CurrentCharacterModelGUID;
			CharacterCreatorCameraItem cameraSettingsByModelID = characterCreatorCamera2.GetCameraSettingsByModelID(currentCharacterModelGUID);
			Vector3 position = hybridPlayer.DefaultCharacterCreatorLookTargetPosition.position;
			(bool, Vector3, float) editInPlaceInfo = characterCreatorCamera2.GetEditInPlaceInfo(cameraSettingsByModelID);
			LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(PlayerManager.Instance.Players[playerIndex].LimitedCharacterCreatorAccess);
			if (editInPlaceInfo.Item1 || (limitedCreatorAccessByGUID != null && limitedCreatorAccessByGUID.EditInPlace))
			{
				position = ((!(editInPlaceInfo.Item2 != Vector3.zero)) ? character.Data.Position : editInPlaceInfo.Item2);
			}
			lookTarget.transform.position = position;
			UIForm orNull = UI.GetOrNull<UIForm>(player.PlayerIndex);
			if (!(orNull != null) || !orNull.IsVisible)
			{
				float num = hybridPlayer.MouseDelta.x * characterCreatorCamera2.MouseRotateSpeed * (generalOptions.CameraRotateSensitivity * 0.01f);
				if ((!characterCreatorCamera3.IsMouseDraggingView && !isUsingGamePad) || characterCreatorCamera3.IsDizzy)
				{
					num = 0f;
				}
				float num2 = characterCreatorCamera2.MaxMouseRotateSpeed * Time.unscaledDeltaTime;
				if (Mathf.Abs(num) > num2)
				{
					num = ((num < 0f) ? (0f - num2) : num2);
				}
				lookTarget.localEulerAngles += new Vector3(0f, num, 0f);
				characterCreatorCamera3.IsMouseDraggingView = hybridPlayer.ButtonRightClick.Pressed;
				float rotation = ((num > 0f) ? num : (0f - num));
				characterCreatorCamera3.AddRotation(rotation);
				characterCreatorCamera3.UpdateTimedRotations();
				float num3 = (characterCreatorCamera3.CurrentDistance - cameraSettingsByModelID.CloseZoomDistance) / (cameraSettingsByModelID.FarZoomDistance - cameraSettingsByModelID.CloseZoomDistance);
				float t = characterCreatorCamera.ZoomRatioHeadFocusCurve.Evaluate(num3);
				player.AudioSystemCameraZoomRatio = num3;
				player.AudioSystemCameraZoomDistance = characterCreatorCamera3.CurrentDistance;
				float num4 = character.Visual.Data.CharacterHeight;
				if (num4 <= 0f)
				{
					num4 = cameraTransform.localPosition.y - cameraSettingsByModelID.CloseBoneOffset;
				}
				float a = num4 + cameraSettingsByModelID.CloseBoneOffset;
				if (characterCreatorCamera3.IsChangingHeightSlider)
				{
					a = characterCreatorCamera3.StartingHeightSliderHeight + cameraSettingsByModelID.CloseBoneOffset;
				}
				float y = Mathf.Lerp(a, cameraSettingsByModelID.FarHeight, t);
				float num5 = 0f;
				if (!InputManager.Instance.IsPointerOverUIWithoutComponent<HideUIContainerIfClickedOutsideOfPanel>(player.PlayerIndex) && !characterCreatorCamera3.IsChangingHeightSlider)
				{
					num5 = (0f - hybridPlayer.Zoom.Value) * cameraSettingsByModelID.ZoomSpeed * (generalOptions.CameraZoomSensitivity * 0.01f);
				}
				if (characterCreatorCamera3.CurrentDistance == 0f)
				{
					characterCreatorCamera3.CurrentDistance = cameraSettingsByModelID.FarZoomDistance;
					characterCreatorCamera3.TargetDistance = cameraSettingsByModelID.FarZoomDistance;
				}
				characterCreatorCamera3.TargetDistance = Mathf.Clamp(characterCreatorCamera3.TargetDistance + num5, cameraSettingsByModelID.CloseZoomDistance, cameraSettingsByModelID.FarZoomDistance);
				characterCreatorCamera3.CurrentDistance = Mathf.SmoothDamp(characterCreatorCamera3.CurrentDistance, characterCreatorCamera3.TargetDistance, ref characterCreatorCamera3.TargetDistanceSpeed, cameraSettingsByModelID.ZoomDampTimeInSeconds, float.PositiveInfinity, Time.unscaledDeltaTime);
				rotatorContainerTransform.position = lookTarget.position;
				rotatorContainerTransform.localEulerAngles = new Vector3(0f, editInPlaceInfo.Item3, 0f);
				cameraTransform.localEulerAngles = new Vector3(Mathf.Lerp(cameraSettingsByModelID.CloseXAngle, cameraSettingsByModelID.FarXAngle, t), 0f, 0f);
				cameraTransform.localPosition = new Vector3(0f, y, 0f - characterCreatorCamera3.CurrentDistance);
				hybridCamera.CharacterCreatorCamera.CurrentFieldOfView = Mathf.Lerp(cameraSettingsByModelID.CloseFieldOfView, cameraSettingsByModelID.FarFieldOfView, t);
			}
		}
	}
}
