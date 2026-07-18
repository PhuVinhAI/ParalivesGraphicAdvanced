using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class LotManager : MonoBehaviour
{
	private static LotManager _instance;

	public Material LotImpostorMaterial;

	public AssetLot CurrentSpecialLot;

	public Dictionary<ulong, List<AssetLot>> LotsWithLotItemLayers = new Dictionary<ulong, List<AssetLot>>();

	public List<ulong> ActiveLotItemLayers = new List<ulong>();

	private ItemManager _itemManager;

	private int _clusterID;

	private Vector2 _area1min;

	private Vector2 _area1max;

	private Vector2 _area2min;

	private Vector2 _area2max;

	public static LotManager Instance => _instance;

	public bool SpecialLotIsCharacterCreator { get; set; }

	public List<AssetLot> Lots { get; set; } = new List<AssetLot>();

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		_itemManager = ItemManager.Instance;
	}

	public void RegisterLot(AssetLot assetLot)
	{
		Lots.AddUnique(assetLot);
	}

	public void UnregisterLot(AssetLot assetLot)
	{
		if (Lots.Contains(assetLot))
		{
			Lots.Remove(assetLot);
		}
	}

	public AssetLot GetLotByGUID(ulong guid)
	{
		for (int i = 0; i < Lots.Count; i++)
		{
			if (Lots[i].GUID == guid)
			{
				return Lots[i];
			}
		}
		return null;
	}

	public void SetLotAssetOrTownLotSaveDirty(ulong lotGUID)
	{
		if (lotGUID == TownManager.Instance.CurrentTown.TownLotGUID)
		{
			TownManager.Instance.CurrentTown.IsSaveDirty = true;
		}
		AssetData asset = AssetManager.Instance.GetAsset(lotGUID);
		if (asset != null)
		{
			asset.IsSaveDirty = true;
			(asset as AssetLot).IsImpostorDirty = true;
		}
	}

	public ulong GetProxyLot(ulong lotGUID)
	{
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter)
			{
				LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
				if (lotPerimeterZoneObject.LotGUID == lotGUID && lotPerimeterZoneObject.IsUsingProxyPremadeLot)
				{
					return lotPerimeterZoneObject.ProxyPremadeLotGUID;
				}
			}
		}
		return 0uL;
	}

	public void DeleteNonValidLoadedLots()
	{
		for (int num = Lots.Count - 1; num >= 0; num--)
		{
			AssetLot assetLot = Lots[num];
			if (assetLot.GUID != TownManager.Instance.CurrentTown.TownLotGUID && !assetLot.IsPremadeLot && !CheckAllZones(assetLot))
			{
				AssetHousehold householdOwnerOfLot = HouseholdManager.Instance.GetHouseholdOwnerOfLot(assetLot.GUID);
				if (householdOwnerOfLot != null)
				{
					householdOwnerOfLot.Data.OwnedLots.Remove(assetLot.GUID);
					householdOwnerOfLot.IsSaveDirty = true;
				}
				AssetManager.Instance.DeleteAsset(assetLot);
				UnregisterLot(assetLot);
			}
		}
		static bool CheckAllZones(AssetLot lot)
		{
			foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
			{
				if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter)
				{
					LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
					if (lot.GUID == lotPerimeterZoneObject.LotGUID)
					{
						return true;
					}
					if (lotPerimeterZoneObject.IsUsingProxyPremadeLot && lot.GUID == lotPerimeterZoneObject.ProxyPremadeLotGUID)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public ulong GetLotFromPosition(Vector3 position)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return 0uL;
		}
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.LotPerimeter)
			{
				continue;
			}
			LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
			List<Vector3> list = new List<Vector3>();
			foreach (ZoneSegment segment in lotPerimeterZoneObject.Segments)
			{
				list.Add(segment.FirstNode.Position);
			}
			list.Add(lotPerimeterZoneObject.Segments[0].FirstNode.Position);
			if (MathService.PointCollectionContainsPoint(list, position))
			{
				return lotPerimeterZoneObject.LotGUID;
			}
		}
		return 0uL;
	}

	public Vector3 GetLotPosition(ulong lotGUID)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return Vector3.zero;
		}
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter)
			{
				LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
				if (lotPerimeterZoneObject.LotGUID == lotGUID || (lotPerimeterZoneObject.IsUsingProxyPremadeLot && lotPerimeterZoneObject.ProxyPremadeLotGUID == lotGUID))
				{
					return lotPerimeterZoneObject.AveragePosition;
				}
			}
		}
		return Vector3.zero;
	}

	public ItemObjectRoot FindLotFrontDoor(ulong lotGUID, bool allowInteriorDoor = true)
	{
		List<ItemObjectRoot> list = new List<ItemObjectRoot>();
		List<ItemObjectRoot> list2 = new List<ItemObjectRoot>();
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		Items items = Settings.Get<Items>();
		List<SegmentObject> lotSegments = SegmentManager.Instance.GetLotSegments(lotGUID);
		foreach (ItemObjectDoor door in _itemManager.Doors)
		{
			if (door == null || !door.isActiveAndEnabled || door.Item.Root.LotPlacedOnGUID != lotGUID || door.Item.Root.WallSectionPlacedOn == null)
			{
				continue;
			}
			CatalogueItem itemByGUID = items.GetItemByGUID(door.Item.Root.CatalogueGUID);
			if (!buildModeCatalogTags.CompareTagsToTags(buildModeCatalogTags.DoorTags, itemByGUID.Tag))
			{
				continue;
			}
			foreach (SegmentObject item in lotSegments)
			{
				SegmentWallObject segmentWallObject = (SegmentWallObject)item;
				if (item.SegmentType == SegmentTypes.Wall && door.Item.Root.WallSectionPlacedOn.Wall == segmentWallObject && SegmentManager.Instance.IsWallExterior(segmentWallObject, items, buildModeCatalogTags))
				{
					list.AddUnique(door.Item.Root);
				}
			}
			list2.Add(door.Item.Root);
		}
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lotGUID);
		if (lotPerimeterZoneObjectByGUID == null)
		{
			return null;
		}
		ItemObjectRoot itemObjectRoot = null;
		int index = ((lotPerimeterZoneObjectByGUID.FrontSegmentIndex != -1) ? lotPerimeterZoneObjectByGUID.FrontSegmentIndex : 0);
		SegmentObject segment = lotPerimeterZoneObjectByGUID.Segments[index].Segment;
		Vector3 vector = (segment.NodeA.Position + segment.NodeB.Position) / 2f;
		vector.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector);
		float num = float.MaxValue;
		if (list.Count != 0)
		{
			foreach (ItemObjectRoot item2 in list)
			{
				float num2 = Vector3.Distance(item2.transform.position, vector);
				if (num2 < num)
				{
					itemObjectRoot = item2;
					num = num2;
				}
			}
		}
		if (itemObjectRoot == null && list.Count > 0)
		{
			itemObjectRoot = list[0];
		}
		if (itemObjectRoot == null && list2.Count > 0 && allowInteriorDoor)
		{
			itemObjectRoot = list2[0];
		}
		return itemObjectRoot;
	}

	public void ClearAllLoadedLots()
	{
		foreach (AssetLot lot in Lots)
		{
			lot.Unload();
			lot.ClearItems();
		}
		Lots.Clear();
		CurrentSpecialLot = null;
		SpecialLotIsCharacterCreator = false;
		LotsWithLotItemLayers.Clear();
		ActiveLotItemLayers.Clear();
	}

	public void MoveLot(ulong toLotGUID, ulong lotToMoveGUID, bool isPremade, int playerIndex)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player;
		if (player.State != GameStates.BuildMode)
		{
			player.State = GameStates.BuildMode;
			SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.GetHybridPlayer(playerIndex));
		}
		if (!(player.ItemSelected != null) || !player.ItemSelected.IsLotMovementItem)
		{
			if (player.ItemSelected != null || player.SegmentSelected != null || (bool)player.PlatformSelected)
			{
				player.SegmentSelected = null;
				player.PlatformSelected = null;
				player.ItemSelected = null;
			}
			if ((MovementRotationScaleWidget)WidgetManager.Instance.GetWidget(playerIndex, Settings.Get<Widgets>().WidgetMovementRotationScale.GUID) != null)
			{
				SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
				{
					PlayerIndex = playerIndex,
					OnTargetObject = null
				});
			}
			ulong lotMovingObject = Settings.Get<Items>().LotMovingObject;
			ItemObjectRoot itemObjectRoot = _itemManager.SpawnItemGeneric(lotMovingObject, toLotGUID);
			if (!(itemObjectRoot == null))
			{
				itemObjectRoot.IsLotMovementItem = true;
				Vector3 position = (itemObjectRoot.CubeTransform.LocalPosition = GetLotPosition(toLotGUID));
				position.y = (itemObjectRoot.CubeTransform.LocalPosition.y = TerrainManager.Instance.GetHeightAtWorldPosition(position));
				itemObjectRoot.Layer = 0;
				player.ItemSelected = itemObjectRoot;
				player.LotInMovement = lotToMoveGUID;
			}
		}
	}

	public void SaveLotAsPremade(ulong lotGUID, string premadeLotName, int playerOwnerIndex, bool createThumbnail = true)
	{
		AssetMod destinationMod = ModManager.Instance.MyPremadeLotsMod;
		string subFolder = "";
		bool userCreated = true;
		if (ModManager.Instance.IsMainModBeingEdited)
		{
			destinationMod = (AssetMod)AssetManager.Instance.GetAsset(ModManager.MainModGUID);
			subFolder = "PremadeLots/";
			userCreated = false;
		}
		if (createThumbnail)
		{
			PremadeLotThumbnailManager.Instance.CreateRequest(lotGUID, delegate
			{
				DoSave();
			});
		}
		else
		{
			DoSave();
		}
		void DoSave()
		{
			AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(lotGUID);
			FetchItems(assetLot, isPremade: true);
			FetchLotData(assetLot, isPremade: true);
			string folderPath = destinationMod.FilePath + "/" + subFolder;
			ulong newGUID = AssetManager.GetNewGUID();
			string fileName = newGUID.ToString();
			AssetLot assetLot2 = (AssetLot)AssetManager.Instance.CreateNewAssetFile(folderPath, "lot", ModManager.MainModGUID, fileName, newGUID);
			assetLot.Data.CachedSurface = GetLotSurface(assetLot);
			assetLot.Data.CachedLotValue = GetLotValue(assetLot);
			assetLot.Data.CachedBedrooms = GetNbBedroomsInLot(assetLot);
			assetLot.Data.CachedBathrooms = GetNbBathroomsInLot(assetLot);
			assetLot2.Data = assetLot.Data.GetDataForPremade();
			assetLot2.IsPremadeLot = true;
			assetLot2.PremadeLotName = ((premadeLotName == "New premade name") ? newGUID.ToString() : premadeLotName);
			assetLot2.UserCreated = userCreated;
			assetLot2.IsFromWorkshop = false;
			assetLot2.PublishedFileId = 0uL;
			assetLot2.ImpostorTextures = assetLot.ImpostorTextures;
			bool flag = true;
			LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(assetLot.Data.LotTypeGUID);
			if (lotTypeByGUID != null)
			{
				flag = lotTypeByGUID.GenerateImpostor;
			}
			if (lotGUID != TownManager.Instance.CurrentTown.TownLotGUID && flag)
			{
				if (!assetLot.ImpostorFileExists())
				{
					SaveImpostor(assetLot);
				}
				if (assetLot.ImpostorFileExists())
				{
					File.Copy(assetLot.ImportFilePath, assetLot2.ImportFilePath, overwrite: true);
				}
			}
			assetLot.PremadeLoadedGUID = newGUID;
			assetLot.MultiplePremadesLoaded = false;
			SetLotAssetOrTownLotSaveDirty(assetLot.GUID);
			assetLot2.TriggerSave();
			assetLot2.SaveThumbnailTexture(PremadeLotThumbnailManager.Instance.CurrentThumbnail);
			AssetManager.Instance.WriteMetaFile(assetLot2);
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGameSaved, TranslationManager.Get("UIPrompt_PremadeLotSaved", premadeLotName));
		}
	}

	public void OverridePremadeLot(ulong premadeLotGUID, ulong lotGUID, bool createThumbnail = true)
	{
		if (createThumbnail)
		{
			PremadeLotThumbnailManager.Instance.CreateRequest(lotGUID, delegate
			{
				DoSave();
			});
		}
		else
		{
			DoSave();
		}
		void DoSave()
		{
			AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(lotGUID);
			FetchItems(assetLot, isPremade: true);
			FetchLotData(assetLot, isPremade: true);
			assetLot.Data.CachedSurface = GetLotSurface(assetLot);
			assetLot.Data.CachedLotValue = GetLotValue(assetLot);
			assetLot.Data.CachedBedrooms = GetNbBedroomsInLot(assetLot);
			assetLot.Data.CachedBathrooms = GetNbBathroomsInLot(assetLot);
			AssetLot assetLot2 = (AssetLot)AssetManager.Instance.GetAsset(premadeLotGUID);
			assetLot2.Data = assetLot.Data.GetDataForPremade();
			assetLot2.ImpostorTextures = assetLot.ImpostorTextures;
			bool flag = true;
			LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(assetLot.Data.LotTypeGUID);
			if (lotTypeByGUID != null)
			{
				flag = lotTypeByGUID.GenerateImpostor;
			}
			if (lotGUID != TownManager.Instance.CurrentTown.TownLotGUID && flag)
			{
				if (!assetLot.ImpostorFileExists())
				{
					SaveImpostor(assetLot);
				}
				if (assetLot.ImpostorFileExists())
				{
					File.Copy(assetLot.ImportFilePath, assetLot2.ImportFilePath, overwrite: true);
				}
			}
			assetLot2.TriggerSave();
			assetLot2.SaveThumbnailTexture(PremadeLotThumbnailManager.Instance.CurrentThumbnail);
			if ((assetLot.PremadeLoadedGUID == 0L || (AssetLot)AssetManager.Instance.GetAsset(assetLot.PremadeLoadedGUID) == null) && !assetLot.MultiplePremadesLoaded)
			{
				assetLot.PremadeLoadedGUID = premadeLotGUID;
				SetLotAssetOrTownLotSaveDirty(assetLot.GUID);
			}
			AssetManager.Instance.WriteMetaFile(assetLot2);
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileGameSaved, TranslationManager.Get("UIPrompt_PremadeLotOverwritten", assetLot2.PremadeLotName));
		}
	}

	public void LoadPremadeLot(AssetLot premadeLotAsset, ulong lotGUID, int playerOwnerIndex, int cost)
	{
		Vector3 lotPosition = GetLotPosition(lotGUID);
		LoadLot(premadeLotAsset, isPremade: true, lotPosition);
		HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.AddUnique(premadeLotAsset.GUID);
		Player player = PlayerManager.Instance.GetHybridPlayer(playerOwnerIndex).Player;
		if ((player.ItemInPlacement != null && player.ItemInPlacement.Item.IsLotMovementItem) || (player.ItemSelected != null && player.ItemSelected.IsLotMovementItem))
		{
			SystemManager.Instance.RegisterMessage(new MessageConfirmMoveLot
			{
				PlayerIndex = playerOwnerIndex
			});
		}
		lotPosition.y = TerrainManager.Instance.GetHeightAtWorldPosition(lotPosition);
		SetLotInMovementList(player, premadeLotAsset.GUID, lotPosition, Quaternion.identity);
		player.InitialMoveLotData = new MoveLotData
		{
			LotInMovement = new List<ObjectToMove>(player.LotInMovementList),
			InitialPosition = lotPosition,
			InitialRotation = Quaternion.identity,
			IsPremade = true,
			Cost = cost
		};
		AssetLot lotByGUID = GetLotByGUID(lotGUID);
		lotByGUID.Data.LayerOffset = premadeLotAsset.Data.LayerOffset;
		lotByGUID.Data.MinimumLayer = premadeLotAsset.Data.MinimumLayer;
		lotByGUID.Data.ImpostorEntrancePosition = premadeLotAsset.Data.ImpostorEntrancePosition;
		MoveLot(lotByGUID.GUID, premadeLotAsset.GUID, isPremade: true, playerOwnerIndex);
	}

	public void SetLotInMovementList(Player player, ulong lotGUID, Vector3 center, Quaternion rotation)
	{
		foreach (NodeObject lotNode in NodeManager.Instance.GetLotNodes(lotGUID))
		{
			if (!(lotNode == null) && lotNode.isActiveAndEnabled)
			{
				player.LotInMovementList.AddUnique(new ObjectToMove
				{
					Transform = lotNode.transform,
					Offset = lotNode.transform.localPosition - center,
					RotationDifference = math.mul(math.inverse(rotation), lotNode.transform.localRotation),
					Node = lotNode
				});
			}
		}
		foreach (SegmentObject lotSegment in SegmentManager.Instance.GetLotSegments(lotGUID))
		{
			if (!(lotSegment == null) && lotSegment.isActiveAndEnabled && lotSegment.SegmentType == SegmentTypes.Wall)
			{
				if (player.FirstSegmentForGrid == null && !lotSegment.IsCurved && !((SegmentWallObject)lotSegment).IsFence())
				{
					player.FirstSegmentForGrid = lotSegment;
				}
				player.LotInMovementList.AddUnique(new ObjectToMove
				{
					Transform = lotSegment.transform,
					Offset = lotSegment.transform.localPosition - center,
					RotationDifference = math.mul(math.inverse(rotation), lotSegment.transform.localRotation),
					Segment = lotSegment,
					StartPlacedHeight = lotSegment.PlacedAtHeight
				});
			}
		}
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(lotGUID))
		{
			if (!(lotZone == null) && lotZone.isActiveAndEnabled && !lotZone.IsGlobal)
			{
				player.LotInMovementList.AddUnique(new ObjectToMove
				{
					Transform = lotZone.transform,
					Offset = lotZone.transform.localPosition - center,
					RotationDifference = math.mul(math.inverse(rotation), lotZone.transform.localRotation),
					Zone = lotZone
				});
			}
		}
		foreach (ItemObjectRoot lotItem in _itemManager.GetLotItems(lotGUID))
		{
			if (!(lotItem == null) && lotItem.isActiveAndEnabled && !lotItem.IsLotMovementItem)
			{
				player.LotInMovementList.AddUnique(new ObjectToMove
				{
					Transform = lotItem.transform,
					Offset = lotItem.transform.localPosition - center,
					RotationDifference = math.mul(math.inverse(rotation), lotItem.transform.localRotation),
					Item = lotItem
				});
			}
		}
	}

	public void GenerateTempGrid(AssetLot lot)
	{
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lot.GUID);
		if (!(lotPerimeterZoneObjectByGUID == null))
		{
			lot.TempGridData.CellDimension = Settings.Get<WallPlacementGrid>().DefaultCellDimension;
			if (lotPerimeterZoneObjectByGUID.FrontSegmentIndex != -1 && !PlayerManager.Instance.Players[0].AlignGridWithWorld)
			{
				SegmentObject segment = lotPerimeterZoneObjectByGUID.Segments[lotPerimeterZoneObjectByGUID.FrontSegmentIndex].Segment;
				Vector2 p = new Vector2(segment.NodeA.Position.x, segment.NodeA.Position.z);
				Vector2 p2 = new Vector2(segment.NodeB.Position.x, segment.NodeB.Position.z);
				float angleBetweenTwoVectors = MathService.GetAngleBetweenTwoVectors(p, p2, Vector2.zero, new Vector2(0f, 1f));
				lot.TempGridData.Rotation = 0f - angleBetweenTwoVectors;
			}
		}
	}

	public void SaveImpostor(AssetLot assetLot)
	{
		int num = 8;
		List<CombineInstance> list = new List<CombineInstance>();
		LotImpostors impostorSetting = Settings.Get<LotImpostors>();
		UlongAndGuid[] tagsToSave = impostorSetting.ItemTagsToSaveInImpostor;
		Items itemSetting = Settings.Get<Items>();
		Surfaces surfaceSetting = Settings.Get<Surfaces>();
		BuildModeCatalogTags tagSetting = Settings.Get<BuildModeCatalogTags>();
		ItemAutoTiling autoTilingSettings = Settings.Get<ItemAutoTiling>();
		string text = "";
		List<(Mesh mesh, Transform transform, ulong[] textures, Color[] colors, bool[] isGlass, ulong priorityTag, string, Vector2[] tiling)> unsortedMeshes = new List<(Mesh, Transform, ulong[], Color[], bool[], ulong, string, Vector2[])>();
		foreach (ItemObjectRoot lotItem in assetLot.LotItems)
		{
			lotItem.ShouldBeShownOnImpostor = false;
		}
		bool[] noGlass = new bool[4];
		List<int> fencePostsAdded = new List<int>();
		Vector2[] emptyTiling = new Vector2[0];
		foreach (SegmentObject lotSegment in SegmentManager.Instance.GetLotSegments(assetLot.GUID))
		{
			if (lotSegment == null || lotSegment.gameObject == null || !lotSegment.gameObject.activeInHierarchy || lotSegment.SegmentType != SegmentTypes.Wall || lotSegment.NodeA == null || lotSegment.NodeB == null)
			{
				continue;
			}
			SegmentWallObject segmentWallObject = lotSegment as SegmentWallObject;
			new List<AssetLotDataWallSection>();
			bool flag = SegmentManager.Instance.IsWallExterior(segmentWallObject, itemSetting, tagSetting);
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				if (!wallSection.gameObject.activeInHierarchy || wallSection.DisabledByUser)
				{
					continue;
				}
				if (wallSection.IsFence)
				{
					FenceData fenceByGUID = Settings.Get<Fences>().GetFenceByGUID(wallSection.FenceGUID);
					ulong[] array = new ulong[fenceByGUID.Surfaces.Length];
					for (int i = 0; i < fenceByGUID.Surfaces.Length; i++)
					{
						array[i] = surfaceSetting.GetSurfaceByGUID(fenceByGUID.Surfaces[i]).Texture;
					}
					unsortedMeshes.Add((wallSection.Fence.Mesh, wallSection.Fence.transform, array, wallSection.FenceColors, noGlass, impostorSetting.WallPriority, "fence", emptyTiling));
					AddFencePost(segmentWallObject.NodeA, wallSection.Fence.transform, array, wallSection.FenceColors);
					AddFencePost(segmentWallObject.NodeB, wallSection.Fence.transform, array, wallSection.FenceColors);
				}
				else
				{
					if (!flag && !segmentWallObject.AlwaysMergedWithImpostor)
					{
						continue;
					}
					Surface surfaceByGUID = surfaceSetting.GetSurfaceByGUID(wallSection.SurfaceSideAGUID);
					ulong[] item = new ulong[1] { surfaceByGUID.Texture };
					unsortedMeshes.Add((wallSection.SideA.MeshWithHoles, wallSection.SideA.transform, item, wallSection.ColorsSideA, noGlass, (segmentWallObject.OutsideSide == WallVerticalSectionPartSides.SideA) ? impostorSetting.WallPriority : 0, segmentWallObject.name + " sideA", emptyTiling));
					Surface surfaceByGUID2 = surfaceSetting.GetSurfaceByGUID(wallSection.SurfaceSideBGUID);
					ulong[] item2 = new ulong[1] { surfaceByGUID2.Texture };
					unsortedMeshes.Add((wallSection.SideB.MeshWithHoles, wallSection.SideB.transform, item2, wallSection.ColorsSideB, noGlass, (segmentWallObject.OutsideSide == WallVerticalSectionPartSides.SideB) ? impostorSetting.WallPriority : 0, segmentWallObject.name + " sideB", emptyTiling));
					unsortedMeshes.Add((wallSection.Top.MeshWithHoles, wallSection.Top.transform, new ulong[1], new Color[1] { Color.white }, noGlass, impostorSetting.WallPriority, segmentWallObject.name + " top", emptyTiling));
					foreach (ItemObjectRoot itemsOnThi in wallSection.ItemsOnThis)
					{
						AddItem(itemsOnThi, saveNonMergedItems: true, segmentWallObject.OutsideSide);
					}
					foreach (MoldingObject molding in wallSection.Moldings)
					{
						MoldingElement moldingByGUID = Settings.Get<Moldings>().GetMoldingByGUID(molding.Data.MoldingSettingGUID);
						if (moldingByGUID == null)
						{
							continue;
						}
						ulong[] array2 = new ulong[moldingByGUID.Surfaces.Length];
						for (int j = 0; j < moldingByGUID.Surfaces.Length; j++)
						{
							array2[j] = surfaceSetting.GetSurfaceByGUID(moldingByGUID.Surfaces[j]).Texture;
						}
						foreach (MoldingObjectRenderer visual in molding.Visuals)
						{
							unsortedMeshes.Add((visual.MeshFilter.mesh, visual.transform, array2, molding.Data.Colors, noGlass, 0uL, molding.name, emptyTiling));
						}
					}
				}
			}
		}
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(assetLot.GUID))
		{
			if (lotZone == null || lotZone.SegmentType != SegmentTypes.Wall || lotZone.IsGlobal)
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in (lotZone as ZoneWallObject).Platforms)
			{
				if (platform == null || platform.gameObject == null || !platform.gameObject.activeInHierarchy || platform.DisabledByUser)
				{
					continue;
				}
				Surface surfaceByGUID3 = surfaceSetting.GetSurfaceByGUID(platform.SurfaceGUID);
				ulong[] item3 = new ulong[1] { surfaceByGUID3.Texture };
				unsortedMeshes.Add((platform.TopRenderer.MeshFilter.sharedMesh, platform.TopRenderer.transform, item3, platform.Colors, noGlass, impostorSetting.FloorPriority, lotZone.name, emptyTiling));
				foreach (ItemObjectRoot itemsOnThi2 in platform.ItemsOnThis)
				{
					AddItem(itemsOnThi2, saveNonMergedItems: true, WallVerticalSectionPartSides.Top);
				}
			}
		}
		List<ulong> list2 = new List<ulong>();
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		ImpostorTexturePriority[] impostorTexturePriorities = impostorSetting.ImpostorTexturePriorities;
		foreach (ImpostorTexturePriority impostorTexturePriority in impostorTexturePriorities)
		{
			int num2 = impostorTexturePriority.MaxAmountOfTexturesPicked;
			foreach (var item5 in unsortedMeshes)
			{
				if (item5.priorityTag != impostorTexturePriority.GUID)
				{
					continue;
				}
				ulong[] item4 = item5.textures;
				for (int l = 0; l < item4.Length; l++)
				{
					ulong num3 = item4[l];
					if (num3 != 0L && !list2.Contains(num3))
					{
						text = text + "\n" + assetLot.GUID + " " + list2.Count + ": [" + impostorTexturePriority.DisplayName + "] / " + item5.Item7 + " = " + num3 + "/" + AssetManager.Instance.GetAsset(num3).FileName;
						list2.Add(num3);
						num2--;
						if (num2 <= 0)
						{
							break;
						}
					}
				}
				if ((num2 <= 0 && impostorTexturePriority.MaxAmountOfTexturesPicked > 0) || list2.Count >= num)
				{
					break;
				}
			}
		}
		assetLot.Data.ImpostorTilings.Clear();
		assetLot.Data.ImpostorTilings.Add(Vector2.one * 0.5f);
		foreach (var item6 in unsortedMeshes)
		{
			for (int m = 0; m < item6.Rest.Item1.Length; m++)
			{
				assetLot.Data.ImpostorTilings.AddUnique(item6.Rest.Item1[m]);
			}
		}
		if (list2.Count < num)
		{
			foreach (var item7 in unsortedMeshes)
			{
				if (item7.priorityTag != 0L)
				{
					continue;
				}
				ulong[] item4 = item7.textures;
				foreach (ulong num4 in item4)
				{
					if (num4 != 0L)
					{
						if (!dictionary.ContainsKey(num4))
						{
							dictionary.Add(num4, 0);
						}
						dictionary[num4]++;
					}
				}
			}
			List<KeyValuePair<ulong, int>> list3 = dictionary.OrderByDescending((KeyValuePair<ulong, int> x) => x.Value).ToList();
			int num5 = Mathf.Min(list3.Count, num - list2.Count);
			for (int num6 = 0; num6 < num5; num6++)
			{
				list2.Add(list3[num6].Key);
			}
		}
		foreach (var item8 in unsortedMeshes)
		{
			int[] array3 = new int[4] { 999, 999, 999, 999 };
			for (int num7 = 0; num7 < item8.textures.Length; num7++)
			{
				if (item8.isGlass[num7])
				{
					array3[num7] = num;
					continue;
				}
				ulong num8 = item8.textures[num7];
				for (int num9 = 0; num9 < list2.Count; num9++)
				{
					if (list2[num9] == num8)
					{
						if (num9 >= num)
						{
							array3[num7] = 999;
						}
						else
						{
							array3[num7] = num9;
						}
					}
				}
			}
			CombineMesh(list, item8.mesh, item8.transform, array3, item8.colors, item8.Rest.Item1, assetLot);
		}
		Mesh mesh = new Mesh();
		mesh.indexFormat = IndexFormat.UInt32;
		mesh.CombineMeshes(list.ToArray());
		mesh.RecalculateNormals();
		if (mesh.vertices.Length == 0)
		{
			if (assetLot.ImpostorFileExists())
			{
				assetLot.DeleteImpostorFile();
			}
			return;
		}
		assetLot.ImpostorTextures = new List<ulong>();
		for (int num10 = 0; num10 < Mathf.Min(num, list2.Count); num10++)
		{
			assetLot.ImpostorTextures.Add(list2[num10]);
		}
		AssetManager.Instance.WriteMetaFile(assetLot);
		if (Settings.Get<LotImpostors>().PrintImpostorTextures)
		{
			Debug.Log(text);
		}
		CustomMeshFileUtils.WriteCustomMeshFile(assetLot.ImportFilePath, mesh);
		void AddFencePost(NodeObject node, Transform transform, ulong[] textures, Color[] colors)
		{
			if (!fencePostsAdded.Contains(node.InstanceID))
			{
				NodeWallObject nodeWallObject = node as NodeWallObject;
				if (!(nodeWallObject.FencePost == null))
				{
					Mesh mesh2 = nodeWallObject.FencePost.GetFenceMeshFilter().mesh;
					unsortedMeshes.Add((mesh2, nodeWallObject.FencePost.transform, textures, colors, noGlass, impostorSetting.WallPriority, "fencepost", emptyTiling));
					fencePostsAdded.Add(node.InstanceID);
				}
			}
		}
		void AddItem(ItemObjectRoot itemObjectRoot, bool saveNonMergedItems, WallVerticalSectionPartSides wallOutsideSide)
		{
			if (!(itemObjectRoot == null) && itemObjectRoot.gameObject.activeInHierarchy)
			{
				itemObjectRoot.ShouldBeShownOnImpostor = false;
				CatalogueItem itemByGUID = itemSetting.GetItemByGUID(itemObjectRoot.CatalogueGUID);
				bool flag2 = false;
				ulong num11 = 0uL;
				if (itemByGUID.Tag != null && itemByGUID.Tag.Length != 0)
				{
					UlongAndGuid[] array4 = itemByGUID.Tag;
					foreach (UlongAndGuid ulongAndGuid in array4)
					{
						if (flag2)
						{
							break;
						}
						UlongAndGuid[] array5 = tagsToSave;
						for (int num12 = 0; num12 < array5.Length; num12++)
						{
							if (array5[num12] == ulongAndGuid)
							{
								flag2 = true;
								break;
							}
						}
					}
				}
				if (flag2)
				{
					UlongAndGuid[] array4 = itemByGUID.Tag;
					foreach (UlongAndGuid ulongAndGuid2 in array4)
					{
						BuildModeCatalogTag tagByGUID = tagSetting.GetTagByGUID(ulongAndGuid2);
						if (tagByGUID != null && num11 == 0L && tagByGUID.ImpostorTexturePriority != 0L)
						{
							num11 = tagByGUID.ImpostorTexturePriority;
						}
					}
					foreach (ItemMeshReference child in itemObjectRoot.GetChildren<ItemMeshReference>())
					{
						ulong[] array6 = new ulong[4];
						bool[] array7 = new bool[4];
						Vector2[] array8 = new Vector2[4]
						{
							Vector2.one,
							Vector2.one,
							Vector2.one,
							Vector2.one
						};
						if (child.Surfaces != null && child.Surfaces.Count > 0)
						{
							for (int num13 = 0; num13 < child.Surfaces.Count; num13++)
							{
								Surface surface = null;
								surface = ((itemObjectRoot.SurfaceOverrides == null || itemObjectRoot.SurfaceOverrides.Length <= num13 || itemObjectRoot.SurfaceOverrides[num13] == 0L) ? surfaceSetting.GetSurfaceByGUID(child.Surfaces[num13]) : surfaceSetting.GetSurfaceByGUID(itemObjectRoot.SurfaceOverrides[num13]));
								if (surface != null)
								{
									if (surface.IsGlass)
									{
										array7[num13] = true;
										array6[num13] = 0uL;
									}
									else
									{
										array6[num13] = surface.Texture;
									}
									array8[num13] = surface.Tiling;
								}
							}
						}
						Vector2[] scaleTiling = ItemManager.Instance.GetScaleTiling(child, autoTilingSettings);
						for (int num14 = 0; num14 < scaleTiling.Length; num14++)
						{
							scaleTiling[num14] = Vector2.Scale(array8[num14], scaleTiling[num14]);
						}
						unsortedMeshes.Add((child.MeshFilter.sharedMesh, child.transform, array6, itemObjectRoot.Colors, array7, num11, itemObjectRoot.name, scaleTiling));
					}
					{
						foreach (ItemObjectRoot itemsOnThi3 in itemObjectRoot.ItemsOnThis)
						{
							AddItem(itemsOnThi3, saveNonMergedItems: false, WallVerticalSectionPartSides.Top);
						}
						return;
					}
				}
				if (saveNonMergedItems)
				{
					if (itemObjectRoot.WallSectionPlacedOn != null)
					{
						SegmentWallSectionObject wallSectionPlacedOn = itemObjectRoot.WallSectionPlacedOn;
						Vector3 b = wallSectionPlacedOn.transform.position + wallSectionPlacedOn.SideA.MeshFilter.mesh.bounds.center;
						Vector3 b2 = wallSectionPlacedOn.transform.position + wallSectionPlacedOn.SideB.MeshFilter.mesh.bounds.center;
						Vector3 a = (wallSectionPlacedOn.Wall.NodeA.Position + wallSectionPlacedOn.Wall.NodeB.Position) / 2f + (itemObjectRoot.transform.rotation * Vector3.forward).normalized;
						bool flag3 = Vector3.Distance(a, b) < Vector3.Distance(a, b2);
						itemObjectRoot.ShouldBeShownOnImpostor = wallOutsideSide == WallVerticalSectionPartSides.Top || wallOutsideSide == WallVerticalSectionPartSides.SideA == flag3;
					}
					if (itemObjectRoot.FloorPlacedOn != null)
					{
						ZoneWallObject wallZone = itemObjectRoot.FloorPlacedOn.WallZone;
						foreach (ZoneSegment segment in wallZone.Segments)
						{
							SegmentWallObject segmentWallObject2 = segment.Segment as SegmentWallObject;
							bool flag4 = segmentWallObject2.IsFence();
							bool flag5 = segmentWallObject2.WallSections.Count > 1;
							if (flag5)
							{
								bool flag6 = false;
								bool flag7 = false;
								foreach (SegmentWallSectionObject wallSection2 in segmentWallObject2.WallSections)
								{
									if (wallSection2.gameObject.activeInHierarchy)
									{
										flag6 = true;
									}
									else
									{
										flag7 = true;
									}
								}
								flag5 = flag6 && flag7;
							}
							if (flag4 || flag5)
							{
								List<ZoneObject> lotZones = ZoneManager.Instance.GetLotZones(assetLot.GUID);
								int num15 = 0;
								foreach (ZoneObject item9 in lotZones)
								{
									if (item9.Layer == wallZone.Layer && item9.Cluster == wallZone.Cluster && !item9.IsGlobal && item9.SegmentType == SegmentTypes.Wall)
									{
										foreach (ZoneSegment segment2 in item9.Segments)
										{
											if (segment2.Segment.InstanceID == segment.Segment.InstanceID)
											{
												num15++;
												break;
											}
										}
										if (num15 == 2)
										{
											break;
										}
									}
								}
								if (num15 == 1)
								{
									itemObjectRoot.ShouldBeShownOnImpostor = true;
								}
							}
						}
					}
				}
			}
		}
	}

	private void CombineMesh(List<CombineInstance> meshesToCombine, Mesh mesh, Transform transform, int[] zones, Color[] colors, Vector2[] tiling, AssetLot lot)
	{
		if (mesh == null)
		{
			return;
		}
		mesh = UnityEngine.Object.Instantiate(mesh);
		List<Vector2> list = new List<Vector2>(mesh.vertexCount);
		List<Color> list2 = new List<Color>(mesh.vertexCount);
		Color[] colors2 = mesh.colors;
		for (int i = 0; i < mesh.vertexCount; i++)
		{
			int num = 0;
			if (colors2.Length > i)
			{
				Color color = colors2[i];
				if (color == Color.white)
				{
					num = 0;
				}
				else if (color == Color.red)
				{
					num = 1;
				}
				else if (color == Color.green)
				{
					num = 2;
				}
				else if (color == Color.blue)
				{
					num = 3;
				}
			}
			int num2 = 0;
			if (tiling.Length > num)
			{
				num2 = lot.Data.ImpostorTilings.IndexOf(tiling[num]);
			}
			Vector2 item = new Vector2(zones[num], num2);
			list.Add(item);
			if (colors.Length != 0)
			{
				if (num >= colors.Length)
				{
					num = 0;
				}
				list2.Add(colors[num]);
			}
		}
		mesh.SetUVs(1, list);
		mesh.SetColors(list2);
		meshesToCombine.Add(new CombineInstance
		{
			mesh = mesh,
			transform = transform.localToWorldMatrix
		});
	}

	public void ReplaceImpostorWithRealLot(AssetLot lot, bool fromVisit)
	{
		if ((!fromVisit || !SavedGameManager.Instance.VisitedLots.Contains(lot.GUID)) && !(lot.ImpostorObject == null))
		{
			if (fromVisit)
			{
				SavedGameManager.Instance.VisitedLots.AddUnique(lot.GUID);
			}
			lot.IsSaveDirty = true;
			Logger<GameLoadingManager>.GetLogger()?.LogMsg("Replacing impostor " + lot.GUID + " with real lot", "ReplaceImpostorWithRealLot", 1058, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\LotManager.cs");
			BulldozeLot(lot.GUID, 0, doNotShowPrompt: true, doNotClearUndoStack: false, doNotGiveMoney: true, fromPlayer: false);
			GameLoadingManager.Instance.CreateRequest(lot, fromVisit);
		}
	}

	public void ReplaceRealLotWithImpostor(AssetLot lot)
	{
		Logger<GameLoadingManager>.GetLogger()?.LogMsg("Replacing real lot " + lot.GUID + " with impostor", "ReplaceRealLotWithImpostor", 1067, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\LotManager.cs");
		lot.DestroyImpostor();
		BulldozeLot(lot.GUID, 0, doNotShowPrompt: true, doNotClearUndoStack: false, doNotGiveMoney: true, fromPlayer: false);
		LoadLot(lot);
		lot.ReplacedByImpostor = true;
	}

	public void FetchItems(AssetLot assetLot, bool isPremade = false)
	{
		assetLot.Data.Items.Clear();
		foreach (ItemObjectRoot lotItem in _itemManager.GetLotItems(assetLot.GUID))
		{
			if (!(lotItem == null) && lotItem.gameObject.activeInHierarchy)
			{
				AssetLotDataItem assetLotDataItem = _itemManager.RootToAsset(lotItem);
				if (isPremade)
				{
					assetLotDataItem.Position -= GetLotPosition(assetLot.GUID);
				}
				assetLot.Data.Items.Add(assetLotDataItem);
			}
		}
		assetLot.Data.Items.AddRange(assetLot.UnloadedItems);
	}

	public void FetchLotData(AssetLot assetLot, bool isPremade = false)
	{
		assetLot.Data.Nodes.Clear();
		assetLot.Data.Walls.Clear();
		assetLot.Data.Zones.Clear();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(assetLot.GUID))
		{
			if (lotZone == null || lotZone.SegmentType != SegmentTypes.Wall || lotZone.IsGlobal)
			{
				continue;
			}
			ZoneWallObject zoneWallObject = lotZone as ZoneWallObject;
			List<ZoneSegment> segments = lotZone.Segments;
			List<ZoneWallPlatformObject> platforms = zoneWallObject.Platforms;
			List<AssetSegmentDataZoneSegment> list3 = new List<AssetSegmentDataZoneSegment>();
			List<AssetLotDataZonePlatform> list4 = new List<AssetLotDataZonePlatform>();
			foreach (ZoneSegment item in segments)
			{
				int instanceID = item.Segment.InstanceID;
				list.Add(instanceID);
				list3.Add(new AssetSegmentDataZoneSegment
				{
					SegmentEntityInstanceID = instanceID,
					FirstNodeEntityInstanceID = item.FirstNode.InstanceID,
					FromAToB = item.FromAToB
				});
			}
			foreach (ZoneWallPlatformObject item2 in platforms)
			{
				if (item2 == null || item2.gameObject == null)
				{
					continue;
				}
				int instanceID2 = item2.InstanceID;
				bool isCeiling = item2.IsCeiling;
				int num = (isCeiling ? (-1) : item2.Height);
				bool activeInHierarchy = item2.gameObject.activeInHierarchy;
				bool flag = activeInHierarchy || num == 0 || isCeiling;
				for (int i = 0; i < list4.Count; i++)
				{
					AssetLotDataZonePlatform assetLotDataZonePlatform = list4[i];
					if (assetLotDataZonePlatform.Height == num)
					{
						flag = false;
						if (assetLotDataZonePlatform.IsDisabled && activeInHierarchy)
						{
							list4[i] = new AssetLotDataZonePlatform
							{
								InstanceID = instanceID2,
								Colors = item2.Colors,
								Height = num,
								ParaMaterialGUID = item2.SurfaceGUID,
								Layer = item2.WallZone.Layer,
								IsDisabled = !activeInHierarchy,
								FloorOrientation = item2.FloorOrientation,
								DisabledByUser = item2.DisabledByUser
							};
						}
					}
				}
				if (flag)
				{
					list4.Add(new AssetLotDataZonePlatform
					{
						InstanceID = instanceID2,
						Colors = item2.Colors,
						Height = num,
						ParaMaterialGUID = item2.SurfaceGUID,
						Layer = item2.WallZone.Layer,
						IsDisabled = !activeInHierarchy,
						FloorOrientation = item2.FloorOrientation,
						DisabledByUser = item2.DisabledByUser
					});
				}
			}
			assetLot.Data.Zones.Add(new AssetLotDataZone
			{
				InstanceID = lotZone.InstanceID,
				AveragePosition = lotZone.AveragePosition,
				SurfaceArea = lotZone.SurfaceArea,
				SegmentInstanceIDs = list3,
				Layer = lotZone.Layer,
				ZonePlatforms = list4,
				LastTimeEdited = zoneWallObject.LastTimeEdited
			});
		}
		foreach (SegmentObject lotSegment in SegmentManager.Instance.GetLotSegments(assetLot.GUID))
		{
			if (lotSegment == null || lotSegment.gameObject == null || !lotSegment.gameObject.activeInHierarchy || lotSegment.SegmentType != SegmentTypes.Wall || lotSegment.NodeA == null || lotSegment.NodeB == null || lotSegment.NodeA == lotSegment.NodeB || lotSegment.Length <= 0.001f)
			{
				continue;
			}
			SegmentWallObject segmentWallObject = lotSegment as SegmentWallObject;
			List<AssetLotDataWallSection> list5 = new List<AssetLotDataWallSection>();
			bool flag2 = true;
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				int instanceID3 = wallSection.InstanceID;
				bool disabledByUser = wallSection.DisabledByUser;
				flag2 = flag2 && disabledByUser;
				List<AssetLotDataWallMolding> list6 = new List<AssetLotDataWallMolding>();
				foreach (MoldingObject molding in wallSection.Moldings)
				{
					list6.Add(new AssetLotDataWallMolding
					{
						GUID = molding.Data.MoldingSettingGUID,
						IsOnSideA = molding.Data.IsOnSideA,
						Colors = molding.Data.Colors
					});
				}
				list5.Add(new AssetLotDataWallSection
				{
					InstanceID = instanceID3,
					ColorsSideA = wallSection.ColorsSideA,
					ColorsSideB = wallSection.ColorsSideB,
					StartHeight = wallSection.StartHeight,
					EndHeight = wallSection.EndHeight,
					ParaMaterialGUIDA = wallSection.SurfaceSideAGUID,
					ParaMaterialGUIDB = wallSection.SurfaceSideBGUID,
					IsDisabled = disabledByUser,
					IsManualSplit = wallSection.WasManuallySplit,
					Moldings = list6,
					IsFence = wallSection.IsFence,
					FenceGUID = wallSection.FenceGUID,
					FenceColors = wallSection.FenceColors
				});
			}
			Vector3 quadraticBezierPosition = Vector3.zero;
			if (segmentWallObject.IsCurved)
			{
				quadraticBezierPosition = segmentWallObject.CurveControlPoint;
			}
			if (!flag2 || list.Contains(segmentWallObject.InstanceID))
			{
				int instanceID4 = segmentWallObject.NodeA.InstanceID;
				int instanceID5 = segmentWallObject.NodeB.InstanceID;
				list2.Add(instanceID4);
				list2.Add(instanceID5);
				assetLot.Data.Walls.Add(new AssetLotDataWall
				{
					InstanceID = segmentWallObject.InstanceID,
					NodeAInstanceID = instanceID4,
					NodeBInstanceID = instanceID5,
					QuadraticBezierPosition = quadraticBezierPosition,
					Layer = segmentWallObject.Layer,
					Height = segmentWallObject.Height,
					Thickness = segmentWallObject.Thickness,
					WallSections = list5,
					PlacedAtHeight = segmentWallObject.PlacedAtHeight,
					AlwaysMergedWithImpostor = segmentWallObject.AlwaysMergedWithImpostor
				});
			}
		}
		foreach (NodeObject lotNode in NodeManager.Instance.GetLotNodes(assetLot.GUID))
		{
			if (!(lotNode == null) && !(lotNode.gameObject == null) && lotNode.gameObject.activeInHierarchy && lotNode.SegmentType == SegmentTypes.Wall)
			{
				Vector3 position = lotNode.Position;
				if (isPremade)
				{
					position -= GetLotPosition(assetLot.GUID);
				}
				if (list2.Contains(lotNode.InstanceID))
				{
					assetLot.Data.Nodes.Add(new AssetLotDataNode
					{
						InstanceID = lotNode.InstanceID,
						Position = position,
						Layer = lotNode.Layer
					});
				}
			}
		}
	}

	public string GetLogDebugName(AssetLot assetLot)
	{
		string text = "";
		Occupations occupations = Settings.Get<Occupations>();
		if (assetLot.GUID == TownManager.Instance.CurrentTown.TownLotGUID)
		{
			return "Town Lot";
		}
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(assetLot.GUID);
		if (lotPerimeterZoneObjectByGUID != null && lotPerimeterZoneObjectByGUID.HouseholdOwnerGUID != 0L)
		{
			text = ((AssetHousehold)AssetManager.Instance.GetAsset(lotPerimeterZoneObjectByGUID.HouseholdOwnerGUID)).Data.GetHouseholdName() ?? "";
		}
		if (assetLot.Data.Companies != null && assetLot.Data.Companies.Length != 0)
		{
			text += " - ";
			if (assetLot.Data.Companies != null)
			{
				ulong[] companies = assetLot.Data.Companies;
				foreach (ulong guid in companies)
				{
					Company companyByGUID = occupations.GetCompanyByGUID(guid);
					if (companyByGUID != null)
					{
						text = text + companyByGUID.DisplayName + " ";
					}
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = $"Lot {assetLot.GUID}";
		}
		return text;
	}

	public bool CheckIfLotIsImpostorAndLoadIfItIs(AssetLot lotAsset)
	{
		lotAsset.UnloadedItems.Clear();
		lotAsset.LoadedItems.Clear();
		lotAsset.LoadedPlatforms.Clear();
		lotAsset.LoadedWalls.Clear();
		lotAsset.LoadedWallSections.Clear();
		lotAsset.PlacementItemDatas.Clear();
		lotAsset.AttachementItemDatas.Clear();
		LotTypes lotTypes = Settings.Get<LotTypes>();
		bool flag = true;
		LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(lotAsset.Data.LotTypeGUID);
		if (lotTypeByGUID != null)
		{
			flag = lotTypeByGUID.GenerateImpostor;
		}
		bool flag2 = flag && Settings.Get<LotImpostors>().UseImpostors;
		bool flag3 = HouseholdManager.Instance.OwnsLot(lotAsset.GUID);
		if (!SavedGameManager.Instance.VisitedLots.Contains(lotAsset.GUID) && flag2 && !flag3 && lotAsset.GUID != TownManager.Instance.CurrentTown.TownLotGUID && lotAsset.ImpostorFileExists())
		{
			lotAsset.LoadImpostor();
			return true;
		}
		return false;
	}

	public void LoadLot(AssetLot lotAsset, bool isPremade = false, Vector3 lotCenter = default(Vector3), bool cantLoadImpostor = false)
	{
		lotAsset.UnloadedItems.Clear();
		lotAsset.LoadedItems.Clear();
		lotAsset.LoadedPlatforms.Clear();
		lotAsset.LoadedWalls.Clear();
		lotAsset.LoadedWallSections.Clear();
		lotAsset.PlacementItemDatas.Clear();
		lotAsset.AttachementItemDatas.Clear();
		LotTypes lotTypes = Settings.Get<LotTypes>();
		bool flag = true;
		LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(lotAsset.Data.LotTypeGUID);
		if (lotTypeByGUID != null)
		{
			flag = lotTypeByGUID.GenerateImpostor;
		}
		bool flag2 = flag && Settings.Get<LotImpostors>().UseImpostors;
		bool flag3 = HouseholdManager.Instance.OwnsLot(lotAsset.GUID);
		List<ulong> validLotItemLayers = Settings.Get<LotItemLayers>().GetValidLotItemLayers();
		bool alwaysViewAllLotLayerItems = Settings.Get<LotItemLayers>().AlwaysViewAllLotLayerItems;
		if (!isPremade && flag2 && !flag3 && !cantLoadImpostor && lotAsset.GUID != TownManager.Instance.CurrentTown.TownLotGUID && lotAsset.ImpostorFileExists())
		{
			lotAsset.LoadImpostor();
			foreach (AssetLotDataItem item in lotAsset.Data.Items)
			{
				InstanceIDManager.Instance.SetHighestInstanceID(item.InstanceID);
				if (item.PlacedOn.Type != ColliderType.Terrain && !item.ShouldBeShownOnImpostor && !item.AlwaysShownOnImpostor)
				{
					lotAsset.UnloadedItems.Add(item);
					continue;
				}
				if (item.LotLayerGUID != 0L)
				{
					if (!LotsWithLotItemLayers.ContainsKey(item.LotLayerGUID))
					{
						LotsWithLotItemLayers.Add(item.LotLayerGUID, new List<AssetLot>());
					}
					LotsWithLotItemLayers[item.LotLayerGUID].AddUnique(lotAsset);
					if (!alwaysViewAllLotLayerItems && !validLotItemLayers.Contains(item.LotLayerGUID))
					{
						lotAsset.UnloadedItems.Add(item);
						continue;
					}
					ActiveLotItemLayers.AddUnique(item.LotLayerGUID);
				}
				if (lotAsset.IsProxyLot)
				{
					lotCenter = GetLotPosition(lotAsset.GUID);
				}
				item.ManuallyResized = true;
				LoadOneItem(lotAsset, item, isPremade || lotAsset.IsProxyLot, lotCenter);
			}
			RefreshItemPlacementData(lotAsset, isPremade);
			RefreshItemAttachmentData(lotAsset);
		}
		else
		{
			LoadLotData(lotAsset, isPremade, lotCenter);
			LoadLotItems(lotAsset, isPremade, lotCenter);
		}
	}

	public void LoadLotData(AssetLot lotAsset, bool isPremade, Vector3 lotCenter)
	{
		Dictionary<int, NodeObject> nodes = LoadNodes(lotAsset, isPremade, lotCenter);
		Dictionary<int, SegmentObject> walls = LoadWalls(lotAsset, nodes, isPremade);
		LoadZones(lotAsset, walls, nodes, isPremade);
	}

	private Dictionary<int, NodeObject> LoadNodes(AssetLot lotAsset, bool isPremade, Vector3 lotCenter)
	{
		Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loading nodes for lot " + lotAsset.GUID + " (there are " + lotAsset.Data.Nodes.Count + " nodes in the lot asset data)", "LoadNodes", 1418, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\LotManager.cs");
		NodeManager instance = NodeManager.Instance;
		Dictionary<int, NodeObject> dictionary = new Dictionary<int, NodeObject>();
		foreach (AssetLotDataNode node in lotAsset.Data.Nodes)
		{
			if (!dictionary.ContainsKey(node.InstanceID))
			{
				NodeObject nodeObject = instance.CreateNodeObject(SegmentTypes.Wall, node.Layer);
				nodeObject.Position = (isPremade ? (node.Position + lotCenter) : node.Position);
				nodeObject.LotPlacedOnGUID = lotAsset.GUID;
				nodeObject.InstanceID = node.InstanceID;
				InstanceIDManager.Instance.SetHighestInstanceID(nodeObject.InstanceID);
				dictionary.Add(nodeObject.InstanceID, nodeObject);
				instance.AllNodes.AddUnique(nodeObject);
				instance.AddLotNode(lotAsset.GUID, nodeObject, fromLoad: true);
			}
		}
		Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loaded nodes for lot " + lotAsset.GUID + ": " + dictionary.Count + " loaded", "LoadNodes", 1440, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\LotManager.cs");
		return dictionary;
	}

	private Dictionary<int, SegmentObject> LoadWalls(AssetLot lotAsset, Dictionary<int, NodeObject> nodes, bool isPremade)
	{
		Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loading segments for lot " + lotAsset.GUID + " (there are " + lotAsset.Data.Walls.Count + " segments in the lot asset data)", "LoadWalls", 1447, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\LotManager.cs");
		SegmentManager instance = SegmentManager.Instance;
		List<int> list = new List<int>();
		foreach (AssetLotDataZone zone in lotAsset.Data.Zones)
		{
			foreach (AssetSegmentDataZoneSegment segmentInstanceID in zone.SegmentInstanceIDs)
			{
				list.Add(segmentInstanceID.SegmentEntityInstanceID);
			}
		}
		Dictionary<int, SegmentObject> dictionary = new Dictionary<int, SegmentObject>();
		foreach (AssetLotDataWall wall in lotAsset.Data.Walls)
		{
			int instanceID = wall.InstanceID;
			if (dictionary.ContainsKey(instanceID) || !nodes.ContainsKey(wall.NodeAInstanceID) || !nodes.ContainsKey(wall.NodeBInstanceID))
			{
				continue;
			}
			bool flag = true;
			foreach (AssetLotDataWallSection wallSection in wall.WallSections)
			{
				flag &= wallSection.IsDisabled;
			}
			if (!list.Contains(wall.InstanceID) && flag)
			{
				continue;
			}
			SegmentWallObject segmentWallObject = instance.CreateSegmentObject(SegmentTypes.Wall, wall.Height, 0, wall.Thickness, wall.Layer, WallHeightType.Null, 0) as SegmentWallObject;
			segmentWallObject.PlacedAtHeight = wall.PlacedAtHeight;
			segmentWallObject.NodeA = nodes[wall.NodeAInstanceID];
			segmentWallObject.NodeA.ConnectedSegments.Add(segmentWallObject);
			segmentWallObject.NodeB = nodes[wall.NodeBInstanceID];
			segmentWallObject.NodeB.ConnectedSegments.Add(segmentWallObject);
			segmentWallObject.AlwaysMergedWithImpostor = wall.AlwaysMergedWithImpostor;
			segmentWallObject.InstanceID = wall.InstanceID;
			InstanceIDManager.Instance.SetHighestInstanceID(segmentWallObject.InstanceID);
			segmentWallObject.Position = segmentWallObject.NodeA.Position;
			if (wall.QuadraticBezierPosition != Vector3.zero)
			{
				segmentWallObject.IsCurved = true;
				segmentWallObject.CurveControlPoint = wall.QuadraticBezierPosition;
			}
			foreach (AssetLotDataWallSection wallSection2 in wall.WallSections)
			{
				segmentWallObject.WallSectionHeights.Add(wallSection2.StartHeight);
				SegmentWallSectionObject segmentWallSectionObject = instance.CreateWallSection(segmentWallObject, wallSection2.StartHeight, wallSection2.EndHeight, wall.Layer, wallSection2.ColorsSideA, wallSection2.ColorsSideB, wallSection2.ParaMaterialGUIDA, wallSection2.ParaMaterialGUIDB, wallSection2.IsDisabled);
				segmentWallSectionObject.WasManuallySplit = wallSection2.IsManualSplit;
				segmentWallSectionObject.IsFence = wallSection2.IsFence;
				segmentWallSectionObject.FenceGUID = wallSection2.FenceGUID;
				segmentWallSectionObject.FenceColors = ((!wallSection2.IsFence) ? null : ((wallSection2.FenceColors != null && wallSection2.FenceColors.Length != 0) ? wallSection2.FenceColors : SwatchManager.Instance.GetNullColors()));
				segmentWallObject.WallSections.Add(segmentWallSectionObject);
				segmentWallObject.WallSectionHeights.Add(wallSection2.StartHeight);
				segmentWallSectionObject.InstanceID = wallSection2.InstanceID;
				InstanceIDManager.Instance.SetHighestInstanceID(segmentWallSectionObject.InstanceID);
				foreach (AssetLotDataWallMolding molding in wallSection2.Moldings)
				{
					MoldingManager.Instance.CreateMolding(segmentWallSectionObject, new MoldingData
					{
						IsOnSideA = molding.IsOnSideA,
						MoldingSettingGUID = molding.GUID,
						Colors = molding.Colors
					});
				}
			}
			dictionary.Add(segmentWallObject.InstanceID, segmentWallObject);
			instance.AddLotSegment(lotAsset.GUID, segmentWallObject, fromLoad: true);
			segmentWallObject.LotPlacedOnGUID = lotAsset.GUID;
			instance.AllSegments.AddUnique(segmentWallObject);
			instance.DirtyPoints.AddUnique(segmentWallObject);
			instance.DirtyMeshes.AddUnique(segmentWallObject);
			WallHeightManager.Instance.SetWallHeight(lotAsset.GUID, 0, wall.Layer, wall.Height);
		}
		Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loaded segments for lot " + lotAsset.GUID + ": " + dictionary.Count + " loaded", "LoadWalls", 1524, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\LotManager.cs");
		return dictionary;
	}

	private void LoadZones(AssetLot lotAsset, Dictionary<int, SegmentObject> walls, Dictionary<int, NodeObject> nodes, bool isPremade)
	{
		Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loading zones for lot " + lotAsset.GUID + " (there are " + lotAsset.Data.Zones.Count + " zones in the lot asset data)", "LoadZones", 1531, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\LotManager.cs");
		ZoneManager instance = ZoneManager.Instance;
		int num = 0;
		foreach (AssetLotDataZone zone in lotAsset.Data.Zones)
		{
			bool flag = false;
			foreach (AssetSegmentDataZoneSegment segmentInstanceID in zone.SegmentInstanceIDs)
			{
				if (!walls.ContainsKey(segmentInstanceID.SegmentEntityInstanceID) || !nodes.ContainsKey(segmentInstanceID.FirstNodeEntityInstanceID))
				{
					flag = true;
				}
			}
			if (flag)
			{
				continue;
			}
			ZoneObject zoneObject = instance.CreateZone(SegmentTypes.Wall, zone.Layer);
			num++;
			zoneObject.LotPlacedOnGUID = lotAsset.GUID;
			instance.AddLotZone(lotAsset.GUID, zoneObject, fromLoad: true);
			instance.AllZones.AddUnique(zoneObject);
			zoneObject.InstanceID = zone.InstanceID;
			InstanceIDManager.Instance.SetHighestInstanceID(zoneObject.InstanceID);
			List<NodeObject> list = new List<NodeObject>();
			foreach (AssetSegmentDataZoneSegment segmentInstanceID2 in zone.SegmentInstanceIDs)
			{
				zoneObject.Segments.Add(new ZoneSegment
				{
					FirstNode = nodes[segmentInstanceID2.FirstNodeEntityInstanceID],
					Segment = walls[segmentInstanceID2.SegmentEntityInstanceID],
					FromAToB = segmentInstanceID2.FromAToB
				});
				list.Add(nodes[segmentInstanceID2.FirstNodeEntityInstanceID]);
			}
			zoneObject.Position = zoneObject.Segments[0].FirstNode.Position;
			ZoneWallObject zoneWallObject = zoneObject as ZoneWallObject;
			zoneObject.AveragePosition = (isPremade ? ZoneManager.Instance.GetAveragePosition(list) : zone.AveragePosition);
			zoneObject.SurfaceArea = zone.SurfaceArea;
			zoneWallObject.LastTimeEdited = zone.LastTimeEdited;
			foreach (AssetLotDataZonePlatform zonePlatform in zone.ZonePlatforms)
			{
				bool flag2 = zonePlatform.Height == -1;
				int height = zonePlatform.Height;
				if (flag2)
				{
					height = 0;
				}
				ZoneWallPlatformObject zoneWallPlatformObject = instance.CreatePlatformAndUnderside(zoneWallObject, height, zonePlatform.Colors, zonePlatform.ParaMaterialGUID, zonePlatform.FloorOrientation, flag2);
				zoneWallObject.Platforms.Add(zoneWallPlatformObject);
				instance.DirtyPlatformMeshes.AddUnique(zoneWallPlatformObject);
				zoneWallPlatformObject.InstanceID = zonePlatform.InstanceID;
				zoneWallPlatformObject.DisabledByUser = zonePlatform.DisabledByUser;
				InstanceIDManager.Instance.SetHighestInstanceID(zoneWallPlatformObject.InstanceID);
				if (zonePlatform.IsDisabled)
				{
					zoneWallPlatformObject.gameObject.SetActive(value: false);
				}
			}
		}
		Logger<GameLoadingManager>.GetLogger()?.LogMsg("Loaded zones for lot " + lotAsset.GUID + ": " + num + " loaded", "LoadZones", 1591, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\LotManager.cs");
	}

	public void LoadLotStructure(AssetLot lotAsset, bool fromVisit = false)
	{
		foreach (SegmentObject lotSegment in SegmentManager.Instance.GetLotSegments(lotAsset.GUID))
		{
			if (lotSegment.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			if (!lotAsset.LoadedWalls.ContainsKey(lotSegment.InstanceID))
			{
				lotAsset.LoadedWalls.Add(lotSegment.InstanceID, lotSegment);
			}
			foreach (SegmentWallSectionObject wallSection in (lotSegment as SegmentWallObject).WallSections)
			{
				if (!lotAsset.LoadedWallSections.ContainsKey(wallSection.InstanceID))
				{
					lotAsset.LoadedWallSections.Add(wallSection.InstanceID, wallSection);
				}
			}
			lotSegment.InvisibleBecauseOfLotLoading = fromVisit;
		}
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(lotAsset.GUID))
		{
			if (lotZone.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in (lotZone as ZoneWallObject).Platforms)
			{
				if (!lotAsset.LoadedPlatforms.ContainsKey(platform.InstanceID))
				{
					lotAsset.LoadedPlatforms.Add(platform.InstanceID, platform);
				}
			}
			lotZone.InvisibleBecauseOfLotLoading = fromVisit;
			lotZone.CeilingInvisibleBecauseOfLotLoading = fromVisit;
		}
	}

	private void LoadLotItems(AssetLot lotAsset, bool isPremade, Vector3 lotCenter)
	{
		LoadLotStructure(lotAsset);
		foreach (AssetLotDataItem item in lotAsset.Data.Items)
		{
			LoadOneItem(lotAsset, item, isPremade, lotCenter);
		}
		RefreshItemPlacementData(lotAsset, isPremade);
		RefreshItemAttachmentData(lotAsset);
		if (!isPremade)
		{
			BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
			BuildModeRefreshManager.IsWallVisibilityModeRefreshed = false;
		}
		BuildModeRefreshManager.IsClusterStateRefreshed = false;
		BuildModeRefreshManager.IsZoneStateRefreshed = false;
	}

	public ItemObjectRoot LoadOneItem(AssetLot lotAsset, AssetLotDataItem itemData, bool isPremade, Vector3 lotCenter, bool fromVisit = false)
	{
		if (lotAsset.LoadedItems.ContainsKey(itemData.InstanceID))
		{
			if (Application.isEditor)
			{
				Debug.LogError($"Could not load item {itemData.InstanceID} because that instanceID was already loaded.");
			}
			return null;
		}
		ItemObjectRoot itemObjectRoot = _itemManager.AssetToRoot(itemData, lotAsset.GUID, fromLoad: true);
		if (itemObjectRoot == null)
		{
			if (Application.isEditor)
			{
				Debug.LogError($"Could not load item {itemData.InstanceID} with GUID {itemData.CatalogueGUID} because no item with that GUID exists in the Item settings or position is NaN.");
			}
			lotAsset.IsSaveDirty = true;
			return null;
		}
		if (isPremade)
		{
			itemObjectRoot.transform.localPosition += lotCenter;
			itemObjectRoot.CubeTransform.LocalPosition += lotCenter;
			_itemManager.DirtyVisibilities.Remove(itemObjectRoot);
		}
		lotAsset.LoadedItems.Add(itemObjectRoot.InstanceID, itemObjectRoot);
		if (itemData.PlacedOn.Type != ColliderType.None)
		{
			lotAsset.PlacementItemDatas.Add(itemObjectRoot, itemData.PlacedOn);
		}
		if (lotAsset.ImpostorObject != null && (itemData.AlwaysShownOnImpostor || itemData.ShouldBeShownOnImpostor))
		{
			itemObjectRoot.PlacementSetByImpostor = true;
			itemObjectRoot.ImpostorItemPlacement = itemData.PlacedOn;
		}
		if (itemData.SegmentSnappedToID != 0 && lotAsset.LoadedWalls.ContainsKey(itemData.SegmentSnappedToID))
		{
			itemObjectRoot.SegmentSnappedTo = lotAsset.LoadedWalls[itemData.SegmentSnappedToID];
		}
		if (itemData.ItemChairSlots.Count > 0)
		{
			lotAsset.AttachementItemDatas[itemObjectRoot] = new List<int>();
			foreach (AssetLotDataChairSlot itemChairSlot in itemData.ItemChairSlots)
			{
				if (itemChairSlot.InstanceID != -1)
				{
					lotAsset.AttachementItemDatas[itemObjectRoot].Add(itemChairSlot.InstanceID);
				}
			}
		}
		itemObjectRoot.InvisibleBecauseOfLotLoading = fromVisit;
		return itemObjectRoot;
	}

	public void RefreshItemPlacementData(AssetLot lotAsset, bool isPremade)
	{
		SegmentManager instance = SegmentManager.Instance;
		foreach (KeyValuePair<ItemObjectRoot, AssetLotDataItemPlacement> placementItemData in lotAsset.PlacementItemDatas)
		{
			ItemObjectRoot key = placementItemData.Key;
			if (placementItemData.Value.Type == ColliderType.Terrain)
			{
				key.PlacedOnTerrain = true;
			}
			if (placementItemData.Value.Type == ColliderType.Wall)
			{
				if (lotAsset.LoadedWallSections.ContainsKey(placementItemData.Value.InstanceID))
				{
					SegmentWallSectionObject segmentWallSectionObject = (key.WallSectionPlacedOn = lotAsset.LoadedWallSections[placementItemData.Value.InstanceID]);
					segmentWallSectionObject.ItemsOnThis.Add(key);
					if (!isPremade)
					{
						_itemManager.ItemOnWallInitialize.AddUnique(key);
						_itemManager.DirtyItemOnWallCheckNextFrame.AddUnique(key);
					}
					instance.ChangedWallHeightWaitFrames = 2;
					continue;
				}
				SegmentWallSectionObject segmentWallSectionObject3 = null;
				GameObject gameObject = _itemManager.FindNewSegmentWallItemPlacedOn(key);
				if (gameObject != null)
				{
					segmentWallSectionObject3 = gameObject.GetComponent<SegmentWallSectionRenderer>().WallSection;
				}
				if (segmentWallSectionObject3 != null && !segmentWallSectionObject3.IsFence && !segmentWallSectionObject3.DisabledByUser)
				{
					key.WallSectionPlacedOn = segmentWallSectionObject3;
					key.PlacedOnData = null;
					_itemManager.ItemOnWallInitialize.AddUnique(key);
					segmentWallSectionObject3.ItemsOnThis.AddUnique(key);
					if (key.Hole != null && key.Hole.WallHole)
					{
						instance.DirtyMeshes.AddUnique(segmentWallSectionObject3.Wall);
					}
					lotAsset.IsSaveDirty = true;
				}
			}
			else if (placementItemData.Value.Type == ColliderType.Floor && lotAsset.LoadedPlatforms.ContainsKey(placementItemData.Value.InstanceID))
			{
				ZoneWallPlatformObject zoneWallPlatformObject = (key.FloorPlacedOn = lotAsset.LoadedPlatforms[placementItemData.Value.InstanceID]);
				zoneWallPlatformObject.ItemsOnThis.Add(key);
				_itemManager.ItemOnFloorInitializeNextFrame.AddUnique(key);
			}
			else if (placementItemData.Value.Type == ColliderType.Object && lotAsset.LoadedItems.ContainsKey(placementItemData.Value.InstanceID))
			{
				ItemObjectRoot itemObjectRoot = (key.ItemPlacedOn = lotAsset.LoadedItems[placementItemData.Value.InstanceID]);
				itemObjectRoot.ItemsOnThis.Add(key);
				if (key.PlacementSlotPlacedOn != 0L && itemObjectRoot.ItemPlacementSlots.ContainsKey(key.PlacementSlotPlacedOn))
				{
					key.ItemPlacedOn.ItemPlacementSlots[key.PlacementSlotPlacedOn].ItemOnInstanceID = key.InstanceID;
				}
				_itemManager.ItemOnItemInitialize.AddUnique(key);
				_itemManager.DirtyItemOnItem.AddUnique(key);
			}
			else if (placementItemData.Value.Type == ColliderType.Character)
			{
				_itemManager.AddAnimationItem(placementItemData.Value.HeldByCharacterGUID, placementItemData.Value.HeldByCharacterLocatorGUID, key.CatalogueGUID, key.gameObject, Vector3.zero, Vector3.zero);
			}
		}
		foreach (SegmentObject lotSegment in instance.GetLotSegments(lotAsset.GUID))
		{
			if (lotSegment.isActiveAndEnabled && lotSegment.SegmentType == SegmentTypes.Wall)
			{
				instance.DirtyMeshes.AddUnique(lotSegment);
			}
		}
		lotAsset.PlacementItemDatas.Clear();
	}

	public void RefreshItemAttachmentData(AssetLot lotAsset)
	{
		foreach (KeyValuePair<ItemObjectRoot, List<int>> attachementItemData in lotAsset.AttachementItemDatas)
		{
			ItemObjectRoot key = attachementItemData.Key;
			foreach (int item in attachementItemData.Value)
			{
				if (lotAsset.LoadedItems.ContainsKey(item))
				{
					ItemObjectRoot itemObjectRoot = lotAsset.LoadedItems[item];
					itemObjectRoot.ItemAttachedTo = key;
					key.ItemsAttachedToThis.AddUnique(itemObjectRoot);
					_itemManager.DirtyItemAttachedToItem.AddUnique(itemObjectRoot);
				}
			}
		}
		lotAsset.AttachementItemDatas.Clear();
	}

	private int GetItemsOfTagInLot(AssetLot lot, UlongAndGuid[] tags)
	{
		int num = 0;
		Items items = Settings.Get<Items>();
		foreach (ItemObjectRoot lotItem in _itemManager.GetLotItems(lot.GUID))
		{
			CatalogueItem itemByGUID = items.GetItemByGUID(lotItem.CatalogueGUID);
			if (itemByGUID != null && HasTag(itemByGUID))
			{
				num++;
			}
		}
		return num;
		bool HasTag(CatalogueItem itemData)
		{
			if (itemData.Tag == null || itemData.Tag.Length == 0)
			{
				return false;
			}
			UlongAndGuid[] array = itemData.Tag;
			foreach (UlongAndGuid ulongAndGuid in array)
			{
				UlongAndGuid[] array2 = tags;
				foreach (UlongAndGuid ulongAndGuid2 in array2)
				{
					if (ulongAndGuid == ulongAndGuid2)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public int GetNbBedroomsInLot(AssetLot lot)
	{
		if (lot.Data.CachedBedrooms > -1 && lot.ImpostorObject != null)
		{
			return lot.Data.CachedBedrooms;
		}
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		int itemsOfTagInLot = GetItemsOfTagInLot(lot, buildModeCatalogTags.BedroomTags);
		lot.Data.CachedBedrooms = itemsOfTagInLot;
		return itemsOfTagInLot;
	}

	public int GetNbBathroomsInLot(AssetLot lot)
	{
		if (lot.Data.CachedBathrooms > -1 && lot.ImpostorObject != null)
		{
			return lot.Data.CachedBathrooms;
		}
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		int itemsOfTagInLot = GetItemsOfTagInLot(lot, buildModeCatalogTags.BathroomTags);
		lot.Data.CachedBathrooms = itemsOfTagInLot;
		return itemsOfTagInLot;
	}

	public float GetLotSurface(AssetLot lot)
	{
		if (lot.Data.CachedSurface > -1f)
		{
			return lot.Data.CachedSurface;
		}
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lot.GUID);
		if (lotPerimeterZoneObjectByGUID != null)
		{
			lot.Data.CachedSurface = lotPerimeterZoneObjectByGUID.SurfaceArea;
			return lot.Data.CachedSurface;
		}
		return -1f;
	}

	public int GetLotValue(ulong lotGUID, bool forceUseCached = false)
	{
		AssetLot lotByGUID = GetLotByGUID(lotGUID);
		if (lotByGUID == null)
		{
			return 0;
		}
		return GetLotValue(lotByGUID, forceUseCached);
	}

	public int GetLotValue(AssetLot lot, bool forceUseCached = false)
	{
		if (lot.Data.CachedLotValue > 0 && (forceUseCached || lot.ImpostorObject != null))
		{
			return lot.Data.CachedLotValue;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(lot.Data.LotTypeGUID);
		float num5 = 1f;
		if (lotTypeByGUID != null)
		{
			num5 = lotTypeByGUID.LotPriceMultiplier;
		}
		foreach (ItemObjectRoot lotItem in _itemManager.GetLotItems(lot.GUID))
		{
			if (lotItem != null && lotItem.gameObject != null && lotItem.gameObject.activeInHierarchy)
			{
				num2 += lotItem.GetPrice();
			}
		}
		foreach (SegmentObject lotSegment in SegmentManager.Instance.GetLotSegments(lot.GUID))
		{
			num3 += lotSegment.GetPrice();
		}
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(lot.GUID))
		{
			num4 += lotZone.GetPrice();
		}
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (!allZone.IsGlobal && allZone.SegmentType == SegmentTypes.LotPerimeter)
			{
				LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
				if (lotPerimeterZoneObject.LotGUID == lot.GUID)
				{
					num = MoneyManager.GetLotTerrainCost(lotPerimeterZoneObject.SurfaceArea);
					break;
				}
			}
		}
		int num6 = num + num2 + num3 + num4;
		num6 = Mathf.RoundToInt((float)num6 * num5);
		if (num6 > 0)
		{
			lot.Data.CachedLotValue = num6;
		}
		return lot.Data.CachedLotValue;
	}

	public void ResetOwnedLotData()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.JustCameOutOfTheIntro)
		{
			return;
		}
		foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
		{
			AssetLot lotByGUID = GetLotByGUID(ownedLot);
			if (lotByGUID != null)
			{
				lotByGUID.ItemsByCatalogueGUID.Clear();
				lotByGUID.Data.CachedLotValue = -1;
			}
		}
	}

	public void LoadSpecialLot(ulong GUID)
	{
		if (CurrentSpecialLot != null)
		{
			if (CurrentSpecialLot.GUID != GUID)
			{
				UnloadSpecialLot();
			}
			return;
		}
		CurrentSpecialLot = AssetManager.Instance.GetAsset(GUID) as AssetLot;
		if (CurrentSpecialLot == null)
		{
			return;
		}
		SpecialLots specialLots = Settings.Get<SpecialLots>();
		SpecialLot currentSpecialLotData = GetCurrentSpecialLotData();
		if (currentSpecialLotData.AudioContainer != 0L)
		{
			currentSpecialLotData.AudioContainer.Play();
		}
		Vector3 lotPosition = specialLots.LotPosition;
		LoadLot(CurrentSpecialLot, isPremade: true, lotPosition, cantLoadImpostor: true);
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(GUID))
		{
			lotZone.Position = new Vector3(lotZone.Position.x, lotPosition.y, lotZone.Position.z);
			lotZone.IsSpecialLot = true;
		}
		HybridCamera hybridCamera = PlayerManager.Instance.GetHybridPlayer(0).HybridCamera;
		HybridCameraFree freeCamera = hybridCamera.FreeCamera;
		Transform cameraTransform = hybridCamera.FreeCamera.CameraTransform;
		freeCamera.PositionBeforeSpecialLot = freeCamera.LookTarget.position;
		freeCamera.LookTarget.position = lotPosition;
		cameraTransform.transform.LookAt(freeCamera.LookTarget);
	}

	public void UnloadSpecialLot()
	{
		if (CurrentSpecialLot == null)
		{
			return;
		}
		SpecialLot currentSpecialLotData = GetCurrentSpecialLotData();
		if (currentSpecialLotData.AudioContainer != 0L)
		{
			currentSpecialLotData.AudioContainer.Stop();
		}
		if (currentSpecialLotData.StoryboardsToStart != null)
		{
			UlongAndGuid[] storyboardsToStart = currentSpecialLotData.StoryboardsToStart;
			foreach (UlongAndGuid ulongAndGuid in storyboardsToStart)
			{
				StoryboardManager.Instance.Stop(ulongAndGuid);
			}
		}
		BulldozeLot(CurrentSpecialLot.GUID, 0, doNotShowPrompt: true, doNotClearUndoStack: false, doNotGiveMoney: true, fromPlayer: false);
		CurrentSpecialLot = null;
		HybridCamera hybridCamera = PlayerManager.Instance.GetHybridPlayer(0).HybridCamera;
		HybridCameraFree freeCamera = hybridCamera.FreeCamera;
		if (!StoryboardManager.Instance.CurrentlyPlayingStoryboardLocksCameraMovement)
		{
			freeCamera.LookTarget.position = freeCamera.PositionBeforeSpecialLot;
			hybridCamera.FreeCamera.CameraTransform.transform.LookAt(freeCamera.LookTarget);
		}
		SpecialLotIsCharacterCreator = false;
	}

	public AssetLot GetFirstLotFromLotType(ulong lotType)
	{
		if (lotType == 0L)
		{
			return null;
		}
		foreach (AssetLot lot in Lots)
		{
			if (lot.Data.LotTypeGUID == lotType)
			{
				return lot;
			}
		}
		return null;
	}

	public AssetLot GetLotFromCompany(ulong company)
	{
		if (company == 0L)
		{
			return null;
		}
		foreach (AssetLot lot in Lots)
		{
			if (lot.Data.Companies == null)
			{
				continue;
			}
			ulong[] companies = lot.Data.Companies;
			for (int i = 0; i < companies.Length; i++)
			{
				if (companies[i] == company)
				{
					return lot;
				}
			}
		}
		return null;
	}

	public SpecialLot GetCurrentSpecialLotData()
	{
		if (CurrentSpecialLot == null)
		{
			return null;
		}
		SpecialLot[] lots = Settings.Get<SpecialLots>().Lots;
		foreach (SpecialLot specialLot in lots)
		{
			if (specialLot.AssetLot == CurrentSpecialLot.GUID)
			{
				return specialLot;
			}
		}
		return null;
	}

	public void BulldozeLot(ulong lotGUID, int playerIndex, bool doNotShowPrompt, bool doNotClearUndoStack, bool doNotGiveMoney, bool fromPlayer)
	{
		AssetLot lotByGUID = GetLotByGUID(lotGUID);
		List<ItemObjectRoot> lotItems = ItemManager.Instance.GetLotItems(lotGUID);
		List<SegmentObject> lotSegments = SegmentManager.Instance.GetLotSegments(lotGUID);
		List<ZoneObject> lotZones = ZoneManager.Instance.GetLotZones(lotGUID);
		List<NodeObject> lotNodes = NodeManager.Instance.GetLotNodes(lotGUID);
		int num = 0;
		int num2 = 0;
		for (int num3 = lotItems.Count - 1; num3 >= 0; num3--)
		{
			if (lotItems[num3] != null)
			{
				if (!doNotGiveMoney && lotItems[num3].gameObject.activeInHierarchy && !lotItems[num3].IsBurnt)
				{
					num2 += lotItems[num3].GetPrice();
				}
				ItemManager.Instance.DestroyItem(lotItems[num3]);
			}
		}
		num += num2;
		int num4 = 0;
		foreach (SegmentObject item in lotSegments)
		{
			if (item == null || item.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			SegmentWallObject segmentWallObject = item as SegmentWallObject;
			if (segmentWallObject.WallSections != null)
			{
				SegmentWallSectionObject segmentWallSectionObject = segmentWallObject.WallSections[0];
				if (!doNotGiveMoney && segmentWallSectionObject != null && segmentWallSectionObject.gameObject != null && segmentWallSectionObject.gameObject.activeInHierarchy && !segmentWallSectionObject.DisabledByUser)
				{
					int wallSectionCost = MoneyManager.GetWallSectionCost(segmentWallSectionObject);
					num4 += wallSectionCost;
				}
				SegmentManager.Instance.AllSegments.Remove(item);
				SegmentManager.Instance.DestroyOneSegment(item);
			}
		}
		num += num4;
		SegmentManager.Instance.ClearLotSegmentList(lotGUID);
		int num5 = 0;
		foreach (ZoneObject item2 in lotZones)
		{
			if (item2 == null || item2.gameObject == null || item2.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (ZoneWallPlatformObject platform in (item2 as ZoneWallObject).Platforms)
			{
				if (platform == null || platform.gameObject == null)
				{
					continue;
				}
				if (!doNotGiveMoney && platform.gameObject.activeInHierarchy)
				{
					int num6 = 0;
					if (platform.Height != 0 && !platform.IsCeiling)
					{
						num6 = MoneyManager.GetPlatformCost(item2.SurfaceArea);
						num5 += num6;
					}
				}
				foreach (AssetCharacter character in CharacterManager.Instance.Characters)
				{
					if (character.IsDummy || !character.IsVisualLoaded || character.Data.OnZoneWallPlatformObject != platform)
					{
						continue;
					}
					HouseholdManager.Instance.PlaceCharactersAtFrontLotSegment(new List<AssetCharacter> { character }, platform.WallZone.LotPlacedOnGUID);
					foreach (AssetCharacterDataInteraction item3 in character.Data.CurrentInteractionsInQueue)
					{
						item3.State = AssetCharacterDataInteractionState.ToBeDeleted;
					}
				}
				if (platform.NavMeshMeshFilter != null)
				{
					UnityEngine.Object.Destroy(platform.NavMeshMeshFilter.mesh);
				}
				UnityEngine.Object.Destroy(platform.TopRenderer.MeshFilter.mesh);
				UnityEngine.Object.Destroy(platform.UndersideRenderer.MeshFilter.mesh);
			}
			ZoneManager.Instance.AllZones.Remove(item2);
			ZoneManager.Instance.GlobalZones.Remove(item2);
			UnityEngine.Object.Destroy(item2.gameObject);
		}
		ZoneManager.Instance.DestroyGlobalZonesInLot(lotGUID);
		num += num5;
		ZoneManager.Instance.ClearLotZoneList(lotGUID);
		foreach (NodeObject item4 in lotNodes)
		{
			if (item4.SegmentType == SegmentTypes.Wall)
			{
				NodeManager.Instance.AllNodes.Remove(item4);
				UnityEngine.Object.Destroy(item4.gameObject);
			}
		}
		NodeManager.Instance.ClearLotNodeList(lotGUID);
		BuildModeRefreshManager.IsZoneStateRefreshed = false;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		PlayerManager.Instance.SetPlayerCameraLayer(hybridPlayer.Player, 0, lotGUID);
		if (!doNotGiveMoney)
		{
			MoneyManager.Instance.ChangeMoney(num, playerIndex, "BulldozeLot", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\LotManager.cs", 2161);
		}
		if (!doNotClearUndoStack)
		{
			UndoRedoManager.Instance.ClearStack(playerIndex);
		}
		if (!doNotShowPrompt)
		{
			Settings.Get<Audio>().BuildMode.AudioBulldozeLot.Play();
		}
		if (fromPlayer)
		{
			PathfindingManager.Instance.ClearLotSurface(lotGUID);
		}
		TerrainManager.Instance.UpdateLotTerrain(lotGUID);
		if (fromPlayer && lotByGUID != null && lotByGUID.ImpostorObject != null)
		{
			lotByGUID.DestroyImpostor();
			lotByGUID.DeleteImpostorFile();
		}
		if (fromPlayer)
		{
			lotByGUID.MultiplePremadesLoaded = false;
			lotByGUID.PremadeLoadedGUID = 0uL;
			SetLotAssetOrTownLotSaveDirty(lotGUID);
			ResetOwnedLotData();
			UILotInfo orNull = UI.GetOrNull<UILotInfo>(0);
			if (orNull != null)
			{
				orNull.Refresh();
			}
		}
	}

	public void RefreshImpostors(List<ulong> oldLots, List<ulong> newLots)
	{
		if (!Settings.Get<LotImpostors>().UseImpostors)
		{
			return;
		}
		LotTypes lotTypes = Settings.Get<LotTypes>();
		foreach (ulong newLot in newLots)
		{
			AssetLot lotByGUID = GetLotByGUID(newLot);
			if (lotByGUID != null)
			{
				ReplaceImpostorWithRealLot(lotByGUID, fromVisit: false);
			}
		}
		foreach (ulong oldLot in oldLots)
		{
			AssetLot lotByGUID2 = GetLotByGUID(oldLot);
			if (lotByGUID2 == null)
			{
				continue;
			}
			bool flag = true;
			LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(lotByGUID2.Data.LotTypeGUID);
			if (lotTypeByGUID != null)
			{
				flag = lotTypeByGUID.GenerateImpostor;
			}
			if (flag && lotByGUID2.ImpostorObject == null)
			{
				FetchItems(lotByGUID2);
				FetchLotData(lotByGUID2);
				lotByGUID2.Data.CachedLotValue = GetLotValue(lotByGUID2);
				lotByGUID2.Data.CachedBedrooms = GetNbBedroomsInLot(lotByGUID2);
				lotByGUID2.Data.CachedBathrooms = GetNbBathroomsInLot(lotByGUID2);
				if (lotByGUID2.IsImpostorDirty)
				{
					SaveImpostor(lotByGUID2);
				}
				lotByGUID2.IsSaveDirty = true;
				lotByGUID2.TriggerSave();
			}
			if (flag && lotByGUID2.ImpostorFileExists())
			{
				ReplaceRealLotWithImpostor(lotByGUID2);
			}
		}
		ReplaceNonOwnedNonVisitedRealLotsWithImpostors(newLots);
		BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		BuildModeRefreshManager.ShouldRefreshAllZonesForHouseholdChange = true;
	}

	public void ReplaceNonOwnedNonVisitedRealLotsWithImpostors(List<ulong> lots)
	{
		List<ulong> list = new List<ulong>();
		list.AddRangeUnique(lots);
		if (HouseholdManager.Instance.HasAtLeastOneLot)
		{
			list.AddRangeUnique(HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots);
		}
		foreach (ulong item in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
		{
			ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(CharacterManager.Instance.GetCharacterByGUID(item));
			list.AddUnique(lotForCharacter);
		}
		LotTypes lotTypes = Settings.Get<LotTypes>();
		for (int num = SavedGameManager.Instance.VisitedLots.Count - 1; num >= 0; num--)
		{
			ulong num2 = SavedGameManager.Instance.VisitedLots[num];
			if (!list.Contains(num2))
			{
				SavedGameManager.Instance.VisitedLots.RemoveAt(num);
				AssetLot lotByGUID = GetLotByGUID(num2);
				if (lotByGUID != null)
				{
					bool flag = true;
					LotType lotTypeByGUID = lotTypes.GetLotTypeByGUID(lotByGUID.Data.LotTypeGUID);
					if (lotTypeByGUID != null)
					{
						flag = lotTypeByGUID.GenerateImpostor;
					}
					if (flag && lotByGUID.ImpostorFileExists())
					{
						ReplaceRealLotWithImpostor(lotByGUID);
					}
				}
			}
		}
	}

	public void RefreshClustersForLot(AssetLot lot)
	{
		_clusterID = -1;
		List<NodeObject> lotNodes = NodeManager.Instance.GetLotNodes(lot.GUID);
		List<SegmentObject> lotSegments = SegmentManager.Instance.GetLotSegments(lot.GUID);
		List<ZoneObject> lotZones = ZoneManager.Instance.GetLotZones(lot.GUID);
		foreach (ZoneObject item in lotZones)
		{
			item.Cluster = -1;
		}
		foreach (SegmentObject item2 in lotSegments)
		{
			item2.Cluster = -1;
		}
		foreach (NodeObject item3 in lotNodes)
		{
			item3.Cluster = -1;
		}
		List<ClusterZoneData> clusterZones = SetupGlobalZones(lotNodes, lot.GUID);
		Dictionary<int, List<int>> connectedZones = CompareGlobalZones(clusterZones);
		_clusterID = TraverseAllGlobalZones(_clusterID, clusterZones, connectedZones);
		foreach (NodeObject item4 in lotNodes)
		{
			if (item4.gameObject.activeInHierarchy && item4.SegmentType == SegmentTypes.Wall && item4.Cluster == -1)
			{
				PropagateCluster(item4, _clusterID);
				_clusterID++;
			}
		}
		RefreshZoneClusters(lotZones);
		if (CheckForMergeErrors(lotSegments))
		{
			SystemManager.Instance.RegisterMessage(new MessageForceUndo());
			UIFloatingText uIFloatingText = UI.Get<UIFloatingText>(0);
			WidgetVisual widget = WidgetManager.Instance.GetWidget(0, Settings.Get<Widgets>().WidgetNodeCursor.GUID);
			if (widget == null)
			{
				uIFloatingText.ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_ConflictingClusterHeights"));
			}
			else
			{
				uIFloatingText.ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_ConflictingClusterHeights"), widget.Transform.localPosition);
			}
			MoneyManager.Instance.CurrentTransaction = 0;
		}
		else
		{
			MoneyManager.Instance.FinishTransaction();
		}
	}

	private List<ClusterZoneData> SetupGlobalZones(List<NodeObject> nodes, ulong lotGUID)
	{
		List<ClusterZoneData> list = CreateGlobalZoneData(lotGUID);
		CreateOrphanedZoneData(list, nodes);
		return list;
	}

	private Dictionary<int, List<int>> CompareGlobalZones(List<ClusterZoneData> clusterZones)
	{
		if (clusterZones.Count <= 1)
		{
			return new Dictionary<int, List<int>>();
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		for (int i = 0; i < clusterZones.Count; i++)
		{
			dictionary[i] = new List<int>();
		}
		for (int j = 0; j < clusterZones.Count; j++)
		{
			ClusterZoneData clusterZoneData = clusterZones[j];
			int layer = clusterZoneData.Layer;
			for (int k = 0; k < clusterZones.Count; k++)
			{
				if (j == k)
				{
					continue;
				}
				ClusterZoneData clusterZoneData2 = clusterZones[k];
				if (dictionary[j].Contains(k) || dictionary[k].Contains(j))
				{
					continue;
				}
				int layer2 = clusterZoneData2.Layer;
				if (Mathf.Abs(layer - layer2) <= 1 && PointCollectionsOverlap(clusterZoneData.Points, clusterZoneData2.Points, clusterZoneData.IsGlobal, clusterZoneData2.IsGlobal))
				{
					if (!dictionary[j].Contains(k))
					{
						dictionary[j].Add(k);
					}
					if (!dictionary[k].Contains(j))
					{
						dictionary[k].Add(j);
					}
				}
			}
		}
		return dictionary;
	}

	private int TraverseAllGlobalZones(int clusterId, List<ClusterZoneData> clusterZones, Dictionary<int, List<int>> connectedZones)
	{
		if (clusterZones.Count <= 1)
		{
			return clusterId;
		}
		clusterId++;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, List<int>> connectedZone in connectedZones)
		{
			if (!list.Contains(connectedZone.Key))
			{
				TraverseZones(connectedZone.Key, clusterId, list, clusterZones, connectedZones);
			}
			clusterId++;
		}
		return clusterId;
	}

	private List<ClusterZoneData> CreateGlobalZoneData(ulong lotGUID)
	{
		List<ClusterZoneData> list = new List<ClusterZoneData>();
		foreach (ZoneObject globalZone in ZoneManager.Instance.GlobalZones)
		{
			if (globalZone.SegmentType != SegmentTypes.Wall || globalZone.GlobalLotPlacedOnGUID != lotGUID)
			{
				continue;
			}
			NodeObject nodeObject = null;
			List<Vector3> list2 = new List<Vector3>();
			foreach (ZoneSegment segment in globalZone.Segments)
			{
				NodeObject firstNode = segment.FirstNode;
				if (nodeObject == null)
				{
					nodeObject = firstNode;
				}
				list2.Add(firstNode.Position);
			}
			list2.Add(nodeObject.Position);
			list.Add(new ClusterZoneData
			{
				Layer = nodeObject.Layer,
				Points = list2,
				Node = nodeObject,
				IsGlobal = true
			});
		}
		return list;
	}

	private void CreateOrphanedZoneData(List<ClusterZoneData> clusterZones, List<NodeObject> nodes)
	{
		List<SegmentObject> list = new List<SegmentObject>();
		foreach (NodeObject node in nodes)
		{
			if (!node.gameObject.activeInHierarchy || node.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			for (int i = 0; i < node.ConnectedSegments.Count; i++)
			{
				List<Vector3> list2 = new List<Vector3>();
				SegmentObject segmentObject = node.ConnectedSegments[i];
				if (!list.Contains(segmentObject))
				{
					list.Add(segmentObject);
					list2.Add(segmentObject.NodeA.Position);
					list2.Add(segmentObject.NodeB.Position);
					clusterZones.Add(new ClusterZoneData
					{
						Layer = node.Layer,
						Points = list2,
						Node = node,
						IsGlobal = false
					});
				}
			}
		}
	}

	private void TraverseZones(int zoneId, int clusterId, List<int> traversedZones, List<ClusterZoneData> clusterZones, Dictionary<int, List<int>> connectedZones)
	{
		traversedZones.Add(zoneId);
		PropagateCluster(clusterZones[zoneId].Node, clusterId);
		for (int i = 0; i < connectedZones[zoneId].Count; i++)
		{
			int num = connectedZones[zoneId][i];
			if (!traversedZones.Contains(num))
			{
				TraverseZones(num, clusterId, traversedZones, clusterZones, connectedZones);
			}
		}
	}

	private bool PointCollectionsOverlap(List<Vector3> area1, List<Vector3> area2, bool isArea1Global, bool isArea2Global)
	{
		if (!IsZoneInside(area1, area2))
		{
			return false;
		}
		int count = area1.Count;
		int count2 = area2.Count;
		for (int i = 0; i < count - 1; i++)
		{
			for (int j = 0; j < count2 - 1; j++)
			{
				if (MathService.DoLineSegmentsIntersect(area1[i], area1[i + 1], area2[j], area2[j + 1]))
				{
					return true;
				}
			}
		}
		if (isArea1Global)
		{
			for (int k = 0; k < count2; k++)
			{
				if (MathService.PointCollectionContainsPoint(area1, area2[k]))
				{
					return true;
				}
			}
		}
		if (isArea2Global)
		{
			for (int l = 0; l < count; l++)
			{
				if (MathService.PointCollectionContainsPoint(area2, area1[l]))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsZoneInside(List<Vector3> area1, List<Vector3> area2)
	{
		_area1min.x = (_area1max.x = area1[0].x);
		_area1min.y = (_area1max.y = area1[0].z);
		_area2min.x = (_area2max.x = area2[0].x);
		_area2max.y = (_area2max.y = area2[0].z);
		int count = area1.Count;
		int count2 = area2.Count;
		for (int i = 1; i < count; i++)
		{
			Vector3 vector = area1[i];
			if (vector.x < _area1min.x)
			{
				_area1min.x = vector.x;
			}
			if (vector.z < _area1min.y)
			{
				_area1min.y = vector.z;
			}
			if (vector.x > _area1max.x)
			{
				_area1max.x = vector.x;
			}
			if (vector.z > _area1max.y)
			{
				_area1max.y = vector.z;
			}
		}
		for (int j = 1; j < count2; j++)
		{
			Vector3 vector2 = area2[j];
			if (vector2.x < _area2min.x)
			{
				_area2min.x = vector2.x;
			}
			if (vector2.z < _area2min.y)
			{
				_area2min.y = vector2.z;
			}
			if (vector2.x > _area2max.x)
			{
				_area2max.x = vector2.x;
			}
			if (vector2.z > _area2max.y)
			{
				_area2max.y = vector2.z;
			}
		}
		if (_area1max.x < _area2min.x || _area2max.x < _area1min.x)
		{
			return false;
		}
		if (_area1max.y < _area2min.y || _area2max.y < _area1min.y)
		{
			return false;
		}
		return true;
	}

	private void PropagateCluster(NodeObject node, int clusterId)
	{
		int layer = node.Layer;
		if (node.Cluster == clusterId)
		{
			return;
		}
		node.Cluster = clusterId;
		Wall wall = Settings.Get<Wall>();
		int num = 0;
		for (int i = 0; i < node.ConnectedSegments.Count; i++)
		{
			if (node.ConnectedSegments[i].PlacedAtHeight != 0)
			{
				num = node.ConnectedSegments[i].PlacedAtHeight;
			}
		}
		for (int j = 0; j < node.ConnectedSegments.Count; j++)
		{
			SegmentObject segmentObject = node.ConnectedSegments[j];
			segmentObject.PlacedAtHeight = num;
			SegmentWallObject segmentWallObject = segmentObject as SegmentWallObject;
			WallHeightManager.Instance.SetWallHeight(node.LotPlacedOnGUID, clusterId, layer, segmentWallObject.Height);
			WallHeightManager.Instance.SetPlacedOnHeight(node.LotPlacedOnGUID, clusterId, layer, num);
			NodeObject nodeA = segmentObject.NodeA;
			NodeObject nodeB = segmentObject.NodeB;
			segmentObject.Cluster = clusterId;
			if (wall.ShowClusterDebug)
			{
				SegmentManager.Instance.DirtyMaterials.AddUnique(segmentObject);
			}
			PropagateCluster(nodeA, clusterId);
			PropagateCluster(nodeB, clusterId);
		}
		node.PlacedAtHeight = num;
	}

	private void RefreshZoneClusters(List<ZoneObject> zonesToUpdate)
	{
		foreach (ZoneObject item in zonesToUpdate)
		{
			if (item.SegmentType == SegmentTypes.Wall)
			{
				item.Cluster = item.Segments[0].Segment.Cluster;
			}
		}
	}

	private bool CheckForMergeErrors(List<SegmentObject> segments)
	{
		Dictionary<(ulong, int, int), float> dictionary = new Dictionary<(ulong, int, int), float>();
		Dictionary<(ulong, int), int> dictionary2 = new Dictionary<(ulong, int), int>();
		foreach (SegmentObject segment in segments)
		{
			if (segment == null || !segment.gameObject.activeInHierarchy || segment.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			SegmentWallObject segmentWallObject = segment as SegmentWallObject;
			int height = segmentWallObject.Height;
			if (height != 0 && segment.Cluster != -1)
			{
				if (dictionary.ContainsKey((segment.LotPlacedOnGUID, segment.Layer, segment.Cluster)))
				{
					if (dictionary[(segment.LotPlacedOnGUID, segment.Layer, segment.Cluster)] != (float)height)
					{
						return true;
					}
				}
				else
				{
					dictionary.Add((segment.LotPlacedOnGUID, segment.Layer, segment.Cluster), height);
				}
			}
			if (segment.Layer != 0)
			{
				continue;
			}
			int placedAtHeight = segmentWallObject.PlacedAtHeight;
			if (dictionary2.ContainsKey((segment.LotPlacedOnGUID, segment.Cluster)))
			{
				if (dictionary2[(segment.LotPlacedOnGUID, segment.Cluster)] != placedAtHeight)
				{
					return true;
				}
			}
			else
			{
				dictionary2.Add((segment.LotPlacedOnGUID, segment.Cluster), placedAtHeight);
			}
		}
		return false;
	}

	public bool IsPointInsideLot(ulong lotGUID, Vector3 position)
	{
		AssetLot lotByGUID = GetLotByGUID(lotGUID);
		foreach (ZoneObject allZone in ZoneManager.Instance.AllZones)
		{
			if (allZone.IsGlobal || allZone.SegmentType != SegmentTypes.LotPerimeter)
			{
				continue;
			}
			LotPerimeterZoneObject lotPerimeterZoneObject = allZone as LotPerimeterZoneObject;
			if (lotPerimeterZoneObject.LotGUID != lotByGUID.GUID)
			{
				continue;
			}
			List<Vector3> list = new List<Vector3>();
			foreach (ZoneSegment segment in lotPerimeterZoneObject.Segments)
			{
				list.Add(segment.FirstNode.Position);
			}
			list.Add(lotPerimeterZoneObject.Segments[0].FirstNode.Position);
			if (MathService.PointCollectionContainsPoint(list, position))
			{
				return true;
			}
		}
		return false;
	}

	public void DirtyPathfindingForLot(ulong lotGUID)
	{
		foreach (ZoneObject lotZone in ZoneManager.Instance.GetLotZones(lotGUID))
		{
			if (lotZone.SegmentType == SegmentTypes.Wall)
			{
				PathfindingManager.Instance.DirtyObjectLists.AddDirty(lotZone as ZoneWallObject);
			}
		}
		foreach (SegmentObject lotSegment in SegmentManager.Instance.GetLotSegments(lotGUID))
		{
			if (lotSegment.SegmentType == SegmentTypes.Wall)
			{
				PathfindingManager.Instance.DirtyObjectLists.AddDirty(lotSegment);
			}
		}
		foreach (ItemObjectRoot lotItem in ItemManager.Instance.GetLotItems(lotGUID))
		{
			PathfindingManager.Instance.DirtyObjectLists.AddDirty(lotItem);
		}
	}

	public void ZoomToMiddleOfLot(AssetLot lot, int playerIndex)
	{
		if (lot != null)
		{
			Vector3 averagePosition = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lot.GUID).AveragePosition;
			PlayerManager.Instance.GetHybridPlayer(0).HybridCamera.FreeCamera.ZoomTo(averagePosition, 1f);
			UI.Get<UITownMap>(playerIndex).LotToPunchscale = lot.GUID;
		}
	}

	public ulong CopyProxyLot(ulong lotGUID, ulong proxyLotGUID = 0uL, int proxyCost = 0)
	{
		if (proxyLotGUID == 0L)
		{
			proxyLotGUID = lotGUID;
		}
		ulong newGUID = AssetManager.GetNewGUID();
		AssetLot assetLot = (AssetLot)AssetManager.Instance.CreateNewAssetFile(TownManager.Instance.CurrentTown.FilePath, "lot", TownManager.Instance.CurrentTown.GUID, newGUID.ToString(), newGUID);
		AssetLot assetLot2 = (AssetLot)AssetManager.Instance.GetAsset(proxyLotGUID);
		if (proxyCost != 0)
		{
			if (assetLot2.Data.CachedLotValue > 0)
			{
				MoneyManager.Instance.CurrentTransaction -= assetLot2.Data.CachedLotValue;
			}
			else
			{
				MoneyManager.Instance.CurrentTransaction -= proxyCost;
			}
		}
		assetLot.Data = assetLot2.Data.Copy();
		BulldozeLot(lotGUID, 0, doNotShowPrompt: true, doNotClearUndoStack: false, doNotGiveMoney: true, fromPlayer: false);
		assetLot2.DestroyImpostor();
		assetLot.IsPremadeLot = false;
		if (assetLot2.ImpostorFileExists())
		{
			assetLot.ImpostorTextures = assetLot2.ImpostorTextures;
			File.Copy(assetLot2.ImportFilePath, assetLot.ImportFilePath, overwrite: true);
		}
		AssetManager.Instance.WriteMetaFile(assetLot);
		assetLot.SavingFromProxy = true;
		assetLot.TriggerSave();
		assetLot.SaveThumbnailTexture(assetLot2.ThumbnailTexture);
		if (lotGUID != TownManager.Instance.CurrentTown.ProxyPremadeLotGUID)
		{
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lotGUID);
			lotPerimeterZoneObjectByGUID.IsUsingProxyPremadeLot = false;
			lotPerimeterZoneObjectByGUID.LotGUID = newGUID;
			foreach (AssetLotDataItem item in assetLot.Data.Items)
			{
				item.Position += lotPerimeterZoneObjectByGUID.AveragePosition;
			}
			foreach (AssetLotDataNode node in assetLot.Data.Nodes)
			{
				node.Position += lotPerimeterZoneObjectByGUID.AveragePosition;
			}
			foreach (AssetCharacter character in CharacterManager.Instance.Characters)
			{
				if (character.WaitingToLoadInLot == lotGUID)
				{
					character.WaitingToLoadInLot = newGUID;
				}
			}
			if (proxyCost > 0)
			{
				MoneyManager.Instance.CurrentTransaction += MoneyManager.GetLotTerrainCost(lotPerimeterZoneObjectByGUID.SurfaceArea);
			}
		}
		RegisterLot(assetLot);
		GameLoadingManager.Instance.CreateRequest(assetLot, fromVisit: false);
		if (proxyCost > 0)
		{
			MoneyManager.Instance.FinishTransaction();
		}
		return newGUID;
	}

	private void ResetVisibility(AssetHousehold prevHouseHold)
	{
		foreach (ulong ownedLot in prevHouseHold.Data.OwnedLots)
		{
			SegmentManager.Instance.ResetLotVisibility(ownedLot);
		}
	}

	public void ChangeHousehold(LotPerimeterZoneObject lot)
	{
		AssetHousehold prevHousehold = null;
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			prevHousehold = HouseholdManager.Instance.CurrentHousehold;
			prevHousehold.IsSaveDirty = true;
			foreach (ulong character in prevHousehold.Data.Characters)
			{
				AssetManager.Instance.GetCharacter(character).IsSaveDirty = true;
			}
		}
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(0);
		uITransitionFade.ActionFadedIn = delegate
		{
			if (prevHousehold != null)
			{
				ResetVisibility(prevHousehold);
			}
			GoToLiveMode(lot);
		};
		uITransitionFade.Show();
		SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = lot.HouseholdOwnerGUID;
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		currentHousehold.Data.BoughtLotOnce = true;
		if (currentHousehold.Data.Characters.Count > 0)
		{
			CharacterManager.Instance.SelectCharacter(currentHousehold.Data.Characters[0], 0);
		}
		UndoRedoManager.Instance.ClearStack(0);
		List<ulong> list = new List<ulong>();
		if (prevHousehold != null)
		{
			foreach (ulong ownedLot in prevHousehold.Data.OwnedLots)
			{
				list.AddUnique(ownedLot);
			}
		}
		List<ulong> list2 = new List<ulong>();
		foreach (ulong ownedLot2 in currentHousehold.Data.OwnedLots)
		{
			list2.AddUnique(ownedLot2);
		}
		foreach (ulong item2 in list2)
		{
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(item2);
			if (lotPerimeterZoneObjectByGUID.IsUsingProxyPremadeLot)
			{
				ulong item = CopyProxyLot(lotPerimeterZoneObjectByGUID.ProxyPremadeLotGUID, 0uL);
				currentHousehold.Data.OwnedLots.Remove(lotPerimeterZoneObjectByGUID.LotGUID);
				currentHousehold.Data.OwnedLots.AddUnique(item);
			}
		}
		currentHousehold.IsSaveDirty = true;
		TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
		RefreshImpostors(list, currentHousehold.Data.OwnedLots);
		GetHouseholdCharactersOutOfImpostor();
		SavedGameManager.Instance.VisitedLots.Clear();
	}

	public void GetHouseholdCharactersOutOfImpostor()
	{
		foreach (AssetLot lot in Lots)
		{
			if (lot.ImpostorObject == null)
			{
				continue;
			}
			AssetLotData data = lot.Data;
			List<AssetCharacter> list = new List<AssetCharacter>();
			foreach (ulong item in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
				if (CharacterManager.Instance.GetLotForCharacter(characterByGUID) == lot.GUID)
				{
					if (data.ImpostorEntrancePosition != Vector3.zero)
					{
						characterByGUID.Data.Position = data.ImpostorEntrancePosition;
					}
					else
					{
						list.Add(characterByGUID);
					}
				}
			}
			if (list.Count > 0)
			{
				HouseholdManager.Instance.PlaceCharactersAtFrontLotSegment(list, lot.GUID);
			}
		}
	}

	public void GoToLiveMode(LotPerimeterZoneObject lot)
	{
		BuildModeRefreshManager.IsZoneStateRefreshed = false;
		BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		BuildModeRefreshManager.ShouldRefreshAllZonesForHouseholdChange = true;
		SystemManager.Instance.RegisterMessage(new MessageSetPlayerLiveMode
		{
			PlayerIndex = 0
		});
		Vector3 position = lot.AveragePosition;
		List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
		if (charactersInCurrentHousehold.Count > 0)
		{
			List<AssetCharacter> list = new List<AssetCharacter>();
			foreach (ulong item in charactersInCurrentHousehold)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
				list.Add(characterByGUID);
				if (!HouseholdManager.Instance.CurrentHousehold.Data.WasPlayedOnce)
				{
					OccupationsManager.Instance.GiveVacationDay(characterByGUID);
				}
				PathfindingManager.Instance.Unstuck(characterByGUID);
			}
			if (!HouseholdManager.Instance.CurrentHousehold.Data.WasPlayedOnce)
			{
				HouseholdManager.Instance.PlaceCharactersAtFrontLotSegment(list, lot.LotGUID);
				HouseholdManager.Instance.CurrentHousehold.Data.WasPlayedOnce = true;
			}
			position = CharacterManager.Instance.GetCharacterByGUID(charactersInCurrentHousehold[0]).Data.Position;
		}
		PlayerManager.Instance.HybridPlayer1.HybridCamera.FreeCamera.ZoomTo(position, Settings.Get<Setting.FreeCamera>().HouseholdChangeZoom);
	}
}
