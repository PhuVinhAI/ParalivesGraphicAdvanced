using System.Collections.Generic;
using Setting;
using UnityEngine;

public class DeleteItemEvent : ParaMessageSystem<MessageDeleteItem>
{
	public override void UpdateMessage(MessageDeleteItem message)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		ItemObjectRoot itemObjectRoot = null;
		Vector3 originalPosition = Vector3.zero;
		ItemStates itemStates = Settings.Get<ItemStates>();
		if (!(message.ItemToDelete != null))
		{
			(itemObjectRoot, originalPosition) = FindObjectToDeleteInPlayer(player);
		}
		else
		{
			itemObjectRoot = message.ItemToDelete;
		}
		if (itemObjectRoot == null)
		{
			return;
		}
		int orGenerateActionId = GetOrGenerateActionId(message, player);
		DeleteItem(player, itemObjectRoot, originalPosition, orGenerateActionId, message.GiveMoney, message.GenerateUndoRedo, message.PlayAudio);
		if (player.ItemInPlacement != null && player.ItemInPlacement.Item == itemObjectRoot)
		{
			player.ItemInPlacement = null;
		}
		if (player.ItemSelected != null && player.ItemSelected == itemObjectRoot)
		{
			player.ItemSelected = null;
		}
		if (player.ItemBulldozed != null && player.ItemBulldozed == itemObjectRoot)
		{
			player.ItemBulldozed = null;
		}
		player.IsDoingCancelableAction = false;
		if (!(itemObjectRoot != null))
		{
			return;
		}
		LotManager.Instance.SetLotAssetOrTownLotSaveDirty(itemObjectRoot.LotPlacedOnGUID);
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(itemObjectRoot);
		if (!message.WriteMemory || !HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		List<MemoryDataItemStates> list = new List<MemoryDataItemStates>();
		foreach (KeyValuePair<ulong, float> stateValue in itemObjectRoot.StateValues)
		{
			if (itemStates.GetStateByGUID(stateValue.Key).InjectToMemories)
			{
				list.Add(new MemoryDataItemStates
				{
					StateGUID = stateValue.Key,
					Value = stateValue.Value
				});
			}
		}
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(character), MemoryLogType.LotItemSold, new MemoryData
			{
				ItemGUID = itemObjectRoot.CatalogueGUID,
				ItemInstanceID = itemObjectRoot.InstanceID,
				ItemSkinGUID = itemObjectRoot.CurrentSkinGUID,
				ItemStates = list.ToArray(),
				Value = itemObjectRoot.GetPrice()
			}, forceEvenPaused: true);
		}
	}

	private void DeleteItem(Player player, ItemObjectRoot itemToDelete, Vector3 originalPosition, int undoRedoActionId, bool giveMoney, bool generateUndoRedo, bool playAudio = true)
	{
		if (itemToDelete == null)
		{
			return;
		}
		if (player.ItemInPlacement != null && player.ItemInPlacement.Item == itemToDelete)
		{
			originalPosition = player.ItemInPlacement.OriginalPosition;
			player.IsDoingCancelableAction = false;
			player.HasSnap = false;
			player.ItemAlignmentLines.Clear();
			player.ItemSnapLines.Clear();
			player.FreezeCameraMovement = false;
			player.ItemSelected = null;
			player.ItemInPlacement = null;
			foreach (ItemMeshDeformation child in itemToDelete.GetChildren<ItemMeshDeformation>())
			{
				ItemManager.Instance.DirtyMeshDeformations.Add(child);
			}
		}
		if (itemToDelete.CharacterHoldingGUID != 0)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(itemToDelete.CharacterHoldingGUID);
			if (characterByGUID != null && characterByGUID.Data.CarriedItemInstanceID == itemToDelete.InstanceID)
			{
				characterByGUID.Data.CarriedItemInstanceID = -1;
			}
			itemToDelete.CharacterHoldingGUID = 0uL;
			ItemManager.Instance.RemoveAnimationItem(itemToDelete.CharacterHoldingGUID, itemToDelete.InstanceID);
		}
		ItemCubeTransform cubeTransform = itemToDelete.CubeTransform;
		int num = 0;
		if (!itemToDelete.IsBurnt && giveMoney)
		{
			num = itemToDelete.GetPrice();
		}
		MoneyManager.Instance.ChangeMoney(num, player.PlayerIndex, "DeleteItem", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\Items\\MessageDeleteItem.cs", 118);
		if (generateUndoRedo)
		{
			if (playAudio)
			{
				Settings.Get<Audio>().BuildMode.AudioDeleteItem.Play();
			}
			PlayerManager.Instance.Players[0].ShakeCamera(Settings.Get<CameraShake>().CameraShakeProfileDeleteItem);
		}
		if (originalPosition == Vector3.zero)
		{
			originalPosition = cubeTransform.LocalPosition;
		}
		if (generateUndoRedo)
		{
			DeleteItemAction action = new DeleteItemAction
			{
				GameFrame = Time.frameCount,
				ActionID = undoRedoActionId,
				Item = itemToDelete,
				OriginalPosition = originalPosition,
				MoneyChange = num
			};
			UndoRedoManager.Instance.AddAction(action, player.PlayerIndex);
		}
		PathfindingManager.Instance.DirtyObjectLists.ItemOnNavmesh.AddUnique(itemToDelete);
		itemToDelete.gameObject.SetActive(value: false);
		ItemManager.Instance.CheckItemOnItemSizes.Remove(itemToDelete);
		itemToDelete.IsPositionIllegal = false;
		ItemManager.Instance.RefreshFloorsInLotForItemHoles(itemToDelete);
		if (itemToDelete.IsWallItem && itemToDelete.WallSectionPlacedOn != null && itemToDelete.Hole != null && itemToDelete.Hole.WallHole)
		{
			ItemManager.Instance.RefreshWallsInFacadeForItemHoles(itemToDelete);
		}
		ItemObjectRoot itemPlacedOn = itemToDelete.ItemPlacedOn;
		if (itemPlacedOn != null && itemPlacedOn.ItemPlacementSlots.ContainsKey(itemToDelete.PlacementSlotPlacedOn) && itemPlacedOn.ItemPlacementSlots[itemToDelete.PlacementSlotPlacedOn].ItemOnInstanceID == itemToDelete.InstanceID)
		{
			itemPlacedOn.ItemPlacementSlots[itemToDelete.PlacementSlotPlacedOn].ItemOnInstanceID = -1;
		}
		if (player.PreviousItemOn != null && itemToDelete.PlacementSlotPlacedOn != 0L)
		{
			player.PreviousItemOn.IsOnSlot = false;
			if (player.PreviousItemOn.ItemPlacementSlots.ContainsKey(itemToDelete.PlacementSlotPlacedOn))
			{
				player.PreviousItemOn.ItemPlacementSlots[itemToDelete.PlacementSlotPlacedOn].ItemOnInstanceID = -1;
			}
			foreach (ItemMeshReference child2 in player.PreviousItemOn.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child2);
			}
			player.PreviousItemOn = null;
		}
		ItemObjectRoot itemAttachedTo = itemToDelete.ItemAttachedTo;
		if (itemAttachedTo != null && itemAttachedTo.ItemChairSlots.ContainsKey(itemToDelete.ChairSlotPlacedOn) && itemAttachedTo.ItemChairSlots[itemToDelete.ChairSlotPlacedOn].ItemInSlotInstanceID == itemToDelete.InstanceID)
		{
			itemAttachedTo.ItemChairSlots[itemToDelete.ChairSlotPlacedOn].ItemInSlotInstanceID = -1;
			itemAttachedTo.IsOnSlot = false;
			foreach (ItemMeshReference child3 in itemAttachedTo.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child3);
			}
		}
		bool flag = false;
		if (itemToDelete.FloorPlacedOn != null)
		{
			flag = !itemToDelete.FloorPlacedOn.isActiveAndEnabled;
		}
		foreach (ItemObjectRoot itemsAttachedToThi in itemToDelete.ItemsAttachedToThis)
		{
			if (itemsAttachedToThi != null && itemsAttachedToThi.gameObject.activeInHierarchy)
			{
				if (flag)
				{
					DeleteItem(player, itemsAttachedToThi, Vector3.zero, undoRedoActionId, giveMoney, generateUndoRedo);
				}
				else
				{
					itemsAttachedToThi.ItemAttachedTo = null;
				}
			}
		}
		foreach (ItemObjectRoot itemsOnThi in itemToDelete.ItemsOnThis)
		{
			if (itemsOnThi != null && itemsOnThi.gameObject.activeInHierarchy)
			{
				DeleteItem(player, itemsOnThi, Vector3.zero, undoRedoActionId, giveMoney, generateUndoRedo);
			}
		}
		if (player.PreviousItemOn != null)
		{
			player.PreviousItemOn.IsOnSlot = false;
			foreach (ItemMeshReference child4 in player.PreviousItemOn.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child4);
			}
			player.PreviousItemOn = null;
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				if (item.UsedItem.IsSome(out var value) && value.ItemInstanceID == itemToDelete.InstanceID)
				{
					item.UsedItem = ItemIDAndSlotOption.None;
				}
				if (item.TargetItem.IsSome(out var value2) && value2.ItemInstanceID == itemToDelete.InstanceID)
				{
					item.TargetItem = ItemIDAndSlotOption.None;
				}
				if (item.ItemInstanceID == itemToDelete.InstanceID)
				{
					item.ItemInstanceID = -1;
				}
			}
		}
	}

	private int GetOrGenerateActionId(MessageDeleteItem message, Player player)
	{
		int num = 0;
		if (message.UndoRedoActionId != -1)
		{
			return message.UndoRedoActionId;
		}
		if (message.CombineWithLastUndoRedo)
		{
			return PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).Player.UndoRedo.LastCreatedID;
		}
		return UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
	}

	private (ItemObjectRoot Item, Vector3 OriginalPosition) FindObjectToDeleteInPlayer(Player player)
	{
		ItemObjectRoot itemSelected = player.ItemSelected;
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		ItemObjectRoot itemBulldozed = player.ItemBulldozed;
		if ((itemSelected == null || itemSelected.IsLotMovementItem) && (itemInPlacement == null || itemInPlacement.Item.IsLotMovementItem) && itemBulldozed == null)
		{
			return (Item: null, OriginalPosition: Vector3.zero);
		}
		if (itemInPlacement != null && itemInPlacement.IsNewItem)
		{
			return (Item: null, OriginalPosition: Vector3.zero);
		}
		ItemObjectRoot item = ((!(itemSelected == null)) ? itemSelected : ((itemBulldozed == null) ? itemInPlacement.Item : itemBulldozed));
		Vector3 item2 = Vector3.zero;
		if (itemInPlacement != null)
		{
			item2 = itemInPlacement.OriginalPosition;
		}
		return (Item: item, OriginalPosition: item2);
	}
}
