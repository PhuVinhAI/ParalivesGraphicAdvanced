using System;
using Setting;
using UnityEngine;

public struct SocialClusterCandidatePosition : IEquatable<SocialClusterCandidatePosition>
{
	public enum Types
	{
		Floor,
		Posture,
		ItemSlot
	}

	public Vector3 Position;

	public float LookingAngleDegree;

	public float LookingAngleFreedomDegree;

	public Types Type;

	public ulong PostureGUID;

	public ulong InteractionGUIDToPerformOnItemSlot;

	public ulong ItemSlotGUID;

	public int ItemInstanceID;

	public bool IsInSocialRoomPolygon;

	public SocialClusterRoomBlob SocialRoomBlob;

	public override readonly string ToString()
	{
		switch (Type)
		{
		case Types.Floor:
			return $"On Floor at {Position} at angle {LookingAngleDegree}";
		case Types.Posture:
		{
			Posture postureByGUID = Settings.Get<Actions>().GetPostureByGUID(PostureGUID);
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(InteractionGUIDToPerformOnItemSlot);
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(ItemInstanceID);
			return $"At {Position} Doing {interactionByGUID.DisplayName} with posture {postureByGUID.DisplayName} on item {itemByInstanceID.name} (instance {ItemInstanceID} slot {ItemSlotGUID})";
		}
		case Types.ItemSlot:
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(ItemInstanceID);
			string slotDisplayName = Settings.Get<ItemSlots>().GetSlotDisplayName(ItemSlotGUID);
			return $"At {Position} Looking at {LookingAngleDegree} at item {itemByInstanceID.name} (instance {ItemInstanceID}), on slot {slotDisplayName}({ItemSlotGUID})";
		}
		default:
			throw new NotImplementedException();
		}
	}

	public static SocialClusterCandidatePosition CreateItemSlot(Vector3 position, float lookingAngleDegree, ulong itemSlotGUID, int itemInstanceID)
	{
		return new SocialClusterCandidatePosition
		{
			Position = position,
			LookingAngleDegree = lookingAngleDegree,
			LookingAngleFreedomDegree = 360f,
			ItemSlotGUID = itemSlotGUID,
			ItemInstanceID = itemInstanceID,
			Type = Types.ItemSlot
		};
	}

	public static SocialClusterCandidatePosition CreateFloorPosition(Vector3 position, float lookingAngleDegree, ulong postureGUID)
	{
		return new SocialClusterCandidatePosition
		{
			Position = position,
			LookingAngleDegree = lookingAngleDegree,
			LookingAngleFreedomDegree = 360f,
			PostureGUID = postureGUID,
			Type = Types.Floor
		};
	}

	public static SocialClusterCandidatePosition CreatePosturePosition(Vector3 position, float lookingAngleDegree, float lookingAngleFreedomDegree, ulong itemSlotGUID, int itemInstanceID, ulong postureGUID, ulong interactionGUIDToPerformOnItemSlot)
	{
		return new SocialClusterCandidatePosition
		{
			Position = position,
			LookingAngleDegree = lookingAngleDegree,
			LookingAngleFreedomDegree = lookingAngleFreedomDegree,
			Type = Types.Posture,
			ItemSlotGUID = itemSlotGUID,
			ItemInstanceID = itemInstanceID,
			PostureGUID = postureGUID,
			InteractionGUIDToPerformOnItemSlot = interactionGUIDToPerformOnItemSlot
		};
	}

	public bool Equals(SocialClusterCandidatePosition other)
	{
		if (Type != other.Type)
		{
			return false;
		}
		if (Type == Types.Floor)
		{
			if (Position == other.Position && LookingAngleDegree == other.LookingAngleDegree && LookingAngleFreedomDegree == other.LookingAngleFreedomDegree)
			{
				return PostureGUID == other.PostureGUID;
			}
			return false;
		}
		if (Type == Types.ItemSlot)
		{
			if (Position == other.Position && ItemSlotGUID == other.ItemSlotGUID)
			{
				return ItemInstanceID == other.ItemInstanceID;
			}
			return false;
		}
		if (PostureGUID == other.PostureGUID && InteractionGUIDToPerformOnItemSlot == other.InteractionGUIDToPerformOnItemSlot && ItemSlotGUID == other.ItemSlotGUID)
		{
			return ItemInstanceID == other.ItemInstanceID;
		}
		return false;
	}
}
