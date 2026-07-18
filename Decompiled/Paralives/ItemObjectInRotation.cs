using Unity.Mathematics;
using UnityEngine;

public class ItemObjectInRotation
{
	public ItemObjectRoot Item;

	public Vector3 ItemPositionOnStartRotation;

	public Vector3 MouseScreenPositionOnStartRotation;

	public ColliderType ColliderTypeOnStartRotation;

	public quaternion RotationOnStartRotation;

	public Vector3 StartObjectLookDirection;

	public bool DidRotate;

	public ulong ItemPlacementSlot;

	public ulong ChairSlot;
}
