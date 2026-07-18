using UnityEngine;

public class UpdateCheckItemsForCameraVisibility : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (PlayerManager.WallVisibility != WallVisibilityState.Camera)
		{
			return;
		}
		Vector3 position = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).MainCameraTransform.transform.position;
		foreach (ItemObjectRoot itemsRenderingAsWall in ItemManager.Instance.ItemsRenderingAsWalls)
		{
			int lotLayer = player.GetLotLayer(itemsRenderingAsWall.LotPlacedOnGUID);
			if (itemsRenderingAsWall.Layer != lotLayer)
			{
				continue;
			}
			bool invisibleBecauseOfCamera = itemsRenderingAsWall.InvisibleBecauseOfCamera;
			float num = Vector3.Dot(itemsRenderingAsWall.transform.rotation * new Vector3(0f, 0f, 1f), position - itemsRenderingAsWall.CubeTransform.LocalPosition);
			int num2 = (int)Mathf.Pow(2f, player.PlayerIndex);
			if (num > 0f && invisibleBecauseOfCamera)
			{
				int cameraVisibilityBitmask = itemsRenderingAsWall.CameraVisibilityBitmask;
				cameraVisibilityBitmask &= ~num2;
				if (cameraVisibilityBitmask == 0)
				{
					itemsRenderingAsWall.InvisibleBecauseOfCamera = false;
					ItemManager.Instance.DirtyVisibilities.AddUnique(itemsRenderingAsWall);
				}
				else
				{
					itemsRenderingAsWall.CameraVisibilityBitmask = cameraVisibilityBitmask;
				}
			}
			if (!(num < 0f))
			{
				continue;
			}
			if (!invisibleBecauseOfCamera)
			{
				itemsRenderingAsWall.InvisibleBecauseOfCamera = true;
				itemsRenderingAsWall.CameraVisibilityBitmask = num2;
				ItemManager.Instance.DirtyVisibilities.AddUnique(itemsRenderingAsWall);
				continue;
			}
			int cameraVisibilityBitmask2 = itemsRenderingAsWall.CameraVisibilityBitmask;
			if ((cameraVisibilityBitmask2 & num2) != num2)
			{
				cameraVisibilityBitmask2 |= num2;
				itemsRenderingAsWall.CameraVisibilityBitmask = cameraVisibilityBitmask2;
			}
		}
	}
}
