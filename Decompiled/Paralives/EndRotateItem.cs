using Setting;
using Unity.Mathematics;
using UnityEngine;

public class EndRotateItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Up)
		{
			return;
		}
		ItemObjectInRotation itemInRotation = player.ItemInRotation;
		if (itemInRotation == null)
		{
			return;
		}
		ItemObjectRoot item = itemInRotation.Item;
		if (item.IsPositionIllegal)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("ItemPlacementError_MustStayOnLot"), item.CubeTransform.LocalPosition);
			player.ItemInRotation = null;
			return;
		}
		Transform transform = item.transform;
		quaternion quaternion2 = math.mul(math.inverse(itemInRotation.RotationOnStartRotation), transform.rotation);
		quaternion x = MathExtensions.RoundDecimal(quaternion2, 5);
		if (!quaternion.identity.Equals(x) && !item.IsLotMovementItem)
		{
			item.CubeTransform.LocalRotation = transform.localEulerAngles;
			player.LastItemRotation = new quaternion(0f, transform.rotation.y, 0f, transform.rotation.w);
			int lastCreatedID = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).Player.UndoRedo.LastCreatedID;
			RotateItemAction rotateItemAction = new RotateItemAction
			{
				ActionID = lastCreatedID,
				GameFrame = Time.frameCount,
				Item = item,
				RotationDifference = quaternion2
			};
			UndoRedoManager.Instance.AddAction(rotateItemAction, player.PlayerIndex);
			rotateItemAction.NotifyChanges();
		}
		player.ItemInRotation = null;
		player.ItemRotationWallSnap.Clear();
		if (item.ItemPlacedOn != null && item.PlacementSlotPlacedOn == 0L)
		{
			ItemManager.Instance.ItemOnItemInitialize.AddUnique(item);
		}
		foreach (ItemMeshDeformation child in item.GetChildren<ItemMeshDeformation>())
		{
			ItemManager.Instance.DirtyMeshDeformations.Add(child);
		}
		if (!itemInRotation.Item.IsWallItem && !itemInRotation.Item.IsCeilingItemNotOnCeiling)
		{
			Settings.Get<Audio>().BuildMode.AudioItemPlacement.Play();
		}
	}
}
