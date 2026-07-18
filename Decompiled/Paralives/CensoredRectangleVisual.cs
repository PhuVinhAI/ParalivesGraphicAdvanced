using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.Rendering;

public class CensoredRectangleVisual : MonoBehaviour
{
	private List<CensoredRectangleVisualInstance> _censoredRectangleVisualInstance = new List<CensoredRectangleVisualInstance>();

	private CensoredEffectRectangle _photoModeCensoredEffectRectangle;

	public CharacterVisual CharacterVisual { get; set; }

	public ulong CurrentPhotoModeBoneGroup { get; set; }

	public ulong CurrentPhotoModeRendering { get; set; }

	public void SetVisibility(bool isVisible)
	{
		foreach (CensoredRectangleVisualInstance item in _censoredRectangleVisualInstance)
		{
			item.MeshRenderer.gameObject.SetActive(isVisible);
		}
	}

	private void LateUpdate()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(CharacterVisual.CharacterGUID);
		if (character == null || PlayerManager.Instance.GetHybridPlayer(0).Player.State == GameStates.CharacterCreator || character.Visual.Data.ForThumbnail)
		{
			return;
		}
		CensoredEffect censoredEffect = Settings.Get<CensoredEffect>();
		MarkAllRectanglesHasUnused();
		if (censoredEffect.TestASpecificRectangle)
		{
			CreateAndUpdateRectangles(character, censoredEffect, censoredEffect.CurrentCensoredEffectRectangleToTest, CharacterCensorRectangleReason.DebugTest);
		}
		if (censoredEffect.TestNakedRectangle)
		{
			CreateAndUpdateRectangles(character, censoredEffect, censoredEffect.CensoredEffectRectangleWhenNaked, CharacterCensorRectangleReason.Naked);
		}
		List<AssetCharacterDataInteraction> currentInteractionsInQueue = character.Data.CurrentInteractionsInQueue;
		for (int i = 0; i < currentInteractionsInQueue.Count; i++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[i];
			if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction.IsActionPerformedVisually && assetCharacterDataInteraction.CurrentActionList != null && assetCharacterDataInteraction.CurrentActionListIndex < assetCharacterDataInteraction.CurrentActionList.Count && assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex].Data.AnimationWasInited && assetCharacterDataInteraction.AnimationContainerPlayingData != null && !assetCharacterDataInteraction.AnimationContainerPlayingData.CompletedTheAnimationContainer)
			{
				AnimationUnit currentlyPlayingAnimation = assetCharacterDataInteraction.AnimationContainerPlayingData.CurrentlyPlayingAnimation;
				if (currentlyPlayingAnimation != null && (currentlyPlayingAnimation.Effects & AnimationEffects.CensoredRectangleOverlay) == AnimationEffects.CensoredRectangleOverlay)
				{
					CensoredEffectRectangle censoredRectangleOverlay = currentlyPlayingAnimation.CensoredRectangleOverlay;
					CreateAndUpdateRectangles(character, censoredEffect, censoredRectangleOverlay, CharacterCensorRectangleReason.Animation);
				}
			}
		}
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (statusEffectSaveDatum == null || !statusEffectSaveDatum.Active)
			{
				continue;
			}
			StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
			if (statusEffectByGUID == null || statusEffectByGUID.Effects == null || statusEffectByGUID.Effects.Length == 0)
			{
				continue;
			}
			StatusEffectEffect[] effects = statusEffectByGUID.Effects;
			foreach (StatusEffectEffect statusEffectEffect in effects)
			{
				if (statusEffectEffect.EffectType == StatusEffectEffectTypes.CensoredRectangleOverlay)
				{
					CensoredEffectRectangle censoredRectangleOverlay2 = statusEffectEffect.CensoredRectangleOverlay;
					CreateAndUpdateRectangles(character, censoredEffect, censoredRectangleOverlay2, CharacterCensorRectangleReason.Naked);
				}
			}
		}
		if (CurrentPhotoModeBoneGroup != 0)
		{
			if (_photoModeCensoredEffectRectangle == null)
			{
				_photoModeCensoredEffectRectangle = new CensoredEffectRectangle
				{
					BoneGroups = new UlongAndGuid[1] { 0uL },
					UseDefaultCensoredRendering = true,
					RenderingEffect = 0uL
				};
			}
			_photoModeCensoredEffectRectangle.BoneGroups[0] = CurrentPhotoModeBoneGroup;
			_photoModeCensoredEffectRectangle.UseDefaultCensoredRendering = CurrentPhotoModeRendering == 0;
			_photoModeCensoredEffectRectangle.RenderingEffect = CurrentPhotoModeRendering;
			CreateAndUpdateRectangles(character, censoredEffect, _photoModeCensoredEffectRectangle, CharacterCensorRectangleReason.PhotoMode);
		}
		DeleteAllUnusedRectangles();
	}

	private void CreateAndUpdateRectangles(AssetCharacter character, CensoredEffect setting, CensoredEffectRectangle censoredRectangleOverlay, CharacterCensorRectangleReason reason)
	{
		Camera playerCamera = PlayerManager.Instance.GetHybridPlayer(0).HybridCamera.Camera;
		Transform playerCameraTransform = playerCamera.transform;
		CensoredEffectRendering renderingData = null;
		CensoredEffectRendering[] rendering = setting.Rendering;
		foreach (CensoredEffectRendering censoredEffectRendering in rendering)
		{
			if (((censoredRectangleOverlay.UseDefaultCensoredRendering || censoredEffectRendering.GUID == 0L) && censoredEffectRendering.GUID == setting.DefaultRenderingForAnimationCensoring) || (!censoredRectangleOverlay.UseDefaultCensoredRendering && censoredEffectRendering.GUID == censoredRectangleOverlay.RenderingEffect))
			{
				renderingData = censoredEffectRendering;
			}
		}
		UlongAndGuid[] boneGroups = censoredRectangleOverlay.BoneGroups;
		foreach (UlongAndGuid ulongAndGuid in boneGroups)
		{
			bool flag = false;
			foreach (CensoredRectangleVisualInstance item in _censoredRectangleVisualInstance)
			{
				if (item.BoneGroupGUID == ulongAndGuid && item.Reason == reason)
				{
					flag = true;
					UpdateRectangle(item);
					break;
				}
			}
			if (!flag)
			{
				CensoredRectangleVisualInstance censoredRectangleVisualInstance = new CensoredRectangleVisualInstance
				{
					BoneGroupGUID = ulongAndGuid,
					Reason = reason
				};
				_censoredRectangleVisualInstance.Add(censoredRectangleVisualInstance);
				UpdateRectangle(censoredRectangleVisualInstance);
			}
		}
		void UpdateRectangle(CensoredRectangleVisualInstance rectangle)
		{
			rectangle.IsStillUsed = true;
			CensoredEffectBoneGroup censoredEffectBoneGroup = null;
			CensoredEffectBoneGroup[] boneGroups2 = setting.BoneGroups;
			foreach (CensoredEffectBoneGroup censoredEffectBoneGroup2 in boneGroups2)
			{
				if (censoredEffectBoneGroup2.GUID == rectangle.BoneGroupGUID)
				{
					censoredEffectBoneGroup = censoredEffectBoneGroup2;
					break;
				}
			}
			if (censoredEffectBoneGroup == null || censoredEffectBoneGroup.BonesToCoverUp == null || censoredEffectBoneGroup.BonesToCoverUp.Length == 0)
			{
				rectangle.Transform.localScale = Vector3.zero;
			}
			else
			{
				bool flag2 = false;
				if (rectangle.GameObject == null)
				{
					flag2 = true;
					rectangle.GameObject = new GameObject("NakednessCensorshipRectangle");
					rectangle.Transform = rectangle.GameObject.transform;
					rectangle.Transform.parent = base.transform.parent;
					rectangle.MeshFilter = rectangle.GameObject.AddComponent<MeshFilter>();
					rectangle.MeshRenderer = rectangle.GameObject.AddComponent<MeshRenderer>();
					rectangle.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
					rectangle.GameObject.layer = UnityLayersManager.Instance.GameObjects.AfterStencilBuffer;
				}
				if (rectangle.LastColor != renderingData.Color || rectangle.LastShaderType != renderingData.Shader || rectangle.LastMesh != renderingData.Mesh || rectangle.LastTexture != renderingData.Texture || rectangle.LastPixelSize != renderingData.PixelSize || rectangle.LastDoodleWobbleSpeed != renderingData.DoodleWobbleSpeed || rectangle.LastDoodleWobbleIntensity != renderingData.DoodleWobbleIntensity || rectangle.LastDoodleTiling != renderingData.DoodleTiling)
				{
					flag2 = true;
					rectangle.LastColor = renderingData.Color;
					rectangle.LastShaderType = renderingData.Shader;
					rectangle.LastMesh = renderingData.Mesh;
					rectangle.LastTexture = renderingData.Texture;
					rectangle.LastPixelSize = renderingData.PixelSize;
					rectangle.LastDoodleWobbleSpeed = renderingData.DoodleWobbleSpeed;
					rectangle.LastDoodleWobbleIntensity = renderingData.DoodleWobbleIntensity;
					rectangle.LastDoodleTiling = renderingData.DoodleTiling;
				}
				if (flag2)
				{
					rectangle.MeshFilter.mesh = ((renderingData.Mesh != 0) ? AssetManager.Instance.GetMesh(renderingData.Mesh) : HybridReferences.Instance.QuadMesh);
					if (rectangle.CurrentMaterial != null)
					{
						Object.Destroy(rectangle.CurrentMaterial);
					}
					rectangle.CurrentMaterial = MaterialBuilder.Init().WithLightingMethod(ShaderLightingMethod.Unlit).IsTransparent()
						.WithShaderType(renderingData.Shader)
						.WithColor(renderingData.Color)
						.BuildNew();
					if (renderingData.Texture != 0 && rectangle.CurrentMaterial.HasProperty("_MainTex"))
					{
						rectangle.CurrentTexture = AssetManager.Instance.GetTexture(renderingData.Texture);
						if (rectangle.CurrentTexture != null)
						{
							rectangle.CurrentMaterial.SetTexture("_MainTex", rectangle.CurrentTexture);
						}
					}
					else
					{
						rectangle.CurrentTexture = null;
					}
					if (renderingData.Shader == ShaderType.PixelCensoring)
					{
						rectangle.CurrentMaterial.SetFloat("_PixelSize", renderingData.PixelSize);
					}
					rectangle.MeshRenderer.material = rectangle.CurrentMaterial;
					if (renderingData.Shader == ShaderType.Doodle)
					{
						rectangle.CurrentMaterial.SetFloat("_WobbleSpeed", renderingData.DoodleWobbleSpeed);
						rectangle.CurrentMaterial.SetVector("_WobbleIntensity", renderingData.DoodleWobbleIntensity);
						rectangle.CurrentMaterial.SetVector("_Tiling", renderingData.DoodleTiling);
					}
				}
				Plane plane = new Plane(playerCameraTransform.forward, playerCameraTransform.position);
				float num = 0f;
				float num2 = float.MaxValue;
				int num3 = -1;
				Vector3 vector = Vector3.zero;
				float num4 = 0f;
				for (int k = 0; k < censoredEffectBoneGroup.BonesToCoverUp.Length; k++)
				{
					BonesToCover bonesToCover = censoredEffectBoneGroup.BonesToCoverUp[k];
					if (bonesToCover != null && bonesToCover.BoneName != null && CharacterVisual.BoneTransformByName.ContainsKey(bonesToCover.BoneName) && (bonesToCover.OnlyEnableIfSliderIsActive == 0 || !(CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, bonesToCover.OnlyEnableIfSliderIsActive) < 0.5f)))
					{
						if (bonesToCover.Radius > num)
						{
							num = bonesToCover.Radius;
						}
						Vector3 vector2 = CharacterVisual.transform.right * bonesToCover.Offset.x + CharacterVisual.transform.up * bonesToCover.Offset.y + CharacterVisual.transform.forward * bonesToCover.Offset.z;
						Vector3 vector3 = CharacterVisual.BoneTransformByName[bonesToCover.BoneName].Transform.position + vector2;
						float num5 = Mathf.Max(0f, plane.GetDistanceToPoint(vector3) - bonesToCover.Radius);
						if (num5 < num2)
						{
							num3 = k;
							num2 = num5;
							vector = vector3;
							num4 = bonesToCover.Radius;
						}
					}
				}
				if (num3 == -1)
				{
					rectangle.Transform.localScale = Vector3.zero;
				}
				else
				{
					Vector3 vector4 = plane.ClosestPointOnPlane(vector);
					Vector3 vector5 = vector + num4 * (vector4 - vector).normalized;
					bool flag3 = false;
					float distanceToPoint = plane.GetDistanceToPoint(vector5);
					if (distanceToPoint < (0f - num) * 2f)
					{
						rectangle.Transform.localScale = Vector3.zero;
					}
					else
					{
						if (distanceToPoint <= playerCamera.nearClipPlane)
						{
							flag3 = true;
							vector5 = playerCameraTransform.position + playerCameraTransform.forward * (playerCamera.nearClipPlane * 1.01f);
						}
						Plane plane2 = new Plane(playerCameraTransform.forward, vector5);
						Plane horizontalPlane = default(Plane);
						Plane verticalPlane = default(Plane);
						Vector3 referencePos = default(Vector3);
						float minX = float.MaxValue;
						float maxX = float.MinValue;
						float minY = float.MaxValue;
						float maxY = float.MinValue;
						bool horizontalAndVerticalPlanesCreated = false;
						bool flag4 = false;
						for (int l = 0; l < censoredEffectBoneGroup.BonesToCoverUp.Length; l++)
						{
							BonesToCover bonesToCover2 = censoredEffectBoneGroup.BonesToCoverUp[l];
							float boneRadius;
							if (bonesToCover2 != null && bonesToCover2.BoneName != null && CharacterVisual.BoneTransformByName.ContainsKey(bonesToCover2.BoneName))
							{
								Vector3 vector6 = CharacterVisual.transform.right * bonesToCover2.Offset.x + CharacterVisual.transform.up * bonesToCover2.Offset.y + CharacterVisual.transform.forward * bonesToCover2.Offset.z;
								Vector3 vector7 = CharacterVisual.BoneTransformByName[bonesToCover2.BoneName].Transform.position + vector6;
								boneRadius = bonesToCover2.Radius;
								if (flag3)
								{
									Vector3 modifiedBonePosition = plane2.ClosestPointOnPlane(vector7);
									ConsiderBoneAsPartOfRectangle(modifiedBonePosition);
									flag4 = true;
								}
								else
								{
									Ray ray = new Ray(playerCameraTransform.position, (vector7 - playerCameraTransform.position).normalized);
									if (plane2.Raycast(ray, out var enter))
									{
										Vector3 point = ray.GetPoint(enter);
										if (Vector3.Distance(point, vector7) < 2f)
										{
											ConsiderBoneAsPartOfRectangle(point);
											flag4 = true;
										}
									}
								}
							}
							void ConsiderBoneAsPartOfRectangle(Vector3 vector8)
							{
								if (!horizontalAndVerticalPlanesCreated)
								{
									horizontalAndVerticalPlanesCreated = true;
									referencePos = vector8;
									horizontalPlane = new Plane(playerCameraTransform.up, referencePos);
									verticalPlane = new Plane(playerCameraTransform.right, referencePos);
								}
								Vector3 point2 = horizontalPlane.ClosestPointOnPlane(vector8);
								Vector3 point3 = verticalPlane.ClosestPointOnPlane(vector8);
								float distanceToPoint2 = verticalPlane.GetDistanceToPoint(point2);
								float distanceToPoint3 = horizontalPlane.GetDistanceToPoint(point3);
								if (minX > distanceToPoint2 - boneRadius)
								{
									minX = distanceToPoint2 - boneRadius;
								}
								if (maxX < distanceToPoint2 + boneRadius)
								{
									maxX = distanceToPoint2 + boneRadius;
								}
								if (minY > distanceToPoint3 - boneRadius)
								{
									minY = distanceToPoint3 - boneRadius;
								}
								if (maxY < distanceToPoint3 + boneRadius)
								{
									maxY = distanceToPoint3 + boneRadius;
								}
							}
						}
						if (flag4)
						{
							Vector3 position = referencePos + playerCameraTransform.right * Mathf.Lerp(minX, maxX, 0.5f) + playerCameraTransform.up * Mathf.Lerp(minY, maxY, 0.5f);
							position += -playerCameraTransform.transform.forward * censoredEffectBoneGroup.OffsetTowardsCamera;
							rectangle.Transform.position = position;
							rectangle.Transform.forward = playerCameraTransform.transform.forward;
							float num6 = (maxX - minX) * ((censoredEffectBoneGroup.ScaleMultiplier.x == 0f) ? 1f : censoredEffectBoneGroup.ScaleMultiplier.x);
							float num7 = (maxY - minY) * ((censoredEffectBoneGroup.ScaleMultiplier.y == 0f) ? 1f : censoredEffectBoneGroup.ScaleMultiplier.y);
							if (renderingData.ScaleWithBone && censoredEffectBoneGroup.NameOfTheBoneToScaleWith != null && censoredEffectBoneGroup.NameOfTheBoneToScaleWith.Length > 0 && CharacterVisual.BoneTransformByName.ContainsKey(censoredEffectBoneGroup.NameOfTheBoneToScaleWith))
							{
								BoneTransform boneTransform = CharacterVisual.BoneTransformByName[censoredEffectBoneGroup.NameOfTheBoneToScaleWith];
								num6 *= boneTransform.Transform.localScale.x;
								num7 *= boneTransform.Transform.localScale.y;
							}
							if (renderingData.PreserveTextureAspect && rectangle.CurrentTexture != null)
							{
								num6 = num7 * ((float)rectangle.CurrentTexture.width / (float)rectangle.CurrentTexture.height);
							}
							else if (renderingData.PreserveMeshAspect && (rectangle.CurrentTexture == null || !renderingData.PreserveTextureAspect))
							{
								if (num6 > num7)
								{
									num7 = num6;
								}
								else
								{
									num6 = num7;
								}
							}
							num6 *= renderingData.RectangleScale.x;
							num7 *= renderingData.RectangleScale.y;
							rectangle.Transform.localScale = new Vector3(num6, num7);
						}
						else
						{
							rectangle.Transform.localScale = Vector3.zero;
						}
						if (renderingData.Shader == ShaderType.PixelCensoring)
						{
							rectangle.CurrentMaterial.SetVector("_TransformPosition", rectangle.Transform.position);
						}
					}
				}
			}
		}
	}

	private void MarkAllRectanglesHasUnused()
	{
		foreach (CensoredRectangleVisualInstance item in _censoredRectangleVisualInstance)
		{
			item.IsStillUsed = false;
		}
	}

	private void DeleteAllUnusedRectangles()
	{
		for (int i = 0; i < _censoredRectangleVisualInstance.Count; i++)
		{
			CensoredRectangleVisualInstance censoredRectangleVisualInstance = _censoredRectangleVisualInstance[i];
			if (!censoredRectangleVisualInstance.IsStillUsed)
			{
				DeleteRectangle(censoredRectangleVisualInstance);
				_censoredRectangleVisualInstance.RemoveAt(i);
				i--;
			}
		}
	}

	private void DeleteRectangle(CensoredRectangleVisualInstance rectangle)
	{
		Object.Destroy(rectangle.CurrentMaterial);
		Object.Destroy(rectangle.GameObject);
	}

	private void DeleteAllRectangles()
	{
		foreach (CensoredRectangleVisualInstance item in _censoredRectangleVisualInstance)
		{
			DeleteRectangle(item);
		}
		_censoredRectangleVisualInstance.Clear();
	}

	private void OnDisable()
	{
		DeleteAllRectangles();
	}
}
