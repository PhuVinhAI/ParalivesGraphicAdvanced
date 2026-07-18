using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateMoveItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		Wall wall = Settings.Get<Wall>();
		Settings.Get<SnappingAndAlignment>();
		Vector3 screenPosition = InputManager.Instance.GetCursorPosition(player.PlayerIndex);
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (itemInPlacement == null || itemInPlacement.Item == null || itemInPlacement.FromRotationWidget)
		{
			return;
		}
		if (itemInPlacement.CursorTeleported)
		{
			itemInPlacement.CursorTeleported = false;
			screenPosition = itemInPlacement.CursorTeleportPosition;
		}
		CursorManager.Instance.CurrentCursorGUID = Settings.Get<Cursors>().MoveItemCursor;
		player.IsDoingCancelableAction = true;
		player.ItemSelected = null;
		ItemManager instance = ItemManager.Instance;
		ItemObjectRoot item = itemInPlacement.Item;
		Transform transform = item.transform;
		ItemCubeTransform cubeTransform = item.CubeTransform;
		instance.DirtyCubeTransforms.Add(cubeTransform);
		Vector3 finalSize = cubeTransform.FinalSize;
		foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
		{
			instance.DirtyItemOnItem.Add(itemsOnThi);
		}
		foreach (ItemObjectRoot itemsAttachedToThi in item.ItemsAttachedToThis)
		{
			instance.DirtyItemAttachedToItem.Add(itemsAttachedToThi);
		}
		bool isWallItem = item.IsWallItem;
		bool isCeilingItem = item.IsCeilingItem;
		bool flag = false;
		if (isCeilingItem)
		{
			flag = item.UsesCeilingRaycast;
		}
		bool itemCanStackOnOther = item.ItemCanStackOnOther;
		bool num = player.ItemInRotation != null;
		bool isInOffset = itemInPlacement.IsInOffset;
		bool flag2 = item.ItemOffset != null;
		if (num || isInOffset)
		{
			return;
		}
		instance.ShowMoveItemKeybindingTips(item);
		if (!itemInPlacement.IsNewItem && !itemInPlacement.Item.IsLotMovementItem)
		{
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_SellItem", "Delete");
		}
		if (!itemInPlacement.Item.IsWallItem)
		{
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_Rotate", "LargeRotateItem");
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_RotateSmallCounterclockwise", "SmallRotateItemLeft");
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_RotateSmallClockwise", "SmallRotateItemRight");
		}
		if (itemInPlacement.Item.CenterToWallThickness)
		{
			UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_SwitchRotateWallItem", "LargeRotateItem");
		}
		int num2 = 0;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		if (flag2)
		{
			vector = item.ItemOffset.Offset;
			vector2 = transform.rotation * vector;
		}
		Vector3 vector3 = itemInPlacement.LocalMouseOffset;
		if (!player.HasSnap)
		{
			vector3 = Vector3.zero;
		}
		Vector3 vector4 = transform.rotation * vector3;
		if (!isWallItem && (!isCeilingItem || flag))
		{
			vector2 -= vector4;
		}
		Vector3 rayOffset = ((!(isCeilingItem ^ flag)) ? (-vector2) : Vector3.zero);
		RaycastHit raycastHit;
		ColliderType colliderType;
		GameObject gameObject;
		(raycastHit, colliderType, gameObject) = RaycastSystem.ScreenCastAndGoThroughTerrain(screenPosition, includeTerrain: true, !isWallItem && !item.IsLotMovementItem, isWallItem && !item.IsLotMovementItem, includeObjects: false, includeWidgets: false, rayOffset, isCeilingItem && flag);
		if (item.IsLotMovementItem)
		{
			(raycastHit, colliderType, gameObject) = RaycastSystem.ScreenCast(screenPosition, includeTerrain: true, includeFloor: false, includeWalls: false, includeObjects: false, includeWidgets: false, rayOffset);
		}
		Vector3 vector5 = raycastHit.point;
		bool flag3 = true;
		float distance = 1000f;
		if (gameObject != null)
		{
			distance = raycastHit.distance;
			switch (colliderType)
			{
			case ColliderType.Object:
				num2 = gameObject.GetComponent<ItemObjectRoot>().Layer;
				break;
			case ColliderType.Wall:
			{
				SegmentWallObject wall2 = gameObject.GetComponent<SegmentWallSectionRenderer>().WallSection.Wall;
				if (!player.IsEditingTown && HouseholdManager.Instance.HasCurrentHousehold && !HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Contains(wall2.LotPlacedOnGUID))
				{
					colliderType = ColliderType.None;
					gameObject = null;
				}
				else
				{
					num2 = wall2.Layer;
				}
				break;
			}
			case ColliderType.Floor:
			{
				flag3 = false;
				ZoneWallPlatformObject wallZonePlatform = gameObject.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform;
				num2 = wallZonePlatform.WallZone.Layer + ((wallZonePlatform.IsCeiling && !item.IsCeilingItem) ? 1 : 0);
				SetFitToRoom(item, wallZonePlatform);
				break;
			}
			}
		}
		if (colliderType == ColliderType.None)
		{
			vector5 = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, InputManager.Instance.GetCursorPosition(player.PlayerIndex), 0uL);
		}
		if (item.IsLotMovementItem)
		{
			vector5.y = TerrainManager.Instance.GetHeightAtWorldPosition(vector5);
		}
		switch (colliderType)
		{
		case ColliderType.Floor:
			itemInPlacement.LastCollidedObject = gameObject;
			break;
		case ColliderType.Terrain:
			itemInPlacement.LastCollidedObject = gameObject;
			break;
		}
		if (flag3)
		{
			SetFitToRoom(item, null);
		}
		if (!isCeilingItem && !isWallItem)
		{
			Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
			foreach (var item10 in RaycastSystem.ScreenCastAll(screenPosition, includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: true, includeWidgets: false, rayOffset, hitBackfaces: false, includeInvisibleObjects: false, includeInvisibleWalls: false, includeInvisibleFloors: false, distance))
			{
				ColliderType item2 = item10.type;
				GameObject item3 = item10.gameObject;
				var (raycastHit2, _, _) = item10;
				if (item2 == ColliderType.Object && item3 != null && item3 != item.gameObject)
				{
					ItemObjectRoot component = item3.GetComponent<ItemObjectRoot>();
					bool flag4 = component.SurfaceCanBeNotFlat || Vector3.Dot(raycastHit2.normal, Vector3.up) > 0.9f;
					if (component.ItemCanBeStackedOn && flag4 && (itemCanStackOnOther || (component.ItemCanBeStackedOn && component.AnyItemCanBeStackedOn)))
					{
						player.PreviousItemOn = component;
						vector5 = raycastHit2.point;
						colliderType = ColliderType.Object;
						itemInPlacement.LastCollidedObject = item3;
						num2 = component.Layer;
						break;
					}
				}
			}
			if (item.LotPlacedOnGUID != 0L)
			{
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(item.LotPlacedOnGUID);
				Vector3 vector6 = PlacementSlot(item, vector5, lotByGUID);
				if (vector6 != default(Vector3))
				{
					vector5 = vector6;
				}
				Vector3 vector7 = ChairSlot(itemInPlacement, vector5, lotByGUID);
				if (vector7 != default(Vector3))
				{
					colliderType = ColliderType.None;
					itemInPlacement.LastCollidedObject = null;
					vector5 = vector7;
				}
			}
		}
		if (isCeilingItem)
		{
			bool isCeilingItemNotOnCeiling = false;
			if (colliderType == ColliderType.Floor && gameObject != null)
			{
				ZoneWallPlatformRenderer component2 = gameObject.GetComponent<ZoneWallPlatformRenderer>();
				if (flag)
				{
					if (component2.IsUnderside)
					{
						gameObject = component2.WallZonePlatform.gameObject;
						itemInPlacement.LastCollidedObject = component2.gameObject;
						num2 = component2.WallZonePlatform.WallZone.Layer - ((!component2.WallZonePlatform.IsCeiling) ? 1 : 0);
						vector5.y -= 0.03f;
					}
					else
					{
						item.UsesCeilingRaycast = false;
						itemInPlacement.LocalMouseOffset = float3.zero;
					}
				}
				else
				{
					if (component2.IsUnderside)
					{
						gameObject = component2.WallZonePlatform.gameObject;
					}
					ZoneWallPlatformObject wallZonePlatform2 = component2.WallZonePlatform;
					float y = wallZonePlatform2.transform.position.y;
					if (wallZonePlatform2.IsCeiling)
					{
						vector5.y = y;
					}
					else
					{
						List<ZoneWallPlatformObject> platforms = wallZonePlatform2.WallZone.Platforms;
						float num3 = float.MaxValue;
						foreach (ZoneWallPlatformObject item11 in platforms)
						{
							if (item11.gameObject.activeInHierarchy)
							{
								float num4 = item11.transform.position.y - SegmentManager.PLATFORM_OFFSET;
								if (num4 > y && num4 < num3)
								{
									num3 = num4;
									itemInPlacement.LastCollidedObject = item11.UndersideRenderer.gameObject;
									num2 = item11.WallZone.Layer - ((!item11.IsCeiling) ? 1 : 0);
								}
							}
						}
						if (num3 == float.MaxValue)
						{
							var (raycastHit3, colliderType2, gameObject2) = RaycastSystem.Cast(vector5, Vector3.up, 100f, includeTerrain: false, includeFloor: true, includeWalls: false, includeObjects: false, includeWidgets: false, includeInvisibleObjects: false, includeInvisibleWalls: false, includeInvisibleFloors: true);
							if (colliderType2 == ColliderType.Floor)
							{
								num3 = raycastHit3.point.y;
								ZoneWallPlatformObject wallZonePlatform3 = gameObject2.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform;
								num2 = wallZonePlatform3.WallZone.Layer - ((!wallZonePlatform3.IsCeiling) ? 1 : 0);
								itemInPlacement.LastCollidedObject = wallZonePlatform3.UndersideRenderer.gameObject;
							}
							else
							{
								num3 = y + (float)player.CurrentFullWallHeight * Settings.Get<Wall>().StepHeight;
								isCeilingItemNotOnCeiling = true;
							}
						}
						vector5.y = num3;
					}
				}
			}
			else if (colliderType == ColliderType.Terrain)
			{
				vector5.y += (float)player.CurrentFullWallHeight * Settings.Get<Wall>().StepHeight;
				item.UsesCeilingRaycast = false;
				isCeilingItemNotOnCeiling = true;
			}
			bool isCeilingItemNotOnCeiling2 = item.IsCeilingItemNotOnCeiling;
			item.IsCeilingItemNotOnCeiling = isCeilingItemNotOnCeiling;
			if (item.IsCeilingItemNotOnCeiling != isCeilingItemNotOnCeiling2)
			{
				foreach (ItemMeshReference child in itemInPlacement.Item.GetChildren<ItemMeshReference>())
				{
					instance.DirtyMaterials.AddUnique(child);
				}
			}
		}
		if (isWallItem)
		{
			if (colliderType == ColliderType.Wall && gameObject != null)
			{
				Vector3 zero = Vector3.zero;
				zero.z -= finalSize.z / 2f;
				Vector3 vector8 = vector2 - transform.rotation * zero;
				Vector3 localMouseOffset = itemInPlacement.LocalMouseOffset;
				localMouseOffset.z = 0f;
				Vector3 vector9 = vector2 - transform.rotation * localMouseOffset;
				(RaycastHit hit, ColliderType type, GameObject gameObject) tuple5 = RaycastSystem.ScreenCast(screenPosition, includeTerrain: false, includeFloor: false, includeWalls: true, includeObjects: false, includeWidgets: false, -vector8);
				RaycastHit item5 = tuple5.hit;
				colliderType = tuple5.type;
				gameObject = tuple5.gameObject;
				vector5 = item5.point - vector9;
				if (gameObject != null && colliderType == ColliderType.Wall)
				{
					SegmentWallSectionObject wallSection = gameObject.GetComponent<SegmentWallSectionRenderer>().WallSection;
					if (wallSection.IsFence)
					{
						item5.normal = item.transform.forward;
					}
					SegmentWallObject wall3 = wallSection.Wall;
					num2 = wall3.Layer;
					if (item.WallSectionPlacedOn != wallSection && item.Hole != null && item.Hole.WallHole)
					{
						if (item.WallSectionPlacedOn != null && !item.WallSectionPlacedOn.IsFence)
						{
							SegmentManager.Instance.DirtyMeshes.AddUnique(item.WallSectionPlacedOn.Wall);
							if (!SegmentManager.Instance.IsOnSameFacade(wallSection, item.WallSectionPlacedOn))
							{
								UpdateWallsOnSameFacade(item.LotPlacedOnGUID, item.WallSectionPlacedOn);
							}
						}
						item.WallSectionPlacedOn = wallSection;
						if (!wallSection.IsFence)
						{
							SegmentManager.Instance.DirtyMeshes.AddUnique(wall3);
						}
					}
					if (item.WallSectionPlacedOn != null && item.Hole != null && item.Hole.WallHole)
					{
						UpdateWallsOnSameFacade(item.LotPlacedOnGUID, wallSection);
					}
					if (wall3 != null && player.PreviousSnapLineWall != wall3)
					{
						player.PreviousSnapLineWall = wall3;
						player.ItemAlignmentLines.Clear();
						player.ItemSnapLines.Clear();
					}
					bool isCurved = wall3.IsCurved;
					if (OnSidesOfWall(item5.normal))
					{
						Quaternion rotation = Quaternion.identity;
						if (itemInPlacement.LastCollidedNormal.magnitude != 0f)
						{
							rotation = Quaternion.LookRotation(itemInPlacement.LastCollidedNormal, new Vector3(0f, 1f, 0f));
						}
						GameObject lastCollidedObject = itemInPlacement.LastCollidedObject;
						_ = itemInPlacement.LastCollidedNormal;
						Vector3 normalized = item.transform.forward.normalized;
						if (normalized != item5.normal.normalized && normalized != -item5.normal.normalized)
						{
							itemInPlacement.Item.LockWallNormalOfItemInWall = false;
						}
						Quaternion quaternion2 = Quaternion.LookRotation(itemInPlacement.Item.LockWallNormalOfItemInWall ? itemInPlacement.Item.transform.forward : item5.normal, new Vector3(0f, 1f, 0f));
						bool flag5 = false;
						if (isCurved && !item.CenterToWallThickness && !(Vector3.Dot(wall3.CurveControlPoint, item5.normal) > 0f))
						{
							_ = itemInPlacement.LocalMouseOffset;
							Vector3 vector10 = vector2 - transform.rotation * zero;
							(RaycastHit hit, ColliderType type, GameObject gameObject) tuple6 = RaycastSystem.ScreenCast(screenPosition, includeTerrain: false, includeFloor: false, includeWalls: true, includeObjects: false, includeWidgets: false, -vector10);
							item5 = tuple6.hit;
							colliderType = tuple6.type;
							gameObject = tuple6.gameObject;
							vector5 = item5.point;
							Vector3 point = item5.point;
							Vector3 vector11 = quaternion2 * Vector3.forward;
							Vector3 vector12 = quaternion2 * Vector3.right;
							Vector3 origin = point + vector12 * cubeTransform.FinalSize.x * 0.5f + vector11;
							Vector3 origin2 = point + vector12 * (0f - cubeTransform.FinalSize.x) * 0.5f + vector11;
							int num5 = 0;
							num5 |= 1 << UnityLayersManager.Instance.GameObjects.Wall;
							RaycastHit hitInfo;
							bool num6 = Physics.Raycast(origin, -vector11, out hitInfo, 1.25f, num5);
							Vector3 point2 = hitInfo.point;
							bool flag6 = Physics.Raycast(origin2, -vector11, out hitInfo, 1.25f, num5);
							Vector3 point3 = hitInfo.point;
							if (num6 && flag6)
							{
								float num7 = point3.x - point2.x;
								Vector3 vector13 = Vector3.Normalize(new Vector3(point3.z - point2.z, 0f, 0f - num7));
								Quaternion quaternion3 = Quaternion.LookRotation(vector13, new Vector3(0f, 1f, 0f));
								Vector3 vector14 = Vector3.Lerp(point2, point3, 0.5f);
								vector14 += vector13 * finalSize.z / 2f;
								Plane plane = new Plane(item5.normal, item5.point - item5.normal * 0.01f);
								if (plane.GetSide(vector14) && plane.GetSide(point2) && plane.GetSide(point3))
								{
									vector5 = vector14;
									quaternion2 = quaternion3;
									flag5 = true;
								}
							}
						}
						if (!flag5)
						{
							if (item.CenterToWallThickness)
							{
								float num8 = (float)wall.DefaultThickness * wall.ThicknessUnits;
								float num9 = (float)wall3.Thickness * wall.ThicknessUnits;
								vector5 += -item5.normal * num9 * 0.5f;
								float num10 = item.OriginalSize.z - num8;
								cubeTransform.Size = new Vector3(itemInPlacement.Item.CubeTransform.Size.x, itemInPlacement.Item.CubeTransform.Size.y, num9 + num10);
							}
							else if (item.IsResizable && !item.ResizableAxes.z)
							{
								vector5 += item5.normal * (finalSize.z / 2f);
							}
							foreach (ItemCubeTransform child2 in itemInPlacement.Item.GetChildren<ItemCubeTransform>())
							{
								instance.DirtyCubeTransforms.AddUnique(child2);
								instance.DirtySizes.AddUnique(child2);
							}
							vector5 += transform.rotation * item.WallOffset;
						}
						float3 float5 = math.mul(quaternion2, vector);
						GameObject item7 = RaycastSystem.ScreenCast(screenPosition, includeTerrain: false, includeFloor: false, includeWalls: true, includeObjects: false, includeWidgets: false, -float5).gameObject;
						if (lastCollidedObject != wallSection.gameObject && item7 != null && lastCollidedObject == item7.GetComponent<SegmentWallSectionRenderer>().WallSection.gameObject)
						{
							transform.rotation = rotation;
						}
						else
						{
							itemInPlacement.LastCollidedObject = gameObject.GetComponent<SegmentWallSectionRenderer>().WallSection.gameObject;
							itemInPlacement.LastCollidedNormal = item5.normal;
							transform.rotation = quaternion2;
						}
					}
					else if (item.WallSectionPlacedOn != null && item.Hole != null && item.Hole.WallHole && !item.WallSectionPlacedOn.IsFence)
					{
						SegmentManager.Instance.DirtyMeshes.AddUnique(item.WallSectionPlacedOn.Wall);
						UpdateWallsOnSameFacade(item.LotPlacedOnGUID, item.WallSectionPlacedOn);
						item.WallSectionPlacedOn = null;
						colliderType = ColliderType.None;
					}
				}
			}
			else if (colliderType != ColliderType.Wall)
			{
				var (raycastHit4, colliderType3, gameObject3) = RaycastSystem.ScreenCast(screenPosition, includeTerrain: false, includeFloor: true, includeWalls: true);
				if (gameObject3 != null && colliderType3 == ColliderType.Wall && !raycastHit4.normal.Equals(new Vector3(0f, 1f, 0f)))
				{
					transform.rotation = Quaternion.LookRotation(raycastHit4.normal, new float3(0f, 1f, 0f));
				}
				if (item.CenterToWallThickness)
				{
					float a = (float)wall.DefaultThickness * wall.ThicknessUnits;
					cubeTransform.Size = new Vector3(itemInPlacement.Item.CubeTransform.Size.x, itemInPlacement.Item.CubeTransform.Size.y, Mathf.Max(a, itemInPlacement.Item.CubeTransform.Size.z));
					foreach (ItemCubeTransform child3 in itemInPlacement.Item.GetChildren<ItemCubeTransform>())
					{
						instance.DirtyCubeTransforms.AddUnique(child3);
						instance.DirtySizes.AddUnique(child3);
					}
				}
				if (gameObject3 != null && colliderType3 == ColliderType.Floor)
				{
					itemInPlacement.LastCollidedObject = gameObject3;
					colliderType = colliderType3;
				}
				Vector3 localMouseOffset2 = itemInPlacement.LocalMouseOffset;
				localMouseOffset2.z = 0f;
				localMouseOffset2.y = finalSize.y / 2f;
				Vector3 vector15 = transform.rotation * localMouseOffset2;
				vector5 += vector15;
				if (item.WallSectionPlacedOn != null && item.Hole != null && item.Hole.WallHole && !item.WallSectionPlacedOn.IsFence)
				{
					SegmentManager.Instance.DirtyMeshes.AddUnique(item.WallSectionPlacedOn.Wall);
					UpdateWallsOnSameFacade(item.LotPlacedOnGUID, item.WallSectionPlacedOn);
					item.WallSectionPlacedOn = null;
				}
			}
			bool isHoleItemOnFence = item.IsHoleItemOnFence;
			bool isWallItemNotOnWall = itemInPlacement.Item.IsWallItemNotOnWall;
			bool isHoleItemOnCurvedWall = item.IsHoleItemOnCurvedWall;
			itemInPlacement.Item.IsWallItemNotOnWall = colliderType != ColliderType.Wall;
			itemInPlacement.Item.IsHoleItemOnFence = item.Hole != null && item.Hole.WallHole && item.WallSectionPlacedOn != null && item.WallSectionPlacedOn.IsFence;
			itemInPlacement.Item.IsHoleItemOnCurvedWall = item.Hole != null && item.Hole.WallHole && item.WallSectionPlacedOn != null && item.WallSectionPlacedOn.Wall.IsCurved;
			if (itemInPlacement.Item.IsWallItemNotOnWall != isWallItemNotOnWall || isHoleItemOnFence != item.IsHoleItemOnFence || isHoleItemOnCurvedWall != item.IsHoleItemOnCurvedWall)
			{
				foreach (ItemMeshReference child4 in itemInPlacement.Item.GetChildren<ItemMeshReference>())
				{
					instance.DirtyMaterials.AddUnique(child4);
				}
			}
		}
		if (num2 > player.GetLotLayer(item.LotPlacedOnGUID))
		{
			num2 = Mathf.Max(num2, player.GetLotLayer(item.LotPlacedOnGUID));
		}
		item.Layer = num2;
		if (item.PreviousLayer != item.Layer)
		{
			instance.DirtyVisibilities.AddUnique(item);
			item.PreviousLayer = item.Layer;
		}
		itemInPlacement.LastColliderType = colliderType;
		if (vector5.Equals(Vector3.zero))
		{
			return;
		}
		if (flag2)
		{
			if (!isWallItem)
			{
				vector5 += vector2 + vector4;
			}
			else
			{
				vector5 += vector2;
			}
			cubeTransform.LocalPosition = vector5;
		}
		else
		{
			cubeTransform.LocalPosition = vector5;
		}
	}

	private void SetFitToRoom(ItemObjectRoot root, ZoneWallPlatformObject platform)
	{
		foreach (ItemObjectFitToRoomHeight child in root.GetChildren<ItemObjectFitToRoomHeight>())
		{
			child.PlacedOn = platform;
			ItemManager.Instance.DirtyFitToRooms.Add(child);
		}
	}

	private bool OnSidesOfWall(Vector3 colliderNormal)
	{
		return (double)Vector3.Dot(colliderNormal, Vector3.up) < 0.1;
	}

	private void UpdateWallsOnSameFacade(ulong lotGUID, SegmentWallSectionObject wallSection)
	{
		SegmentManager instance = SegmentManager.Instance;
		foreach (SegmentObject lotSegment in instance.GetLotSegments(lotGUID))
		{
			SegmentWallObject segmentWallObject = (SegmentWallObject)lotSegment;
			if (segmentWallObject == wallSection.Wall || !lotSegment.isActiveAndEnabled || lotSegment.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
			{
				if (instance.IsOnSameFacade(wallSection2, wallSection))
				{
					instance.DirtyMeshes.AddUnique(lotSegment);
				}
			}
		}
	}

	private Vector3 PlacementSlot(ItemObjectRoot root, Vector3 position, AssetLot lot)
	{
		SnappingAndAlignment snappingAndAlignment = Settings.Get<SnappingAndAlignment>();
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(root.CatalogueGUID);
		Vector3 result = default(Vector3);
		bool flag = false;
		foreach (ItemObjectPlacementSlot itemPlacementSlot in lot.ItemPlacementSlots)
		{
			ItemObjectRoot root2 = itemPlacementSlot.Item.Root;
			if (itemPlacementSlot == null || !itemPlacementSlot.isActiveAndEnabled || !root2.isActiveAndEnabled || itemPlacementSlot.PlacementSlotForAnimation || itemByGUID.Tag == null || (itemPlacementSlot.ItemOnInstanceID != -1 && itemPlacementSlot.ItemOnInstanceID != root.InstanceID) || !itemPlacementSlot.CompareValidTags(itemByGUID.Tag))
			{
				continue;
			}
			root2.ShowAlignmentForItem = true;
			if (Vector3.Distance(itemPlacementSlot.transform.position, position) < snappingAndAlignment.SnapDistanceWithPlacementSlots && !InputManager.Alt && !flag)
			{
				itemPlacementSlot.SetItemToSlot(root);
				result = itemPlacementSlot.transform.position;
				itemPlacementSlot.Item.Root.IsOnSlot = true;
				flag = true;
			}
			else if (itemPlacementSlot.ItemOnInstanceID == root.InstanceID)
			{
				itemPlacementSlot.ItemOnInstanceID = -1;
				root.PlacementSlotPlacedOn = 0uL;
				itemPlacementSlot.Item.Root.IsOnSlot = false;
			}
			foreach (ItemMeshReference child in root2.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
		}
		return result;
	}

	private Vector3 ChairSlot(ItemObjectInPlacement itemInPlacement, Vector3 position, AssetLot lot)
	{
		ItemObjectRoot item = itemInPlacement.Item;
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
		SnappingAndAlignment snappingAndAlignment = Settings.Get<SnappingAndAlignment>();
		Vector3 result = default(Vector3);
		foreach (ItemObjectChairSlot itemChairSlot in lot.ItemChairSlots)
		{
			if (itemChairSlot == null || !itemChairSlot.isActiveAndEnabled || !itemChairSlot.Item.Root.isActiveAndEnabled || !buildModeCatalogTags.CompareTagsToTags(itemChairSlot.ChairTags.ToArray(), itemByGUID.Tag) || (itemChairSlot.ItemInSlotInstanceID != -1 && itemChairSlot.ItemInSlotInstanceID != item.InstanceID) || itemChairSlot.Item.Root == item)
			{
				continue;
			}
			ItemObjectRoot root = itemChairSlot.Item.Root;
			root.ShowAlignmentForItem = true;
			if (Vector3.Distance(position, itemChairSlot.transform.position) < snappingAndAlignment.SnapDistanceWithPlacementSlots && !Input.GetKey(KeyCode.LeftAlt))
			{
				if (itemChairSlot.ItemInSlotInstanceID != item.InstanceID && itemChairSlot.GUID != item.ChairSlotPlacedOn)
				{
					itemChairSlot.ItemInSlotInstanceID = item.InstanceID;
					item.ChairSlotPlacedOn = itemChairSlot.GUID;
					item.ItemAttachedTo = itemChairSlot.Item.Root;
					root.ItemsAttachedToThis.AddUnique(item);
					itemInPlacement.LastAttachedItem = root;
				}
				root.IsOnSlot = true;
				result = itemChairSlot.transform.position;
				item.transform.rotation = itemChairSlot.transform.rotation;
				item.CubeTransform.LocalRotation = itemChairSlot.transform.eulerAngles;
			}
			else if (itemChairSlot.ItemInSlotInstanceID == item.InstanceID)
			{
				itemChairSlot.ItemInSlotInstanceID = -1;
				item.ChairSlotPlacedOn = 0uL;
				item.ItemAttachedTo = null;
				root.ItemsAttachedToThis.Remove(item);
				root.IsOnSlot = false;
			}
			if (!(root != null))
			{
				continue;
			}
			foreach (ItemMeshReference child in root.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
		}
		return result;
	}
}
