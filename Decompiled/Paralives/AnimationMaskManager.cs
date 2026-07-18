using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using TriLibCore.Extensions;
using UnityEngine;

public sealed class AnimationMaskManager
{
	private static readonly Lazy<AnimationMaskManager> lazy = new Lazy<AnimationMaskManager>(() => new AnimationMaskManager());

	private List<AnimationMaskManagerMaskInstance> _avatarMaskInstances = new List<AnimationMaskManagerMaskInstance>();

	public static AnimationMaskManager Instance => lazy.Value;

	private AnimationMaskManager()
	{
	}

	public void RefreshAnimationMaskOnAllDynamicLayers(CharacterAnimator characterAnimator)
	{
		ulong characterGUID = characterAnimator.CharacterVisual.CharacterGUID;
		AssetCharacter characterAsset = AssetManager.Instance.GetCharacter(characterGUID);
		if (characterAsset == null)
		{
			return;
		}
		ulong characterModelGUID = characterAsset.Data.CurrentCharacterModelGUID;
		Animations animationSettings = Settings.Get<Animations>();
		foreach (CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer2 in characterAnimator.CurrentlyPlayingAnimationContainers)
		{
			currentlyPlayingAnimationContainer2.AnimationMaskSlotsToMask.Clear();
		}
		AnimationMaskSlot[] animationMaskSlots = animationSettings.AnimationMaskSlots;
		foreach (AnimationMaskSlot animationMaskSlot in animationMaskSlots)
		{
			if (animationMaskSlot.CharacterModel != 0 && animationMaskSlot.CharacterModel != characterModelGUID)
			{
				continue;
			}
			animationSettings.GetAnimationMaskSlotByGUID(animationMaskSlot.GUID);
			CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer = null;
			MaskSlotPriority maskSlotPriority = MaskSlotPriority.NotAnimated;
			foreach (CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer3 in characterAnimator.CurrentlyPlayingAnimationContainers)
			{
				AnimationUnit animationUnit = currentlyPlayingAnimationContainer3.AnimationUnit;
				MaskSlotPriority maskSlotPriority2 = MaskSlotPriority.Low;
				if (animationUnit.AnimationMaskingGroup != 0L)
				{
					AnimationMaskingGroup animationMaskingGroupByGUID = animationSettings.GetAnimationMaskingGroupByGUID(animationUnit.AnimationMaskingGroup);
					if (animationMaskingGroupByGUID != null)
					{
						AnimationMaskSlotPriority[] animationMaskSlots2 = animationMaskingGroupByGUID.AnimationMaskSlots;
						foreach (AnimationMaskSlotPriority animationMaskSlotPriority in animationMaskSlots2)
						{
							if (animationMaskSlotPriority.AnimationMaskSlot == animationMaskSlot.GUID)
							{
								maskSlotPriority2 = animationMaskSlotPriority.MaskSlotPriority;
								break;
							}
						}
					}
				}
				if (currentlyPlayingAnimationContainer3.AnimancerLayerIndex > 0 && maskSlotPriority2 == MaskSlotPriority.NotAnimated)
				{
					currentlyPlayingAnimationContainer3.AnimationMaskSlotsToMask.Add(animationMaskSlot.GUID);
				}
				if (currentlyPlayingAnimationContainer == null || maskSlotPriority2 > maskSlotPriority || (maskSlotPriority2 == maskSlotPriority && currentlyPlayingAnimationContainer3.StartUpTime < currentlyPlayingAnimationContainer.StartUpTime))
				{
					currentlyPlayingAnimationContainer = currentlyPlayingAnimationContainer3;
					maskSlotPriority = maskSlotPriority2;
				}
			}
			foreach (CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer4 in characterAnimator.CurrentlyPlayingAnimationContainers)
			{
				if (currentlyPlayingAnimationContainer4.AnimancerLayerIndex > 0 && currentlyPlayingAnimationContainer4 != currentlyPlayingAnimationContainer && !currentlyPlayingAnimationContainer4.AnimationMaskSlotsToMask.Contains(animationMaskSlot.GUID))
				{
					currentlyPlayingAnimationContainer4.AnimationMaskSlotsToMask.Add(animationMaskSlot.GUID);
				}
			}
		}
		foreach (CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer5 in characterAnimator.CurrentlyPlayingAnimationContainers)
		{
			if (currentlyPlayingAnimationContainer5.AnimancerLayerIndex == 0)
			{
				AvatarMask avatarMask = new AvatarMask();
				avatarMask.name = "CustomAvatarMask";
				avatarMask.AddTransformPath(characterAnimator.RigRoot.transform);
				continue;
			}
			Logger<AnimationMaskManager>.GetLogger()?.LogMsg(string.Format("Setting mask for animation {0} on layer {1} with slots to mask: {2}", currentlyPlayingAnimationContainer5.AnimationUnit.DisplayName, currentlyPlayingAnimationContainer5.AnimancerLayerIndex, string.Join(", ", currentlyPlayingAnimationContainer5.AnimationMaskSlotsToMask.Select((ulong guid) => animationSettings.GetAnimationMaskSlotByGUID(guid)?.DisplayName))), "RefreshAnimationMaskOnAllDynamicLayers", 104, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AnimationMaskManager.cs");
			AvatarMask avatarMask2 = GetOrCreateAvatarMask(currentlyPlayingAnimationContainer5.AnimationMaskSlotsToMask);
			characterAnimator.SetAvatarMaskOnLayer(avatarMask2, currentlyPlayingAnimationContainer5.AnimancerLayerIndex);
			currentlyPlayingAnimationContainer5.AvatarMask = avatarMask2;
		}
		AvatarMask GetOrCreateAvatarMask(List<ulong> animationMaskSlotsToMask)
		{
			if (animationMaskSlotsToMask == null || animationMaskSlotsToMask.Count == 0)
			{
				return null;
			}
			AvatarMask avatarMask3 = null;
			Animations animationSettings2 = Settings.Get<Animations>();
			List<string> values = (from x in animationMaskSlotsToMask
				select animationSettings2.GetAnimationMaskSlotByGUID(x)?.DisplayName into x
				where x != null
				select x).ToList();
			Logger<AnimationMaskManager>.GetLogger()?.LogMsg("Getting or creating AvatarMask for character " + characterAsset.Data.FullName + " with mask slots: " + string.Join(", ", values), "RefreshAnimationMaskOnAllDynamicLayers", 120, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\AnimationMaskManager.cs");
			foreach (AnimationMaskManagerMaskInstance avatarMaskInstance in _avatarMaskInstances)
			{
				if (avatarMaskInstance.AnimationMaskSlotGUIDsToMask.Length == animationMaskSlotsToMask.Count)
				{
					bool flag = true;
					ulong[] animationMaskSlotGUIDsToMask = avatarMaskInstance.AnimationMaskSlotGUIDsToMask;
					foreach (ulong item in animationMaskSlotGUIDsToMask)
					{
						if (!animationMaskSlotsToMask.Contains(item))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						avatarMask3 = avatarMaskInstance.AvatarMask;
					}
				}
			}
			if (avatarMask3 == null)
			{
				animationMaskSlotsToMask.ConvertAll((ulong guid) => Settings.Get<Animations>().GetAnimationMaskSlotByGUID(guid)?.DisplayName ?? "Unknown");
				CharacterManager.Instance.GetCharacterByGUID(characterGUID);
				avatarMask3 = new AvatarMask
				{
					name = "CustomAvatarMask"
				};
				for (int num2 = 0; num2 < 13; num2++)
				{
					AvatarMaskBodyPart index = (AvatarMaskBodyPart)num2;
					avatarMask3.SetHumanoidBodyPartActive(index, value: true);
				}
				Transform transform = characterAnimator.AssetRig.Rig.transform;
				Transform parent = transform.parent;
				transform.parent = null;
				avatarMask3.AddTransformPath(characterAnimator.AssetRig.Rig.transform, recursive: true);
				transform.parent = parent;
				foreach (ulong item2 in animationMaskSlotsToMask)
				{
					AnimationMaskSlot[] animationMaskSlots3 = animationSettings2.AnimationMaskSlots;
					foreach (AnimationMaskSlot animationMaskSlot2 in animationMaskSlots3)
					{
						if ((animationMaskSlot2.CharacterModel == 0 || animationMaskSlot2.CharacterModel == characterModelGUID) && animationMaskSlot2.GUID == item2)
						{
							if (animationMaskSlot2.AvatarMaskBodyParts != null)
							{
								EnumAndGuid<AvatarMaskBodyPart>[] avatarMaskBodyParts = animationMaskSlot2.AvatarMaskBodyParts;
								foreach (EnumAndGuid<AvatarMaskBodyPart> enumAndGuid in avatarMaskBodyParts)
								{
									avatarMask3.SetHumanoidBodyPartActive(enumAndGuid, value: false);
								}
							}
							if (animationMaskSlot2.AnimationMaskBones != null)
							{
								AnimationMaskBone[] animationMaskBones = animationMaskSlot2.AnimationMaskBones;
								foreach (AnimationMaskBone animationMaskBone in animationMaskBones)
								{
									var (num4, transform2) = GetBoneIndexFromBoneName(animationMaskBone.BoneName, characterAnimator.RigRoot.transform);
									if (num4 != -1)
									{
										avatarMask3.SetTransformActive(num4, value: false);
										for (int num5 = 0; num5 < transform2.transform.CountChild(); num5++)
										{
											avatarMask3.SetTransformActive(num4 + num5, value: false);
										}
									}
								}
							}
						}
					}
				}
				_avatarMaskInstances.Add(new AnimationMaskManagerMaskInstance
				{
					AvatarMask = avatarMask3,
					AnimationMaskSlotGUIDsToMask = animationMaskSlotsToMask.ToArray()
				});
			}
			return avatarMask3;
		}
	}

	private (int index, Transform transform) GetBoneIndexFromBoneName(string boneName, Transform transform)
	{
		int currentIndex = 0;
		return GetBoneIndexFromBoneName(boneName, transform, ref currentIndex);
	}

	private (int index, Transform transform) GetBoneIndexFromBoneName(string boneName, Transform transform, ref int currentIndex)
	{
		if (transform.name.Equals(boneName, StringComparison.OrdinalIgnoreCase))
		{
			return (index: currentIndex, transform: transform);
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			currentIndex++;
			var (num, item) = GetBoneIndexFromBoneName(boneName, transform.GetChild(i), ref currentIndex);
			if (num != -1)
			{
				return (index: num, transform: item);
			}
		}
		return (index: -1, transform: null);
	}
}
