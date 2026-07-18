using System.Collections.Generic;
using UnityEngine;

public class StartMoveLot : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.IsMovingLot || player.ItemInPlacement == null)
		{
			return;
		}
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (itemInPlacement.Item.IsLotMovementItem)
		{
			player.IsMovingLot = true;
			ulong lotInMovement = player.LotInMovement;
			Vector3 position = itemInPlacement.Item.transform.position;
			Quaternion rotation = itemInPlacement.Item.transform.rotation;
			if (player.LotInMovementList.Count == 0)
			{
				LotManager.Instance.SetLotInMovementList(player, lotInMovement, position, rotation);
			}
			player.MoveLotData = new MoveLotActionData
			{
				MoveLotItem = itemInPlacement.Item,
				StartPosition = position,
				StartRotation = rotation
			};
			AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(lotInMovement);
			if (player.InitialMoveLotData == null)
			{
				player.InitialMoveLotData = new MoveLotData
				{
					LotInMovement = new List<ObjectToMove>(player.LotInMovementList),
					InitialPosition = position,
					InitialRotation = rotation,
					IsPremade = assetLot.IsPremadeLot
				};
			}
		}
	}
}
