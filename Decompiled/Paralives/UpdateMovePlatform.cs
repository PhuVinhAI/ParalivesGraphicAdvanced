using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateMovePlatform : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Pressed || player.PlatformInPlacement == null)
		{
			return;
		}
		float stepHeight = Settings.Get<Wall>().StepHeight;
		PlatformInPlacement platformInPlacement = player.PlatformInPlacement;
		Vector3 forward = Camera.main.transform.forward;
		forward.y = 0f;
		Plane plane = new Plane(forward, platformInPlacement.PlanePosition);
		Vector3 up = platformInPlacement.Platform.transform.up;
		float3 planePosition = PlaneCastService.GetPlanePosition(plane);
		float y = ((Vector3)MathService.GetClosestPointOnInfiniteLine(platformInPlacement.PlanePosition, up, planePosition) - platformInPlacement.PlanePosition).y;
		float num = platformInPlacement.HeightMin * stepHeight;
		float num2 = (platformInPlacement.HeightMax - 1f) * stepHeight;
		float num3 = Mathf.Clamp((y - num) / (num2 - num), 0f, 1f);
		y = Mathf.Round(y / stepHeight) * stepHeight + platformInPlacement.StartingHeight;
		y = Mathf.Clamp(y, num, num2);
		Settings.Get<Audio>().BuildMode.AudioChangeFloorHeight.Play(new AudioUserActionData
		{
			Float = num3
		});
		platformInPlacement.Platform.transform.position = new Vector3(platformInPlacement.Platform.transform.position.x, y, platformInPlacement.Platform.transform.position.z);
		foreach (ItemObjectRoot itemsOnThi in platformInPlacement.Platform.ItemsOnThis)
		{
			ItemManager.Instance.DirtyItemOnFloor.AddUnique(itemsOnThi);
		}
	}
}
