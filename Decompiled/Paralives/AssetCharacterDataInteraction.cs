using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AssetCharacterDataInteraction
{
	public ulong GUID;

	public ulong InteractionSettingGUID;

	public Vector3 ClickedWorldPosition;

	public int ItemInstanceID = -1;

	public int ItemInstanceIDLoaded = -2;

	public ulong OwnerCharacterGUID;

	public ulong TargetCharacterGUID;

	public ulong LotGUID;

	public InteractionTarget Target;

	public InteractionRequirementsCheckData InteractionRequirementsCheckData;

	public AssetCharacterDataInteractionState State;

	public float CreatedFrameCount;

	public bool IsCancelling;

	public bool IsWaitingOnPathfindingToBeCancelled;

	public bool IsWaitingToBeSetRunning;

	public bool HasSuccessBeenDetermined;

	public bool IsSuccess;

	public int CharacterAnimationIndex;

	public bool AddHangoutOnDelete = true;

	public ItemIDAndSlotOption TargetItem = ItemIDAndSlotOption.None;

	public ItemIDAndSlotOption UsedItem = ItemIDAndSlotOption.None;

	public ulong TargetedLocatorTagGUID;

	public int ItemCreatedInstanceID;

	public List<(ulong, float)> CopiedItemStates = new List<(ulong, float)>();

	public List<CurrentAction> CurrentActionList;

	public int CurrentActionListIndex;

	public bool IsActionPerformedVisually;

	public bool IsFromIdleAutonomy;

	public bool IsFromForcedAutonomy;

	public AnimationContainerPlayingData AnimationContainerPlayingData;

	public MoveToItemLocatorData MoveToItemLocatorData;

	public List<ulong> AudioToStopIfInteractionEnds = new List<ulong>();

	public List<ulong> AudioToStopIfActionStops = new List<ulong>();

	public bool IsLocomotionRunning;

	public Option<float> LocomotionEndRotation;

	public ulong SocialClusterSettingGUID;

	public ulong SocialGroupGUID;

	public bool SocialGroupIsSolo;

	public ulong SocialGroupClusterGUID;

	public int SocialClusterIndex;

	public int SocialClusterAtIndexIsConsumed = -1;

	public Option<Vector3> SocialClusterOverrideLookAtPosition = Option<Vector3>.None;

	public ulong OriginalSkinGUID;

	public ulong FallbackSkinGUID;

	public ulong ChildInteractionGUID;

	public ulong ParentInteractionGUID;

	public ulong ForceInjectActionGUID;

	public ItemObjectRoot Item { get; set; }

	public bool IsFromAnyAutonomy
	{
		get
		{
			if (!IsFromIdleAutonomy)
			{
				return IsFromForcedAutonomy;
			}
			return true;
		}
	}

	public string MultitaskingCompatibilityReport { get; set; }

	public ulong OutfitTypeGUID { get; set; }

	public ulong SkinGUID
	{
		get
		{
			if (FallbackSkinGUID != 0L)
			{
				return FallbackSkinGUID;
			}
			return OriginalSkinGUID;
		}
	}

	public bool HasStarted => CurrentActionList != null;
}
