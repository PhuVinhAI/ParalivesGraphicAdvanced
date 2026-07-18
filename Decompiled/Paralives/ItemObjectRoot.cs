using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class ItemObjectRoot : ItemObjectComponent
{
	private bool _placedOnTerrain;

	private SegmentObject _segmentSnappedTo;

	private ulong _lotPlacedOnGUID;

	[Header("Colors")]
	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong DefaultSwatchGroup;

	public ulong DefaultSwatchGUID;

	[Header("Can Stack")]
	[Tooltip("If true, other items can be placed on top of this item.")]
	public bool ItemCanBeStackedOn;

	[VisibilityBasedOnBoolField("ItemCanBeStackedOn", true)]
	public bool SurfaceCanBeNotFlat;

	[VisibilityBasedOnBoolField("ItemCanBeStackedOn", true)]
	[Tooltip("if true, ANY item can be stacked on this item even if the items do not have ItemCanStackOnOther set to true. Useful for big city items like a bridge where you want to be able to place anything on it like benches which can't normally be placed on other items.")]
	public bool AnyItemCanBeStackedOn;

	[Tooltip("If true, this item can be placed on top of other items")]
	public bool ItemCanStackOnOther;

	[Header("Wall Item")]
	public bool IsWallItem;

	[VisibilityBasedOnBoolField("IsWallItem", true)]
	public bool CenterToWallThickness;

	[VisibilityBasedOnBoolField("IsWallItem", true)]
	public Vector3 WallOffset;

	[VisibilityBasedOnBoolField("IsWallItem", true)]
	public bool SnapsToBottomOfWall;

	[Header("Ceiling Item")]
	public bool IsCeilingItem;

	[VisibilityBasedOnBoolField("IsCeilingItem", true)]
	public bool UsesCeilingRaycast;

	[Header("Pathfinding")]
	public PathfindingImpact PathfindingImpact = PathfindingImpact.BlockWalking;

	[Header("Resizable")]
	public bool IsResizable;

	[VisibilityBasedOnBoolField("IsResizable", true)]
	public bool3 ResizableAxes;

	[VisibilityBasedOnBoolField("IsResizable", true)]
	public Vector3 MinSizes;

	[VisibilityBasedOnBoolField("IsResizable", true)]
	public bool HasMaxSize;

	[VisibilityBasedOnBoolField("HasMaxSize", true)]
	public Vector3 MaxSizes;

	[Header("Scalable")]
	public bool IsScalable;

	[VisibilityBasedOnBoolField("IsScalable", true)]
	public bool3 ScalableAxes;

	[VisibilityBasedOnBoolField("IsScalable", true)]
	public bool HasMinScale;

	[VisibilityBasedOnBoolField("HasMinScale", true)]
	public float MinScale;

	[VisibilityBasedOnBoolField("IsScalable", true)]
	public bool HasMaxScale;

	[VisibilityBasedOnBoolField("HasMaxScale", true)]
	public float MaxScale;

	[Header("Flippable")]
	public bool3 ItemIsFlippable;

	public bool FlipSpecificTransforms;

	[Header("States")]
	public List<ItemStateValue> DefaultStateValues = new List<ItemStateValue>();

	private Dictionary<Type, List<UnityEngine.Object>> _cachedLists = new Dictionary<Type, List<UnityEngine.Object>>();

	private NavMeshModifier[] _navMeshModifiers;

	public bool CanSetAlphaDirty;

	[Header("Transparency")]
	public bool IsTransparent;

	private ItemStates StateSetting;

	private ItemHole _hole;

	private bool _holeSet;

	private int _price = -1;

	public int InstanceID { get; set; }

	public int Layer { get; set; }

	public int PreviousLayer { get; set; } = -1;

	public bool AlwaysVisibleOnWalls { get; set; }

	public bool RenderAsWall { get; set; }

	public ulong CatalogueGUID { get; set; }

	public Vector3 OriginalSize { get; set; }

	public ItemObjectOffset ItemOffset { get; set; }

	public bool IsFlipped { get; set; }

	public Color[] Colors { get; set; }

	public Color[] PreviewColors { get; set; }

	public ulong[] SurfaceOverrides { get; set; } = new ulong[4];

	public ulong[] SurfaceOverridePreviews { get; set; }

	public bool IsAnimated { get; set; }

	public bool IsPositionIllegal { get; set; }

	public bool IsWallItemNotOnWall { get; set; }

	public bool IsHoleItemOnFence { get; set; }

	public bool IsHoleItemOnCurvedWall { get; set; }

	public bool IsCeilingItemNotOnCeiling { get; set; }

	public bool LockWallNormalOfItemInWall { get; set; }

	public bool InvisibleBecauseOfLayers { get; set; }

	public bool InvisibleBecauseOfCamera { get; set; }

	public bool InvisibleBecauseOfWallMode { get; set; }

	public bool InvisibleBecauseOfMuseumDonation { get; set; }

	public bool InvisibleBecauseOfLotLoading { get; set; }

	public bool ShadowsOnlyBecauseOfItemFade { get; set; }

	public int CameraVisibilityBitmask { get; set; }

	public float Timer { get; set; }

	public List<ItemObjectRoot> ItemsOnThis { get; set; } = new List<ItemObjectRoot>();

	public ItemObjectRoot ItemPlacedOn { get; set; }

	public ulong PlacementSlotPlacedOn { get; set; }

	public ulong ChairSlotPlacedOn { get; set; }

	public List<ItemObjectRoot> ItemsAttachedToThis { get; set; } = new List<ItemObjectRoot>();

	public ItemObjectRoot ItemAttachedTo { get; set; }

	public int ItemRopeAInstanceID { get; set; }

	public int ItemRopeBInstanceID { get; set; }

	public ulong ItemRopeGUID { get; set; }

	public SegmentWallSectionObject WallSectionPlacedOn { get; set; }

	public ZoneWallPlatformObject FloorPlacedOn { get; set; }

	public bool ShowHoverHighlight { get; set; } = true;

	public bool ShowAlignmentForItem { get; set; }

	public bool IsOnSlot { get; set; }

	public bool IsLotLayerItem { get; set; }

	public bool PlacedOnTerrain
	{
		get
		{
			return _placedOnTerrain;
		}
		set
		{
			if (ItemRopeAInstanceID != 0 && ItemRopeBInstanceID != 0)
			{
				value = false;
			}
			_placedOnTerrain = value;
			if (value)
			{
				ItemManager.Instance.ItemOnTerrainInitialize.AddUnique(this);
			}
		}
	}

	public ItemObjectPlacedOn PlacedOnData { get; set; }

	public ulong CurrentSkinGUID { get; set; }

	public ulong ItemSpawnerGroupGUID { get; set; }

	public ItemObjectRoot SpawnedBy { get; set; }

	public ulong CommunityBundleGroupGUID { get; set; }

	public SegmentObject SegmentSnappedTo
	{
		get
		{
			return _segmentSnappedTo;
		}
		set
		{
			_segmentSnappedTo = value;
			if (_segmentSnappedTo == null)
			{
				DistanceFromSnappedSegmentNodeA = 0f;
				DistanceFromSnappedSegmentNodeB = 0f;
			}
			else
			{
				DistanceFromSnappedSegmentNodeA = Vector3.Distance(_segmentSnappedTo.NodeA.Position, MathService.GetClosestPointOnInfiniteLine(_segmentSnappedTo.NodeA.Position, _segmentSnappedTo.NodeA.Position - _segmentSnappedTo.NodeB.Position, base.CubeTransform.LocalPosition));
				DistanceFromSnappedSegmentNodeB = Vector3.Distance(_segmentSnappedTo.NodeB.Position, MathService.GetClosestPointOnInfiniteLine(_segmentSnappedTo.NodeB.Position, _segmentSnappedTo.NodeB.Position - _segmentSnappedTo.NodeA.Position, base.CubeTransform.LocalPosition));
			}
		}
	}

	public float DistanceFromSnappedSegmentNodeA { get; set; }

	public float DistanceFromSnappedSegmentNodeB { get; set; }

	public bool MovedItemFromUISelected { get; set; }

	public ulong CharacterHoldingGUID { get; set; }

	public ulong CharacterHoldingBodyLocatorGUID { get; set; }

	public ulong CreatorGUID { get; set; }

	public bool IsScaledToCharacterHeight { get; set; }

	public ulong StoryboardGUID { get; set; }

	public ulong LotPlacedOnGUID
	{
		get
		{
			return _lotPlacedOnGUID;
		}
		set
		{
			if (PlayerManager.Instance.Players[0].LotBuiltOnAnywhere != 0L)
			{
				_lotPlacedOnGUID = PlayerManager.Instance.Players[0].LotBuiltOnAnywhere;
			}
			else
			{
				_lotPlacedOnGUID = value;
			}
		}
	}

	public ulong PreviousLotPlacedOnGUID { get; set; }

	public bool IsLotMovementItem { get; set; }

	public ulong IsImpostorForLot { get; set; }

	public bool ShouldBeShownOnImpostor { get; set; }

	public bool AlwaysShownOnImpostor { get; set; }

	public bool PlacementSetByImpostor { get; set; }

	public AssetLotDataItemPlacement ImpostorItemPlacement { get; set; }

	public bool OverrideInteractionsOnImpostor { get; set; }

	public ulong LotLayer { get; set; }

	public Vector3 FastTravelDestination { get; set; }

	public ulong HighestSkillPortrait { get; set; }

	public Dictionary<ulong, ItemMeshReferences> MeshReferences { get; set; } = new Dictionary<ulong, ItemMeshReferences>();

	public Dictionary<ulong, ItemObjectTexts> ItemTexts { get; set; } = new Dictionary<ulong, ItemObjectTexts>();

	public Dictionary<ulong, ItemObjectPictures> ItemPictures { get; set; } = new Dictionary<ulong, ItemObjectPictures>();

	public Dictionary<ulong, ItemObjectPlacementSlot> ItemPlacementSlots { get; set; } = new Dictionary<ulong, ItemObjectPlacementSlot>();

	public Dictionary<ulong, ItemObjectChairSlot> ItemChairSlots { get; set; } = new Dictionary<ulong, ItemObjectChairSlot>();

	public Dictionary<ulong, int> NbSlotsByRepeaters { get; set; } = new Dictionary<ulong, int>();

	public Dictionary<ulong, List<ulong>> SlotGUIDSByRepeaters { get; set; } = new Dictionary<ulong, List<ulong>>();

	public Dictionary<ulong, int> NbChairSlotsByRepeaters { get; set; } = new Dictionary<ulong, int>();

	public Dictionary<ulong, List<ulong>> ChairSlotGUIDsByRepeaters { get; set; } = new Dictionary<ulong, List<ulong>>();

	public Dictionary<ulong, Dictionary<ulong, int>> ChairSlotInstanceIDByRepeaters { get; set; } = new Dictionary<ulong, Dictionary<ulong, int>>();

	public Dictionary<ulong, int> NbPlacementSlotsByRepeaters { get; set; } = new Dictionary<ulong, int>();

	public Dictionary<ulong, List<ulong>> PlacementSlotGUIDsByRepeaters { get; set; } = new Dictionary<ulong, List<ulong>>();

	public Dictionary<ulong, Dictionary<ulong, int>> PlacementSlotInstanceIDByRepeaters { get; set; } = new Dictionary<ulong, Dictionary<ulong, int>>();

	public Dictionary<ulong, float> StateValues { get; set; } = new Dictionary<ulong, float>();

	public Dictionary<ulong, float> StateTargets { get; set; } = new Dictionary<ulong, float>();

	public List<ulong> UsageLevels { get; set; } = new List<ulong>();

	public bool IsBurnt
	{
		get
		{
			RefreshStateSetting();
			return HasState(StateSetting.ItemStateBurnt);
		}
	}

	public bool IsBroken
	{
		get
		{
			RefreshStateSetting();
			return HasState(StateSetting.ItemStateBroken);
		}
	}

	public bool IsOnFire
	{
		get
		{
			RefreshStateSetting();
			return HasState(StateSetting.ItemStateOnFire);
		}
	}

	public bool IsForSale
	{
		get
		{
			RefreshStateSetting();
			return HasState(StateSetting.ItemStateForSale);
		}
	}

	public ItemHole Hole
	{
		get
		{
			if (_holeSet)
			{
				return _hole;
			}
			List<UnityEngine.Object> children = GetChildren<ItemHole>();
			if (children != null && children.Count > 0)
			{
				Hole = children[0] as ItemHole;
			}
			return _hole;
		}
		set
		{
			_hole = value;
			_holeSet = true;
		}
	}

	public bool ManuallyResized { get; set; }

	public bool CannotBatch { get; set; }

	public bool SlotsAreIllegal
	{
		get
		{
			if (ItemOffset != null && (ItemOffset.Offset.y > 0f || (IsWallItem && ItemOffset.Offset.z > 0f)))
			{
				return true;
			}
			if (!CheckItemScale())
			{
				return true;
			}
			if (base.transform.eulerAngles.x != 0f || base.transform.eulerAngles.z != 0f)
			{
				return true;
			}
			return false;
		}
	}

	public WallVerticalSectionPartSides WallSideOn
	{
		get
		{
			SegmentWallSectionObject wallSectionPlacedOn = WallSectionPlacedOn;
			if (wallSectionPlacedOn == null)
			{
				return WallVerticalSectionPartSides.Top;
			}
			Vector3 b = wallSectionPlacedOn.transform.position + wallSectionPlacedOn.SideA.MeshFilter.mesh.bounds.center;
			Vector3 b2 = wallSectionPlacedOn.transform.position + wallSectionPlacedOn.SideB.MeshFilter.mesh.bounds.center;
			Vector3 a = (wallSectionPlacedOn.Wall.NodeA.Position + wallSectionPlacedOn.Wall.NodeB.Position) / 2f + (base.transform.rotation * Vector3.forward).normalized;
			if (Vector3.Distance(a, b) < Vector3.Distance(a, b2))
			{
				return WallVerticalSectionPartSides.SideA;
			}
			return WallVerticalSectionPartSides.SideB;
		}
	}

	private void RefreshStateSetting()
	{
		if (StateSetting == null)
		{
			StateSetting = Settings.Get<ItemStates>();
		}
	}

	private bool HasState(ulong stateGUID)
	{
		if (StateValues.ContainsKey(stateGUID))
		{
			return StateValues[stateGUID] >= 1f;
		}
		return false;
	}

	private bool CheckItemScale()
	{
		if (base.Item.Root.CubeTransform.LocalScale != Vector3.one && !base.Item.Root.IsScalable)
		{
			return false;
		}
		if ((base.Item.Root.CubeTransform.LocalScale.x != 1f && !base.Item.Root.ScalableAxes.x) || (base.Item.Root.CubeTransform.LocalScale.y != 1f && !base.Item.Root.ScalableAxes.y && base.Item.Root.CubeTransform.LocalScale.z != 1f && !base.Item.Root.ScalableAxes.z))
		{
			return false;
		}
		return true;
	}

	private void Start()
	{
		if (PlayerManager.Instance.HybridPlayer1.Player.State == GameStates.PrefabEditor || IsImpostorForLot != 0)
		{
			return;
		}
		if (IsWallItem && GetComponent<ItemObjectDoor>() != null)
		{
			NavMeshObstacle navMeshObstacle = base.gameObject.AddComponent<NavMeshObstacle>();
			navMeshObstacle.shape = NavMeshObstacleShape.Box;
			navMeshObstacle.size = base.CubeTransform.FinalSize;
			navMeshObstacle.carving = true;
			navMeshObstacle.carveOnlyStationary = false;
		}
		if (GetComponentInChildren<ItemLODGroup>() == null)
		{
			ItemLODGroup itemLODGroup = base.gameObject.AddComponent<ItemLODGroup>();
			itemLODGroup.Item = base.Item;
			ItemMeshReference[] componentsInChildren = GetComponentsInChildren<ItemMeshReference>(includeInactive: true);
			itemLODGroup.LODGroupLevel = new List<LODGroupLevel>
			{
				new LODGroupLevel
				{
					ItemMeshReferences = componentsInChildren.Select((ItemMeshReference x) => new UlongAndGuid
					{
						Value = x.Item.GUID
					}).ToList()
				}
			};
		}
	}

	private void OnDrawGizmosSelected()
	{
	}

	public void SetMesh(ulong itemGUID, ulong assetGUID, Vector3 padding)
	{
		if (!MeshReferences.ContainsKey(itemGUID))
		{
			MeshReferences.Add(itemGUID, new ItemMeshReferences
			{
				AssetMesh = assetGUID,
				CurrentPadding = padding
			});
		}
		else
		{
			MeshReferences[itemGUID].AssetMesh = assetGUID;
			MeshReferences[itemGUID].CurrentPadding = padding;
		}
	}

	public void SetText(ulong itemGUID, string text)
	{
		if (!ItemTexts.ContainsKey(itemGUID))
		{
			ItemTexts.Add(itemGUID, new ItemObjectTexts
			{
				Value = text
			});
		}
		else
		{
			ItemTexts[itemGUID].Value = text;
		}
	}

	public void SetPicture(ulong itemGUID, ulong assetGUID, bool isFitted)
	{
		if (!ItemPictures.ContainsKey(itemGUID))
		{
			ItemPictures.Add(itemGUID, new ItemObjectPictures
			{
				AssetPicture = assetGUID,
				IsFitted = isFitted
			});
		}
		else
		{
			ItemPictures[itemGUID].AssetPicture = assetGUID;
			ItemPictures[itemGUID].IsFitted = isFitted;
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectRoot:");
		if (ItemCanBeStackedOn)
		{
			yaml.AppendLine(" ItemCanBeStackedOn:" + ItemCanBeStackedOn);
		}
		if (ItemCanBeStackedOn)
		{
			if (SurfaceCanBeNotFlat)
			{
				yaml.AppendLine("  SurfaceCanBeNotFlat:" + SurfaceCanBeNotFlat);
			}
			if (AnyItemCanBeStackedOn)
			{
				yaml.AppendLine("  AnyItemCanBeStackedOn:" + AnyItemCanBeStackedOn);
			}
		}
		if (ItemCanStackOnOther)
		{
			yaml.AppendLine(" ItemCanStackOnOther:" + ItemCanStackOnOther);
		}
		if (!ItemIsFlippable.Equals(default(bool3)))
		{
			bool3 itemIsFlippable = ItemIsFlippable;
			yaml.AppendLine(" ItemIsFlippable:" + itemIsFlippable.ToString());
		}
		if ((ItemIsFlippable.x || ItemIsFlippable.y || ItemIsFlippable.z) && FlipSpecificTransforms)
		{
			yaml.AppendLine(" FlipSpecificTransforms:" + FlipSpecificTransforms);
		}
		if (SnapsToBottomOfWall)
		{
			yaml.AppendLine(" IsDoor:" + SnapsToBottomOfWall);
		}
		if (IsCeilingItem)
		{
			yaml.AppendLine(" IsCeilingItem:" + IsCeilingItem);
		}
		if (IsCeilingItem && UsesCeilingRaycast)
		{
			yaml.AppendLine("  UsesCeilingRaycast:" + UsesCeilingRaycast);
		}
		if (PathfindingImpact != PathfindingImpact.BlockWalking)
		{
			yaml.AppendLine(" PathfindingImpact:" + PathfindingImpact);
		}
		if (IsWallItem)
		{
			yaml.AppendLine(" IsWallItem:" + IsWallItem);
		}
		if (IsWallItem)
		{
			if (CenterToWallThickness)
			{
				yaml.AppendLine("  CenterToWallThickness:" + CenterToWallThickness);
			}
			if (WallOffset != default(Vector3))
			{
				yaml.AppendLine("  WallOffset:" + WallOffset.ToString("F4"));
			}
		}
		if (IsResizable)
		{
			yaml.AppendLine(" IsResizable:" + IsResizable);
		}
		if (IsResizable)
		{
			if (!ResizableAxes.Equals(default(bool3)))
			{
				bool3 itemIsFlippable = ResizableAxes;
				yaml.AppendLine("  ResizableAxes:" + itemIsFlippable.ToString());
			}
			if (MinSizes != default(Vector3))
			{
				yaml.AppendLine("  MinSizes:" + MinSizes.ToString("F4"));
			}
			if (HasMaxSize)
			{
				yaml.AppendLine("  HasMaxSize:" + HasMaxSize);
			}
			if (HasMaxSize && MaxSizes != default(Vector3))
			{
				yaml.AppendLine("  MaxSizes:" + MaxSizes.ToString("F4"));
			}
		}
		if (IsScalable)
		{
			yaml.AppendLine(" IsScalable:" + IsScalable);
		}
		if (IsScalable)
		{
			if (!ScalableAxes.Equals(default(bool3)))
			{
				bool3 itemIsFlippable = ScalableAxes;
				yaml.AppendLine("  ScalableAxes:" + itemIsFlippable.ToString());
			}
			if (HasMinScale)
			{
				yaml.AppendLine("  HasMinScale:" + HasMinScale);
			}
			if (HasMinScale && MinScale != 0f)
			{
				yaml.AppendLine("  MinScale:" + MinScale);
			}
			if (HasMaxScale)
			{
				yaml.AppendLine("  HasMaxScale:" + HasMaxScale);
			}
			if (HasMaxScale && MaxScale != 0f)
			{
				yaml.AppendLine("  MaxScale:" + MaxScale);
			}
		}
		if (DefaultSwatchGroup != 0L)
		{
			yaml.AppendLine(" DefaultSwatchGroup:" + DefaultSwatchGroup);
		}
		if (DefaultSwatchGUID != 0L)
		{
			yaml.AppendLine(" DefaultSwatchGUID:" + DefaultSwatchGUID);
		}
		List<UnityEngine.Object> children = GetChildren<ItemMeshReference>();
		if (children.Count > 0)
		{
			yaml.AppendLine(" ItemMeshReferences:");
			foreach (ItemMeshReference item in children)
			{
				if (!item.Item.IsRepeated())
				{
					yaml.AppendLine("  GUID:" + item.GetComponent<ItemObject>().GUID);
					yaml.AppendLine("   AssetMesh:" + item.AssetMesh);
					if (item.DefaultPadding != default(Vector3))
					{
						yaml.AppendLine("   UserPadding:" + item.DefaultPadding.ToString("F4"));
					}
					if (item.OverrideMeshForCollision)
					{
						yaml.AppendLine("   AssetMesh:" + item.AssetMesh);
						yaml.AppendLine("   MeshForCollision:" + item.MeshForCollision);
					}
				}
			}
		}
		List<UnityEngine.Object> children2 = GetChildren<ItemObjectText>();
		if (children2.Count > 0)
		{
			yaml.AppendLine(" ItemObjectTexts:");
			foreach (ItemObjectText item2 in children2)
			{
				if (!item2.Item.IsRepeated())
				{
					yaml.AppendLine("  GUID:" + item2.GetComponent<ItemObject>().GUID);
					yaml.AppendLine("   Value:" + item2.Text);
				}
			}
		}
		List<UnityEngine.Object> children3 = GetChildren<ItemObjectPicture>();
		if (children3.Count > 0)
		{
			yaml.AppendLine(" ItemPictures:");
			foreach (ItemObjectPicture item3 in children3)
			{
				if (!item3.Item.IsRepeated())
				{
					yaml.AppendLine("  GUID:" + item3.GetComponent<ItemObject>().GUID);
					yaml.AppendLine("   AssetPicture:" + item3.AssetPicture);
					if (item3.IsFitted)
					{
						yaml.AppendLine("   IsFitted:" + item3.IsFitted);
					}
				}
			}
		}
		List<UnityEngine.Object> children4 = GetChildren<ItemObjectPlacementSlot>();
		if (children4.Count > 0)
		{
			yaml.AppendLine(" ItemPlacementSlots:");
			foreach (ItemObjectPlacementSlot item4 in children4)
			{
				yaml.AppendLine("  GUID:" + item4.GUID);
			}
		}
		List<UnityEngine.Object> children5 = GetChildren<ItemObjectChairSlot>();
		if (children5.Count > 0)
		{
			yaml.AppendLine(" ItemObjectChairSlot:");
			foreach (ItemObjectChairSlot item5 in children5)
			{
				yaml.AppendLine("  GUID:" + item5.GUID);
			}
		}
		if (DefaultStateValues.Count > 0)
		{
			yaml.AppendLine(" ItemStates:");
			foreach (ItemStateValue defaultStateValue in DefaultStateValues)
			{
				yaml.AppendLine("  GUID:" + defaultStateValue.State);
				yaml.AppendLine("   Value:" + defaultStateValue.DefaultValue);
			}
		}
		if (Skinnable)
		{
			yaml.AppendLine(" Skinnable:" + Skinnable);
			if (SkinTagGUID != 0L)
			{
				yaml.AppendLine("  SkinTagGUID: " + SkinTagGUID);
			}
		}
		if (IsTransparent)
		{
			yaml.AppendLine(" IsTransparent:" + IsTransparent);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " ItemCanBeStackedOn")
			{
				Put(ref ItemCanBeStackedOn);
			}
			if (ItemCanBeStackedOn)
			{
				if (text == "  SurfaceCanBeNotFlat")
				{
					Put(ref SurfaceCanBeNotFlat);
				}
				if (text == "  AnyItemCanBeStackedOn")
				{
					Put(ref AnyItemCanBeStackedOn);
				}
			}
			if (text == " ItemCanStackOnOther")
			{
				Put(ref ItemCanStackOnOther);
			}
			if (text == " ItemIsFlippable")
			{
				Put(ref ItemIsFlippable);
			}
			if (text == " FlipSpecificTransforms")
			{
				Put(ref FlipSpecificTransforms);
			}
			if (text == " IsDoor")
			{
				Put(ref SnapsToBottomOfWall);
			}
			if (text == " IsCeilingItem")
			{
				Put(ref IsCeilingItem);
			}
			if (IsCeilingItem && text == "  UsesCeilingRaycast")
			{
				Put(ref UsesCeilingRaycast);
			}
			if (text == " PathfindingImpact")
			{
				PathfindingImpact = EnumService.Parse<PathfindingImpact>(base.Value);
			}
			if (text == " IsWallItem")
			{
				Put(ref IsWallItem);
			}
			if (IsWallItem)
			{
				if (text == "  CenterToWallThickness")
				{
					Put(ref CenterToWallThickness);
				}
				if (text == "  WallOffset")
				{
					Put(ref WallOffset);
				}
			}
			if (text == " IsResizable")
			{
				Put(ref IsResizable);
			}
			if (IsResizable)
			{
				if (text == "  ResizableAxes")
				{
					Put(ref ResizableAxes);
				}
				if (text == "  MinSizes")
				{
					Put(ref MinSizes);
				}
				if (text == "  HasMaxSize")
				{
					Put(ref HasMaxSize);
				}
				if (text == "  MaxSizes")
				{
					Put(ref MaxSizes);
				}
			}
			if (text == " IsScalable")
			{
				Put(ref IsScalable);
			}
			if (IsScalable)
			{
				if (text == "  ScalableAxes")
				{
					Put(ref ScalableAxes);
				}
				if (text == "  HasMinScale")
				{
					Put(ref HasMinScale);
				}
				if (text == "  MinScale")
				{
					Put(ref MinScale);
				}
				if (text == "  HasMaxScale")
				{
					Put(ref HasMaxScale);
				}
				if (text == "  MaxScale")
				{
					Put(ref MaxScale);
				}
			}
			if (text == " DefaultSwatchGroup")
			{
				Put(ref DefaultSwatchGroup);
			}
			if (text == " DefaultSwatchGUID")
			{
				Put(ref DefaultSwatchGUID);
			}
			if (text == " ItemMeshReferences")
			{
				ulong key = 0uL;
				do
				{
					i++;
					(text, base.Value) = lines[i];
					if (text == "  GUID")
					{
						key = ulong.Parse(base.Value);
						MeshReferences.Add(key, new ItemMeshReferences());
					}
					if (text == "   AssetMesh")
					{
						MeshReferences[key].AssetMesh = ulong.Parse(base.Value);
					}
					if (text == "   UserPadding")
					{
						MeshReferences[key].CurrentPadding = Parse<Vector3>(base.Value);
					}
				}
				while (text[1] == ' ' && i < lines.Count - 1);
				i--;
			}
			if (text == " ItemObjectTexts")
			{
				ulong key2 = 0uL;
				do
				{
					i++;
					(text, base.Value) = lines[i];
					if (text == "  GUID")
					{
						key2 = ulong.Parse(base.Value);
						ItemTexts.Add(key2, new ItemObjectTexts());
					}
					if (text == "   Value")
					{
						ItemTexts[key2].Value = base.Value;
					}
				}
				while (text[1] == ' ' && i < lines.Count - 1);
				i--;
			}
			if (text == " ItemPictures")
			{
				ulong key3 = 0uL;
				do
				{
					i++;
					(text, base.Value) = lines[i];
					if (text == "  GUID")
					{
						key3 = ulong.Parse(base.Value);
						ItemPictures.Add(key3, new ItemObjectPictures());
					}
					if (text == "   AssetPicture")
					{
						ItemPictures[key3].AssetPicture = ulong.Parse(base.Value);
					}
					if (text == "   IsFitted")
					{
						ItemPictures[key3].IsFitted = bool.Parse(base.Value);
					}
				}
				while (text[1] == ' ' && i < lines.Count - 1);
				i--;
			}
			if (text == " ItemStates")
			{
				ulong state = 0uL;
				do
				{
					i++;
					(text, base.Value) = lines[i];
					if (text == "  GUID")
					{
						state = ulong.Parse(base.Value);
					}
					if (text == "   Value")
					{
						DefaultStateValues.Add(new ItemStateValue
						{
							State = state,
							DefaultValue = float.Parse(base.Value)
						});
					}
				}
				while (text[1] == ' ' && i < lines.Count - 1);
				i--;
			}
			if (text == " Skinnable")
			{
				Put(ref Skinnable);
			}
			if (Skinnable && text == "  SkinTagGUID")
			{
				Put(ref SkinTagGUID);
			}
			if (text == " IsTransparent")
			{
				Put(ref IsTransparent);
			}
		}
	}

	public void CopyFrom(ItemObjectRoot baseRoot)
	{
		MeshReferences = baseRoot.MeshReferences.Copy();
		ItemPictures = baseRoot.ItemPictures.Copy();
		ItemTexts = baseRoot.ItemTexts.Copy();
		Layer = baseRoot.Layer;
		AlwaysVisibleOnWalls = baseRoot.AlwaysVisibleOnWalls;
		RenderAsWall = baseRoot.RenderAsWall;
		CatalogueGUID = baseRoot.CatalogueGUID;
		OriginalSize = baseRoot.OriginalSize;
		ItemOffset = baseRoot.ItemOffset.Copy();
		IsFlipped = baseRoot.IsFlipped.Copy();
		Colors = baseRoot.Colors.Copy();
		CurrentSkinGUID = baseRoot.CurrentSkinGUID;
		ManuallyResized = baseRoot.ManuallyResized;
		SurfaceOverrides = baseRoot.SurfaceOverrides.Copy();
		UsesCeilingRaycast = baseRoot.UsesCeilingRaycast;
		ItemSpawnerGroupGUID = baseRoot.ItemSpawnerGroupGUID;
	}

	public void ToggleColliders(bool enabled)
	{
		foreach (MeshCollider child in GetChildren<MeshCollider>())
		{
			child.enabled = enabled;
		}
		foreach (ItemObjectRoot itemsOnThi in ItemsOnThis)
		{
			itemsOnThi.ToggleColliders(enabled);
		}
	}

	public void SetNavmeshModifierImpact(PathfindingImpact impact)
	{
		if (_navMeshModifiers == null)
		{
			MeshCollider[] componentsInChildren = GetComponentsInChildren<MeshCollider>();
			_navMeshModifiers = new NavMeshModifier[componentsInChildren.Length];
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				_navMeshModifiers[i] = componentsInChildren[i].gameObject.AddComponent<NavMeshModifier>();
			}
		}
		switch (impact)
		{
		case PathfindingImpact.None:
		{
			for (int m = 0; m < _navMeshModifiers.Length; m++)
			{
				_navMeshModifiers[m].overrideArea = false;
				_navMeshModifiers[m].ignoreFromBuild = true;
			}
			break;
		}
		case PathfindingImpact.BlockWalking:
		{
			for (int k = 0; k < _navMeshModifiers.Length; k++)
			{
				_navMeshModifiers[k].overrideArea = true;
				_navMeshModifiers[k].ignoreFromBuild = false;
				_navMeshModifiers[k].area = 1;
			}
			break;
		}
		case PathfindingImpact.CanBeWalkedOn:
		{
			for (int l = 0; l < _navMeshModifiers.Length; l++)
			{
				_navMeshModifiers[l].overrideArea = true;
				_navMeshModifiers[l].ignoreFromBuild = false;
				if (PlacedOnTerrain)
				{
					_navMeshModifiers[l].area = UnityLayersManager.Instance.NavmeshArea.Terrain;
				}
				else
				{
					_navMeshModifiers[l].area = UnityLayersManager.Instance.NavmeshArea.Floor;
				}
			}
			break;
		}
		case PathfindingImpact.AlwaysBlock:
		{
			for (int j = 0; j < _navMeshModifiers.Length; j++)
			{
				_navMeshModifiers[j].overrideArea = true;
				_navMeshModifiers[j].ignoreFromBuild = false;
				_navMeshModifiers[j].area = 1;
			}
			break;
		}
		}
	}

	public List<UnityEngine.Object> GetChildren<T>() where T : UnityEngine.Object
	{
		if (_cachedLists.ContainsKey(typeof(T)))
		{
			return _cachedLists[typeof(T)];
		}
		List<UnityEngine.Object> list = new List<UnityEngine.Object>();
		T[] componentsInChildren = GetComponentsInChildren<T>(includeInactive: true);
		foreach (T item in componentsInChildren)
		{
			list.Add(item);
		}
		_cachedLists.Add(typeof(T), list);
		return _cachedLists[typeof(T)];
	}

	public GameObject GetGameObjectFromChildren(ulong targetObjectGUID)
	{
		return GetChildItemObject(targetObjectGUID)?.gameObject;
	}

	public ItemObject GetChildItemObject(ulong itemObjectGUID)
	{
		foreach (ItemObject child in GetChildren<ItemObject>())
		{
			if (child.GUID == itemObjectGUID)
			{
				return child;
			}
		}
		return null;
	}

	public void ClearCachedLists()
	{
		_cachedLists.Clear();
	}

	public bool IsItemOwnedByPlayer()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 0)
		{
			return false;
		}
		if (HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Contains(LotPlacedOnGUID))
		{
			return true;
		}
		return false;
	}

	public ItemObjectPlacementSlot GetValidPlacementSlot(ulong slotGUID = 0uL, ulong targetSlot = 0uL, List<ItemObjectRoot> itemsToIgnore = null, bool ignoreBoxCast = false)
	{
		foreach (ItemObjectPlacementSlot value in ItemPlacementSlots.Values)
		{
			if (value == null || value.CubeTransform == null || (slotGUID != 0L && value.Tag != slotGUID))
			{
				continue;
			}
			ItemObjectSlot componentInParent = value.GetComponentInParent<ItemObjectSlot>();
			if (targetSlot == 0L || !(componentInParent != null) || componentInParent.GUID == targetSlot)
			{
				if (ignoreBoxCast)
				{
					return value;
				}
				if (value.BoxCastOnPlacementSlot(itemsToIgnore).Count == 0)
				{
					return value;
				}
			}
		}
		return null;
	}

	public ItemObjectPlacementSlot GetValidPlacementSlot(ulong placementSlotTag = 0uL, ulong targetSlot = 0uL, bool requiresItemPlacementSlotEmpty = false, LogStringBuilder logStringBuilder = null)
	{
		logStringBuilder?.AppendLine(Logger<ItemObjectRoot>.GetUrledMsg($"Searching for valid placement slot with tag {placementSlotTag}, targetSlot {targetSlot}, requiresItemPlacementSlotEmpty:{requiresItemPlacementSlotEmpty} with {ItemPlacementSlots.Values.Count} placements.", 848, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Components\\ItemObjectRoot.cs"));
		foreach (ItemObjectPlacementSlot value in ItemPlacementSlots.Values)
		{
			if (value == null || value.CubeTransform == null || (placementSlotTag != 0L && value.Tag != placementSlotTag))
			{
				continue;
			}
			ItemObjectSlot componentInParent = value.GetComponentInParent<ItemObjectSlot>();
			if (targetSlot != 0L && componentInParent != null && componentInParent.GUID != targetSlot)
			{
				continue;
			}
			if (requiresItemPlacementSlotEmpty)
			{
				if (value.ItemOnInstanceID != -1)
				{
					logStringBuilder?.AppendLine(Logger<ItemObjectRoot>.GetUrledMsg($"<color=#aa0000>Placement Slot {value.GUID} invalid because it has item with instance ID {value.ItemOnInstanceID}.</color>", 863, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Components\\ItemObjectRoot.cs"));
					continue;
				}
				List<ItemObjectRoot> list = value.BoxCastOnPlacementSlot();
				if (list.Count > 0)
				{
					logStringBuilder?.AppendLine(Logger<ItemObjectRoot>.GetUrledMsg($"<color=#aa0000>Placement Slot {value.GUID} invalid because boxcast hits {list.Count} items.</color>", 870, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Components\\ItemObjectRoot.cs"));
					continue;
				}
			}
			logStringBuilder?.AppendLine(Logger<ItemObjectRoot>.GetUrledMsg($"-><color=#449944>Found a valid placement slot {value.GUID}.</color>", 875, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Components\\ItemObjectRoot.cs"));
			return value;
		}
		logStringBuilder?.AppendLine(Logger<ItemObjectRoot>.GetUrledMsg($"-><color=#aa0000>Found no valid placement slot for tag {placementSlotTag}, targetSlot {targetSlot}, requiresItemPlacementSlotEmpty:{requiresItemPlacementSlotEmpty}.</color>", 879, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Components\\ItemObjectRoot.cs"));
		return null;
	}

	public void ResetNbSlots(ulong repeaterGUID)
	{
		if (!NbSlotsByRepeaters.ContainsKey(repeaterGUID))
		{
			NbSlotsByRepeaters.Add(repeaterGUID, 0);
		}
		NbSlotsByRepeaters[repeaterGUID] = 0;
	}

	public void IncrementNbSlots(ulong repeaterGUID)
	{
		NbSlotsByRepeaters[repeaterGUID]++;
	}

	public ulong GetSlotGUID(ulong repeaterGUID)
	{
		if (!SlotGUIDSByRepeaters.ContainsKey(repeaterGUID))
		{
			SlotGUIDSByRepeaters.Add(repeaterGUID, new List<ulong>());
		}
		if (SlotGUIDSByRepeaters[repeaterGUID].Count > NbSlotsByRepeaters[repeaterGUID])
		{
			return SlotGUIDSByRepeaters[repeaterGUID][NbSlotsByRepeaters[repeaterGUID]];
		}
		ulong newGUID = AssetManager.GetNewGUID();
		SlotGUIDSByRepeaters[repeaterGUID].Add(newGUID);
		return newGUID;
	}

	public void ResetNbChairSlots(ulong repeaterGUID)
	{
		if (!ChairSlotInstanceIDByRepeaters.ContainsKey(repeaterGUID))
		{
			ChairSlotInstanceIDByRepeaters.Add(repeaterGUID, new Dictionary<ulong, int>());
		}
		if (ChairSlotGUIDsByRepeaters.ContainsKey(repeaterGUID))
		{
			foreach (KeyValuePair<ulong, ItemObjectChairSlot> itemChairSlot in ItemChairSlots)
			{
				ChairSlotInstanceIDByRepeaters[repeaterGUID][itemChairSlot.Key] = itemChairSlot.Value.ItemInSlotInstanceID;
			}
		}
		if (!NbChairSlotsByRepeaters.ContainsKey(repeaterGUID))
		{
			NbChairSlotsByRepeaters.Add(repeaterGUID, 0);
		}
		NbChairSlotsByRepeaters[repeaterGUID] = 0;
	}

	public void IncrementNbChairSlots(ulong repeaterGUID)
	{
		NbChairSlotsByRepeaters[repeaterGUID]++;
	}

	public ulong GetChairSlotGUID(ulong repeaterGUID)
	{
		if (!ChairSlotGUIDsByRepeaters.ContainsKey(repeaterGUID))
		{
			ChairSlotGUIDsByRepeaters.Add(repeaterGUID, new List<ulong>());
		}
		if (ChairSlotGUIDsByRepeaters[repeaterGUID].Count > NbChairSlotsByRepeaters[repeaterGUID])
		{
			return ChairSlotGUIDsByRepeaters[repeaterGUID][NbChairSlotsByRepeaters[repeaterGUID]];
		}
		ulong newGUID = AssetManager.GetNewGUID();
		ChairSlotGUIDsByRepeaters[repeaterGUID].Add(newGUID);
		return newGUID;
	}

	public int GetChairSlotAssignedInstanceID(ulong repeaterGUID, ulong chairSlotGUID)
	{
		if (ChairSlotInstanceIDByRepeaters.ContainsKey(repeaterGUID) && ChairSlotInstanceIDByRepeaters[repeaterGUID].ContainsKey(chairSlotGUID))
		{
			return ChairSlotInstanceIDByRepeaters[repeaterGUID][chairSlotGUID];
		}
		return -1;
	}

	public void ResetNbPlacementSlots(ulong repeaterGUID)
	{
		if (!PlacementSlotInstanceIDByRepeaters.ContainsKey(repeaterGUID))
		{
			PlacementSlotInstanceIDByRepeaters.Add(repeaterGUID, new Dictionary<ulong, int>());
		}
		if (PlacementSlotGUIDsByRepeaters.ContainsKey(repeaterGUID))
		{
			foreach (KeyValuePair<ulong, ItemObjectPlacementSlot> itemPlacementSlot in ItemPlacementSlots)
			{
				PlacementSlotInstanceIDByRepeaters[repeaterGUID][itemPlacementSlot.Key] = itemPlacementSlot.Value.ItemOnInstanceID;
			}
		}
		if (!NbPlacementSlotsByRepeaters.ContainsKey(repeaterGUID))
		{
			NbPlacementSlotsByRepeaters.Add(repeaterGUID, 0);
		}
		NbPlacementSlotsByRepeaters[repeaterGUID] = 0;
	}

	public void IncrementNbPlacementSlots(ulong repeaterGUID)
	{
		NbPlacementSlotsByRepeaters[repeaterGUID]++;
	}

	public ulong GetPlacementSlotGUID(ulong repeaterGUID)
	{
		if (!PlacementSlotGUIDsByRepeaters.ContainsKey(repeaterGUID))
		{
			PlacementSlotGUIDsByRepeaters.Add(repeaterGUID, new List<ulong>());
		}
		if (PlacementSlotGUIDsByRepeaters[repeaterGUID].Count > NbPlacementSlotsByRepeaters[repeaterGUID])
		{
			return PlacementSlotGUIDsByRepeaters[repeaterGUID][NbPlacementSlotsByRepeaters[repeaterGUID]];
		}
		ulong newGUID = AssetManager.GetNewGUID();
		PlacementSlotGUIDsByRepeaters[repeaterGUID].Add(newGUID);
		return newGUID;
	}

	public int GetPlacementSlotAssignedInstanceID(ulong repeaterGUID, ulong placementSlotGUID)
	{
		if (PlacementSlotInstanceIDByRepeaters.ContainsKey(repeaterGUID) && PlacementSlotInstanceIDByRepeaters[repeaterGUID].ContainsKey(placementSlotGUID))
		{
			return PlacementSlotInstanceIDByRepeaters[repeaterGUID][placementSlotGUID];
		}
		return -1;
	}

	public void ResetChairSlots()
	{
		for (int num = ItemsAttachedToThis.Count - 1; num >= 0; num--)
		{
			ItemObjectRoot itemObjectRoot = ItemsAttachedToThis[num];
			if (itemObjectRoot.ChairSlotPlacedOn != 0L && ItemChairSlots[itemObjectRoot.ChairSlotPlacedOn] == null)
			{
				itemObjectRoot.ChairSlotPlacedOn = 0uL;
				itemObjectRoot.ItemAttachedTo = null;
				ItemsAttachedToThis.Remove(itemObjectRoot);
			}
		}
		ItemChairSlots.Clear();
		foreach (ItemObjectChairSlot child in GetChildren<ItemObjectChairSlot>())
		{
			if (child.isActiveAndEnabled)
			{
				ItemChairSlots[child.GUID] = child;
			}
		}
		foreach (KeyValuePair<ulong, Dictionary<ulong, int>> chairSlotInstanceIDByRepeater in ChairSlotInstanceIDByRepeaters)
		{
			chairSlotInstanceIDByRepeater.Value.Clear();
		}
	}

	public void ResetItemPlacementSlots()
	{
		for (int num = ItemsOnThis.Count - 1; num >= 0; num--)
		{
			ItemObjectRoot itemObjectRoot = ItemsOnThis[num];
			if (itemObjectRoot.PlacementSlotPlacedOn != 0L && ItemPlacementSlots.ContainsKey(itemObjectRoot.PlacementSlotPlacedOn) && ItemPlacementSlots[itemObjectRoot.PlacementSlotPlacedOn] == null)
			{
				itemObjectRoot.PlacementSlotPlacedOn = 0uL;
				itemObjectRoot.ItemPlacedOn = null;
				ItemsOnThis.Remove(itemObjectRoot);
			}
		}
		ItemPlacementSlots.Clear();
		foreach (ItemObjectPlacementSlot child in GetChildren<ItemObjectPlacementSlot>())
		{
			if (child.isActiveAndEnabled)
			{
				ItemPlacementSlots[child.GUID] = child;
			}
		}
		foreach (KeyValuePair<ulong, Dictionary<ulong, int>> placementSlotInstanceIDByRepeater in PlacementSlotInstanceIDByRepeaters)
		{
			placementSlotInstanceIDByRepeater.Value.Clear();
		}
	}

	public void SetupSkin(ulong skinGUID)
	{
		if (skinGUID != 0L)
		{
			Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(skinGUID);
			if (skinByGUID != null)
			{
				SetupSkin(skinByGUID);
			}
		}
	}

	public void SetupSkin(Skin skin)
	{
		CurrentSkinGUID = skin.GUID;
		SkinProperty[] properties = skin.GetProperties();
		if (properties == null)
		{
			return;
		}
		_price = -1;
		SkinProperty[] array = properties;
		foreach (SkinProperty property in array)
		{
			foreach (ItemObjectComponent child in GetChildren<ItemObjectComponent>())
			{
				child.ProcessSkinProperty(property);
			}
		}
	}

	public bool HasSkinProperty(Skin skin)
	{
		if (skin == null)
		{
			return false;
		}
		foreach (ItemObjectComponent child in GetChildren<ItemObjectComponent>())
		{
			if (!child.Skinnable)
			{
				continue;
			}
			SkinProperty[] properties = skin.GetProperties();
			if (properties == null)
			{
				continue;
			}
			SkinProperty[] array = properties;
			foreach (SkinProperty skinProperty in array)
			{
				if (child.HasSkinProperty(skinProperty.Tag))
				{
					return true;
				}
			}
		}
		return false;
	}

	public UIContextMenuItemData[] GetValidSkinsAsContextMenuItems(Action<Skin> onSkinChangeEvent)
	{
		Skin[] allSkins = Settings.Get<Skins>().AllSkins;
		List<Skin> list = new List<Skin>();
		Skin[] array = allSkins;
		foreach (Skin skin in array)
		{
			if (HasSkinProperty(skin))
			{
				list.Add(skin);
			}
		}
		UIContextMenuItemData[] array2 = new UIContextMenuItemData[list.Count];
		for (int j = 0; j < array2.Length; j++)
		{
			Skin skin2 = list[j];
			array2[j] = new UIContextMenuItemData
			{
				ItemName = skin2.DisplayName,
				IsOn = (CurrentSkinGUID == skin2.GUID),
				ClickAction = delegate
				{
					onSkinChangeEvent(skin2);
				}
			};
		}
		return array2;
	}

	public override void ProcessSkinProperty(SkinProperty property)
	{
		if (!Skinnable || SkinTagGUID != property.Tag)
		{
			return;
		}
		if (property.SwatchGroup != 0L)
		{
			DefaultSwatchGroup = property.SwatchGroup;
		}
		foreach (ItemMeshReference child in GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.Add(child);
		}
	}

	public float GetDepthFromWall()
	{
		if (!IsWallItem || WallSectionPlacedOn == null)
		{
			return 0f;
		}
		float num = Mathf.Abs((base.CubeTransform.transform.rotation * base.CubeTransform.FinalSize).z);
		if (CenterToWallThickness)
		{
			num -= (float)WallSectionPlacedOn.Wall.Thickness * Settings.Get<Wall>().ThicknessUnits;
		}
		return num;
	}

	public Vector3 GetPositionOnWall()
	{
		if (!IsWallItem)
		{
			return Vector3.zero;
		}
		Vector3 vector = base.CubeTransform.transform.rotation * base.CubeTransform.FinalSize;
		if (CenterToWallThickness)
		{
			return base.transform.position + new Vector3(0f, 0f, (0f - vector.z) / 2f);
		}
		return base.transform.position;
	}

	public BoundingBox GetWorldBoundingBox()
	{
		Vector3 position = base.transform.position;
		Vector3 finalSize = base.CubeTransform.FinalSize;
		Vector3 vector = base.transform.rotation * finalSize;
		if (!IsWallItem)
		{
			if (IsCeilingItem)
			{
				position.y -= vector.y;
			}
			else
			{
				position.y += vector.y / 2f;
			}
		}
		return new BoundingBox(position, base.CubeTransform.FinalSize, base.transform.rotation);
	}

	public int GetPrice()
	{
		int basePrice = 0;
		if (_price != -1)
		{
			basePrice = _price;
		}
		else if (CatalogueGUID != 0L)
		{
			basePrice = (_price = ItemManager.Instance.GetItemBasePrice(CatalogueGUID, CurrentSkinGUID));
		}
		return ItemManager.Instance.GetItemModifiedPrice(basePrice, StateValues);
	}

	public ulong[] GetDefaultSurfaces()
	{
		ulong[] array = new ulong[4];
		ItemMeshReference[] componentsInChildren = GetComponentsInChildren<ItemMeshReference>();
		foreach (ItemMeshReference itemMeshReference in componentsInChildren)
		{
			for (int j = 0; j < itemMeshReference.Surfaces.Count; j++)
			{
				if (itemMeshReference.Surfaces[j] != 0uL)
				{
					array[j] = itemMeshReference.Surfaces[j];
				}
			}
		}
		return array;
	}
}
