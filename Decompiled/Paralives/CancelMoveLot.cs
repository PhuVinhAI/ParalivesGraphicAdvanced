using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class CancelMoveLot : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if ((player.ItemInPlacement == null && player.ItemSelected == null) || !player.IsInMoveLotMode)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		bool flag = false;
		bool flag2 = false;
		if (hybridPlayer.ButtonCancel.Down && !player.PlayerActionBlockedByUIWindow)
		{
			flag = true;
		}
		if (hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick && player.PlayerActionBlockedByUIWindow)
		{
			flag = true;
			hybridPlayer.ForceTriggerCancelEscapeBackWithRightClick = false;
		}
		if (hybridPlayer.ButtonToggleParaBuild.Down)
		{
			flag2 = true;
		}
		if (player.State != GameStates.BuildMode || player.State == GameStates.Pipette || player.State == GameStates.Bulldozer || player.State == GameStates.PlaceSegment)
		{
			flag2 = true;
		}
		if (player.ItemSelected != null && flag)
		{
			flag2 = true;
		}
		UIBuildModeCancelMoveItem uIBuildModeCancelMoveItem = UI.Get<UIBuildModeCancelMoveItem>(player.PlayerIndex);
		UIBuildModeCatalog uIBuildModeCatalog = UI.Get<UIBuildModeCatalog>(player.PlayerIndex);
		if (uIBuildModeCancelMoveItem.HasClickedCancel || uIBuildModeCatalog.HasClickedCancel || uIBuildModeCatalog.HasClickedSecondItem)
		{
			flag = true;
			uIBuildModeCatalog.HasClickedSecondItem = false;
		}
		if (!flag && !flag2)
		{
			return;
		}
		Wall wall = Settings.Get<Wall>();
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (itemInPlacement != null)
		{
			Vector3 originalPosition = itemInPlacement.OriginalPosition;
			if (itemInPlacement.Item.ItemOffset != null)
			{
				originalPosition.y = itemInPlacement.Item.ItemOffset.OriginalPosition.y;
			}
			Quaternion originalRotation = itemInPlacement.OriginalRotation;
			Quaternion quaternion2 = Quaternion.Inverse(itemInPlacement.Item.transform.rotation) * originalRotation;
			foreach (ObjectToMove lotInMovement in player.LotInMovementList)
			{
				Vector3 vector = MathService.RotatePointAroundPivot(lotInMovement.Offset, float3.zero, originalRotation * Quaternion.Inverse(originalRotation));
				Transform transform = lotInMovement.Transform;
				Quaternion localRotation = lotInMovement.RotationDifference * originalRotation;
				Vector3 vector2 = (transform.localPosition = originalPosition + vector);
				transform.localRotation = localRotation;
				if (lotInMovement.Segment != null)
				{
					SegmentObject segment = lotInMovement.Segment;
					segment.SegmentPoints[0] = segment.NodeA.Position;
					segment.SegmentPoints[segment.SegmentPoints.Count - 1] = segment.NodeB.Position;
					segment.CurveControlPoint = quaternion2 * segment.CurveControlPoint;
					transform.rotation = Quaternion.identity;
					int height = (lotInMovement.EndPlacedHeight = (segment.PlacedAtHeight = Mathf.RoundToInt(vector2.y / wall.StepHeight) + lotInMovement.StartPlacedHeight));
					WallHeightManager.Instance.SetPlacedOnHeight(segment.LotPlacedOnGUID, segment.Cluster, segment.Layer, height);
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
			itemInPlacement.Item.transform.rotation = originalRotation;
			player.ItemSelected = itemInPlacement.Item;
			TerrainManager.Instance.UpdateLotTerrain(itemInPlacement.Item.LotPlacedOnGUID);
			if (hybridPlayer.ButtonToggleParaBuild.Down || player.State != GameStates.BuildMode)
			{
				ItemManager.Instance.DestroyItem(itemInPlacement.Item);
			}
		}
		player.IsMovingLot = false;
		player.FirstSegmentForGrid = null;
		player.LotInMovementList.Clear();
		if (flag2)
		{
			SystemManager.Instance.RegisterMessage(new MessageCancelMoveLot
			{
				PlayerIndex = player.PlayerIndex
			});
		}
	}
}
