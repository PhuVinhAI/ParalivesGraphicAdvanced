using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateNewPlatform : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Pressed)
		{
			PlatformPreviewWidget platformPreviewWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetPlatformPreview.GUID) as PlatformPreviewWidget;
			if (!(platformPreviewWidget == null))
			{
				float stepHeight = Settings.Get<Wall>().StepHeight;
				Vector3 forward = Camera.main.transform.forward;
				forward.y = 0f;
				Plane plane = new Plane(forward, platformPreviewWidget.PlanePosition);
				Vector3 up = platformPreviewWidget.Transform.up;
				float3 planePosition = PlaneCastService.GetPlanePosition(plane);
				float y = ((Vector3)MathService.GetClosestPointOnInfiniteLine(platformPreviewWidget.PlanePosition, up, planePosition) - platformPreviewWidget.PlanePosition).y;
				float num = platformPreviewWidget.HeightMin * stepHeight;
				float num2 = (platformPreviewWidget.HeightMax - 1f) * stepHeight;
				float num3 = Mathf.Clamp((y - num) / (num2 - num), 0f, 1f);
				y = Mathf.Round(y / stepHeight) * stepHeight + platformPreviewWidget.StartingHeight;
				y = Mathf.Clamp(y, num, num2);
				Settings.Get<Audio>().BuildMode.AudioChangeFloorHeight.Play(new AudioUserActionData
				{
					Float = num3
				});
				platformPreviewWidget.Transform.position = new Vector3(platformPreviewWidget.Transform.position.x, y, platformPreviewWidget.Transform.position.z);
			}
		}
	}
}
