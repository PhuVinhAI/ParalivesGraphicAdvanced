using Setting;
using UnityEngine;

public class UpdatePriceLabel : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!Settings.Get<Wall>().ShowPriceLabel)
		{
			return;
		}
		UIFloatingText uIFloatingText = UI.Get<UIFloatingText>(player.PlayerIndex);
		int num = 0;
		uIFloatingText.HideItemByID(player.PriceLabelID);
		if (player.SegmentInPlacement != null && player.SegmentInPlacement.SegmentType == SegmentTypes.Wall)
		{
			num = MoneyManager.GetWallCostFromWall(player.SegmentInPlacement as SegmentWallObject);
		}
		PlatformPreviewWidget platformPreviewWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetPlatformPreview.GUID) as PlatformPreviewWidget;
		if (platformPreviewWidget != null)
		{
			num = MoneyManager.GetPlatformCost(platformPreviewWidget.Platform.WallZone.SurfaceArea);
		}
		SegmentMovePreviewWidget segmentMovePreviewWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetSegmentMovePreview.GUID) as SegmentMovePreviewWidget;
		if (segmentMovePreviewWidget != null)
		{
			SegmentObject segmentToMove = segmentMovePreviewWidget.SegmentToMove;
			Vector3 expansionVector = segmentMovePreviewWidget.ExpansionVector;
			foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
			{
				if ((segmentsInOwnLot.NodeA == segmentToMove.NodeA && segmentsInOwnLot.NodeB == segmentToMove.NodeB) || segmentsInOwnLot.SegmentType != SegmentTypes.Wall)
				{
					continue;
				}
				int num2 = 0;
				foreach (SegmentWallSectionObject wallSection in (segmentsInOwnLot as SegmentWallObject).WallSections)
				{
					if (wallSection.gameObject.activeInHierarchy)
					{
						num2 += wallSection.EndHeight - wallSection.StartHeight;
					}
				}
				Vector3 position = segmentsInOwnLot.NodeA.Position;
				Vector3 position2 = segmentsInOwnLot.NodeB.Position;
				float num3 = Vector3.Distance(position, position2);
				Vector3 a = position;
				Vector3 a2 = position2;
				float num4 = num3;
				bool flag = false;
				if (segmentsInOwnLot.NodeA == segmentToMove.NodeA || segmentsInOwnLot.NodeA == segmentToMove.NodeB)
				{
					a += expansionVector;
					num4 = Vector3.Distance(a, position2);
					flag = true;
				}
				if (segmentsInOwnLot.NodeB == segmentToMove.NodeA || segmentsInOwnLot.NodeB == segmentToMove.NodeB)
				{
					a2 += expansionVector;
					num4 = Vector3.Distance(a2, position);
					flag = true;
				}
				float length = num4 - num3;
				if (flag)
				{
					num += MoneyManager.GetWallCost(num2, length);
				}
			}
		}
		if (player.State == GameStates.ReplaceWallWithFence && (bool)player.SegmentHovered && player.SegmentHovered.SegmentType == SegmentTypes.Wall)
		{
			SegmentWallObject segmentWallObject = player.SegmentHovered as SegmentWallObject;
			float length2 = Vector3.Distance(segmentWallObject.NodeA.Position, segmentWallObject.NodeB.Position);
			SegmentWallSectionObject segmentWallSectionObject = segmentWallObject.WallSections[segmentWallObject.WallSections.Count - 1];
			ulong selectedFence = player.SelectedFence;
			if (!segmentWallSectionObject.IsFence || segmentWallSectionObject.FenceGUID != selectedFence)
			{
				int num5 = MoneyManager.GetWallSectionCost(segmentWallSectionObject);
				if (segmentWallSectionObject.DisabledByUser)
				{
					num5 = 0;
				}
				num = MoneyManager.GetFenceCost(selectedFence, length2) - num5;
			}
		}
		if (num != 0)
		{
			ulong profileID = (MoneyManager.Instance.CanPurchase(num) ? Settings.Get<FloatingText>().ProfileMoneyLabelGreen : Settings.Get<FloatingText>().ProfileMoneyLabelRed);
			Vector3 vector = InputManager.Instance.GetCursorPosition(player.PlayerIndex) - new Vector3(50f, 50f);
			if (player.SegmentInPlacement != null)
			{
				Widgets widgets = Settings.Get<Widgets>();
				Vector3 localPosition = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgets.WidgetNodeCursor.GUID).transform.localPosition;
				Vector3 position3 = player.SegmentInPlacement.NodeA.Position;
				Vector3 position4 = player.SegmentInPlacement.NodeB.Position;
				Vector3 position5 = player.SegmentInPlacement.CurveControlPoint + position3;
				Vector3 vector2 = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.WorldToScreenPoint(position5);
				Vector3 vector3 = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.WorldToScreenPoint(position4 + new Vector3(0f, localPosition.y, 0f));
				Vector3 normalized = (vector3 - vector2).normalized;
				vector = vector3 + normalized * 150f;
			}
			player.PriceLabelID = uIFloatingText.ShowAtScreenPosition(profileID, FormatService.GetMoney(-num, includePlusSign: true), vector).ItemID;
		}
	}
}
