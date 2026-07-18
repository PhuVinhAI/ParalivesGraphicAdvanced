using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateCharacterBoneDeformations : ParaSystemBase
{
	public override void Update()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return;
		}
		for (int i = 0; i < CharacterManager.Instance.CharactersToDeformBones.Count; i++)
		{
			foreach (KeyValuePair<string, BoneTransform> item in CharacterManager.Instance.CharactersToDeformBones[i].BoneTransformByName)
			{
				BoneTransform value = item.Value;
				Transform transform = value.Transform;
				if (value.HasCachedLocalPositionTransformation)
				{
					transform.localPosition = value.DefaultLocalPosition;
				}
				if (value.HasCachedLocalRotationTransformation)
				{
					transform.localRotation = Quaternion.Euler(value.DefaultLocalEulerAngle);
				}
				if (value.HasCachedLocalScaleTransformation)
				{
					transform.localScale = value.DefaultLocalScale;
				}
			}
		}
	}

	public override void LateUpdate()
	{
		DeformationSliders settingsDeformation = Settings.Get<DeformationSliders>();
		CharacterDeformationSliderManager instance = CharacterDeformationSliderManager.Instance;
		for (int i = 0; i < CharacterManager.Instance.CharactersToDeformBones.Count; i++)
		{
			CharacterVisual characterVisual = CharacterManager.Instance.CharactersToDeformBones[i];
			AssetCharacter character = AssetManager.Instance.GetCharacter(characterVisual.CharacterGUID);
			if (character != null)
			{
				character.Visual.Data.CurrentCharacterModel = character.GetCurrentCharacterModel();
				UpdateBoneDeformation(character, characterVisual, settingsDeformation, instance);
			}
		}
	}

	private void UpdateBoneDeformation(AssetCharacter assetCharacter, CharacterVisual characterVisual, DeformationSliders settingsDeformation, CharacterDeformationSliderManager characterDeformationSliderManager)
	{
		AssetCharacterVisualData data = assetCharacter.Visual.Data;
		if (characterVisual.IsInEdition || data.AreBoneDeformationsDirty || data.ForThumbnail || characterVisual.IsFakePhotoModeModel || !settingsDeformation.CacheBoneDeformationTransformationsForEachCharacter)
		{
			data.AreBoneDeformationsDirty = false;
			foreach (KeyValuePair<string, BoneTransform> item in characterVisual.BoneTransformByName)
			{
				BoneTransform value = item.Value;
				value.HasCachedLocalPositionTransformation = false;
				value.CachedLocalPosition = default(Vector3);
				value.HasCachedLocalRotationTransformation = false;
				value.CachedLocalRotation = default(Quaternion);
				value.CachedLocalEulerAngle = default(Vector3);
				value.HasCachedLocalScaleTransformation = false;
				value.CachedLocalScale = default(Vector3);
			}
			for (int i = 0; i < settingsDeformation.Sliders.Length; i++)
			{
				DeformationSlider deformationSlider = settingsDeformation.Sliders[i];
				if (deformationSlider.CharacterModelGUID != assetCharacter.Data.CurrentCharacterModelGUID || deformationSlider.BoneDeformationSliderItems == null)
				{
					continue;
				}
				float characterSliderValue = characterDeformationSliderManager.GetCharacterSliderValue(data, deformationSlider.GUID);
				if (characterSliderValue == -1f || (deformationSlider.OnlyApplyIfDeformationIsActive != 0L && characterDeformationSliderManager.GetCharacterSliderValue(data, deformationSlider.OnlyApplyIfDeformationIsActive) != 1f))
				{
					continue;
				}
				characterSliderValue = characterDeformationSliderManager.RemapDeformationSliderValuesWithRangeLimiting(deformationSlider, characterSliderValue, assetCharacter);
				if (characterSliderValue == deformationSlider.DefaultValue)
				{
					continue;
				}
				for (int j = 0; j < deformationSlider.BoneDeformationSliderItems.Length; j++)
				{
					BoneDeformationSliderItem boneDeformationSliderItem = deformationSlider.BoneDeformationSliderItems[j];
					float startRatio = boneDeformationSliderItem.StartRatio;
					float endRatio = boneDeformationSliderItem.EndRatio;
					if ((j != 0 && (characterSliderValue < startRatio || characterSliderValue > endRatio)) || !characterVisual.BoneTransformByName.TryGetValue(boneDeformationSliderItem.BoneName, out var value2))
					{
						continue;
					}
					float num = math.clamp((characterSliderValue - startRatio) / (endRatio - startRatio), 0f, 1f);
					if (boneDeformationSliderItem.Invert)
					{
						num = 1f - num;
					}
					if (boneDeformationSliderItem.BoneName == null)
					{
						Debug.LogWarning("Deformation " + deformationSlider.DisplayName + " has bone with no name");
					}
					else if (boneDeformationSliderItem.TransformType == BoneSliderItemType.LocalPosition)
					{
						value2.HasCachedLocalPositionTransformation = true;
						value2.CachedLocalPositionIsAdditive = boneDeformationSliderItem.AdditiveToAnimation;
						if (boneDeformationSliderItem.AdditiveToAnimation)
						{
							value2.CachedLocalPosition += (Vector3)boneDeformationSliderItem.Offset * num * boneDeformationSliderItem.DeformationMultiplier;
						}
						else
						{
							value2.CachedLocalPosition = value2.DefaultLocalPosition + (Vector3)boneDeformationSliderItem.Offset * num * boneDeformationSliderItem.DeformationMultiplier;
						}
					}
					else if (boneDeformationSliderItem.TransformType == BoneSliderItemType.LocalEulerAngle)
					{
						value2.HasCachedLocalRotationTransformation = true;
						value2.CachedLocalRotationIsAdditive = boneDeformationSliderItem.AdditiveToAnimation;
						if (boneDeformationSliderItem.AdditiveToAnimation)
						{
							value2.CachedLocalEulerAngle += (Vector3)boneDeformationSliderItem.Offset * num * boneDeformationSliderItem.DeformationMultiplier;
						}
						else
						{
							value2.CachedLocalRotation = Quaternion.Slerp(Quaternion.Euler(value2.DefaultLocalEulerAngle), Quaternion.Euler(value2.DefaultLocalEulerAngle + (Vector3)boneDeformationSliderItem.Offset), num * boneDeformationSliderItem.DeformationMultiplier);
						}
					}
					else if (boneDeformationSliderItem.TransformType == BoneSliderItemType.LocalScale)
					{
						value2.HasCachedLocalScaleTransformation = true;
						value2.CachedLocalScaleIsAdditive = boneDeformationSliderItem.AdditiveToAnimation;
						if (boneDeformationSliderItem.AdditiveToAnimation)
						{
							value2.CachedLocalScale += (Vector3)boneDeformationSliderItem.Offset * num * boneDeformationSliderItem.DeformationMultiplier;
						}
						else
						{
							value2.CachedLocalScale = value2.DefaultLocalScale + (Vector3)boneDeformationSliderItem.Offset * num * boneDeformationSliderItem.DeformationMultiplier;
						}
					}
				}
			}
		}
		foreach (KeyValuePair<string, BoneTransform> item2 in characterVisual.BoneTransformByName)
		{
			BoneTransform value3 = item2.Value;
			Transform transform = value3.Transform;
			if (value3.HasCachedLocalPositionTransformation)
			{
				if (value3.CachedLocalPositionIsAdditive)
				{
					transform.localPosition += value3.CachedLocalPosition;
				}
				else
				{
					transform.localPosition = value3.CachedLocalPosition;
				}
			}
			if (value3.HasCachedLocalRotationTransformation)
			{
				if (value3.CachedLocalRotationIsAdditive)
				{
					transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.Euler(transform.localEulerAngles + value3.CachedLocalEulerAngle), 1f);
				}
				else
				{
					transform.localRotation = value3.CachedLocalRotation;
				}
			}
			if (value3.HasCachedLocalScaleTransformation)
			{
				if (value3.CachedLocalScaleIsAdditive)
				{
					transform.localScale += value3.CachedLocalScale;
				}
				else
				{
					transform.localScale = value3.CachedLocalScale;
				}
			}
		}
		characterVisual.BoneTransformByName["HumanGameRig"].Transform.localScale = characterVisual.RootScale;
	}
}
