using System.Collections.Generic;
using UnityEngine;

public class ItemObjectInScale
{
	public ItemObjectRoot Item;

	public float LongestSide;

	public Vector3 StartPlanePosition;

	public Vector3 OriginalItemScale;

	public Vector3 OriginalPivot;

	public List<ItemObjectChairSlot> ChairSlots = new List<ItemObjectChairSlot>();

	public List<ItemObjectPlacementSlot> PlacementSlots = new List<ItemObjectPlacementSlot>();
}
