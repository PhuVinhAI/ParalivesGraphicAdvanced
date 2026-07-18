using System.Collections.Generic;
using UnityEngine;

public class DropItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L || data.ItemInstanceID < 0)
		{
			return _errorResult;
		}
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _normalResult;
		}
		if (itemRoot.CharacterHoldingGUID != data.CharacterGUID)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID.Data.CarriedItemInstanceID == itemRoot.InstanceID)
		{
			characterByGUID.Data.CarriedItemInstanceID = -1;
		}
		itemRoot.CharacterHoldingGUID = 0uL;
		ItemManager.Instance.RemoveAnimationItem(data.CharacterGUID, itemRoot.InstanceID);
		if (outcome.DropOnFloor)
		{
			Vector3 localPosition = itemRoot.transform.localPosition;
			if (characterByGUID.Data.OnZoneWallPlatformObject != null)
			{
				itemRoot.FloorPlacedOn = characterByGUID.Data.OnZoneWallPlatformObject;
				localPosition.y = itemRoot.FloorPlacedOn.transform.position.y;
				ItemManager.Instance.ItemOnFloorInitialize.AddUnique(itemRoot);
			}
			else
			{
				itemRoot.PlacedOnTerrain = true;
				localPosition.y = TerrainManager.Instance.GetHeightAtWorldPosition(localPosition);
				ItemManager.Instance.ItemOnTerrainInitialize.AddUnique(itemRoot);
			}
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(itemRoot.CubeTransform);
			itemRoot.transform.localEulerAngles = Vector3.zero;
			itemRoot.transform.localPosition = localPosition;
			return _normalResult;
		}
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(data.ItemInstanceID);
		data.Interaction.TargetItem.IsSome(out var value);
		ulong num = 0uL;
		if (data.Interaction != null && value.ItemSlotGUID != null && value.ItemSlotGUID.Count > 0)
		{
			num = value.ItemSlotGUID[0];
		}
		ulong targetSlot = num;
		ItemObjectPlacementSlot validPlacementSlot = itemByInstanceID.GetValidPlacementSlot(outcome.ItemPlacementSlotsTypeGUID, targetSlot, new List<ItemObjectRoot> { itemRoot });
		if (validPlacementSlot != null)
		{
			validPlacementSlot.SetItemToSlot(itemRoot);
		}
		itemByInstanceID.ItemsOnThis.Add(itemRoot);
		itemRoot.ItemPlacedOn = itemByInstanceID;
		ItemManager.Instance.DirtyCubeTransforms.AddUnique(itemRoot.CubeTransform);
		ItemManager.Instance.ItemOnItemInitialize.AddUnique(itemRoot);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Drop item";
	}
}
