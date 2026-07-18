using Animancer;
using Setting;
using UnityEngine;

public class UpdateCharacterCreatorAnimations : ParaSystemBase
{
	public override void Update()
	{
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			ulong gUID = assetCharacter.GUID;
			CharacterVisual characterCreatorVisual = CharacterManager.Instance.GetCharacterCreatorVisual(gUID);
			if (characterCreatorVisual == null)
			{
				continue;
			}
			CharacterAnimator animator = characterCreatorVisual.CharacterAnimator;
			if (animator == null || animator.IsPlayingCheatAnimation || !characterCreatorVisual.IsInEdition)
			{
				continue;
			}
			HybridCameraCharacterCreator characterCreatorCamera = characterCreatorVisual.InEditionHybridPlayer.HybridCamera.CharacterCreatorCamera;
			_ = assetCharacter.Visual;
			ulong currentCharacterModelGUID = assetCharacter.Data.CurrentCharacterModelGUID;
			CharacterModel characterModel = Settings.Get<CharacterModels>().GetModelByGUID(currentCharacterModelGUID);
			CharacterCreatorCamera characterCreatorCamera2 = Settings.Get<CharacterCreatorCamera>();
			CharacterCreatorCameraItem cameraSettingsByModelID = characterCreatorCamera2.GetCameraSettingsByModelID(currentCharacterModelGUID);
			float num = (characterCreatorCamera.CurrentDistance - cameraSettingsByModelID.CloseZoomDistance) / (cameraSettingsByModelID.FarZoomDistance - cameraSettingsByModelID.CloseZoomDistance);
			bool flag = num < cameraSettingsByModelID.ZoomRatioThresholdForMouseFollow;
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
			float num2 = hybridPlayer.MouseDelta.x * characterCreatorCamera2.MouseRotateSpeed;
			float num3 = characterCreatorCamera2.ThresholdSpeedForSpinning * Time.unscaledDeltaTime;
			bool flag2 = num2 > num3 || num2 < 0f - num3;
			float totalRotation = characterCreatorCamera.GetTotalRotation(characterCreatorCamera2.TimeTriggeringSpin);
			bool flag3 = hybridPlayer.Player.CharacterCreatorAnimationForCategory != 0;
			if (hybridPlayer.Player.CharacterCreatorAnimationForCategory != 0L && animator.CurrentlyPlayingAnimationGUID != hybridPlayer.Player.CharacterCreatorAnimationForCategory)
			{
				animator.PlayAnimation(hybridPlayer.Player.CharacterCreatorAnimationForCategory);
			}
			if (!flag3)
			{
				if (totalRotation > characterCreatorCamera2.MinAngleTriggeringSpin && !flag && characterCreatorCamera.IsMouseDraggingView && flag2 && !characterCreatorCamera.IsDizzy)
				{
					animator.PlayAnimation(characterModel.DizzyRotationAnimation);
				}
				else if (!characterCreatorCamera.IsDizzy && !hybridPlayer.Player.IsPlayingCharacterCreatorReactionAnimation)
				{
					if (flag && animator.CurrentlyPlayingAnimationGUID != characterModel.SubtleCharacterCreatorIdleAnimation)
					{
						animator.PlayAnimation(characterModel.SubtleCharacterCreatorIdleAnimation);
					}
					if (!flag && animator.CurrentlyPlayingAnimationGUID != characterModel.DefaultCharacterCreatorIdleAnimation)
					{
						animator.PlayAnimation(characterModel.DefaultCharacterCreatorIdleAnimation);
					}
				}
			}
			if (!flag && !flag3)
			{
				float totalRotation2 = characterCreatorCamera.GetTotalRotation(characterCreatorCamera2.TimeTriggeringDizziness);
				Transform lookTarget = characterCreatorCamera.LookTarget;
				float y = lookTarget.localEulerAngles.y;
				float num4 = y - num2;
				bool flag4 = num4 % 360f == 0f || y % 360f == 0f || num4 >= 360f || num4 <= 0f;
				if (totalRotation2 > characterCreatorCamera2.MinAngleTriggeringDizziness && flag2 && flag4)
				{
					characterCreatorCamera.LookTarget.localEulerAngles = new Vector3(lookTarget.localEulerAngles.x, 0f, lookTarget.localEulerAngles.z);
					AnimancerState animancerState = animator.PlayAnimation(characterModel.DizzyAnimation);
					if (animancerState != null)
					{
						animancerState.Events.OnEnd = delegate
						{
							characterCreatorCamera.IsDizzy = false;
							ReturnToIdle();
						};
					}
					characterCreatorCamera.IsDizzy = true;
					characterCreatorCamera.TimedRotations.Clear();
				}
			}
			if (hybridPlayer.Player.CharacterCreatorReactionAnimationToPlay != 0L && !flag3)
			{
				if (flag)
				{
					hybridPlayer.Player.CharacterCreatorReactionAnimationToPlay = 0uL;
				}
				else
				{
					AnimancerState animancerState2 = animator.PlayAnimation(hybridPlayer.Player.CharacterCreatorReactionAnimationToPlay);
					if (animancerState2 != null)
					{
						animancerState2.Events.OnEnd = delegate
						{
							hybridPlayer.Player.IsPlayingCharacterCreatorReactionAnimation = false;
							ReturnToIdle();
						};
					}
					hybridPlayer.Player.IsPlayingCharacterCreatorReactionAnimation = true;
					hybridPlayer.Player.LastPlayedCharacterCreatorReactionAnimation = hybridPlayer.Player.CharacterCreatorReactionAnimationToPlay;
					hybridPlayer.Player.CharacterCreatorReactionAnimationToPlay = 0uL;
				}
			}
			Camera camera = characterCreatorVisual.InEditionHybridPlayer.HybridCamera.Camera;
			Vector3 vector = new Vector3(characterCreatorVisual.transform.position.x, camera.transform.position.y, characterCreatorVisual.transform.position.z);
			Vector3 normalized = (camera.transform.position - vector).normalized;
			Vector3 inPoint = characterCreatorVisual.transform.position + normalized * Settings.Instance.CharacterAnimation.PAMMouseTagetDistance;
			inPoint.y = camera.transform.position.y;
			Vector3 position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 1f);
			Vector3 targetPosition = new Plane(normalized, inPoint).ClosestPointOnPlane(camera.ScreenToWorldPoint(position));
			float num5 = Vector3.Angle(-characterCreatorCamera.LookTarget.forward, -normalized);
			bool flag5 = num < cameraSettingsByModelID.ZoomRatioThresholdForMouseFollow;
			float targetWeight = ((characterCreatorVisual.IsInEdition && !flag5 && num5 < Settings.Instance.CharacterAnimation.PAMCharacterAngleThreshold) ? 1f : 0f);
			float lerpSpeed = Time.unscaledDeltaTime * Settings.Instance.CharacterAnimation.PAMMouseConstraintWeightLerpSpeed;
			characterCreatorVisual.ProceduralAnimator.UpdateMultiAimConstraint(targetPosition, targetWeight, lerpSpeed);
			void ReturnToIdle()
			{
				animator.PlayAnimation(characterModel.DefaultCharacterCreatorIdleAnimation);
			}
		}
	}
}
