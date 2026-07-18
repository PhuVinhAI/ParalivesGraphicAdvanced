using System;
using System.Collections.Generic;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnGUIDField("MeshGUID", "")]
public class EquipmentMesh
{
	[AlwaysHidden]
	public ulong GUID;

	[AssetInspector(AssetType.Mesh)]
	public ulong MeshGUID;

	public MeshTickness MeshTickness;

	public BodySides Side;

	[SettingItemReference(typeof(Equipment), "EquipmentSlots", true)]
	public UlongAndGuid[] MeshSlotGUIDs;

	public SlotBasedVisibilityEntry[] SlotBasedVisibilityEntries;

	public Action ActionTestDeformations;

	public bool HideBecauseOfSlotBasedVisibility(List<ulong> filledSlots)
	{
		if (SlotBasedVisibilityEntries == null || SlotBasedVisibilityEntries.Length == 0)
		{
			return false;
		}
		SlotBasedVisibilityEntry[] slotBasedVisibilityEntries = SlotBasedVisibilityEntries;
		foreach (SlotBasedVisibilityEntry slotBasedVisibilityEntry in slotBasedVisibilityEntries)
		{
			if (filledSlots.Contains(slotBasedVisibilityEntry.EquipmentSlot) != slotBasedVisibilityEntry.MustBeOccupied)
			{
				return true;
			}
		}
		return false;
	}
}
