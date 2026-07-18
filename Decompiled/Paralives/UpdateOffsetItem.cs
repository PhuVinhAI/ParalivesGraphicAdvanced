using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateOffsetItem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		float offsetSnappingDistance = Settings.Get<SnappingAndAlignment>().OffsetSnappingDistance;
		ItemObjectInPlacement itemInPlacement = player.ItemInPlacement;
		if (itemInPlacement == null)
		{
			return;
		}
		bool flag = player.ItemInRotation != null;
		bool isInOffset = itemInPlacement.IsInOffset;
		ItemObjectRoot item = itemInPlacement.Item;
		Transform transform = item.transform;
		ItemCubeTransform cubeTransform = item.CubeTransform;
		Vector3 rayOffset = transform.rotation * itemInPlacement.LocalMouseOffset;
		if (!isInOffset || flag)
		{
			return;
		}
		bool isWallItem = item.IsWallItem;
		ItemObjectOffset itemOffset = item.ItemOffset;
		if (isWallItem)
		{
			Plane plane = new Plane(transform.forward, itemOffset.OriginalPosition);
			Vector3 inNormal = plane.ClosestPointOnPlane(hybridPlayer.MainCameraTransform.forward + itemOffset.OriginalPosition) - itemOffset.OriginalPosition;
			float3 planePosition = PlaneCastService.GetPlanePosition(new Plane(inNormal, itemOffset.OriginalPosition), rayOffset);
			float distanceToPoint = plane.GetDistanceToPoint(planePosition);
			itemOffset.Offset.z = distanceToPoint;
			Settings.Get<Audio>().BuildMode.AudioOffsetItem.Play(new AudioUserActionData
			{
				Float = itemOffset.Offset.z
			});
		}
		else
		{
			Vector3 forward = hybridPlayer.MainCameraTransform.forward;
			forward.y = 0f;
			float3 planePosition2 = PlaneCastService.GetPlanePosition(new Plane(forward, itemOffset.OriginalPosition), rayOffset);
			itemOffset.Offset.y = planePosition2.y - itemOffset.OriginalPosition.y;
			Wall wall = Settings.Get<Wall>();
			if (item.IsLotMovementItem)
			{
				itemOffset.Offset.y = (float)Mathf.RoundToInt(itemOffset.Offset.y / wall.StepHeight) * wall.StepHeight;
			}
			Settings.Get<Audio>().BuildMode.AudioOffsetItem.Play(new AudioUserActionData
			{
				Float = itemOffset.Offset.y
			});
		}
		if (!InputManager.Alt && math.abs(math.length(itemOffset.Offset)) < offsetSnappingDistance)
		{
			itemOffset.Offset = Vector3.zero;
		}
		cubeTransform.LocalPosition = itemOffset.OriginalPosition + transform.rotation * itemOffset.Offset;
	}
}
