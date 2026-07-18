using System.Collections.Generic;
using Animancer;
using Setting;
using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _animancer;

	public bool IsPlayingCheatAnimation;

	public List<GameObject> RaycastPrimitives = new List<GameObject>();

	public CharacterVisual CharacterVisual { get; set; }

	public ulong CurrentlyPlayingAnimationGUID { get; private set; }

	public GameObject RigRoot { get; private set; }

	public GameObject HeadRoot { get; private set; }

	public List<CurrentlyPlayingAnimationContainer> CurrentlyPlayingAnimationContainers { get; private set; } = new List<CurrentlyPlayingAnimationContainer>();

	public AssetRig AssetRig { get; private set; }

	public AnimancerState PreviousWalkState { get; set; }

	public void InitAnimator(CharacterVisual characterVisual, GameObject rigRoot)
	{
		RigRoot = rigRoot;
		HeadRoot = RigRoot.transform.FindGrandChild("Head").gameObject;
		CharacterVisual = characterVisual;
		ulong currentCharacterModelGUID = AssetManager.Instance.GetCharacter(CharacterVisual.CharacterGUID).Data.CurrentCharacterModelGUID;
		CharacterModels characterModels = Settings.Get<CharacterModels>();
		CharacterModel modelByGUID = characterModels.GetModelByGUID(currentCharacterModelGUID);
		ulong assetRigGUID = modelByGUID.AssetRigGUID;
		AssetRig = AssetManager.Instance.GetAsset(assetRigGUID) as AssetRig;
		if (modelByGUID.RaycastPrimitives != null)
		{
			RaycastPrimitive[] raycastPrimitives = modelByGUID.RaycastPrimitives;
			foreach (RaycastPrimitive raycastPrimitive in raycastPrimitives)
			{
				Transform transform = RigRoot.transform.FindGrandChild(raycastPrimitive.AttachedBoneName);
				if (transform != null)
				{
					GameObject gameObject = GameObject.CreatePrimitive(raycastPrimitive.PrimitiveType);
					gameObject.transform.parent = transform;
					gameObject.transform.localPosition = Vector3.zero + raycastPrimitive.Offset;
					gameObject.transform.localRotation = Quaternion.identity;
					gameObject.transform.localScale = raycastPrimitive.Scale;
					gameObject.transform.GetComponent<MeshRenderer>().enabled = characterModels.DebugDisplayRaycastPrimitive;
					gameObject.transform.name = CharacterVisual.CharacterGUID.ToString() ?? "";
					gameObject.layer = LayerMask.NameToLayer("CharacterVisual");
					RaycastTarget raycastTarget = gameObject.AddComponent<RaycastTarget>();
					raycastTarget.ColliderType = ColliderType.Character;
					raycastTarget.RaycastObject = gameObject;
					RaycastPrimitives.Add(gameObject);
				}
			}
		}
		GameObject gameObject2 = (modelByGUID.HasAvatar ? RigRoot : RigRoot.transform.GetChild(1).gameObject);
		Animator animator = gameObject2.AddComponent<Animator>();
		animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		animator.avatar = AssetRig.Avatar;
		_animancer = gameObject2.AddComponent<AnimancerComponent>();
		_animancer.ActionOnDisable = AnimancerComponent.DisableAction.Pause;
		_animancer.Animator = animator;
		_ = _animancer.Layers[0];
		_ = _animancer.Layers[1];
		_ = _animancer.Layers[2];
		_ = _animancer.Layers[3];
		ulong defaultCharacterCreatorIdleAnimation = modelByGUID.DefaultCharacterCreatorIdleAnimation;
		PlayAnimation(defaultCharacterCreatorIdleAnimation);
	}

	public void SetModeTimeToUnscaled()
	{
		_animancer.UpdateMode = AnimatorUpdateMode.UnscaledTime;
	}

	public AnimancerState PlayAnimation(ulong animationAssetGUID, AnimationContainerPlayingData animationContainerPlayingData = null, float fadeDuration = 0.25f, float playSpeed = 1f)
	{
		ulong animationContainerUniqueGUID = animationContainerPlayingData?.UniqueContainerGUID ?? 0;
		AnimationClip animationClip = AssetManager.Instance.GetAnimation(animationAssetGUID);
		if (animationClip == null)
		{
			return null;
		}
		Logger<CharacterAnimator>.GetLogger()?.LogCharacter(CharacterVisual.CharacterGUID, "Starting animation: " + animationClip.name + ".", "PlayAnimation", 107, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\CharacterAnimator.cs");
		int layerIndex = 0;
		AnimancerState state = null;
		AnimancerState animancerState = null;
		if (animationContainerPlayingData != null)
		{
			animancerState = GetAnimancerState(animationContainerUniqueGUID);
			switch (animationContainerPlayingData.CurrentlyPlayingAnimation.Layer)
			{
			case Setting.AnimancerLayer.Base:
				layerIndex = 0;
				break;
			case Setting.AnimancerLayer.DynamicAndMasked:
				layerIndex = 2;
				break;
			case Setting.AnimancerLayer.EmotionAndFace:
				layerIndex = 1;
				break;
			case Setting.AnimancerLayer.CarryingCharacter:
				layerIndex = 3;
				break;
			}
			Logger<CharacterAnimator>.GetLogger()?.LogCharacter(CharacterVisual.CharacterGUID, $"Calling animancer play animation {animationClip.name} on layer {layerIndex} with fade duration {fadeDuration} and play speed {playSpeed}.", "PlayAnimation", 131, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\CharacterAnimator.cs");
			state = _animancer.Layers[layerIndex].Play(animationClip, fadeDuration);
		}
		else
		{
			state = _animancer.Play(animationClip, fadeDuration);
		}
		state.Speed = playSpeed;
		state.Time = 0f;
		CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer = null;
		if (animationContainerUniqueGUID != 0L)
		{
			for (int i = 0; i < CurrentlyPlayingAnimationContainers.Count; i++)
			{
				if (CurrentlyPlayingAnimationContainers[i].AnimancerLayerIndex == layerIndex)
				{
					string text = CurrentlyPlayingAnimationContainers[i].AnimationUnit?.DisplayName ?? "Unknown";
					Logger<CharacterAnimator>.GetLogger()?.LogCharacter(CharacterVisual.CharacterGUID, $"Removing animation container at index {i}({CurrentlyPlayingAnimationContainers[i].ContainerGUID}) because we are about to start a new one playing animation {text} on layer {CurrentlyPlayingAnimationContainers[i].AnimancerLayerIndex}.", "PlayAnimation", 150, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\CharacterAnimator.cs");
					CurrentlyPlayingAnimationContainers.RemoveAt(i);
					break;
				}
			}
			animancerState?.Stop();
			currentlyPlayingAnimationContainer = new CurrentlyPlayingAnimationContainer
			{
				ContainerGUID = animationContainerUniqueGUID,
				AnimationAssetGUID = animationAssetGUID,
				AnimationUnit = animationContainerPlayingData.CurrentlyPlayingAnimation,
				AnimancerLayerIndex = layerIndex
			};
			CurrentlyPlayingAnimationContainers.Add(currentlyPlayingAnimationContainer);
			Logger<CharacterAnimator>.GetLogger()?.LogCharacter(CharacterVisual.CharacterGUID, $"Adding animation container: {currentlyPlayingAnimationContainer.ContainerGUID} on layerIndex {layerIndex}.", "PlayAnimation", 168, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\CharacterAnimator.cs");
		}
		AnimationMaskManager.Instance.RefreshAnimationMaskOnAllDynamicLayers(this);
		state.Events.OnEnd = delegate
		{
			Logger<CharacterAnimator>.GetLogger()?.LogCharacter(CharacterVisual.CharacterGUID, $"OnEnd of Animation {animationClip.name} ended on layer {layerIndex} for container GUID: {animationContainerUniqueGUID}.", "PlayAnimation", 175, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\CharacterAnimator.cs");
			if (animationContainerUniqueGUID != 0L)
			{
				RemoveAnimationContainer(animationContainerUniqueGUID);
			}
			if (layerIndex > 0)
			{
				_animancer.Layers[layerIndex].StartFade(0f, 0.25f);
			}
			state.Events = null;
		};
		if (currentlyPlayingAnimationContainer != null)
		{
			currentlyPlayingAnimationContainer.CurrentAnimancerState = state;
		}
		CurrentlyPlayingAnimationGUID = animationAssetGUID;
		return state;
	}

	public void StopAnimationContainer(ulong containerGUID)
	{
		foreach (CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer in CurrentlyPlayingAnimationContainers)
		{
			if (currentlyPlayingAnimationContainer.ContainerGUID == containerGUID)
			{
				_animancer.Layers[currentlyPlayingAnimationContainer.AnimancerLayerIndex].Stop();
				break;
			}
		}
		RemoveAnimationContainer(containerGUID);
	}

	private void RemoveAnimationContainer(ulong containerGUID)
	{
		for (int i = 0; i < CurrentlyPlayingAnimationContainers.Count; i++)
		{
			CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer = CurrentlyPlayingAnimationContainers[i];
			if (currentlyPlayingAnimationContainer.ContainerGUID == containerGUID)
			{
				string text = CurrentlyPlayingAnimationContainers[i].AnimationUnit?.DisplayName ?? "Unknown";
				Logger<CharacterAnimator>.GetLogger()?.LogCharacter(CharacterVisual.CharacterGUID, $"Removing animation container: {containerGUID} at index {i} playing animation {text} on layer {currentlyPlayingAnimationContainer.AnimancerLayerIndex}.", "RemoveAnimationContainer", 214, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\CharacterAnimator.cs");
				CurrentlyPlayingAnimationContainers.RemoveAt(i);
				if (currentlyPlayingAnimationContainer.AnimancerLayerIndex > 0)
				{
					AnimationMaskManager.Instance.RefreshAnimationMaskOnAllDynamicLayers(this);
				}
				break;
			}
		}
	}

	public bool IsCurrentContainerAnimationPlaying(ulong containerGUID)
	{
		foreach (CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer in CurrentlyPlayingAnimationContainers)
		{
			if (currentlyPlayingAnimationContainer.ContainerGUID == containerGUID)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasBaseLayerAnimationPlaying()
	{
		foreach (CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer in CurrentlyPlayingAnimationContainers)
		{
			if (currentlyPlayingAnimationContainer.AnimancerLayerIndex == 0)
			{
				return true;
			}
		}
		return false;
	}

	public void SetAvatarMaskOnLayer(AvatarMask avatarMask, int layerIndex)
	{
		string text = "";
		if (avatarMask != null)
		{
			for (int i = 0; i < 13; i++)
			{
				AvatarMaskBodyPart index = (AvatarMaskBodyPart)i;
				if (!avatarMask.GetHumanoidBodyPartActive(index))
				{
					if (text != "")
					{
						text += ", ";
					}
					text = text + index.ToString() + " ";
				}
			}
		}
		Logger<CharacterAnimator>.GetLogger()?.LogCharacter(CharacterVisual.CharacterGUID, string.Format("Setting avatar mask on layer {0} with mask: {1} - Masked body parts: {2}", layerIndex, avatarMask?.name ?? "null", text), "SetAvatarMaskOnLayer", 260, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\CharacterAnimator.cs");
		_animancer.Layers.SetMask(layerIndex, avatarMask);
	}

	public AnimancerState GetAnimancerState(ulong containerGUID)
	{
		List<ulong> list = CurrentlyPlayingAnimationContainers.ConvertAll((CurrentlyPlayingAnimationContainer x) => x.ContainerGUID);
		Logger<CharacterAnimator>.GetLogger()?.LogCharacter(CharacterVisual.CharacterGUID, string.Format("GetAnimancerState: {0} - CurrentlyPlayingAnimationContainers count: {1} - Containers GUIDs: {2}", containerGUID, list.Count, string.Join(", ", list)), "GetAnimancerState", 268, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\CharacterAnimator.cs");
		foreach (CurrentlyPlayingAnimationContainer currentlyPlayingAnimationContainer in CurrentlyPlayingAnimationContainers)
		{
			if (currentlyPlayingAnimationContainer.ContainerGUID == containerGUID)
			{
				return currentlyPlayingAnimationContainer.CurrentAnimancerState;
			}
		}
		return null;
	}

	public void SetRaycastPrimitiveActive(bool active)
	{
		foreach (GameObject raycastPrimitive in RaycastPrimitives)
		{
			raycastPrimitive.SetActive(active);
		}
	}
}
