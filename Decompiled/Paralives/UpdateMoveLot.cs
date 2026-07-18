using System;
using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateMoveLot : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInPlacement == null)
		{
			return;
		}
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (!itemInPlacement.Item.IsLotMovementItem)
		{
			return;
		}
		Vector3 position = itemInPlacement.Item.transform.position;
		Quaternion rotation = itemInPlacement.Item.transform.rotation;
		if (PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonToggleGrid.Down)
		{
			UI.Get<UIBuildModeCatalog>(player.PlayerIndex).ToggleGrid();
		}
		AssetLotGridData assetLotGridData = SetUpGrid(player, itemInPlacement.Item.LotPlacedOnGUID);
		Gameplay gameplay = Settings.Get<Gameplay>();
		Wall wall = Settings.Get<Wall>();
		foreach (ObjectToMove lotInMovement in player.LotInMovementList)
		{
			Transform transform = lotInMovement.Transform;
			Quaternion quaternion2 = lotInMovement.RotationDifference * rotation;
			Quaternion localRotation = Quaternion.Euler(transform.eulerAngles.x, quaternion2.eulerAngles.y, transform.eulerAngles.z);
			Vector3 vector = MathService.RotatePointAroundPivot(lotInMovement.Offset, Vector3.zero, rotation * Quaternion.Inverse(player.MoveLotData.StartRotation));
			Vector3 vector2 = position + vector;
			if (gameplay.UsesWallGrid && !InputManager.Alt && assetLotGridData != null)
			{
				if (Vector2.Distance(vector2.ToVector2_XZ(), transform.localPosition.ToVector2_XZ()) < assetLotGridData.CellDimension)
				{
					vector2 = transform.localPosition;
				}
				if (localRotation.eulerAngles.y - transform.eulerAngles.y == 0f)
				{
					vector2 = GetClosestXZPointInGrid(assetLotGridData, transform.position, vector2.ToVector2_XZ());
				}
			}
			vector2.y = lotInMovement.Offset.y + position.y;
			transform.localPosition = vector2;
			transform.localRotation = localRotation;
			if (lotInMovement.Segment != null)
			{
				SegmentObject segment = lotInMovement.Segment;
				if (player.ItemInRotation == null)
				{
					int height = (lotInMovement.EndPlacedHeight = (segment.PlacedAtHeight = Mathf.RoundToInt(vector2.y / wall.StepHeight) + lotInMovement.StartPlacedHeight));
					WallHeightManager.Instance.SetPlacedOnHeight(segment.LotPlacedOnGUID, segment.Cluster, segment.Layer, height);
				}
				segment.SegmentPoints[0] = segment.NodeA.Position;
				segment.SegmentPoints[segment.SegmentPoints.Count - 1] = segment.NodeB.Position;
			}
			if (!(lotInMovement.Zone != null))
			{
				continue;
			}
			ZoneObject zone = lotInMovement.Zone;
			List<NodeObject> list = new List<NodeObject>();
			foreach (ZoneSegment segment2 in zone.Segments)
			{
				list.Add(segment2.FirstNode);
			}
			zone.AveragePosition = ZoneManager.Instance.GetAveragePosition(list);
		}
		TerrainManager.Instance.UpdateLotTerrain(itemInPlacement.Item.LotPlacedOnGUID);
		player.MoveLotData.EndPosition = position;
		player.MoveLotData.EndRotation = rotation;
	}

	private AssetLotGridData SetUpGrid(Player player, ulong lotGUID)
	{
		AssetLotGridData assetLotGridData = null;
		if (Settings.Get<Gameplay>().UsesWallGrid && !InputManager.Alt)
		{
			AssetLot assetLot = LotManager.Instance.GetLotByGUID(lotGUID);
			if (assetLot == null)
			{
				assetLot = (AssetLot)AssetManager.Instance.GetAsset(lotGUID);
			}
			if (assetLot == null)
			{
				return null;
			}
			SegmentObject firstSegmentForGrid = player.FirstSegmentForGrid;
			if (firstSegmentForGrid == null)
			{
				return null;
			}
			assetLotGridData = assetLot.GetGridData();
			float cellDimension = assetLotGridData.CellDimension;
			Vector2 vector = assetLotGridData.OffsetFromOrigin;
			float rotation = assetLotGridData.Rotation;
			HybridCameraFree freeCamera = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).HybridCamera.FreeCamera;
			float distance = freeCamera.Distance;
			Vector2 cameraPosition = new Vector2(freeCamera.LookTarget.position.x, freeCamera.LookTarget.position.z);
			if (player.ShowUI && cellDimension > 0f)
			{
				player.ShowGrid(distance, cameraPosition, cellDimension, rotation, vector);
			}
			Vector3 closestXZPointInGrid = GetClosestXZPointInGrid(assetLotGridData, vector, firstSegmentForGrid.Position.ToVector2_XZ());
			if (Mathf.Abs(firstSegmentForGrid.Position.x - closestXZPointInGrid.x) > 0.01f || Mathf.Abs(firstSegmentForGrid.Position.z - closestXZPointInGrid.z) > 0.01f)
			{
				Vector3 vector2 = closestXZPointInGrid - firstSegmentForGrid.Position;
				foreach (ObjectToMove lotInMovement in player.LotInMovementList)
				{
					lotInMovement.Transform.position += vector2;
				}
			}
		}
		return assetLotGridData;
	}

	private Vector3 RoundVector(Vector3 vector)
	{
		vector.x = Mathf.Round(vector.x);
		vector.y = Mathf.Round(vector.y);
		vector.z = Mathf.Round(vector.z);
		return vector;
	}

	private Vector3 GetClosestXZPointInGrid(AssetLotGridData gridData, Vector3 originPoint, Vector2 movementPoint)
	{
		Vector2 vector = originPoint.ToVector2_XZ();
		float f = gridData.Rotation * (float)Math.PI / 180f;
		Vector2 vector2 = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
		float2 closestPointOnInfiniteLine = MathService.GetClosestPointOnInfiniteLine(vector, vector2, movementPoint);
		float num = (float)Mathf.RoundToInt(Vector2.Distance(closestPointOnInfiniteLine, vector) / gridData.CellDimension) * gridData.CellDimension;
		float f2 = (gridData.Rotation + 90f) * (float)Math.PI / 180f;
		Vector2 vector3 = new Vector2(Mathf.Cos(f2), Mathf.Sin(f2));
		Vector2 vector4 = new Vector2(vector.x + num * Mathf.Cos(f), vector.y + num * Mathf.Sin(f));
		Vector2 vector5 = new Vector2(vector.x - num * Mathf.Cos(f), vector.y - num * Mathf.Sin(f));
		closestPointOnInfiniteLine = ((Vector2.Distance(vector4, movementPoint) > Vector2.Distance(vector5, movementPoint)) ? vector5 : vector4);
		float2 closestPointOnInfiniteLine2 = MathService.GetClosestPointOnInfiniteLine(closestPointOnInfiniteLine, new Vector2(vector2.y, 0f - vector2.x), movementPoint);
		num = (float)Mathf.RoundToInt(Vector2.Distance(closestPointOnInfiniteLine, closestPointOnInfiniteLine2) / gridData.CellDimension) * gridData.CellDimension;
		Vector2 vector6 = new Vector2(closestPointOnInfiniteLine.x + num * vector3.x, closestPointOnInfiniteLine.y + num * vector3.y);
		Vector2 vector7 = new Vector2(closestPointOnInfiniteLine.x - num * vector3.x, closestPointOnInfiniteLine.y - num * vector3.y);
		Vector2 vector8 = ((Vector2.Distance(vector6, movementPoint) > Vector2.Distance(vector7, movementPoint)) ? vector7 : vector6);
		return new Vector3(vector8.x, originPoint.y, vector8.y);
	}
}
