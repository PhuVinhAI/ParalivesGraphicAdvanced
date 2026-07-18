using System.Collections.Generic;
using UnityEngine;

public struct SocialClusterCreationEnvironment
{
	public ulong TargetCharacterGUID;

	public bool TargetCharacterMovesAndTurn;

	public ulong TargetLotGUID;

	public Vector3 SocialTargetPosition;

	public Option<Vector3> OverrideLookAtPosition;

	public int TargetedItemId;

	public ulong ActionItemLocatorToLocomotionTo;

	public ulong ActionSlotTypeGuid;

	public float SocialTargetLookingAngleDegree;

	public int GroupSize;

	public float MinimumDistanceBetweenCharacters;

	public Vector2[] RoomPolygon;

	public List<SocialClusterRoomBlob> RoomBlobs;

	public float RoomBlobMaxDistance;

	public float RoomPolygonRaycastDistance;

	public int RoomPolygonRaycastCount;

	public override readonly string ToString()
	{
		string arg = "None";
		if (TargetCharacterGUID != 0)
		{
			arg = CharacterManager.Instance.GetCharacterByGUID(TargetCharacterGUID).Data.FullName;
		}
		return $"TargetCharacterGUID: {arg}, SocialTargetPosition: {SocialTargetPosition}," + $"SocialTargetLookingAngleDegree: {SocialTargetLookingAngleDegree}, GroupSize: {GroupSize}, " + $"MinimumDistanceBetweenCharacters: {MinimumDistanceBetweenCharacters}";
	}
}
