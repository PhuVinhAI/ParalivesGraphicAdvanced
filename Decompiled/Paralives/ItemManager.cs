using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class ItemManager
{
	private static ItemManager _instance;

	public List<ItemObjectRoot> AllItems = new List<ItemObjectRoot>();

	public List<ItemMeshReference> DirtyMeshes = new List<ItemMeshReference>();

	public List<ItemMeshReference> DirtyMaterials = new List<ItemMeshReference>();

	public List<ItemCubeTransform> DirtyCubeTransforms = new List<ItemCubeTransform>();

	public List<ItemObjectText> DirtyTexts = new List<ItemObjectText>();

	public List<ItemCubeTransform> DirtySizes = new List<ItemCubeTransform>();

	public List<ItemObjectRepeater> DirtyRepeaters = new List<ItemObjectRepeater>();

	public List<ItemObjectPicture> DirtyPictures = new List<ItemObjectPicture>();

	public List<ItemObjectPicture> DirtyFitPictures = new List<ItemObjectPicture>();

	public List<ItemObjectRoot> DirtyFlips = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> DirtyVisibilities = new List<ItemObjectRoot>();

	public List<ItemMeshDeformation> DirtyMeshDeformations = new List<ItemMeshDeformation>();

	public Dictionary<ItemMeshDeformation, int> DirtyMeshDeformationsWaitForFrames = new Dictionary<ItemMeshDeformation, int>();

	public List<ItemLODGroup> DirtyItemLODGroups = new List<ItemLODGroup>();

	public List<ItemObjectMannequin> DirtyMannequins = new List<ItemObjectMannequin>();

	public List<ItemObjectMannequin> DirtyMannequinsWaitForFrame = new List<ItemObjectMannequin>();

	public List<ItemObjectFitToRoomHeight> DirtyFitToRooms = new List<ItemObjectFitToRoomHeight>();

	public List<ItemObjectFitToRoomHeight> DirtyFitToRoomsNextFrame = new List<ItemObjectFitToRoomHeight>();

	public List<(ItemObjectRoot item, ulong state, ItemStateEvent stateEvent, float value, bool fromLoad, bool dirtyLot)> DirtyStates = new List<(ItemObjectRoot, ulong, ItemStateEvent, float, bool, bool)>();

	public List<ItemAudioTimerData> UpdateItemStateAudioTimers = new List<ItemAudioTimerData>();

	public List<ItemAudioTimerData> ItemStateAudiosToRemove = new List<ItemAudioTimerData>();

	public List<ItemLerpTimerData> UpdateItemStateLerp = new List<ItemLerpTimerData>();

	public List<ItemLerpTimerData> ItemStateLerpToRemove = new List<ItemLerpTimerData>();

	public List<ItemStateAnimationData> UpdateItemStateAnimations = new List<ItemStateAnimationData>();

	public List<ItemStateAnimationData> ItemStateAnimationToRemove = new List<ItemStateAnimationData>();

	public List<ItemObjectRoot> UpdateTimerStateEffectComponent = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> UpdateContextRequirementStateEffectComponent = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> UpdateItemsWithItemStateEffectBasedOnItemSize = new List<ItemObjectRoot>();

	public Dictionary<ItemObjectRoot, float> UpdateBrokenItemsForPuddles = new Dictionary<ItemObjectRoot, float>();

	public List<ItemObjectRoot> DirtyItemOnItem = new List<ItemObjectRoot>();

	public List<ItemWithFrameCounter> DirtyItemOnItemToItemWaitForFrames = new List<ItemWithFrameCounter>();

	public List<ItemObjectRoot> ItemOnItemInitialize = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> CheckItemOnItemSizes = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> DirtyItemAttachedToItem = new List<ItemObjectRoot>();

	public List<ItemWithFrameCounter> DirtyItemAttachedToItemWaitForFrames = new List<ItemWithFrameCounter>();

	public List<ItemObjectRoot> ItemOnWallInitialize = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> DirtyItemOnWall = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> DirtyItemOnWallCheckNextFrame = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> DirtyCheckIfItemStillOnWall = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> ItemOnFloorInitialize = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> ItemOnFloorInitializeNextFrame = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> DirtyItemOnFloor = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> DirtyCheckIfItemStillOnFloor = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> ItemOnTerrainInitialize = new List<ItemObjectRoot>();

	public List<ItemObjectRoot> DirtyItemOnTerrain = new List<ItemObjectRoot>();

	public List<ItemObjectMirror> Mirrors = new List<ItemObjectMirror>();

	public List<ItemObjectDoor> Doors = new List<ItemObjectDoor>();

	public List<ItemObjectClockHand> ClockHands = new List<ItemObjectClockHand>();

	public List<ItemEnabledByTargetObjectEnableStatus> EnabledByTargetObjectEnableStatuses = new List<ItemEnabledByTargetObjectEnableStatus>();

	public List<ItemObjectLight> Lights = new List<ItemObjectLight>();

	public List<ItemObjectSunbeam> ItemsThatCanHaveASunbeam = new List<ItemObjectSunbeam>();

	public List<ItemObjectRopeBetweenTwoItems> RopeBetweenTwoItems = new List<ItemObjectRopeBetweenTwoItems>();

	public List<ItemAnimation> AnimatedItems = new List<ItemAnimation>();

	public List<ItemObjectRoot> ItemsRenderingAsWalls = new List<ItemObjectRoot>();

	public List<VisibilityBasedOnItemWasDonatedToMuseum> MuseumItems = new List<VisibilityBasedOnItemWasDonatedToMuseum>();

	public Dictionary<ulong, List<AnimationItem>> AnimationItems = new Dictionary<ulong, List<AnimationItem>>();

	public List<ItemObjectSpawner> SpawnerObjects = new List<ItemObjectSpawner>();

	public List<ItemObjectSpawner> DirtySpawnerObjects = new List<ItemObjectSpawner>();

	public Dictionary<ulong, List<ItemObjectRoot>> SpawnersBySpawnGroup = new Dictionary<ulong, List<ItemObjectRoot>>();

	private Vector3 _puddleFinalSize = Vector3.zero;

	public static ItemManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ItemManager();
			}
			return _instance;
		}
	}

	public ItemObjectRoot ItemInEditionRoot { get; set; }

	public int ItemInEditionDirtyFrames { get; set; }

	public GameObject ItemInEdition { get; set; }

	public GameObject ItemForThumbnail { get; set; }

	public bool SeeFrontDoors { get; set; }

	public Vector3 PuddleFinalSize
	{
		get
		{
			if (_puddleFinalSize == Vector3.zero)
			{
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(Settings.Get<ItemBrokenness>().WaterPuddleItemGUID);
				GameObject gameObject = AssetManager.Instance.GetPrefab(itemByGUID.Prefab).Load(forEdition: false, isNestedPrefab: false, 0uL);
				ItemObjectRoot component = gameObject.GetComponent<ItemObjectRoot>();
				gameObject.transform.position = new Vector3(-1000f, -1000f, -1000f);
				_puddleFinalSize = component.CubeTransform.FinalSize;
				Object.Destroy(gameObject);
			}
			return _puddleFinalSize;
		}
		private set
		{
			_puddleFinalSize = value;
		}
	}

	public List<ItemObjectRoot> GetItemsInOwnLots()
	{
		if (PlayerManager.Instance.Players[0].IsEditingTown)
		{
			return AllItems;
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 0)
		{
			return new List<ItemObjectRoot>();
		}
		List<ItemObjectRoot> list = new List<ItemObjectRoot>();
		foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
		{
			list.AddRange(GetLotItems(ownedLot));
		}
		return list;
	}

	public List<ItemObjectRoot> GetLotItems(ulong lotGUID)
	{
		if (AssetManager.Instance.GetAsset(lotGUID) is AssetLot assetLot)
		{
			return assetLot.LotItems;
		}
		return new List<ItemObjectRoot>();
	}

	public ItemObjectRoot GetItemByInstanceID(int itemInstanceID)
	{
		if (itemInstanceID < 0)
		{
			return null;
		}
		for (int num = AllItems.Count - 1; num >= 0; num--)
		{
			if (AllItems[num] == null)
			{
				AllItems.RemoveAt(num);
			}
			else if (AllItems[num].InstanceID == itemInstanceID)
			{
				return AllItems[num];
			}
		}
		return null;
	}

	public AssetLot GetLotOfItemWithUsage(ItemObjectRoot item)
	{
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			if (currentPlayerHouseholdLot != null && currentPlayerHouseholdLot.ItemsWithUsageLevel.Contains(item))
			{
				return currentPlayerHouseholdLot;
			}
		}
		return null;
	}

	public void AddLotItem(ulong lotGUID, ItemObjectRoot item, bool fromLoad = false)
	{
		if (AssetManager.Instance.GetAsset(lotGUID) is AssetLot assetLot)
		{
			assetLot.LotItems.Add(item);
			if (!fromLoad)
			{
				LotManager.Instance.SetLotAssetOrTownLotSaveDirty(lotGUID);
			}
			assetLot.ItemsByCatalogueGUID.Clear();
		}
	}

	public void RemoveLotItem(ItemObjectRoot item)
	{
		if (AssetManager.Instance.GetAsset(item.LotPlacedOnGUID) is AssetLot assetLot && assetLot.LotItems.Contains(item))
		{
			assetLot.LotItems.Remove(item);
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(assetLot.GUID);
			assetLot.ItemsByCatalogueGUID.Clear();
		}
	}

	public void DestroyAllItems()
	{
		foreach (ItemObjectRoot allItem in AllItems)
		{
			if (allItem == null || allItem.gameObject == null)
			{
				continue;
			}
			foreach (ItemMeshReference child in allItem.GetChildren<ItemMeshReference>())
			{
				if (child.WasResized)
				{
					Object.Destroy(child.MeshFilter.mesh);
				}
			}
			Object.Destroy(allItem.gameObject);
		}
		foreach (KeyValuePair<ulong, List<AnimationItem>> animationItem in AnimationItems)
		{
			foreach (AnimationItem item in animationItem.Value)
			{
				if (item.ItemObject != null)
				{
					Object.Destroy(item.ItemObject);
				}
			}
		}
		AnimationItems.Clear();
		AllItems.Clear();
		ItemsRenderingAsWalls.Clear();
		MuseumItems.Clear();
		UpdateItemStateAudioTimers.Clear();
		UpdateItemStateLerp.Clear();
		UpdateItemStateAnimations.Clear();
		UpdateBrokenItemsForPuddles.Clear();
		UpdateTimerStateEffectComponent.Clear();
		UpdateContextRequirementStateEffectComponent.Clear();
		UpdateItemsWithItemStateEffectBasedOnItemSize.Clear();
		FireManager.Instance.ClearAllItemsOnFire();
		ItemLocatorManager.Instance.ItemsWithLocators.Clear();
		ItemSlotManager.Instance.ItemsWithSlots.Clear();
		BedDeformationManager.Instance.BedDeformationCharacters.Clear();
		AudioManager.Instance.ClearActiveAudiosWithItem();
		ItemTransparentVisualManager.Instance.TransparentItems.Clear();
		ItemTransparentVisualManager.Instance.WidgetItemReference.Clear();
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			List<ulong> ownedLots = HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots;
			for (int i = 0; i < ownedLots.Count; i++)
			{
				(AssetManager.Instance.GetAsset(HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots[i]) as AssetLot).ClearItems();
			}
		}
	}

	public void DisconnectItem(ItemObjectRoot item)
	{
		if (item.ItemPlacedOn != null)
		{
			ItemObjectPlacementSlot itemObjectPlacementSlotOfItemPlacedOn = GetItemObjectPlacementSlotOfItemPlacedOn(item.InstanceID);
			if (itemObjectPlacementSlotOfItemPlacedOn != null && itemObjectPlacementSlotOfItemPlacedOn.ItemOnInstanceID == item.InstanceID)
			{
				itemObjectPlacementSlotOfItemPlacedOn.ItemOnInstanceID = -1;
			}
			item.ItemPlacedOn.ItemsOnThis.Remove(item);
			item.ItemPlacedOn = null;
		}
		ItemOnItemInitialize?.Remove(item);
		item.FloorPlacedOn?.ItemsOnThis.Remove(item);
		item.WallSectionPlacedOn?.ItemsOnThis.Remove(item);
		item.FloorPlacedOn = null;
		item.WallSectionPlacedOn = null;
		if (item.CharacterHoldingGUID != 0)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item.CharacterHoldingGUID);
			RemoveAnimationItem(item.CharacterHoldingGUID, item.InstanceID);
			item.CharacterHoldingGUID = 0uL;
			item.CharacterHoldingBodyLocatorGUID = 0uL;
			characterByGUID.Data.CarriedItemInstanceID = -1;
		}
	}

	public void DestroyItem(ItemObjectRoot itemToDestroy)
	{
		if (itemToDestroy.IsWallItem && itemToDestroy.WallSectionPlacedOn != null)
		{
			itemToDestroy.WallSectionPlacedOn.ItemsOnThis.Remove(itemToDestroy);
		}
		if (itemToDestroy.FloorPlacedOn != null)
		{
			itemToDestroy.FloorPlacedOn.ItemsOnThis.Remove(itemToDestroy);
		}
		ItemOnItemInitialize.Remove(itemToDestroy);
		if (itemToDestroy.ItemPlacedOn != null)
		{
			if (itemToDestroy.PlacementSlotPlacedOn != 0L && itemToDestroy.ItemPlacedOn.ItemPlacementSlots.ContainsKey(itemToDestroy.PlacementSlotPlacedOn))
			{
				itemToDestroy.ItemPlacedOn.ItemPlacementSlots[itemToDestroy.PlacementSlotPlacedOn].ItemOnInstanceID = -1;
			}
			itemToDestroy.ItemPlacedOn.ItemsOnThis.Remove(itemToDestroy);
		}
		if (itemToDestroy.ItemAttachedTo != null)
		{
			itemToDestroy.ItemAttachedTo.ItemsAttachedToThis.Remove(itemToDestroy);
		}
		if (itemToDestroy.CharacterHoldingGUID != 0)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(itemToDestroy.CharacterHoldingGUID);
			if (characterByGUID != null && characterByGUID.Data.CarriedItemInstanceID == itemToDestroy.InstanceID)
			{
				characterByGUID.Data.CarriedItemInstanceID = -1;
			}
			itemToDestroy.CharacterHoldingGUID = 0uL;
			RemoveAnimationItem(itemToDestroy.CharacterHoldingGUID, itemToDestroy.InstanceID);
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(itemToDestroy.LotPlacedOnGUID);
		if (lotByGUID != null)
		{
			lotByGUID.ItemsByCatalogueGUID.Clear();
			lotByGUID.LotItems.Remove(itemToDestroy);
			lotByGUID.LoadedItems.Remove(itemToDestroy.InstanceID);
			lotByGUID.ItemsWithUsageLevel.Remove(itemToDestroy);
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemToDestroy.CatalogueGUID);
			if (itemByGUID != null && itemByGUID.Tag != null)
			{
				UlongAndGuid[] tag = itemByGUID.Tag;
				foreach (UlongAndGuid ulongAndGuid in tag)
				{
					if (lotByGUID.ItemsByTag.ContainsKey(ulongAndGuid) && lotByGUID.ItemsByTag[ulongAndGuid].Contains(itemToDestroy))
					{
						lotByGUID.ItemsByTag[ulongAndGuid].Remove(itemToDestroy);
					}
				}
			}
			foreach (ItemObjectPlacementSlot child in itemToDestroy.GetChildren<ItemObjectPlacementSlot>())
			{
				if (lotByGUID.ItemPlacementSlots.Contains(child))
				{
					lotByGUID.ItemPlacementSlots.Remove(child);
				}
			}
			foreach (ItemObjectChairSlot child2 in itemToDestroy.GetChildren<ItemObjectChairSlot>())
			{
				if (lotByGUID.ItemChairSlots.Contains(child2))
				{
					lotByGUID.ItemChairSlots.Remove(child2);
				}
			}
			LotManager.Instance.SetLotAssetOrTownLotSaveDirty(lotByGUID.GUID);
		}
		RemoveItem(itemToDestroy);
		ItemLocatorManager.Instance.TryRemovingItem(itemToDestroy);
		ItemSlotManager.Instance.TryRemoveItemFromSlotList(itemToDestroy);
		ItemTransparentVisualManager.Instance.TransparentItems.Remove(itemToDestroy);
		VisibilityBasedOnItemWasDonatedToMuseum componentInChildren = itemToDestroy.GetComponentInChildren<VisibilityBasedOnItemWasDonatedToMuseum>();
		if (componentInChildren != null && MuseumItems.Contains(componentInChildren))
		{
			MuseumItems.Remove(componentInChildren);
		}
		List<Object> children = itemToDestroy.GetChildren<ItemObjectSpawner>();
		if (children != null && children.Count > 0)
		{
			ItemObjectRoot spawnedItem = (children[0] as ItemObjectSpawner).SpawnedItem;
			if (spawnedItem != null)
			{
				DestroyItem(spawnedItem);
			}
		}
		Object.Destroy(itemToDestroy.gameObject);
	}

	public void RemoveItem(ItemObjectRoot item)
	{
		AllItems.Remove(item);
		ItemsRenderingAsWalls.Remove(item);
		DirtyCheckIfItemStillOnWall.Remove(item);
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			foreach (AssetCharacterDataInteraction item2 in character.Data.CurrentInteractionsInQueue)
			{
				if (item2.UsedItem.IsSome(out var value) && value.ItemInstanceID == item.InstanceID)
				{
					item2.UsedItem = ItemIDAndSlotOption.None;
				}
				if (item2.TargetItem.IsSome(out var value2) && value2.ItemInstanceID == item.InstanceID)
				{
					item2.TargetItem = ItemIDAndSlotOption.None;
				}
				if (item2.ItemInstanceID == item.InstanceID)
				{
					item2.ItemInstanceID = -1;
				}
			}
		}
	}

	public void DestroyObject(GameObject gameObject)
	{
		ItemObject component = gameObject.GetComponent<ItemObject>();
		ItemObjectRoot root = component.Root;
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(root.LotPlacedOnGUID);
		if (lotByGUID != null)
		{
			ItemObjectPlacementSlot[] componentsInChildren = component.GetComponentsInChildren<ItemObjectPlacementSlot>();
			foreach (ItemObjectPlacementSlot item in componentsInChildren)
			{
				if (lotByGUID.ItemPlacementSlots.Contains(item))
				{
					lotByGUID.ItemPlacementSlots.Remove(item);
				}
			}
			ItemObjectChairSlot[] componentsInChildren2 = component.GetComponentsInChildren<ItemObjectChairSlot>();
			foreach (ItemObjectChairSlot item2 in componentsInChildren2)
			{
				if (lotByGUID.ItemChairSlots.Contains(item2))
				{
					lotByGUID.ItemChairSlots.Remove(item2);
				}
			}
		}
		Object.Destroy(gameObject);
	}

	public ItemObjectRoot SpawnItemForThumbnail(ulong catalogueGUID, Color[] colors = null)
	{
		return SpawnItem(catalogueGUID, 0uL, 0uL, needToConsumeMouseUp: false, -1, forPlacement: false, isDuplicate: false, finishAssetCreation: false, fromLoad: false, colors);
	}

	public ItemObjectRoot SpawnItemForPlacement(ulong catalogueGUID, ulong lotGUID, bool needToConsumeMouseUp, int playerIndex, bool isDuplicate, Color[] colors = null)
	{
		return SpawnItem(catalogueGUID, 0uL, lotGUID, needToConsumeMouseUp, playerIndex, forPlacement: true, isDuplicate, finishAssetCreation: true, fromLoad: false, colors);
	}

	public ItemObjectRoot SpawnItemGeneric(ulong catalogueGUID, ulong lotGUID, bool fromLoad = false, Color[] colors = null)
	{
		return SpawnItem(catalogueGUID, 0uL, lotGUID, needToConsumeMouseUp: false, -1, forPlacement: false, isDuplicate: false, finishAssetCreation: true, fromLoad, colors);
	}

	public ItemObjectRoot SpawnItemGenericDuplicate(ulong catalogueGUID, ulong lotGUID, Color[] colors = null)
	{
		return SpawnItem(catalogueGUID, 0uL, lotGUID, needToConsumeMouseUp: false, -1, forPlacement: false, isDuplicate: true, finishAssetCreation: true, fromLoad: false, colors);
	}

	public ItemObjectRoot SpawnItemFromPrefab(ulong catalogueGUID, ulong prefabGUID, ulong lotGUID, Color[] colors = null)
	{
		return SpawnItem(catalogueGUID, prefabGUID, lotGUID, needToConsumeMouseUp: false, -1, forPlacement: false, isDuplicate: false, finishAssetCreation: true, fromLoad: false, colors);
	}

	private ItemObjectRoot SpawnItem(ulong catalogueGUID, ulong prefabGUID, ulong lotGUID, bool needToConsumeMouseUp, int playerIndex, bool forPlacement, bool isDuplicate, bool finishAssetCreation, bool fromLoad, Color[] colors = null)
	{
		AssetPrefab prefab;
		if (prefabGUID == 0L)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(catalogueGUID);
			if (itemByGUID == null)
			{
				Debug.LogError($"Could not load item with GUID {catalogueGUID} because no item with that GUID exists in the Item settings.");
				return null;
			}
			prefab = AssetManager.Instance.GetPrefab(itemByGUID.Prefab);
		}
		else
		{
			prefab = AssetManager.Instance.GetPrefab(prefabGUID);
		}
		if (prefab == null)
		{
			Debug.LogError($"Could not load item ({catalogueGUID}) because the prefab {prefabGUID} doesn't exist.");
			return null;
		}
		GameObject gameObject = prefab.Load(forEdition: false, isNestedPrefab: false, catalogueGUID);
		ItemObjectRoot component = gameObject.GetComponent<ItemObjectRoot>();
		component.Colors = colors;
		if (finishAssetCreation)
		{
			AssetPrefabUtils.FinishItemCreation(gameObject, catalogueGUID);
		}
		if (!isDuplicate)
		{
			ItemCubeTransform cubeTransform = component.CubeTransform;
			component.CatalogueGUID = catalogueGUID;
			component.OriginalSize = cubeTransform.Size;
		}
		if (forPlacement)
		{
			Vector3 vector = Vector3.zero;
			if (component.GetChildren<ItemObjectFitToRoomHeight>().Count > 0)
			{
				vector = new Vector3(0f, 0f, component.CubeTransform.Size.z / 2f);
			}
			PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.ItemInPlacement = new ItemObjectInPlacement
			{
				Item = component,
				IsNewItem = true,
				NeedToConsumeAMouseUp = needToConsumeMouseUp,
				OriginalMoveItemAction = new MoveItemAction
				{
					Item = component
				},
				LocalMouseOffset = vector,
				OriginalMouseOffset = vector
			};
			component.ToggleColliders(enabled: false);
			component.InstanceID = InstanceIDManager.Get();
			DirtyVisibilities.Remove(component);
			ItemLocatorManager.Instance.TryAddItemToLocatorList(component);
			ItemSlotManager.Instance.TryAddItemToSlotList(component);
			foreach (ulong key in component.StateValues.Keys)
			{
				DirtyStates.AddUnique((component, key, ItemStateEvent.OnEnter, 0f, true, true));
			}
		}
		else
		{
			AddUsageToItem(component);
			ItemFinderRuleManager.Instance.AddToItemByTagList(component);
		}
		if (lotGUID != 0L)
		{
			component.LotPlacedOnGUID = lotGUID;
			AddLotItem(component.LotPlacedOnGUID, component, fromLoad);
		}
		if (component.IsTransparent)
		{
			ItemTransparentVisualManager.Instance.TransparentItems.AddUnique(component);
		}
		component.CatalogueGUID = catalogueGUID;
		component.LotLayer = Settings.Get<LotItemLayers>().CurrentLotItemLayer;
		return component;
	}

	public void SetupComponents(ItemObjectRoot root, bool fromLoad = false)
	{
		ItemStateEffectBasedOnTimer component = root.GetComponent<ItemStateEffectBasedOnTimer>();
		if (component != null)
		{
			if (!fromLoad)
			{
				root.Timer = component.ItemEffectOnStateRule.Timer;
			}
			if (root.Timer > -1f)
			{
				UpdateTimerStateEffectComponent.Add(root);
			}
		}
		if (root.GetComponent<ItemStateEffectBasedOnContextRequirements>() != null)
		{
			UpdateContextRequirementStateEffectComponent.Add(root);
		}
		if (root.GetComponent<ItemStateEffectBasedOnItemSize>() != null)
		{
			UpdateItemsWithItemStateEffectBasedOnItemSize.Add(root);
		}
		VisibilityBasedOnItemWasDonatedToMuseum componentInChildren = root.GetComponentInChildren<VisibilityBasedOnItemWasDonatedToMuseum>();
		if (componentInChildren != null)
		{
			componentInChildren.InitializeComponent(root.LotPlacedOnGUID);
		}
		AddUsageToItem(root);
		AddChairSlot(root);
		AddPlacementSlot(root);
		ItemFinderRuleManager.Instance.AddToItemByTagList(root);
	}

	public GameObject SetupNestedGameObject(ItemObjectRoot root, Transform newParent, ulong prefabToSpawn)
	{
		AssetPrefab prefab = AssetManager.Instance.GetPrefab(prefabToSpawn);
		if (prefab == null)
		{
			return null;
		}
		GameObject gameObject = prefab.Load(forEdition: false, isNestedPrefab: true, 0uL);
		DirtyCubeTransforms.AddUnique(newParent.GetComponent<ItemCubeTransform>());
		DirtyCubeTransforms.AddUnique(gameObject.GetComponent<ItemCubeTransform>());
		ItemCubeTransform[] componentsInChildren = gameObject.GetComponentsInChildren<ItemCubeTransform>();
		foreach (ItemCubeTransform item in componentsInChildren)
		{
			DirtyCubeTransforms.AddUnique(item);
		}
		ItemObjectRoot component = gameObject.GetComponent<ItemObjectRoot>();
		foreach (ItemStateValue defaultStateValue in component.DefaultStateValues)
		{
			root.DefaultStateValues.Add(defaultStateValue);
		}
		Object.Destroy(component);
		gameObject.transform.SetParent(newParent);
		ItemObject[] componentsInChildren2 = gameObject.GetComponentsInChildren<ItemObject>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].Item.Root = root;
		}
		ItemMeshReference[] componentsInChildren3 = gameObject.GetComponentsInChildren<ItemMeshReference>();
		foreach (ItemMeshReference itemMeshReference in componentsInChildren3)
		{
			root.SetMesh(itemMeshReference.Item.GUID, itemMeshReference.AssetMesh, itemMeshReference.DefaultPadding);
		}
		return gameObject;
	}

	public void RefreshItem(ItemObjectRoot root)
	{
		SetupComponents(root, fromLoad: true);
		Dictionary<ulong, List<ItemObjectRoot>> itemsOnFirePerLot = FireManager.Instance.ItemsOnFirePerLot;
		if (root.IsOnFire)
		{
			if (!itemsOnFirePerLot.ContainsKey(root.LotPlacedOnGUID))
			{
				itemsOnFirePerLot.Add(root.LotPlacedOnGUID, new List<ItemObjectRoot> { root });
			}
			else
			{
				itemsOnFirePerLot[root.LotPlacedOnGUID].Add(root);
			}
		}
		if (root.IsBroken)
		{
			CheckBrokenessOfItem(root);
		}
		VisibilityBasedOnItemWasDonatedToMuseum componentInChildren = root.GetComponentInChildren<VisibilityBasedOnItemWasDonatedToMuseum>();
		if (componentInChildren != null)
		{
			componentInChildren.RefreshVisibility(0uL);
		}
		foreach (ulong key in root.StateValues.Keys)
		{
			DirtyStates.AddUnique((root, key, ItemStateEvent.OnEnter, 0f, true, true));
		}
	}

	public void RefreshItemSlots(ItemObjectRoot root)
	{
		ItemObjectRoot itemPlacedOn = root.ItemPlacedOn;
		if (itemPlacedOn != null && itemPlacedOn.ItemPlacementSlots.ContainsKey(root.PlacementSlotPlacedOn))
		{
			if (root.gameObject.activeInHierarchy)
			{
				itemPlacedOn.ItemPlacementSlots[root.PlacementSlotPlacedOn].ItemOnInstanceID = root.InstanceID;
			}
			else if (itemPlacedOn.ItemPlacementSlots[root.PlacementSlotPlacedOn].ItemOnInstanceID == root.InstanceID)
			{
				itemPlacedOn.ItemPlacementSlots[root.PlacementSlotPlacedOn].ItemOnInstanceID = -1;
			}
		}
		ItemObjectRoot itemAttachedTo = root.ItemAttachedTo;
		if (itemAttachedTo != null && itemAttachedTo.ItemChairSlots.ContainsKey(root.ChairSlotPlacedOn))
		{
			if (root.gameObject.activeInHierarchy)
			{
				itemAttachedTo.ItemChairSlots[root.ChairSlotPlacedOn].ItemInSlotInstanceID = root.InstanceID;
			}
			else if (itemAttachedTo.ItemChairSlots[root.ChairSlotPlacedOn].ItemInSlotInstanceID == root.InstanceID)
			{
				itemAttachedTo.ItemChairSlots[root.ChairSlotPlacedOn].ItemInSlotInstanceID = -1;
			}
		}
	}

	public int SpawnAnimationItem(ulong itemCatalogueGUID, ulong characterGUID, ulong bodyLocatorGUID, ulong itemSkinGUID, bool scaleWithCharacter, Color[] colorsToUse, Vector3 offsetTowardCharacterRotation, Vector3 angleOffset)
	{
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemCatalogueGUID);
		GameObject gameObject = AssetManager.Instance.GetPrefab(itemByGUID.Prefab).Load(forEdition: false, isNestedPrefab: false, 0uL);
		ItemObjectRoot component = gameObject.GetComponent<ItemObjectRoot>();
		component.CharacterHoldingGUID = characterGUID;
		if (colorsToUse != null)
		{
			component.Colors = colorsToUse;
		}
		if (component.Colors == null)
		{
			component.Colors = SwatchManager.Instance.GetColorsForObject(itemByGUID.SwatchGroup, itemByGUID.DefaultSwatch);
		}
		foreach (ItemStateValue defaultStateValue in component.DefaultStateValues)
		{
			if (!component.StateValues.ContainsKey(defaultStateValue.State))
			{
				component.StateValues.Add(defaultStateValue.State, defaultStateValue.DefaultValue);
			}
			DirtyStates.Add((component, defaultStateValue.State, ItemStateEvent.OnEnter, defaultStateValue.DefaultValue, false, false));
		}
		component.InstanceID = InstanceIDManager.Get();
		component.SetupSkin(itemSkinGUID);
		component.IsScaledToCharacterHeight = scaleWithCharacter;
		AllItems.Add(component);
		AddAnimationItem(characterGUID, bodyLocatorGUID, itemCatalogueGUID, gameObject, offsetTowardCharacterRotation, angleOffset);
		return component.InstanceID;
	}

	public void AddAnimationItem(ulong characterGUID, ulong bodyLocatorGUID, ulong itemCatalogueGUID, GameObject item, Vector3 offsetTowardCharacterRotation, Vector3 angleOffset)
	{
		if (!AnimationItems.ContainsKey(characterGUID))
		{
			AnimationItems.Add(characterGUID, new List<AnimationItem>());
		}
		AnimationItems[characterGUID].Add(new AnimationItem(bodyLocatorGUID, itemCatalogueGUID, item, offsetTowardCharacterRotation, angleOffset));
	}

	public Dictionary<(ulong itemCatalogueGUID, ulong bodyLocatorGUID), GameObject> GetAnimationItemsDictionnary(ulong characterGUID)
	{
		Dictionary<(ulong, ulong), GameObject> dictionary = new Dictionary<(ulong, ulong), GameObject>();
		if (AnimationItems.ContainsKey(characterGUID))
		{
			foreach (AnimationItem item in AnimationItems[characterGUID])
			{
				dictionary.Add((item.ItemCatalogueGUID, item.BodyLocatorGUID), item.ItemObject);
			}
		}
		return dictionary;
	}

	public List<AnimationItem> GetAnimationItems(ulong characterGUID)
	{
		if (AnimationItems.ContainsKey(characterGUID))
		{
			return AnimationItems[characterGUID];
		}
		return new List<AnimationItem>();
	}

	public void RemoveAnimationItem(ulong characterGUID, int itemInstanceID)
	{
		if (!AnimationItems.ContainsKey(characterGUID))
		{
			return;
		}
		List<AnimationItem> list = AnimationItems[characterGUID];
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list[num].ItemObject.GetComponent<ItemObjectRoot>().InstanceID == itemInstanceID)
			{
				list.RemoveAt(num);
			}
		}
		AnimationItems[characterGUID] = list;
	}

	public void DespawnAnimationItem(ulong itemCatalogueGUID, ulong characterGUID, ulong bodyLocatorGUID)
	{
		if (!AnimationItems.ContainsKey(characterGUID))
		{
			return;
		}
		List<AnimationItem> list = AnimationItems[characterGUID];
		for (int num = list.Count - 1; num >= 0; num--)
		{
			AnimationItem animationItem = list[num];
			if (animationItem.ItemCatalogueGUID == itemCatalogueGUID && animationItem.BodyLocatorGUID == bodyLocatorGUID)
			{
				Object.Destroy(animationItem.ItemObject);
				list.RemoveAt(num);
				AllItems.Remove(animationItem.ItemObject.GetComponent<ItemObjectRoot>());
			}
		}
		AnimationItems[characterGUID] = list;
	}

	public void ProcessStateEffectRule(ItemObjectRoot root, StateEffectRule effectRule, bool dirtyLot = true, bool instant = false)
	{
		if (effectRule == null)
		{
			return;
		}
		ulong state = effectRule.State;
		StateRuleEffect stateEffect = effectRule.StateEffect;
		if (root == null)
		{
			return;
		}
		bool flag = root.StateValues.ContainsKey(state);
		DirtyStates.Add((root, state, ItemStateEvent.OnExit, flag ? root.StateValues[state] : 0f, instant, dirtyLot));
		if (!flag && stateEffect != StateRuleEffect.AddState)
		{
			return;
		}
		if (flag)
		{
			switch (stateEffect)
			{
			case StateRuleEffect.AddState:
				return;
			case StateRuleEffect.SetValue:
				if (root.StateValues[state] == effectRule.Value)
				{
					return;
				}
				break;
			}
		}
		switch (stateEffect)
		{
		case StateRuleEffect.SetValue:
			root.StateValues[state] = effectRule.Value;
			break;
		case StateRuleEffect.AddValue:
			root.StateValues[state] += effectRule.Value;
			break;
		case StateRuleEffect.AddState:
			root.StateValues.Add(state, effectRule.Value);
			break;
		case StateRuleEffect.RemoveState:
			root.StateValues.Remove(state);
			break;
		}
		if (dirtyLot && root.LotPlacedOnGUID != 0L && HouseholdManager.Instance.CurrentPlayerHouseholdLotGUIDs.Contains(root.LotPlacedOnGUID))
		{
			AssetData asset = AssetManager.Instance.GetAsset(root.LotPlacedOnGUID);
			if (asset != null)
			{
				asset.IsSaveDirty = true;
			}
		}
		DirtyStates.Add((root, state, ItemStateEvent.OnEnter, 0f, instant, dirtyLot));
	}

	public void ProcessUpdateStateEffectRule(ItemObjectRoot root, ItemEffects effectRule)
	{
		ulong state = effectRule.State;
		StateRuleEffect stateEffect = effectRule.StateEffect;
		bool flag = root.StateValues.ContainsKey(state);
		if ((!flag && stateEffect != StateRuleEffect.AddState) || (flag && stateEffect == StateRuleEffect.AddState) || (stateEffect == StateRuleEffect.SetValue && root.StateValues[state] == effectRule.Value))
		{
			return;
		}
		switch (effectRule.StateEffect)
		{
		case StateRuleEffect.SetValue:
		{
			if (effectRule.Duration <= 0f)
			{
				root.StateValues[state] = effectRule.Value;
				break;
			}
			if (effectRule.Timer == 0f)
			{
				effectRule.InitialValue = root.StateValues[state];
			}
			float t = effectRule.Timer / effectRule.Duration;
			root.StateValues[state] = Mathf.Lerp(effectRule.InitialValue, effectRule.Value, t);
			effectRule.Timer += ParaTime.DeltaMinute;
			if (effectRule.Timer > effectRule.Duration)
			{
				root.StateValues[state] = effectRule.Value;
				effectRule.Timer = 0f;
			}
			break;
		}
		case StateRuleEffect.AddValue:
			if (!root.StateTargets.ContainsKey(state))
			{
				root.StateTargets.Add(state, root.StateValues[state] + effectRule.Value);
			}
			if (effectRule.Duration <= 0f || effectRule.Value == 0f)
			{
				root.StateValues[state] = effectRule.Value;
				break;
			}
			root.StateValues[state] += effectRule.Value / (effectRule.Duration / ParaTime.DeltaMinute);
			if (effectRule.Value > 0f && root.StateValues[state] > root.StateTargets[state])
			{
				root.StateValues[state] = root.StateTargets[state];
				root.StateTargets.Remove(state);
			}
			if (effectRule.Value < 0f && root.StateValues[state] < root.StateTargets[state])
			{
				root.StateValues[state] = root.StateTargets[state];
				root.StateTargets.Remove(state);
			}
			break;
		case StateRuleEffect.AddState:
			if (!root.StateTargets.ContainsKey(state))
			{
				root.StateValues.Add(state, effectRule.Value);
			}
			break;
		case StateRuleEffect.RemoveState:
			if (root.StateTargets.ContainsKey(state))
			{
				root.StateValues.Remove(state);
			}
			break;
		}
		DirtyStates.Add((root, state, ItemStateEvent.OnEnter, 0f, false, true));
	}

	public bool CopyStateFromItemToInteraction(ItemEffects changeStateEffect, AssetCharacterDataInteraction interaction, ItemObjectRoot item)
	{
		if (changeStateEffect == null)
		{
			return false;
		}
		ulong copiedState = changeStateEffect.State;
		float item2 = 0f;
		bool flag = false;
		foreach (KeyValuePair<ulong, float> stateValue in item.StateValues)
		{
			if (stateValue.Key == copiedState)
			{
				flag = true;
				item2 = stateValue.Value;
			}
		}
		if (changeStateEffect.StateEffect == StateRuleEffect.RemoveState)
		{
			int num = interaction.CopiedItemStates.FindIndex(((ulong, float) t) => t.Item1 == copiedState);
			if (num != -1)
			{
				interaction.CopiedItemStates.RemoveAt(num);
			}
			return true;
		}
		if (!flag || interaction == null || interaction.CopiedItemStates == null)
		{
			return false;
		}
		for (int num2 = 0; num2 < interaction.CopiedItemStates.Count; num2++)
		{
			if (interaction.CopiedItemStates[num2].Item1 == copiedState)
			{
				interaction.CopiedItemStates[num2] = (copiedState, item2);
				return true;
			}
		}
		interaction.CopiedItemStates.Add((copiedState, item2));
		return true;
	}

	public void AddUsageToItem(ItemObjectRoot root)
	{
		if (!(AssetManager.Instance.GetAsset(root.LotPlacedOnGUID) is AssetLot assetLot))
		{
			return;
		}
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		Bills bills = Settings.Get<Bills>();
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(root.CatalogueGUID);
		if (itemByGUID == null)
		{
			return;
		}
		if (!itemByGUID.IgnoreUsageLevelFromTags)
		{
			if (itemByGUID.Tag == null)
			{
				return;
			}
			UsageLevel[] usageLevels = bills.UsageLevels;
			foreach (UsageLevel usageLevel in usageLevels)
			{
				if (usageLevel.Tags == null || usageLevel.Tags.Length == 0)
				{
					continue;
				}
				UlongAndGuid[] tags = usageLevel.Tags;
				foreach (UlongAndGuid ulongAndGuid in tags)
				{
					UlongAndGuid[] tag = itemByGUID.Tag;
					foreach (UlongAndGuid ulongAndGuid2 in tag)
					{
						if (buildModeCatalogTags.IsTagOrChildOfTag(ulongAndGuid2, ulongAndGuid, force: true))
						{
							root.UsageLevels.Add(usageLevel.GUID);
						}
					}
				}
			}
		}
		else if (itemByGUID.UsageLevels != null && itemByGUID.UsageLevels.Length != 0)
		{
			UlongAndGuid[] tags = itemByGUID.UsageLevels;
			foreach (UlongAndGuid ulongAndGuid3 in tags)
			{
				root.UsageLevels.Add(ulongAndGuid3);
			}
		}
		if (root.UsageLevels != null && root.UsageLevels.Count > 0)
		{
			assetLot.ItemsWithUsageLevel.AddUnique(root);
		}
	}

	public void AddPlacementSlot(ItemObjectRoot root)
	{
		if (!(AssetManager.Instance.GetAsset(root.LotPlacedOnGUID) is AssetLot assetLot))
		{
			return;
		}
		foreach (ItemObjectPlacementSlot child in root.GetChildren<ItemObjectPlacementSlot>())
		{
			if (child.isActiveAndEnabled)
			{
				assetLot.ItemPlacementSlots.AddUnique(child);
			}
		}
	}

	public void AddChairSlot(ItemObjectRoot root)
	{
		if (!(AssetManager.Instance.GetAsset(root.LotPlacedOnGUID) is AssetLot assetLot))
		{
			return;
		}
		foreach (ItemObjectChairSlot child in root.GetChildren<ItemObjectChairSlot>())
		{
			if (child.isActiveAndEnabled)
			{
				assetLot.ItemChairSlots.AddUnique(child);
			}
		}
	}

	public float EvaluateItemStateOverride(float value, ulong stateGUID, ItemObjectRoot itemRoot)
	{
		ItemState stateByGUID = Settings.Get<ItemStates>().GetStateByGUID(stateGUID);
		if (stateByGUID == null || stateByGUID.OverrideStateRequirements == null)
		{
			return value;
		}
		ContextRequirement[] overrideStateRequirements = stateByGUID.OverrideStateRequirements;
		foreach (ContextRequirement contextRequirement in overrideStateRequirements)
		{
			if (ContextEvaluationManager.Instance.Evaluate(contextRequirement, new ContextData
			{
				ItemReference = itemRoot
			}))
			{
				return contextRequirement.Score;
			}
		}
		return value;
	}

	public int GetCreatedItemInstanceIDFromInteraction(ulong characterGUID)
	{
		List<AssetCharacterDataInteraction> currentInteractionsInQueue = AssetManager.Instance.GetCharacter(characterGUID).Data.CurrentInteractionsInQueue;
		for (int i = 0; i < currentInteractionsInQueue.Count; i++)
		{
			AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[i];
			if (assetCharacterDataInteraction.State == AssetCharacterDataInteractionState.Running && assetCharacterDataInteraction.IsActionPerformedVisually)
			{
				return assetCharacterDataInteraction.ItemCreatedInstanceID;
			}
		}
		return -1;
	}

	public void CheckBrokenessOfItem(ItemObjectRoot root)
	{
		bool flag = false;
		UlongAndGuid[] waterUsageLevelsReference = Settings.Get<ItemBrokenness>().WaterUsageLevelsReference;
		foreach (UlongAndGuid ulongAndGuid in waterUsageLevelsReference)
		{
			if (root.UsageLevels.Contains(ulongAndGuid))
			{
				flag = true;
				break;
			}
		}
		if (!UpdateBrokenItemsForPuddles.ContainsKey(root) && flag)
		{
			UpdateBrokenItemsForPuddles.Add(root, 0f);
		}
	}

	public ItemObjectRoot[] GetItemRootsInRadius(ItemObjectRoot itemOrigin, float radius)
	{
		int layerMask = RaycastSystem.GenerateMask(includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: true, includeResizeWidget: false, includeUnraycastableObjects: true, includeInvisibleWalls: false, includeInvisibleFloors: false);
		Collider[] array = Physics.OverlapSphere(itemOrigin.transform.position, radius, layerMask);
		List<(ItemObjectRoot, float)> list = new List<(ItemObjectRoot, float)>();
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			ItemObjectRoot component = array2[i].GetComponent<ItemObjectRoot>();
			if (component != null && itemOrigin != component && component.gameObject.activeInHierarchy && itemOrigin.LotPlacedOnGUID == component.LotPlacedOnGUID)
			{
				float item = Vector3.Distance(itemOrigin.transform.position, component.transform.position);
				list.Add((component, item));
			}
		}
		list.Sort(((ItemObjectRoot root, float distance) a, (ItemObjectRoot root, float distance) b) => a.distance.CompareTo(b.distance));
		ItemObjectRoot[] array3 = new ItemObjectRoot[list.Count];
		for (int num = 0; num < list.Count; num++)
		{
			array3[num] = list[num].Item1;
		}
		return array3;
	}

	public bool CheckOverlapBox(ItemObjectRoot originItem, Vector3 spawnPoint, Vector3 finalSize, bool inSameFloorRequirement = false, bool allowTerrain = false)
	{
		Collider[] array = new Collider[10];
		Vector3 halfExtents = new Vector3(finalSize.x / 2f, 0.5f, finalSize.z / 2f);
		int mask = RaycastSystem.GenerateMask(includeTerrain: true, includeFloor: true, includeWalls: true, includeObjects: true, includeResizeWidget: false, includeUnraycastableObjects: true, includeInvisibleWalls: false, includeInvisibleFloors: false);
		int num = Physics.OverlapBoxNonAlloc(spawnPoint, halfExtents, array, originItem.transform.rotation, mask);
		bool flag = false;
		bool result = true;
		for (int i = 0; i < num; i++)
		{
			Collider collider = array[i];
			if (collider.TryGetComponent<ItemObjectRoot>(out var component) && component.PathfindingImpact != PathfindingImpact.CanBeWalkedOn)
			{
				return false;
			}
			if (collider.TryGetComponent<SegmentWallSectionRenderer>(out var _))
			{
				return false;
			}
			TerrainChunk component4;
			if (collider.TryGetComponent<ZoneWallPlatformRenderer>(out var component3))
			{
				if (inSameFloorRequirement && originItem.FloorPlacedOn != component3.WallZonePlatform && !component3.WallZonePlatform.IsCeiling)
				{
					return false;
				}
				result = (flag = true);
			}
			else if (!flag && collider.TryGetComponent<TerrainChunk>(out component4))
			{
				result = allowTerrain;
			}
		}
		return result;
	}

	public void RefreshWallsInFacadeForItemHoles(ItemObjectRoot item)
	{
		SegmentManager instance = SegmentManager.Instance;
		if (!item.WallSectionPlacedOn.IsFence)
		{
			instance.DirtyMeshes.AddUnique(item.WallSectionPlacedOn.Wall);
		}
		foreach (SegmentObject lotSegment in instance.GetLotSegments(item.LotPlacedOnGUID))
		{
			SegmentWallObject segmentWallObject = (SegmentWallObject)lotSegment;
			if (segmentWallObject == item.WallSectionPlacedOn.Wall || !lotSegment.isActiveAndEnabled || lotSegment.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				if (instance.IsOnSameFacade(wallSection, item.WallSectionPlacedOn))
				{
					instance.DirtyMeshes.AddUnique(lotSegment);
				}
			}
		}
	}

	public void RefreshFloorsInLotForItemHoles(ItemObjectRoot item)
	{
		if (item.IsWallItem || item.Hole == null)
		{
			return;
		}
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(item.LotPlacedOnGUID))
		{
			if (!(lotZone is ZoneWallObject))
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in ((ZoneWallObject)lotZone).Platforms)
			{
				ZoneManager.Instance.DirtyPlatformMeshes.AddUnique(platform);
			}
		}
	}

	public void CheckStairs(List<ItemObjectRoot> ownItems, SegmentObject segment, bool immediate = true)
	{
		foreach (ItemObjectRoot ownItem in ownItems)
		{
			if (!(ownItem.SegmentSnappedTo == segment))
			{
				continue;
			}
			List<Object> children = ownItem.GetChildren<ItemObjectFitToRoomHeight>();
			if (children.Count > 0)
			{
				if (immediate)
				{
					DirtyFitToRooms.Add((ItemObjectFitToRoomHeight)children[0]);
				}
				else
				{
					DirtyFitToRoomsNextFrame.Add((ItemObjectFitToRoomHeight)children[0]);
				}
			}
		}
	}

	public Vector3[] GetSizeVariants(CatalogueItem itemData)
	{
		if (itemData.HasSizeVariantsOverrides)
		{
			if (itemData.SizeVariants != null && itemData.SizeVariants.Length != 0)
			{
				return itemData.SizeVariants.ToVector3Array();
			}
			return null;
		}
		if (itemData.Tag != null)
		{
			UlongAndGuid[] tag = itemData.Tag;
			foreach (UlongAndGuid ulongAndGuid in tag)
			{
				BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(ulongAndGuid);
				if (tagByGUID != null && tagByGUID.SizeVariants != null && tagByGUID.SizeVariants.Length != 0)
				{
					return tagByGUID.SizeVariants.ToVector3Array();
				}
			}
		}
		return null;
	}

	public Vector3 GetBoundedSizeVariant(ItemObjectRoot root, Vector3 catalogSizeVariant)
	{
		Vector3 size = root.CubeTransform.Size;
		bool3 resizableAxes = root.ResizableAxes;
		Vector3 minSizes = root.MinSizes;
		Vector3 maxSizes = root.MaxSizes;
		bool hasMaxSize = root.HasMaxSize;
		float x = ((resizableAxes.x && catalogSizeVariant.x != 0f) ? ((hasMaxSize && catalogSizeVariant.x > maxSizes.x) ? maxSizes.x : ((catalogSizeVariant.x < minSizes.x) ? minSizes.x : catalogSizeVariant.x)) : size.x);
		float y = ((resizableAxes.y && catalogSizeVariant.y != 0f) ? ((hasMaxSize && catalogSizeVariant.y > maxSizes.y) ? maxSizes.y : ((catalogSizeVariant.y < minSizes.y) ? minSizes.y : catalogSizeVariant.y)) : size.y);
		float z = ((resizableAxes.z && catalogSizeVariant.z != 0f) ? ((hasMaxSize && catalogSizeVariant.z > maxSizes.z) ? maxSizes.z : ((catalogSizeVariant.z < minSizes.z) ? minSizes.z : catalogSizeVariant.z)) : size.z);
		return new Vector3(x, y, z);
	}

	public void UpdateItemsOnTerrain()
	{
		if (!Settings.Get<Setting.Terrain>().EnableUpdateItemOnTerrain3DMeshPainting)
		{
			return;
		}
		foreach (ItemObjectRoot itemsInOwnLot in GetItemsInOwnLots())
		{
			if (itemsInOwnLot.PlacedOnTerrain)
			{
				if (itemsInOwnLot.PlacedOnData != null)
				{
					itemsInOwnLot.PlacedOnData.TerrainFrames = 5;
					DirtyItemOnTerrain.AddUnique(itemsInOwnLot);
				}
				else
				{
					ItemOnTerrainInitialize.AddUnique(itemsInOwnLot);
				}
			}
		}
	}

	public AssetLotDataItem RootToAsset(ItemObjectRoot item)
	{
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
		List<AssetLotDataItemSlots> list = new List<AssetLotDataItemSlots>();
		List<AssetLotDataStateValues> list2 = new List<AssetLotDataStateValues>();
		List<AssetLotDataStateValues> list3 = new List<AssetLotDataStateValues>();
		List<AssetLotDataPictures> list4 = new List<AssetLotDataPictures>();
		List<AssetLotDataPlacementSlot> list5 = new List<AssetLotDataPlacementSlot>();
		List<AssetLotDataChairSlot> list6 = new List<AssetLotDataChairSlot>();
		List<AssetLotDataMeshes> list7 = new List<AssetLotDataMeshes>();
		List<AssetLotDataText> list8 = new List<AssetLotDataText>();
		List<AssetLotDataBedSlot> itemBedSlot = new List<AssetLotDataBedSlot>();
		Vector3 offset = Vector3.zero;
		if (item.ItemOffset != null)
		{
			offset = item.ItemOffset.Offset;
		}
		foreach (KeyValuePair<ulong, ItemObjectPictures> itemPicture in item.ItemPictures)
		{
			list4.Add(new AssetLotDataPictures
			{
				GUID = itemPicture.Key,
				PictureGUID = itemPicture.Value.AssetPicture,
				IsFitted = itemPicture.Value.IsFitted
			});
		}
		foreach (KeyValuePair<ulong, ItemObjectPlacementSlot> itemPlacementSlot in item.ItemPlacementSlots)
		{
			if (itemPlacementSlot.Value != null && itemPlacementSlot.Value.gameObject.activeInHierarchy)
			{
				list5.Add(new AssetLotDataPlacementSlot
				{
					GUID = itemPlacementSlot.Key,
					InstanceID = itemPlacementSlot.Value.ItemOnInstanceID,
					RepeaterGUID = itemPlacementSlot.Value.RepeaterGUID
				});
			}
		}
		foreach (KeyValuePair<ulong, ItemObjectChairSlot> itemChairSlot in item.ItemChairSlots)
		{
			if (itemChairSlot.Value != null && itemChairSlot.Value.gameObject.activeInHierarchy)
			{
				list6.Add(new AssetLotDataChairSlot
				{
					GUID = itemChairSlot.Key,
					InstanceID = itemChairSlot.Value.ItemInSlotInstanceID,
					RepeaterGUID = itemChairSlot.Value.RepeaterGUID
				});
			}
		}
		if (itemByGUID != null)
		{
			foreach (ItemMeshReference child in item.GetChildren<ItemMeshReference>())
			{
				if (itemByGUID.GetPartForIndex(child.MeshIndex) != null || item.MeshReferences[child.Item.GUID].CurrentPadding != child.DefaultPadding)
				{
					list7.Add(new AssetLotDataMeshes
					{
						GUID = child.Item.GUID,
						MeshGUID = item.MeshReferences[child.Item.GUID].AssetMesh,
						UserPadding = item.MeshReferences[child.Item.GUID].CurrentPadding
					});
				}
			}
		}
		foreach (ItemObjectText child2 in item.GetChildren<ItemObjectText>())
		{
			if (child2.IsEditableByUser)
			{
				list8.Add(new AssetLotDataText
				{
					GUID = child2.Item.GUID,
					Text = item.ItemTexts[child2.Item.GUID].Value
				});
			}
		}
		foreach (KeyValuePair<ulong, List<ulong>> slotGUIDSByRepeater in item.SlotGUIDSByRepeaters)
		{
			foreach (ulong item2 in slotGUIDSByRepeater.Value)
			{
				list.Add(new AssetLotDataItemSlots
				{
					Key = slotGUIDSByRepeater.Key,
					Value = item2
				});
			}
		}
		foreach (KeyValuePair<ulong, float> stateValue in item.StateValues)
		{
			list2.Add(new AssetLotDataStateValues
			{
				GUID = stateValue.Key,
				Value = stateValue.Value
			});
		}
		foreach (KeyValuePair<ulong, float> stateTarget in item.StateTargets)
		{
			list3.Add(new AssetLotDataStateValues
			{
				GUID = stateTarget.Key,
				Value = stateTarget.Value
			});
		}
		AssetLotDataItemPlacement assetLotDataItemPlacement = new AssetLotDataItemPlacement
		{
			Type = ColliderType.None
		};
		if (item.PlacementSetByImpostor && item.ImpostorItemPlacement != null && item.ImpostorItemPlacement.Type != ColliderType.None)
		{
			assetLotDataItemPlacement = item.ImpostorItemPlacement;
		}
		else if (item.PlacedOnTerrain)
		{
			assetLotDataItemPlacement.Type = ColliderType.Terrain;
		}
		else if (item.FloorPlacedOn != null)
		{
			assetLotDataItemPlacement.Type = ColliderType.Floor;
			assetLotDataItemPlacement.InstanceID = item.FloorPlacedOn.InstanceID;
		}
		else if (item.ItemPlacedOn != null)
		{
			assetLotDataItemPlacement.Type = ColliderType.Object;
			assetLotDataItemPlacement.InstanceID = item.ItemPlacedOn.InstanceID;
		}
		else if (item.WallSectionPlacedOn != null)
		{
			assetLotDataItemPlacement.Type = ColliderType.Wall;
			assetLotDataItemPlacement.InstanceID = item.WallSectionPlacedOn.InstanceID;
		}
		else if (item.CharacterHoldingGUID != 0L)
		{
			assetLotDataItemPlacement.Type = ColliderType.Character;
			assetLotDataItemPlacement.HeldByCharacterGUID = item.CharacterHoldingGUID;
			assetLotDataItemPlacement.HeldByCharacterLocatorGUID = item.CharacterHoldingBodyLocatorGUID;
		}
		int segmentSnappedToID = 0;
		if (item.SegmentSnappedTo != null)
		{
			segmentSnappedToID = item.SegmentSnappedTo.InstanceID;
		}
		Vector3 localPosition = item.CubeTransform.LocalPosition;
		ulong outfitGUID = 0uL;
		if (item.TryGetComponent<ItemObjectMannequin>(out var component))
		{
			outfitGUID = component.CurrentOutfitGUID;
		}
		return new AssetLotDataItem
		{
			InstanceID = item.InstanceID,
			CatalogueGUID = item.CatalogueGUID,
			Position = localPosition,
			Rotation = item.transform.localRotation,
			Size = item.CubeTransform.Size,
			Scale = item.CubeTransform.LocalScale,
			Layer = item.Layer,
			Flipped = item.IsFlipped,
			Offset = offset,
			Timer = item.Timer,
			SkinGUID = item.CurrentSkinGUID,
			ItemSpawnerGroupGUID = item.ItemSpawnerGroupGUID,
			CommunityBundleGroupGUID = item.CommunityBundleGroupGUID,
			Colors = item.Colors,
			SurfaceOverrides = item.SurfaceOverrides,
			ItemMeshes = list7,
			ItemTexts = list8,
			PlacedOn = assetLotDataItemPlacement,
			ItemPictures = list4,
			ItemPlacementSlots = list5,
			PlacementSlotPlacedOnGUID = item.PlacementSlotPlacedOn,
			ItemChairSlots = list6,
			ChairSlotPlacedOnGUID = item.ChairSlotPlacedOn,
			ItemBedSlot = itemBedSlot,
			ItemSlotGUIDs = list,
			ItemStates = list2,
			ItemStatesTargets = list3,
			CreatorGUID = item.CreatorGUID,
			SegmentSnappedToID = segmentSnappedToID,
			ItemRopeAInstanceID = item.ItemRopeAInstanceID,
			ItemRopeBInstanceID = item.ItemRopeBInstanceID,
			ItemRopeGUID = item.ItemRopeGUID,
			StoryboardGUID = item.StoryboardGUID,
			ManuallyResized = item.ManuallyResized,
			ShouldBeShownOnImpostor = item.ShouldBeShownOnImpostor,
			AlwaysShownOnImpostor = item.AlwaysShownOnImpostor,
			OutfitGUID = outfitGUID,
			LotLayerGUID = item.LotLayer,
			FastTravelDestination = item.FastTravelDestination,
			HighestSkillPortrait = item.HighestSkillPortrait
		};
	}

	public ItemObjectRoot AssetToRoot(AssetLotDataItem itemData, ulong lotGUID, bool fromLoad)
	{
		ItemObjectRoot itemObjectRoot = (fromLoad ? SpawnItemGeneric(itemData.CatalogueGUID, lotGUID, fromLoad) : SpawnItemForPlacement(itemData.CatalogueGUID, 0uL, needToConsumeMouseUp: false, 0, isDuplicate: false));
		if (itemObjectRoot == null || float.IsNaN(itemData.Position.x) || float.IsNaN(itemData.Position.y) || float.IsNaN(itemData.Position.z))
		{
			return null;
		}
		itemObjectRoot.Colors = ((itemData.Colors != null && itemData.Colors.Length != 0) ? itemData.Colors : SwatchManager.Instance.GetNullColors());
		itemObjectRoot.SurfaceOverrides = ((itemData.SurfaceOverrides != null && itemData.SurfaceOverrides.Length == 4) ? itemData.SurfaceOverrides : new ulong[4]);
		itemObjectRoot.Timer = itemData.Timer;
		itemObjectRoot.transform.localPosition = itemData.Position;
		itemObjectRoot.transform.rotation = itemData.Rotation;
		itemObjectRoot.Layer = itemData.Layer;
		itemObjectRoot.InstanceID = itemData.InstanceID;
		InstanceIDManager.Instance.SetHighestInstanceID(itemObjectRoot.InstanceID);
		itemObjectRoot.CreatorGUID = itemData.CreatorGUID;
		ItemLocatorManager.Instance.TryAddItemToLocatorList(itemObjectRoot);
		ItemSlotManager.Instance.TryAddItemToSlotList(itemObjectRoot);
		ItemCubeTransform cubeTransform = itemObjectRoot.CubeTransform;
		cubeTransform.LocalPosition = itemData.Position;
		if (itemObjectRoot.IsResizable)
		{
			itemData.Size.x = math.clamp(itemData.Size.x, itemObjectRoot.MinSizes.x, itemObjectRoot.HasMaxSize ? itemObjectRoot.MaxSizes.x : float.MaxValue);
			itemData.Size.y = math.clamp(itemData.Size.y, itemObjectRoot.MinSizes.y, itemObjectRoot.HasMaxSize ? itemObjectRoot.MaxSizes.y : float.MaxValue);
			if (!itemObjectRoot.CenterToWallThickness)
			{
				itemData.Size.z = math.clamp(itemData.Size.z, itemObjectRoot.MinSizes.z, itemObjectRoot.HasMaxSize ? itemObjectRoot.MaxSizes.z : float.MaxValue);
			}
			cubeTransform.Size = itemData.Size;
		}
		if (itemData.Offset != Vector3.zero)
		{
			itemObjectRoot.ItemOffset = new ItemObjectOffset
			{
				Offset = itemData.Offset
			};
		}
		itemObjectRoot.CubeTransform.LocalScale = (itemData.Scale.Equals(float3.zero) ? new float3(1f, 1f, 1f) : itemData.Scale);
		if (itemData.ItemMeshes != null)
		{
			foreach (AssetLotDataMeshes itemMesh in itemData.ItemMeshes)
			{
				if (itemObjectRoot.MeshReferences.ContainsKey(itemMesh.GUID))
				{
					itemObjectRoot.MeshReferences[itemMesh.GUID].AssetMesh = itemMesh.MeshGUID;
					itemObjectRoot.MeshReferences[itemMesh.GUID].CurrentPadding = itemMesh.UserPadding;
				}
			}
		}
		if (itemData.ItemPictures != null)
		{
			foreach (AssetLotDataPictures itemPicture in itemData.ItemPictures)
			{
				if (itemObjectRoot.ItemPictures.ContainsKey(itemPicture.GUID))
				{
					itemObjectRoot.ItemPictures[itemPicture.GUID].AssetPicture = itemPicture.PictureGUID;
					itemObjectRoot.ItemPictures[itemPicture.GUID].IsFitted = itemPicture.IsFitted;
				}
			}
		}
		foreach (ItemObjectLight child in itemObjectRoot.GetChildren<ItemObjectLight>())
		{
			if (child.LightColorMethod == LightColorMethod.BySwatch)
			{
				child.Light.color = itemObjectRoot.Colors[itemObjectRoot.Colors.Length - 1];
			}
		}
		foreach (ItemObjectPlacementSlot child2 in itemObjectRoot.GetChildren<ItemObjectPlacementSlot>())
		{
			itemObjectRoot.ItemPlacementSlots[child2.GUID] = child2;
		}
		itemObjectRoot.PlacementSlotPlacedOn = itemData.PlacementSlotPlacedOnGUID;
		if (itemData.ItemPlacementSlots != null)
		{
			foreach (AssetLotDataPlacementSlot itemPlacementSlot in itemData.ItemPlacementSlots)
			{
				if (itemObjectRoot.ItemPlacementSlots.ContainsKey(itemPlacementSlot.GUID))
				{
					itemObjectRoot.ItemPlacementSlots[itemPlacementSlot.GUID].ItemOnInstanceID = itemPlacementSlot.InstanceID;
				}
				if (itemPlacementSlot.RepeaterGUID != 0L)
				{
					ulong repeaterGUID = itemPlacementSlot.RepeaterGUID;
					if (!itemObjectRoot.NbPlacementSlotsByRepeaters.ContainsKey(repeaterGUID))
					{
						itemObjectRoot.NbPlacementSlotsByRepeaters.Add(repeaterGUID, 0);
						itemObjectRoot.PlacementSlotGUIDsByRepeaters.Add(repeaterGUID, new List<ulong>());
						itemObjectRoot.PlacementSlotInstanceIDByRepeaters.Add(repeaterGUID, new Dictionary<ulong, int>());
					}
					itemObjectRoot.NbPlacementSlotsByRepeaters[repeaterGUID]++;
					itemObjectRoot.PlacementSlotGUIDsByRepeaters[repeaterGUID].Add(itemPlacementSlot.GUID);
					itemObjectRoot.PlacementSlotInstanceIDByRepeaters[repeaterGUID][itemPlacementSlot.GUID] = itemPlacementSlot.InstanceID;
				}
			}
		}
		foreach (ItemObjectChairSlot child3 in itemObjectRoot.GetChildren<ItemObjectChairSlot>())
		{
			itemObjectRoot.ItemChairSlots[child3.GUID] = child3;
		}
		itemObjectRoot.ChairSlotPlacedOn = itemData.ChairSlotPlacedOnGUID;
		if (itemData.ItemChairSlots != null)
		{
			foreach (AssetLotDataChairSlot itemChairSlot in itemData.ItemChairSlots)
			{
				if (itemObjectRoot.ItemChairSlots.ContainsKey(itemChairSlot.GUID))
				{
					itemObjectRoot.ItemChairSlots[itemChairSlot.GUID].ItemInSlotInstanceID = itemChairSlot.InstanceID;
				}
				if (itemChairSlot.RepeaterGUID != 0L)
				{
					ulong repeaterGUID2 = itemChairSlot.RepeaterGUID;
					if (!itemObjectRoot.NbChairSlotsByRepeaters.ContainsKey(repeaterGUID2))
					{
						itemObjectRoot.NbChairSlotsByRepeaters.Add(repeaterGUID2, 0);
						itemObjectRoot.ChairSlotGUIDsByRepeaters.Add(repeaterGUID2, new List<ulong>());
						itemObjectRoot.ChairSlotInstanceIDByRepeaters.Add(repeaterGUID2, new Dictionary<ulong, int>());
					}
					itemObjectRoot.NbChairSlotsByRepeaters[repeaterGUID2]++;
					itemObjectRoot.ChairSlotGUIDsByRepeaters[repeaterGUID2].Add(itemChairSlot.GUID);
					itemObjectRoot.ChairSlotInstanceIDByRepeaters[repeaterGUID2][itemChairSlot.GUID] = itemChairSlot.InstanceID;
				}
			}
		}
		foreach (ItemObjectMannequin child4 in itemObjectRoot.GetChildren<ItemObjectMannequin>())
		{
			child4.CurrentOutfitGUID = itemData.OutfitGUID;
			DirtyMannequinsWaitForFrame.AddUnique(child4);
		}
		if (itemData.ItemTexts != null)
		{
			foreach (AssetLotDataText itemText in itemData.ItemTexts)
			{
				if (itemObjectRoot.ItemTexts.ContainsKey(itemText.GUID))
				{
					itemObjectRoot.ItemTexts[itemText.GUID].Value = itemText.Text;
				}
			}
		}
		ItemObjectFitToRoomHeight[] componentsInChildren = itemObjectRoot.GetComponentsInChildren<ItemObjectFitToRoomHeight>();
		foreach (ItemObjectFitToRoomHeight item in componentsInChildren)
		{
			DirtyFitToRooms.Add(item);
		}
		if (itemData.ItemSlotGUIDs != null)
		{
			foreach (AssetLotDataItemSlots itemSlotGUID in itemData.ItemSlotGUIDs)
			{
				ulong key = itemSlotGUID.Key;
				ulong value = itemSlotGUID.Value;
				if (!itemObjectRoot.NbSlotsByRepeaters.ContainsKey(key))
				{
					itemObjectRoot.NbSlotsByRepeaters.Add(key, 0);
					itemObjectRoot.SlotGUIDSByRepeaters.Add(key, new List<ulong>());
				}
				itemObjectRoot.NbSlotsByRepeaters[key]++;
				itemObjectRoot.SlotGUIDSByRepeaters[key].Add(value);
			}
		}
		if (itemData.ItemStates != null)
		{
			foreach (AssetLotDataStateValues itemState in itemData.ItemStates)
			{
				itemObjectRoot.StateValues[itemState.GUID] = itemState.Value;
			}
		}
		if (itemData.ItemStatesTargets != null)
		{
			foreach (AssetLotDataStateValues itemStatesTarget in itemData.ItemStatesTargets)
			{
				itemObjectRoot.StateTargets[itemStatesTarget.GUID] = itemStatesTarget.Value;
			}
		}
		RefreshItem(itemObjectRoot);
		if (itemData.Flipped)
		{
			itemObjectRoot.IsFlipped = true;
			DirtyFlips.AddUnique(itemObjectRoot);
		}
		if (itemData.SkinGUID != 0L)
		{
			itemObjectRoot.SetupSkin(itemData.SkinGUID);
		}
		itemObjectRoot.ItemSpawnerGroupGUID = itemData.ItemSpawnerGroupGUID;
		itemObjectRoot.CommunityBundleGroupGUID = itemData.CommunityBundleGroupGUID;
		itemObjectRoot.ItemRopeGUID = itemData.ItemRopeGUID;
		itemObjectRoot.ItemRopeAInstanceID = itemData.ItemRopeAInstanceID;
		itemObjectRoot.ItemRopeBInstanceID = itemData.ItemRopeBInstanceID;
		itemObjectRoot.StoryboardGUID = itemData.StoryboardGUID;
		itemObjectRoot.ManuallyResized = itemData.ManuallyResized;
		itemObjectRoot.ShouldBeShownOnImpostor = itemData.ShouldBeShownOnImpostor;
		itemObjectRoot.AlwaysShownOnImpostor = itemData.AlwaysShownOnImpostor;
		itemObjectRoot.LotLayer = itemData.LotLayerGUID;
		itemObjectRoot.FastTravelDestination = itemData.FastTravelDestination;
		itemObjectRoot.HighestSkillPortrait = itemData.HighestSkillPortrait;
		return itemObjectRoot;
	}

	public GameObject FindNewSegmentWallItemPlacedOn(ItemObjectRoot item)
	{
		Vector3 vector = item.transform.rotation * Vector3.forward;
		SegmentManager.Instance.GetWallColliderStates(item.LotPlacedOnGUID);
		SegmentManager.Instance.ToggleWallColliders(fullCollider: true, item.LotPlacedOnGUID);
		(float3 point, float3 normal, ColliderType colliderType, GameObject gameObject)[] array = RaycastSystem.CastAllGetAll(item.CubeTransform.LocalPosition - vector, item.transform.rotation * Vector3.forward, 3f, includeTerrain: false, includeFloor: false, includeWalls: true, includeObjects: false);
		SegmentManager.Instance.RevertWallColliders(item.LotPlacedOnGUID);
		float num = float.MaxValue;
		GameObject result = null;
		(float3, float3, ColliderType, GameObject)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(float3, float3, ColliderType, GameObject) tuple = array2[i];
			if (tuple.Item3 == ColliderType.Wall)
			{
				float num2 = Vector3.Distance(item.transform.position, tuple.Item1);
				if (num2 < num)
				{
					num = num2;
					result = tuple.Item4;
				}
			}
		}
		return result;
	}

	public static (float yPosition, bool OnTerrain) GetBestYPosition(ItemObjectRoot item)
	{
		ItemObjectRoot itemObjectRoot = item;
		if (itemObjectRoot.SpawnedBy != null)
		{
			itemObjectRoot = itemObjectRoot.SpawnedBy;
		}
		if (itemObjectRoot.ItemAttachedTo != null)
		{
			itemObjectRoot = itemObjectRoot.ItemAttachedTo;
		}
		while (itemObjectRoot.ItemPlacedOn != null && itemObjectRoot.ItemPlacedOn.PathfindingImpact != PathfindingImpact.CanBeWalkedOn)
		{
			itemObjectRoot = itemObjectRoot.ItemPlacedOn;
		}
		if (itemObjectRoot.FloorPlacedOn != null && !itemObjectRoot.IsCeilingItem)
		{
			return (yPosition: itemObjectRoot.FloorPlacedOn.transform.position.y, OnTerrain: false);
		}
		if (itemObjectRoot.WallSectionPlacedOn != null)
		{
			return (yPosition: itemObjectRoot.WallSectionPlacedOn.transform.position.y, OnTerrain: false);
		}
		if (itemObjectRoot.IsWallItem)
		{
			return (yPosition: (Vector3.up * TerrainManager.Instance.GetHeightAtWorldPosition(item.transform.position)).y, OnTerrain: false);
		}
		if (itemObjectRoot.FloorPlacedOn != null && itemObjectRoot.IsCeilingItem)
		{
			foreach (ZoneWallPlatformObject platform in itemObjectRoot.FloorPlacedOn.WallZone.Platforms)
			{
				if (!platform.IsCeiling)
				{
					return (yPosition: platform.transform.position.y, OnTerrain: false);
				}
			}
		}
		return (yPosition: itemObjectRoot.transform.position.y, OnTerrain: true);
	}

	public ItemObjectRoot GetFloorestItem(ItemObjectRoot item)
	{
		ItemObjectRoot itemObjectRoot = item;
		if (itemObjectRoot.SpawnedBy != null)
		{
			return GetFloorestItem(itemObjectRoot.SpawnedBy);
		}
		if (itemObjectRoot.ItemPlacedOn != null)
		{
			return GetFloorestItem(itemObjectRoot.ItemPlacedOn);
		}
		if (itemObjectRoot.FloorPlacedOn == null && itemObjectRoot.ItemAttachedTo != null)
		{
			itemObjectRoot = itemObjectRoot.ItemAttachedTo;
		}
		return itemObjectRoot;
	}

	public static ItemObjectRoot GetBestFloorPositionRecursive(ItemObjectRoot item)
	{
		ItemObjectRoot itemObjectRoot = item;
		if (itemObjectRoot.SpawnedBy != null)
		{
			return GetBestFloorPositionRecursive(itemObjectRoot.SpawnedBy);
		}
		while (itemObjectRoot.ItemPlacedOn != null)
		{
			itemObjectRoot = itemObjectRoot.ItemPlacedOn;
		}
		return itemObjectRoot;
	}

	public void ShowMoveItemKeybindingTips(ItemObjectRoot item)
	{
		UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_Cancel", "escape");
		UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_NoSnap", "alt");
		if (!item.IsWallItem)
		{
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_ShiftOffset", "shift");
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_RotateHoldDrag", "leftclick");
		}
	}

	public static void UpdateItemInvisibleBecauses(Player player, ItemObjectRoot item)
	{
		if ((player.ItemInPlacement != null && player.ItemInPlacement.Item == item) || (player.ItemSelected != null && item == player.ItemSelected && player.ItemSelected.IsLotMovementItem))
		{
			return;
		}
		int layer = item.Layer;
		int lotLayer = player.GetLotLayer(item.LotPlacedOnGUID);
		if (layer <= lotLayer)
		{
			item.InvisibleBecauseOfLayers = false;
		}
		else
		{
			if (player.ItemSelected == item)
			{
				player.ItemSelected = null;
			}
			item.InvisibleBecauseOfLayers = true;
		}
		if (layer < lotLayer)
		{
			item.InvisibleBecauseOfCamera = false;
			item.InvisibleBecauseOfWallMode = false;
		}
		Instance.DirtyVisibilities.Add(item);
	}

	public string GetSkinnedDisplayName(CatalogueItem item, ulong skinGUID)
	{
		if (skinGUID == 0L)
		{
			return item.TranslationKey;
		}
		Skins skins = Settings.Get<Skins>();
		string text = "";
		SkinProperty skinProperty = (skinProperty = skins.GetSkinByGUID(skinGUID).GetProperty(skins.SkinSelectionUITitlePropertyTag));
		if (skinProperty != null)
		{
			text = skinProperty.StringValue;
			return "Skin_" + text;
		}
		return item.TranslationKey;
	}

	public int GetItemBasePrice(ulong catalogueGUID, ulong currentSkinGUID)
	{
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(catalogueGUID);
		if (itemByGUID == null)
		{
			return 0;
		}
		int num = 0;
		if (itemByGUID.PriceSkinProperty != 0L && currentSkinGUID != 0L)
		{
			Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(currentSkinGUID);
			if (skinByGUID == null)
			{
				return itemByGUID.GetPrice();
			}
			return skinByGUID.GetProperty(itemByGUID.PriceSkinProperty)?.Price ?? itemByGUID.GetPrice();
		}
		return itemByGUID.GetPrice();
	}

	public int GetItemModifiedPrice(int basePrice, Dictionary<ulong, float> stateKeys)
	{
		float num = 1f;
		if (stateKeys == null)
		{
			return Mathf.RoundToInt((float)basePrice * num);
		}
		ItemStates itemStates = Settings.Get<ItemStates>();
		foreach (KeyValuePair<ulong, float> stateKey in stateKeys)
		{
			ItemState stateByGUID = itemStates.GetStateByGUID(stateKey.Key);
			if (stateByGUID != null && stateByGUID.AffectsItemPrices && ComparaisonService.Compare(stateByGUID.ComparaisonThreshold, stateKey.Value, stateByGUID.Value))
			{
				basePrice += stateByGUID.PriceModifier;
				num *= stateByGUID.PriceMultiplier;
			}
		}
		return Mathf.RoundToInt((float)basePrice * num);
	}

	public int GetItemModifiedPrice(int basePrice, List<AssetLotDataStateValues> stateValues)
	{
		float num = 1f;
		if (stateValues == null)
		{
			return Mathf.RoundToInt((float)basePrice * num);
		}
		ItemStates itemStates = Settings.Get<ItemStates>();
		foreach (AssetLotDataStateValues stateValue in stateValues)
		{
			ItemState stateByGUID = itemStates.GetStateByGUID(stateValue.GUID);
			if (stateByGUID != null && stateByGUID.AffectsItemPrices && ComparaisonService.Compare(stateByGUID.ComparaisonThreshold, stateValue.Value, stateByGUID.Value))
			{
				basePrice += stateByGUID.PriceModifier;
				num *= stateByGUID.PriceMultiplier;
			}
		}
		return Mathf.RoundToInt((float)basePrice * num);
	}

	public int GetItemModifiedPrice(ulong catalogueGUID, ulong currentSkinGUID, List<AssetLotDataStateValues> stateValues)
	{
		return GetItemModifiedPrice(GetItemBasePrice(catalogueGUID, currentSkinGUID), stateValues);
	}

	public void UpdateItemMaterial(ItemMeshReference item, ItemStates itemStateSettings, Surfaces surfacesSettings, ItemAutoTiling autoTilingSettings, Player player, bool canHover = true)
	{
		if (item.MeshRenderer == null)
		{
			return;
		}
		ItemObjectRoot root = item.Item.Root;
		if (item.Item.IgnoresMaterialRefreshes)
		{
			return;
		}
		Color[] array = ((root.PreviewColors == null) ? root.Colors : root.PreviewColors);
		if (array == null || array.Length == 0)
		{
			array = SwatchManager.Instance.GetNullColors();
		}
		ulong decalOrDetailMapGUID = 0uL;
		bool isDecalMap = false;
		if (item.DecalMap != 0L)
		{
			decalOrDetailMapGUID = item.DecalMap;
			isDecalMap = true;
		}
		else if (item.DetailMap != 0L)
		{
			decalOrDetailMapGUID = item.DetailMap;
		}
		Texture2D texture2D = null;
		float alpha = 0f;
		ulong itemStateDirty = itemStateSettings.ItemStateDirty;
		if (root.StateValues.ContainsKey(itemStateDirty) && root.StateValues[itemStateDirty] > 0f && root.CanSetAlphaDirty)
		{
			ulong dirtyOverlay = item.DirtyOverlay;
			if (dirtyOverlay == 0L)
			{
				dirtyOverlay = root.GetComponent<ItemMeshReference>().DirtyOverlay;
			}
			texture2D = AssetManager.Instance.GetTexture(dirtyOverlay);
			alpha = root.StateValues[itemStateDirty];
		}
		if (root.IsBurnt)
		{
			texture2D = AssetManager.Instance.GetTexture(Settings.Get<Fire>().BurntOverlayTexture);
			alpha = 1f;
		}
		bool flag = player.ItemSelected == root && canHover;
		bool flag2 = player.ItemInPlacement?.Item == root;
		flag2 |= player.ItemInRotation?.Item == root;
		flag2 |= player.ItemInScale?.Item == root;
		flag2 |= player.ItemInResize?.Item == root;
		bool flag3 = player.ItemHovered == root && canHover;
		bool flag4 = flag3 && player.State == GameStates.Bulldozer;
		bool flag5 = root.IsPositionIllegal || root.IsWallItemNotOnWall || root.IsCeilingItemNotOnCeiling || root.IsHoleItemOnFence || root.IsHoleItemOnCurvedWall;
		flag3 &= root.ShowHoverHighlight;
		ZoneDefinition zoneDefinition = ZoneDefinition.None;
		if (item.ColorZoneMap != 0L)
		{
			zoneDefinition = ZoneDefinition.ColorZoneMapNew;
		}
		else if (item.Surfaces.Count == 1)
		{
			zoneDefinition = ZoneDefinition.OneZoneNew;
		}
		else if (item.Surfaces.Count > 1)
		{
			zoneDefinition = ZoneDefinition.VertexZones;
		}
		ShaderLightingMethod shaderLightingMethod = surfacesSettings.DefaultLightingMethod;
		bool flag6 = false;
		ulong num = 0uL;
		if (item.Surfaces.Count > 0)
		{
			Surface surfaceByGUID = surfacesSettings.GetSurfaceByGUID(item.Surfaces[0]);
			ShaderDefiner shaderDefiner = null;
			ulong num2 = 0uL;
			if (surfaceByGUID != null)
			{
				shaderDefiner = surfaceByGUID.ShaderDefiner;
				num2 = surfaceByGUID.SurfaceSpecificPattern;
				flag6 |= shaderDefiner.Transparent;
			}
			if (item.SurfacesOverrides != null && item.SurfacesOverrides.Count > 0)
			{
				if (item.SurfacesOverrides[0].OverrideShaderDefiner && item.SurfacesOverrides[0].ShaderDefiner != null)
				{
					shaderDefiner = item.SurfacesOverrides[0].ShaderDefiner;
				}
				if (item.SurfacesOverrides[0].OverrideSurfaceSpecificPattern && item.SurfacesOverrides[0].SurfaceSpecificPattern != 0L)
				{
					num2 = item.SurfacesOverrides[0].SurfaceSpecificPattern;
				}
			}
			if (shaderDefiner != null && shaderDefiner.ShaderLightingMethod != ShaderLightingMethod.Default)
			{
				shaderLightingMethod = shaderDefiner.ShaderLightingMethod;
			}
			if (num2 != 0L)
			{
				num = Settings.Get<Patterns>().GetPatternByGUID(num2).TextureGUID;
			}
		}
		List<ulong> list = new List<ulong>();
		ulong[] array2 = ((root.SurfaceOverridePreviews == null) ? root.SurfaceOverrides : root.SurfaceOverridePreviews);
		for (int i = 0; i < item.Surfaces.Count; i++)
		{
			if (array2 != null && i < array2.Length && array2[i] != 0L)
			{
				list.Add(array2[i]);
			}
			else
			{
				list.Add(item.Surfaces[i]);
			}
		}
		Vector2[] scaleTiling = GetScaleTiling(item, autoTilingSettings);
		Material material = null;
		if (item.ShowOutlineOnMouseOver)
		{
			material = OutlineManager.Instance.GetItemOutlineMaterial(flag3, flag, flag4, player.ItemUsedForAlignment[0] == root || player.ItemUsedForAlignment[1] == root);
		}
		if (root.ShowAlignmentForItem)
		{
			material = OutlineManager.Instance.GetItemOutlineMaterial(isHovered: false, isSelected: false, isBulldozed: false, root.IsOnSlot);
		}
		int renderQueue = 0;
		if (player.State == GameStates.Painting)
		{
			flag3 = false;
			material = null;
		}
		if (item.IsGlass)
		{
			renderQueue = ((material == null) ? 3000 : 3010);
		}
		else if ((item.GetComponentInChildren<ItemCutoutObject>() != null || item.GetComponent<ItemCutoutObject>() != null) && flag3)
		{
			material = null;
		}
		else if (flag6)
		{
			material = null;
			renderQueue = 3000;
		}
		else
		{
			renderQueue = ((material == null) ? 2450 : 2460);
		}
		bool withBatching = surfacesSettings.EnableMaterialBatching && num == 0L && !flag && !flag2 && !flag5 && !flag4 && texture2D == null && root.CurrentSkinGUID == 0L && !root.CannotBatch && item.AutoTiling == 0;
		if (SeeFrontDoors && LotManager.Instance.FindLotFrontDoor(item.Item.Root.LotPlacedOnGUID) == item.Item.Root)
		{
			ulong defaultCeilingSurface = surfacesSettings.DefaultCeilingSurface;
			list = new List<ulong> { defaultCeilingSurface, defaultCeilingSurface, defaultCeilingSurface, defaultCeilingSurface };
			array = new Color[4]
			{
				Color.magenta,
				Color.magenta,
				Color.magenta,
				Color.magenta
			};
		}
		Material material2 = MaterialBuilder.Init().WithSurfaces(list).WithColors(array)
			.WithPatternTexture(num)
			.WithColorZoneDefinition(zoneDefinition)
			.WithColorZoneMap(item.ColorZoneMap)
			.WithDecalOrDetailMap(decalOrDetailMapGUID, isDecalMap)
			.WithOverrideRenderQueue(renderQueue)
			.IsHovered(flag3 && !flag && !flag2 && material == null)
			.IsItemHovered(flag3 && !flag && !flag2 && material != null)
			.IsFlashingRed(flag5 || flag4)
			.WithLightingMethod(shaderLightingMethod)
			.WithSkinOverrides(item.SurfacesOverrides)
			.WithDirtOverlay(texture2D, alpha)
			.WithTilingPerZone(scaleTiling)
			.WithAnimatedScreenSettings(root.CurrentSkinGUID)
			.UpdateMaterial(item.MeshRenderer, withBatching);
		if (material != null)
		{
			item.MeshRenderer.materials = new Material[2] { material2, material };
		}
		else
		{
			item.MeshRenderer.materials = new Material[1] { material2 };
		}
	}

	public Vector2[] GetScaleTiling(ItemMeshReference item, ItemAutoTiling autoTilingSettings)
	{
		Vector2[] array = new Vector2[4]
		{
			Vector2.one,
			Vector2.one,
			Vector2.one,
			Vector2.one
		};
		if (item.AutoTiling == 0L)
		{
			return array;
		}
		AutoTiling autoTilingByGUID = autoTilingSettings.GetAutoTilingByGUID(item.AutoTiling);
		if (autoTilingByGUID.ZoneOneAutoTiling)
		{
			GetScaleTilingForZone(item, autoTilingByGUID.ZoneOneXTiling, autoTilingByGUID.ZoneOneYTiling, ref array[0], autoTilingByGUID.ZoneOneScaleModifier);
		}
		if (autoTilingByGUID.ZoneTwoAutoTiling)
		{
			GetScaleTilingForZone(item, autoTilingByGUID.ZoneTwoXTiling, autoTilingByGUID.ZoneTwoYTiling, ref array[1], autoTilingByGUID.ZoneTwoScaleModifier);
		}
		if (autoTilingByGUID.ZoneThreeAutoTiling)
		{
			GetScaleTilingForZone(item, autoTilingByGUID.ZoneThreeXTiling, autoTilingByGUID.ZoneThreeYTiling, ref array[2], autoTilingByGUID.ZoneThreeScaleModifier);
		}
		if (autoTilingByGUID.ZoneFourAutoTiling)
		{
			GetScaleTilingForZone(item, autoTilingByGUID.ZoneFourXTiling, autoTilingByGUID.ZoneFourYTiling, ref array[3], autoTilingByGUID.ZoneFourScaleModifier);
		}
		return array;
	}

	public void GetScaleTilingForZone(ItemMeshReference item, TileAxis xTiling, TileAxis yTiling, ref Vector2 scaleTiling, Vector2 scaleModifier)
	{
		if (xTiling != TileAxis.None)
		{
			scaleTiling.x = item.Item.Root.CubeTransform.FinalSize[(int)(xTiling - 1)] * scaleModifier.x;
		}
		if (yTiling != TileAxis.None)
		{
			scaleTiling.y = item.Item.Root.CubeTransform.FinalSize[(int)(yTiling - 1)] * scaleModifier.y;
		}
	}

	public ItemObjectPlacementSlot GetItemObjectPlacementSlotOfItemPlacedOn(int itemInstanceID)
	{
		ItemObjectRoot itemByInstanceID = GetItemByInstanceID(itemInstanceID);
		if (itemByInstanceID == null || itemByInstanceID.ItemPlacedOn == null)
		{
			return null;
		}
		itemByInstanceID.ItemPlacedOn.ItemPlacementSlots.TryGetValue(itemByInstanceID.PlacementSlotPlacedOn, out var value);
		if (value != null)
		{
			return value;
		}
		return null;
	}

	public ulong GetItemToSpawn(ulong spawnerGroupGUID)
	{
		ItemSpawnerGroups itemSpawnerGroups = Settings.Get<ItemSpawnerGroups>();
		ItemSpawnerGroup spawnerGroupByGUID = itemSpawnerGroups.GetSpawnerGroupByGUID(spawnerGroupGUID);
		if (spawnerGroupByGUID == null)
		{
			return 0uL;
		}
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < spawnerGroupByGUID.ItemsToSpawn.Length; i++)
		{
			int spawnerWeightByGUID = itemSpawnerGroups.GetSpawnerWeightByGUID(spawnerGroupByGUID.ItemsToSpawn[i].Rarity);
			for (int j = 0; j < spawnerWeightByGUID; j++)
			{
				list.Add(spawnerGroupByGUID.ItemsToSpawn[i].ItemGUID);
			}
		}
		if (list.Count == 0)
		{
			return 0uL;
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	public List<Skin> GetUsableKnownSkins(AssetCharacter assetCharacter, ulong skinTypeGUID, bool returnRandomAndFirstOneOnly = false)
	{
		Skins skins = Settings.Get<Skins>();
		Actions actions = Settings.Get<Actions>();
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(assetCharacter);
		List<Skin> list = new List<Skin>();
		int num = (returnRandomAndFirstOneOnly ? UnityEngine.Random.Range(0, assetCharacter.Data.KnownSkins.Count) : 0);
		for (int i = 0; i < assetCharacter.Data.KnownSkins.Count; i++)
		{
			ulong num2 = assetCharacter.Data.KnownSkins[(i + num) % assetCharacter.Data.KnownSkins.Count];
			Skin skinByGUID = skins.GetSkinByGUID(num2);
			if (skinByGUID.SkinType != skinTypeGUID)
			{
				continue;
			}
			SkinProperty[] properties = skinByGUID.GetProperties();
			foreach (SkinProperty skinProperty in properties)
			{
				if (skinProperty.Tag != skins.SkinSelectionUIActionStepsPropertyTag)
				{
					continue;
				}
				bool flag = true;
				SkinProperty[] skinnedSteps = skinProperty.SkinnedSteps;
				foreach (SkinProperty skinProperty2 in skinnedSteps)
				{
					ActionUnit actionByGUID = actions.GetActionByGUID(skinProperty2.ActionUnit);
					if (ItemFinderRuleManager.Instance.FindNearestPathableAndFreeItemSlotOfFirstItemFinderActionOnLotPlease(actionByGUID, assetCharacter, num2, lotForCharacter).Item1 != ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Found)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
				list.Add(skinByGUID);
				if (!returnRandomAndFirstOneOnly)
				{
					break;
				}
				return list;
			}
		}
		return list;
	}
}
