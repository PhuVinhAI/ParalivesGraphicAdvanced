using System.Collections.Generic;
using Setting;
using UnityEngine;

public class EndNewPlatform : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Up)
		{
			return;
		}
		PlatformPreviewWidget platformPreviewWidget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetPlatformPreview.GUID) as PlatformPreviewWidget;
		if (platformPreviewWidget == null)
		{
			return;
		}
		float stepHeight = Settings.Get<Wall>().StepHeight;
		ZoneWallPlatformObject platform = platformPreviewWidget.Platform;
		ZoneWallObject wallZone = platform.WallZone;
		int cluster = wallZone.Cluster;
		int layer = wallZone.Layer;
		List<ZoneWallPlatformObject> platforms = wallZone.Platforms;
		float num = platformPreviewWidget.Transform.position.y - (float)WallHeightManager.Instance.GetFloorHeight(wallZone.LotPlacedOnGUID, cluster, layer) * stepHeight;
		bool flag = true;
		foreach (ZoneWallPlatformObject item in platforms)
		{
			if (item.transform.position.y == platformPreviewWidget.Transform.position.y && item.gameObject.activeInHierarchy)
			{
				flag = false;
			}
		}
		if (flag)
		{
			int newHeight = Mathf.RoundToInt(num / stepHeight);
			ZoneManager.Instance.ChangePlatformHeightOrCreateNew(player, platform, newHeight, create: true, destroy: false);
		}
		else
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotPlacePlatformHere"));
		}
		WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetPlatformPreview.GUID);
	}
}
