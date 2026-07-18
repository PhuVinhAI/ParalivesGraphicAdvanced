using System.Collections.Generic;
using UnityEngine;

public struct SocialClusterCharacter
{
	public ulong CharacterGUID;

	public Vector3 Position;

	public float LookingAngleDegree;

	public bool IsStanding;

	public List<ItemIDAndSlot> CurrentUsedItemSlots;

	public ulong CurrentPostureGUID;

	public ulong CarryingCharacterGUID;

	public ulong CarriedByCharacterGUID;
}
