using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class CreateAlignmentAndSnapLinesForItems : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemAlignmentLines.Count > 0)
		{
			player.ItemAlignmentLines.Clear();
		}
		if (player.ItemSnapLines.Count > 0)
		{
			player.ItemSnapLines.Clear();
		}
		if ((player.ItemInPlacement == null && player.ItemInResize == null) || (player.ItemInRotation != null && player.ItemInRotation.DidRotate))
		{
			return;
		}
		ItemObjectRoot itemObjectRoot = ((player.ItemInPlacement == null) ? player.ItemInResize.Item : player.ItemInPlacement.Item);
		Items items = Settings.Get<Items>();
		ItemPlacementProfile snapProfile = items.GetItemByGUID(itemObjectRoot.CatalogueGUID).GetSnapProfile();
		if (snapProfile == null || !snapProfile.IsEnabled() || itemObjectRoot.ChairSlotPlacedOn != 0L || itemObjectRoot.PlacementSlotPlacedOn != 0L)
		{
			return;
		}
		Wall wallSettings = Settings.Get<Wall>();
		ItemCubeTransform cubeTransform = itemObjectRoot.CubeTransform;
		ulong lotPlacedOnGUID = itemObjectRoot.LotPlacedOnGUID;
		if (!itemObjectRoot.IsWallItem)
		{
			bool isOnCeiling = false;
			ZoneWallPlatformObject zoneWallPlatformObject = null;
			bool alignToWalls = !InputManager.ControlOrCommand;
			if (player.ItemInPlacement != null && player.ItemInPlacement.Item == itemObjectRoot && player.ItemInPlacement.LastCollidedObject != null && player.ItemInPlacement.LastColliderType == ColliderType.Floor)
			{
				zoneWallPlatformObject = player.ItemInPlacement.LastCollidedObject.GetComponent<ZoneWallPlatformRenderer>().WallZonePlatform;
				isOnCeiling = zoneWallPlatformObject.IsCeiling;
			}
			UpdateFloorItemWithWalls(lotPlacedOnGUID, itemObjectRoot, isOnCeiling, cubeTransform, wallSettings, snapProfile, player, alignToWalls, zoneWallPlatformObject);
			UpdateFloorItemWithItems(lotPlacedOnGUID, itemObjectRoot, zoneWallPlatformObject, snapProfile, player, alignToWalls, items);
		}
		else
		{
			Plane plane = new Plane(itemObjectRoot.transform.forward, cubeTransform.LocalPosition);
			SegmentWallSectionObject segmentWallSectionObject = null;
			SegmentWallObject wall = null;
			if (player.ItemInPlacement != null && player.ItemInPlacement.Item == itemObjectRoot && player.ItemInPlacement.LastCollidedObject != null && player.ItemInPlacement.LastColliderType == ColliderType.Wall)
			{
				segmentWallSectionObject = player.ItemInPlacement.LastCollidedObject.GetComponent<SegmentWallSectionObject>();
				if (segmentWallSectionObject != null)
				{
					wall = segmentWallSectionObject.Wall;
				}
			}
			else if (itemObjectRoot.WallSectionPlacedOn != null)
			{
				segmentWallSectionObject = itemObjectRoot.WallSectionPlacedOn;
				if (segmentWallSectionObject != null)
				{
					wall = segmentWallSectionObject.Wall;
				}
			}
			UpdateWallItemsWithWalls(wall, wallSettings, plane, player);
			UpdateWallItemsWithItems(segmentWallSectionObject, itemObjectRoot, plane, cubeTransform, snapProfile, player, items);
		}
		CreateAlignmentLineWidgets(itemObjectRoot, player.PlayerIndex);
	}

	private void UpdateFloorItemWithWalls(ulong currentLot, ItemObjectRoot item, bool isOnCeiling, ItemCubeTransform cubeTransform, Wall wallSettings, ItemPlacementProfile snapProfile, Player player, bool alignToWalls, ZoneWallPlatformObject zone)
	{
		List<SegmentObject> list = new List<SegmentObject>();
		if (zone == null)
		{
			list = SegmentManager.Instance.GetLotSegments(currentLot);
		}
		else
		{
			foreach (ZoneSegment segment2 in zone.WallZone.Segments)
			{
				SegmentObject segment = segment2.Segment;
				list.AddUnique(segment);
				NodeObject nodeA = segment.NodeA;
				NodeObject nodeB = segment.NodeB;
				foreach (SegmentObject connectedSegment in nodeA.ConnectedSegments)
				{
					list.AddUnique(connectedSegment);
				}
				foreach (SegmentObject connectedSegment2 in nodeB.ConnectedSegments)
				{
					list.AddUnique(connectedSegment2);
				}
			}
		}
		foreach (SegmentObject item2 in list)
		{
			if (item2.IsCurved || item2.SegmentType != SegmentTypes.Wall || (item2.Layer > item.Layer && !isOnCeiling))
			{
				continue;
			}
			SegmentWallObject segmentWallObject = item2 as SegmentWallObject;
			bool flag = false;
			foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
			{
				if (wallSection.gameObject.activeInHierarchy && !wallSection.IsFence)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				continue;
			}
			Vector3 position = item2.NodeA.Position;
			Vector3 position2 = item2.NodeB.Position;
			position.y = cubeTransform.LocalPosition.y;
			position2.y = cubeTransform.LocalPosition.y;
			Vector3 vector = position2 - position;
			Vector3 direction = Quaternion.AngleAxis(90f, Vector3.up) * vector;
			Vector3 vector2 = Vector3.Normalize(new Vector3(vector.z, 0f, 0f - vector.x)) * segmentWallObject.Thickness * 0.5f * wallSettings.ThicknessUnits;
			float num = Vector3.Distance(cubeTransform.LocalPosition, (position2 + vector2 + position + vector2) / 2f);
			float num2 = Vector3.Distance(cubeTransform.LocalPosition, (position - vector2 + position2 - vector2) / 2f);
			if (snapProfile.WithWalls)
			{
				if (num < num2)
				{
					if (!snapProfile.WithOutsideOfWalls)
					{
						player.ItemSnapLines.Add(new ItemSnapLine
						{
							StartPoint = position2 + vector2,
							EndPoint = position + vector2,
							Segment = item2
						});
					}
					else
					{
						player.ItemSnapLines.Add(new ItemSnapLine
						{
							StartPoint = position - vector2,
							EndPoint = position2 - vector2,
							Segment = item2
						});
					}
				}
				else if (!snapProfile.WithOutsideOfWalls)
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = position - vector2,
						EndPoint = position2 - vector2,
						Segment = item2
					});
				}
				else
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = position2 + vector2,
						EndPoint = position + vector2,
						Segment = item2
					});
				}
			}
			if (alignToWalls)
			{
				player.ItemAlignmentLines.Add(new ItemAlignmentLine
				{
					StartPoint = (position + position2) / 2f,
					Direction = direction,
					AlignmentPosition = AlignmentPositions.Middle,
					Wall = segmentWallObject
				});
			}
		}
	}

	private void UpdateFloorItemWithItems(ulong currentLot, ItemObjectRoot item, ZoneWallPlatformObject currentZone, ItemPlacementProfile snapProfile, Player player, bool alignToWalls, Items itemSetting)
	{
		foreach (ItemObjectRoot lotItem in ItemManager.Instance.GetLotItems(currentLot))
		{
			if (CanItemSnapToOtherItem(item, lotItem, currentZone, null, snapProfile, itemSetting))
			{
				ItemCubeTransform cubeTransform = lotItem.CubeTransform;
				Transform transform = lotItem.transform;
				Vector3 vector = new Vector3(cubeTransform.FinalSize.x * 0.5f, 0f, 0f);
				Vector3 vector2 = new Vector3(0f, 0f, cubeTransform.FinalSize.z * 0.5f);
				Vector3 vector3 = MathService.RotatePointAroundPivot(cubeTransform.LocalPosition - vector + vector2, cubeTransform.LocalPosition, transform.rotation);
				Vector3 vector4 = MathService.RotatePointAroundPivot(cubeTransform.LocalPosition + vector + vector2, cubeTransform.LocalPosition, transform.rotation);
				Vector3 vector5 = MathService.RotatePointAroundPivot(cubeTransform.LocalPosition - vector - vector2, cubeTransform.LocalPosition, transform.rotation);
				Vector3 vector6 = MathService.RotatePointAroundPivot(cubeTransform.LocalPosition + vector - vector2, cubeTransform.LocalPosition, transform.rotation);
				vector3.y = cubeTransform.LocalPosition.y;
				vector4.y = cubeTransform.LocalPosition.y;
				vector5.y = cubeTransform.LocalPosition.y;
				vector6.y = cubeTransform.LocalPosition.y;
				if (snapProfile.AxisPositive.z)
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = vector3,
						EndPoint = vector4
					});
				}
				if (snapProfile.AxisPositive.x)
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = vector4,
						EndPoint = vector6
					});
				}
				if (snapProfile.AxisNegative.z)
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = vector6,
						EndPoint = vector5
					});
				}
				if (snapProfile.AxisNegative.x)
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = vector5,
						EndPoint = vector3
					});
				}
				if (!alignToWalls)
				{
					Vector3 direction = vector3 - vector4;
					player.ItemAlignmentLines.Add(new ItemAlignmentLine
					{
						StartPoint = vector3,
						Direction = direction,
						AlignmentPosition = AlignmentPositions.Max,
						Item = lotItem
					});
					player.ItemAlignmentLines.Add(new ItemAlignmentLine
					{
						StartPoint = cubeTransform.LocalPosition,
						Direction = direction,
						AlignmentPosition = AlignmentPositions.Middle,
						Item = lotItem
					});
					player.ItemAlignmentLines.Add(new ItemAlignmentLine
					{
						StartPoint = vector5,
						Direction = direction,
						AlignmentPosition = AlignmentPositions.Min,
						Item = lotItem
					});
					Vector3 direction2 = vector3 - vector5;
					player.ItemAlignmentLines.Add(new ItemAlignmentLine
					{
						StartPoint = vector4,
						Direction = direction2,
						AlignmentPosition = AlignmentPositions.Max,
						Item = lotItem
					});
					player.ItemAlignmentLines.Add(new ItemAlignmentLine
					{
						StartPoint = cubeTransform.LocalPosition,
						Direction = direction2,
						AlignmentPosition = AlignmentPositions.Middle,
						Item = lotItem
					});
					player.ItemAlignmentLines.Add(new ItemAlignmentLine
					{
						StartPoint = vector5,
						Direction = direction2,
						AlignmentPosition = AlignmentPositions.Min,
						Item = lotItem
					});
				}
			}
		}
	}

	private void UpdateWallItemsWithWalls(SegmentWallObject wall, Wall wallSettings, Plane plane, Player player)
	{
		if (!(wall != null) || wall.IsCurved)
		{
			return;
		}
		int layer = wall.Layer;
		int cluster = wall.Cluster;
		foreach (SegmentWallSectionObject wallSection in wall.WallSections)
		{
			Vector3 point = wall.NodeA.Position + (wall.NodeB.Position - wall.NodeA.Position).normalized * ((wallSection.LengthOffsetNodeASideA > wallSection.LengthOffsetNodeASideB) ? wallSection.LengthOffsetNodeASideA : wallSection.LengthOffsetNodeASideB);
			Vector3 point2 = wall.NodeB.Position + (wall.NodeA.Position - wall.NodeB.Position).normalized * ((wallSection.LengthOffsetNodeBSideA > wallSection.LengthOffsetNodeBSideB) ? wallSection.LengthOffsetNodeBSideA : wallSection.LengthOffsetNodeBSideB);
			float y = (float)(WallHeightManager.Instance.GetFloorHeight(wall.LotPlacedOnGUID, cluster, layer) + wallSection.StartHeight) * wallSettings.StepHeight;
			float y2 = (float)(WallHeightManager.Instance.GetFloorHeight(wall.LotPlacedOnGUID, cluster, layer) + wallSection.EndHeight) * wallSettings.StepHeight;
			point = plane.ClosestPointOnPlane(point);
			point2 = plane.ClosestPointOnPlane(point2);
			Vector3 vector = new Vector3(point.x, y, point.z);
			Vector3 vector2 = new Vector3(point.x, y2, point.z);
			Vector3 vector3 = new Vector3(point2.x, y, point2.z);
			Vector3 vector4 = new Vector3(point2.x, y2, point2.z);
			player.ItemSnapLines.Add(new ItemSnapLine
			{
				StartPoint = vector,
				EndPoint = vector2
			});
			player.ItemSnapLines.Add(new ItemSnapLine
			{
				StartPoint = vector2,
				EndPoint = vector4
			});
			player.ItemSnapLines.Add(new ItemSnapLine
			{
				StartPoint = vector4,
				EndPoint = vector3
			});
			player.ItemSnapLines.Add(new ItemSnapLine
			{
				StartPoint = vector3,
				EndPoint = vector
			});
			player.ItemAlignmentLines.Add(new ItemAlignmentLine
			{
				StartPoint = (vector2 + vector) / 2f,
				Direction = point - point2,
				AlignmentPosition = AlignmentPositions.Middle
			});
			player.ItemAlignmentLines.Add(new ItemAlignmentLine
			{
				StartPoint = (point + point2) / 2f,
				Direction = vector2 - vector,
				AlignmentPosition = AlignmentPositions.Middle
			});
		}
	}

	private void UpdateWallItemsWithItems(SegmentWallSectionObject section, ItemObjectRoot item, Plane plane, ItemCubeTransform cubeTransform, ItemPlacementProfile snapProfile, Player player, Items itemSetting)
	{
		if (!(section != null) || section.IsFence)
		{
			return;
		}
		List<SegmentWallSectionRenderer> roomFromWallSection = ZoneManager.Instance.GetRoomFromWallSection(section.SideA);
		List<SegmentWallSectionRenderer> roomFromWallSection2 = ZoneManager.Instance.GetRoomFromWallSection(section.SideB);
		foreach (ItemObjectRoot itemsInOwnLot in ItemManager.Instance.GetItemsInOwnLots())
		{
			if (!CanItemSnapToOtherItem(item, itemsInOwnLot, null, section, snapProfile, itemSetting))
			{
				continue;
			}
			bool flag = section == itemsInOwnLot.WallSectionPlacedOn;
			bool flag2 = flag || IsInSameRoom(itemsInOwnLot, roomFromWallSection, roomFromWallSection2);
			bool num = IsOnSameFacade(section, itemsInOwnLot.WallSectionPlacedOn);
			ItemCubeTransform cubeTransform2 = itemsInOwnLot.CubeTransform;
			Transform transform = itemsInOwnLot.transform;
			Vector3 vector = plane.ClosestPointOnPlane(cubeTransform2.LocalPosition);
			Quaternion rotation = transform.rotation;
			if (!flag && flag2)
			{
				vector = plane.ClosestPointOnPlane(new Vector3(cubeTransform.LocalPosition.x, cubeTransform2.LocalPosition.y, cubeTransform.LocalPosition.z));
				rotation = item.transform.rotation;
			}
			Vector3 vector2 = new Vector3(cubeTransform2.FinalSize.x * 0.5f, 0f, 0f);
			Vector3 vector3 = new Vector3(0f, cubeTransform2.FinalSize.y * 0.5f, 0f);
			float3 float5 = MathService.RotatePointAroundPivot(vector - vector2 + vector3, vector, rotation);
			float3 float6 = MathService.RotatePointAroundPivot(vector + vector2 + vector3, vector, rotation);
			float3 float7 = MathService.RotatePointAroundPivot(vector - vector2 - vector3, vector, rotation);
			float3 float8 = MathService.RotatePointAroundPivot(vector + vector2 - vector3, vector, rotation);
			if (flag)
			{
				if (snapProfile.AxisPositive.y)
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = float5,
						EndPoint = float6
					});
				}
				if (snapProfile.AxisPositive.x)
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = float6,
						EndPoint = float8
					});
				}
				if (snapProfile.AxisNegative.y)
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = float7,
						EndPoint = float8
					});
				}
				if (snapProfile.AxisNegative.x)
				{
					player.ItemSnapLines.Add(new ItemSnapLine
					{
						StartPoint = float5,
						EndPoint = float7
					});
				}
			}
			if (flag || flag2)
			{
				float3 float9 = float5 - float6;
				player.ItemAlignmentLines.Add(new ItemAlignmentLine
				{
					StartPoint = float5,
					Direction = float9,
					AlignmentPosition = AlignmentPositions.Max,
					Item = itemsInOwnLot
				});
				player.ItemAlignmentLines.Add(new ItemAlignmentLine
				{
					StartPoint = vector,
					Direction = float9,
					AlignmentPosition = AlignmentPositions.Middle,
					Item = itemsInOwnLot
				});
				player.ItemAlignmentLines.Add(new ItemAlignmentLine
				{
					StartPoint = float7,
					Direction = float9,
					AlignmentPosition = AlignmentPositions.Min,
					Item = itemsInOwnLot
				});
			}
			if (num || flag)
			{
				float3 float10 = float5 - float7;
				player.ItemAlignmentLines.Add(new ItemAlignmentLine
				{
					StartPoint = float6,
					Direction = float10,
					AlignmentPosition = AlignmentPositions.Max,
					Item = itemsInOwnLot
				});
				player.ItemAlignmentLines.Add(new ItemAlignmentLine
				{
					StartPoint = vector,
					Direction = float10,
					AlignmentPosition = AlignmentPositions.Middle,
					Item = itemsInOwnLot
				});
				player.ItemAlignmentLines.Add(new ItemAlignmentLine
				{
					StartPoint = float7,
					Direction = float10,
					AlignmentPosition = AlignmentPositions.Min,
					Item = itemsInOwnLot
				});
			}
		}
	}

	private bool IsOnSameFacade(SegmentWallSectionObject wallSection, SegmentWallSectionObject otherWallSection)
	{
		Vector3 position = wallSection.Wall.NodeA.Position;
		Vector3 position2 = wallSection.Wall.NodeB.Position;
		Vector3 position3 = otherWallSection.Wall.NodeA.Position;
		Vector3 position4 = otherWallSection.Wall.NodeB.Position;
		Vector3 vector = position - position2;
		Vector3 vector2 = position3 - position4;
		if (!MathService.AreDirectionsParralel(vector, vector2))
		{
			return false;
		}
		if (wallSection.Wall.Length > otherWallSection.Wall.Length)
		{
			if (Vector3.Distance(position3, MathService.GetClosestPointOnInfiniteLine(position, vector, position3)) > 0f)
			{
				return false;
			}
			if (Vector3.Distance(position4, MathService.GetClosestPointOnInfiniteLine(position, vector, position4)) > 0f)
			{
				return false;
			}
			return true;
		}
		if (Vector3.Distance(position, MathService.GetClosestPointOnInfiniteLine(position3, vector2, position)) > 0f)
		{
			return false;
		}
		if (Vector3.Distance(position2, MathService.GetClosestPointOnInfiniteLine(position3, vector2, position2)) > 0f)
		{
			return false;
		}
		return true;
	}

	private bool IsInSameRoom(ItemObjectRoot otherItem, List<SegmentWallSectionRenderer> wallsA, List<SegmentWallSectionRenderer> wallsB)
	{
		foreach (SegmentWallSectionRenderer item in wallsA)
		{
			if (otherItem.WallSectionPlacedOn.Wall == item.WallSection.Wall)
			{
				return true;
			}
		}
		foreach (SegmentWallSectionRenderer item2 in wallsB)
		{
			if (otherItem.WallSectionPlacedOn.Wall == item2.WallSection.Wall)
			{
				return true;
			}
		}
		return false;
	}

	private bool CanItemSnapToOtherItem(ItemObjectRoot item, ItemObjectRoot otherItem, ZoneWallPlatformObject itemZone, SegmentWallSectionObject itemWallSection, ItemPlacementProfile snapProfile, Items itemSetting)
	{
		if (item == null || otherItem == null || !otherItem.gameObject.activeInHierarchy || otherItem == item || item.IsWallItem != otherItem.IsWallItem || otherItem.ItemPlacedOn != null || (otherItem.IsWallItem && otherItem.WallSectionPlacedOn == null))
		{
			return false;
		}
		if (!item.IsWallItem && otherItem.Layer != item.Layer)
		{
			return false;
		}
		foreach (Player player in PlayerManager.Instance.Players)
		{
			if ((player.ItemInPlacement != null && player.ItemInPlacement.Item == otherItem) || (player.ItemInResize != null && player.ItemInResize.Item == otherItem))
			{
				return false;
			}
		}
		if (itemZone != null && otherItem.FloorPlacedOn != itemZone)
		{
			return false;
		}
		if (item.IsWallItem && itemWallSection.Wall.Cluster != otherItem.WallSectionPlacedOn.Wall.Cluster)
		{
			return false;
		}
		if (snapProfile.WithLayers == null || snapProfile.WithLayers.Length == 0)
		{
			return false;
		}
		UlongAndGuid[] tag = itemSetting.GetItemByGUID(otherItem.CatalogueGUID).Tag;
		if (tag == null || tag.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < snapProfile.WithLayers.Length; i++)
		{
			BuildModeItemLayer layerByGUID = Settings.Get<SnappingAndAlignment>().GetLayerByGUID(snapProfile.WithLayers[i]);
			if (layerByGUID == null || layerByGUID.TagsInLayer == null || layerByGUID.TagsInLayer.Length == 0)
			{
				continue;
			}
			for (int j = 0; j < layerByGUID.TagsInLayer.Length; j++)
			{
				for (int k = 0; k < tag.Length; k++)
				{
					if (layerByGUID.TagsInLayer[j] == tag[k])
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void CreateAlignmentLineWidgets(ItemObjectRoot item, int playerIndex)
	{
		WidgetProfile widgetAlignmentLine = Settings.Get<Widgets>().WidgetAlignmentLine;
		if (widgetAlignmentLine.IsVisible && WidgetManager.Instance.GetWidgets(playerIndex, widgetAlignmentLine.GUID) == null)
		{
			WidgetVisualData widgetVisualData = widgetAlignmentLine.WidgetVisuals[0];
			for (int i = 0; i < 2; i++)
			{
				ItemAlignmentLineWidget itemAlignmentLineWidget = WidgetManager.Instance.CreateWidget<ItemAlignmentLineWidget>(playerIndex, widgetAlignmentLine.GUID, "ItemAlignmentLineWidget_" + i);
				itemAlignmentLineWidget.Item = item;
				Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
					.BuildNew();
				Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
				material.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
				itemAlignmentLineWidget.MeshRenderer.material = material;
				itemAlignmentLineWidget.MeshFilter.mesh = mesh;
				itemAlignmentLineWidget.transform.localScale = Vector3.zero;
			}
		}
	}
}
