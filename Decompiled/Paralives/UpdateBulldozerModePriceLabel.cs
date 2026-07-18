using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateBulldozerModePriceLabel : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		int playerIndex = player.PlayerIndex;
		UIFloatingText uIFloatingText = UI.Get<UIFloatingText>(playerIndex);
		int num = 0;
		uIFloatingText.HideItemByID(player.PriceLabelID);
		if (player.State != GameStates.Bulldozer)
		{
			return;
		}
		if (player.ItemHovered != null)
		{
			if (!player.ItemHovered.IsBurnt)
			{
				num = player.ItemHovered.GetPrice();
			}
		}
		else if ((bool)player.SegmentHovered && player.SegmentHovered.SegmentType == SegmentTypes.Wall)
		{
			SegmentWallObject segmentWallObject = player.SegmentHovered as SegmentWallObject;
			List<Vector3> segmentPoints = player.SegmentHovered.SegmentPoints;
			float num2 = 0f;
			for (int i = 0; i < segmentPoints.Count - 1; i++)
			{
				Vector3 a = segmentPoints[i];
				Vector3 b = segmentPoints[i + 1];
				num2 += Vector3.Distance(a, b);
			}
			if (InputManager.Shift)
			{
				SegmentWallSectionObject segmentWallSectionObject = segmentWallObject.WallSections[player.SegmentSectionHoveredIndex];
				num = MoneyManager.GetWallSectionCost(segmentWallSectionObject);
				if (segmentWallSectionObject.DisabledButVisible)
				{
					num = 0;
				}
			}
			else
			{
				num = MoneyManager.GetWallCostFromWall(segmentWallObject);
			}
		}
		else if ((bool)player.PlatformHovered && player.PlatformHovered.WallZone.SegmentType == SegmentTypes.Wall && player.PlatformHovered.Height != 0)
		{
			num = MoneyManager.GetPlatformCost(player.PlatformHovered.WallZone.SurfaceArea);
		}
		if (num != 0)
		{
			ulong profileMoneyLabelGreen = Settings.Get<FloatingText>().ProfileMoneyLabelGreen;
			player.PriceLabelID = uIFloatingText.ShowAtScreenPosition(profileMoneyLabelGreen, FormatService.GetMoney(num, includePlusSign: true), InputManager.Instance.GetCursorPosition(playerIndex) - new Vector3(50f, 50f)).ItemID;
		}
	}
}
