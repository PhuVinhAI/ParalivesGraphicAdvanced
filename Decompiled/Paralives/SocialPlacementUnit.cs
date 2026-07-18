using System;
using Setting;
using UnityEngine;

public class SocialPlacementUnit
{
	public enum PositionTypes
	{
		Invalid,
		Floor,
		PostureOnItem,
		DontChange,
		TargetItemSlot
	}

	public ulong CharacterGUID;

	public PositionTypes PositionType;

	public Vector3 Position;

	public float TargetRotationY;

	public ulong InteractionGUIDToPerformOnItemSlot;

	public ulong ItemSlotGUID;

	public int ItemInstanceID;

	public override string ToString()
	{
		string fullName = AssetManager.Instance.GetCharacter(CharacterGUID).Data.FullName;
		switch (PositionType)
		{
		case PositionTypes.Floor:
			return $"\t\t- {fullName} : Standing at {Position} with rotation {TargetRotationY}\n";
		case PositionTypes.PostureOnItem:
		{
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(InteractionGUIDToPerformOnItemSlot);
			string name = ItemManager.Instance.GetItemByInstanceID(ItemInstanceID).name;
			return $"\t\t- {fullName} : Doing {interactionByGUID.DisplayName} on {name} at slot {ItemSlotGUID}\n";
		}
		case PositionTypes.DontChange:
			return "\t\t- " + fullName + " : Dont change\n";
		case PositionTypes.TargetItemSlot:
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(ItemInstanceID);
			string slotDisplayName = Settings.Get<ItemSlots>().GetSlotDisplayName(ItemSlotGUID);
			return $"\t\t- {fullName} : Usingitem {itemByInstanceID.name} on it's slot {slotDisplayName}({ItemSlotGUID})\n";
		}
		case PositionTypes.Invalid:
			return "\t\t- " + fullName + " : Invalid position\n";
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public static SocialPlacementUnit CreateDontMove(ulong characterGUID)
	{
		return new SocialPlacementUnit
		{
			CharacterGUID = characterGUID,
			PositionType = PositionTypes.DontChange
		};
	}

	public static SocialPlacementUnit CreateFloorPosition(ulong characterGUID, Vector3 position, float targetRotationY)
	{
		return new SocialPlacementUnit
		{
			CharacterGUID = characterGUID,
			PositionType = PositionTypes.Floor,
			Position = position,
			TargetRotationY = targetRotationY
		};
	}

	public static SocialPlacementUnit CreateTargetItemSlot(ulong characterGUID, int itemInstanceID, ulong itemSlotGUID, Vector3 position, float targetRotationY)
	{
		return new SocialPlacementUnit
		{
			CharacterGUID = characterGUID,
			PositionType = PositionTypes.TargetItemSlot,
			ItemInstanceID = itemInstanceID,
			ItemSlotGUID = itemSlotGUID,
			Position = position,
			TargetRotationY = targetRotationY
		};
	}

	public static SocialPlacementUnit CreatePosturedPosition(ulong characterGUID, Vector3 position, ulong itemSlotGUID, int itemInstanceID, ulong postureGUID, ulong interactionGUIDToPerformOnItemSlot)
	{
		return new SocialPlacementUnit
		{
			CharacterGUID = characterGUID,
			PositionType = PositionTypes.PostureOnItem,
			Position = position,
			ItemSlotGUID = itemSlotGUID,
			ItemInstanceID = itemInstanceID,
			InteractionGUIDToPerformOnItemSlot = interactionGUIDToPerformOnItemSlot
		};
	}

	public static SocialPlacementUnit CreateFromCandidatePosition(ulong characterGUID, SocialClusterCandidatePosition candidate)
	{
		if (candidate.Type == SocialClusterCandidatePosition.Types.Floor)
		{
			return CreateFloorPosition(characterGUID, candidate.Position, candidate.LookingAngleDegree);
		}
		return CreatePosturedPosition(characterGUID, candidate.Position, candidate.ItemSlotGUID, candidate.ItemInstanceID, candidate.PostureGUID, candidate.InteractionGUIDToPerformOnItemSlot);
	}
}
