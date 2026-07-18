using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public struct ItemIDAndSlot
{
	public int ItemInstanceID;

	public List<ulong> ItemSlotGUID;

	public Vector3 LocatorPosition;

	public float LocatorRotation;

	public ulong LocatorTagGUID;

	public bool IsInvalid => ItemInstanceID == -1;

	public bool IsValid => ItemInstanceID != -1;

	public static ItemIDAndSlot Invalid => new ItemIDAndSlot(-1, null, Vector3.zero, 0f, 0uL);

	public ItemIDAndSlot(int instanceGUID, List<ulong> itemSlotsGUID, Vector3 locatorPosition, float locatorRotation, ulong locatorTagGuid)
	{
		ItemInstanceID = instanceGUID;
		ItemSlotGUID = itemSlotsGUID;
		LocatorPosition = locatorPosition;
		LocatorRotation = locatorRotation;
		LocatorTagGUID = locatorTagGuid;
	}

	public ItemIDAndSlot(int instanceGUID, ulong itemSlotsGUID, Vector3 locatorPosition, float locatorRotation, ulong locatorTagGuid)
	{
		ItemInstanceID = instanceGUID;
		ItemSlotGUID = new List<ulong> { itemSlotsGUID };
		LocatorPosition = locatorPosition;
		LocatorRotation = locatorRotation;
		LocatorTagGUID = locatorTagGuid;
	}

	public override string ToString()
	{
		return string.Format("({0}: {1}, {2}: {3}, {4}: {5}, {6}: {7})", "ItemInstanceID", ItemInstanceID, "ItemSlotGUID", string.Join(", ", ItemSlotGUID.Select((ulong x) => x.ToString()).ToArray()), "LocatorPosition", LocatorPosition, "LocatorRotation", LocatorRotation);
	}
}
