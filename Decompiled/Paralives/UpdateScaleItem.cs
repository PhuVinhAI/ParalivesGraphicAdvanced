using Setting;
using UnityEngine;

public class UpdateScaleItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInScale == null)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		ItemObjectInScale itemInScale = player.ItemInScale;
		ItemObjectRoot item = itemInScale.Item;
		Transform transform = item.transform;
		ItemCubeTransform cubeTransform = item.CubeTransform;
		Vector3 forward = hybridPlayer.MainCameraTransform.forward;
		bool isCeilingItem = item.IsCeilingItem;
		bool flag = !InputManager.Alt;
		Vector3 up = transform.up;
		Vector3 inNormal = new Plane(up, itemInScale.StartPlanePosition).ClosestPointOnPlane(forward + itemInScale.StartPlanePosition) - itemInScale.StartPlanePosition;
		Vector3 vector = (Vector3)MathService.GetClosestPointOnInfiniteLine(point: PlaneCastService.GetPlanePosition(new Plane(inNormal, itemInScale.StartPlanePosition)), origin: itemInScale.StartPlanePosition, direction: up) - itemInScale.StartPlanePosition;
		if (isCeilingItem)
		{
			vector *= -1f;
		}
		if (!isCeilingItem)
		{
			vector *= cubeTransform.Pivot.y * 2f + 1f;
		}
		float num = 1f;
		if (itemInScale.OriginalItemScale.y != 1f)
		{
			num = itemInScale.OriginalItemScale.y;
		}
		else if (itemInScale.OriginalItemScale.x != 1f)
		{
			num = itemInScale.OriginalItemScale.x;
		}
		else if (itemInScale.OriginalItemScale.z != 1f)
		{
			num = itemInScale.OriginalItemScale.z;
		}
		float value = num + vector.y;
		if (item.OriginalSize.y <= 0f)
		{
			item.OriginalSize = new Vector3(item.OriginalSize.x, 0.0001f, item.OriginalSize.z);
		}
		if (item.ScalableAxes.y && item.OriginalSize.y > 0f)
		{
			value = num + vector.y / item.OriginalSize.y;
		}
		float min = Settings.Get<Items>().AbsoluteMinimumScale;
		if (item.HasMinScale)
		{
			min = ((item.MinScale == 0f) ? 0.001f : item.MinScale);
		}
		value = Mathf.Clamp(value, min, item.HasMaxScale ? item.MaxScale : float.MaxValue);
		Vector3 vector2 = Vector3.zero;
		vector2.x = (item.ScalableAxes.x ? value : 1f);
		vector2.y = (item.ScalableAxes.y ? value : 1f);
		vector2.z = (item.ScalableAxes.z ? value : 1f);
		if (flag && Mathf.Abs(value - 1f) <= Settings.Get<SnappingAndAlignment>().ScalingSnapDistance)
		{
			vector2 = new Vector3(1f, 1f, 1f);
		}
		if (!cubeTransform.LocalScale.Equals(vector2))
		{
			float num2 = vector2.x / itemInScale.OriginalItemScale.x;
			Settings.Get<Audio>().BuildMode.AudioRescaleItem.Play(new AudioUserActionData
			{
				Float = num2
			});
		}
		cubeTransform.LocalScale = vector2;
		foreach (ItemObjectRoot itemsOnThi in item.ItemsOnThis)
		{
			ItemManager.Instance.DirtyItemOnItem.AddUnique(itemsOnThi);
			if (itemsOnThi.PlacementSlotPlacedOn == 0L)
			{
				ItemManager.Instance.CheckItemOnItemSizes.AddUnique(itemsOnThi);
			}
		}
		foreach (ItemObjectRoot itemsAttachedToThi in item.ItemsAttachedToThis)
		{
			ItemManager.Instance.DirtyItemAttachedToItem.AddUnique(itemsAttachedToThi);
		}
		foreach (ItemCubeTransform child in item.GetChildren<ItemCubeTransform>())
		{
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
			ItemManager.Instance.DirtySizes.AddUnique(child);
		}
		if (item.IsWallItem && item.WallSectionPlacedOn != null && item.Hole != null && item.Hole.WallHole)
		{
			ItemManager.Instance.RefreshWallsInFacadeForItemHoles(item);
		}
		player.IsDoingCancelableAction = true;
	}
}
