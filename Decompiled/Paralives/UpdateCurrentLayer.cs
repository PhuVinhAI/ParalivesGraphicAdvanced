using UnityEngine;

public class UpdateCurrentLayer : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		UpdateMinMaxLayers(player);
		IncrementCurrentPlayerLayer(player);
	}

	private void UpdateMinMaxLayers(Player player)
	{
		foreach (AssetLot lot in LotManager.Instance.Lots)
		{
			bool flag = false;
			int layerOffset = lot.Data.LayerOffset;
			if (!lot.LoadingFromImpostor && lot.ImpostorObject != null)
			{
				player.LotLayers[lot.GUID] = (layerOffset, layerOffset, layerOffset);
				continue;
			}
			int num = int.MaxValue;
			int num2 = int.MinValue;
			foreach (SegmentObject lotSegment in SegmentManager.Instance.GetLotSegments(lot.GUID))
			{
				int layer = lotSegment.Layer;
				flag = true;
				if (layer < num)
				{
					num = layer;
				}
				if (layer > num2)
				{
					num2 = layer;
				}
			}
			if (lot.Data.MinimumLayer > num)
			{
				num = lot.Data.MinimumLayer;
			}
			if (flag)
			{
				int value = (player.LotLayers.ContainsKey(lot.GUID) ? player.LotLayers[lot.GUID].current : layerOffset);
				player.LotLayers[lot.GUID] = (Mathf.Clamp(value, num, num2 + 1), num, num2 + 1);
			}
			else
			{
				player.LotLayers[lot.GUID] = (layerOffset, layerOffset, layerOffset);
			}
		}
	}

	private void IncrementCurrentPlayerLayer(Player player)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player);
		int num = 0;
		if (hybridPlayer.ButtonFloorUp.Down)
		{
			num = 1;
		}
		if (hybridPlayer.ButtonFloorDown.Down)
		{
			num = -1;
		}
		if (num != 0)
		{
			SystemManager.Instance.RegisterMessage(new MessageChangeVisibleLayer
			{
				LayerUp = (num == 1),
				PlayerIndex = player.PlayerIndex
			});
		}
	}
}
