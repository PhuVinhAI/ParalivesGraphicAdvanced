using UnityEngine;

public class ItemObjectInPlacement
{
	public ItemObjectRoot Item;

	public MoveItemAction OriginalMoveItemAction;

	public Vector3 OriginalPosition;

	public Quaternion OriginalRotation;

	public bool IsNewItem;

	public bool NeedToConsumeAMouseUp;

	public bool FromRotationWidget;

	public bool IsInOffset;

	public Vector3 LocalMouseOffset;

	public Vector3 OriginalMouseOffset;

	public Vector3 ResizeMoveOffset;

	public ColliderType LastColliderType;

	public GameObject LastCollidedObject;

	public Vector3 LastCollidedNormal;

	public ItemObjectRoot LastAttachedItem;

	public bool CursorTeleported;

	public Vector3 CursorTeleportPosition;

	public AssetLotDataItem InventoryItem;
}
