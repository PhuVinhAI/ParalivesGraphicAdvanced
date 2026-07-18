using System.Collections.Generic;
using UnityEngine;

public class ItemObjectInResize
{
	public ItemObjectRoot Item;

	public Vector3 StartPlanePosition;

	public Vector3 OriginalItemSize;

	public Vector3 OriginalPosition;

	public Vector2 DynamicPictureSize;

	public Vector2 DynamicPicturePadding;

	public WidgetSide ResizeSide;

	public float CurrentSnap;

	public List<ItemObjectChairSlot> ChairSlots = new List<ItemObjectChairSlot>();

	public List<ItemObjectPlacementSlot> PlacementSlots = new List<ItemObjectPlacementSlot>();
}
