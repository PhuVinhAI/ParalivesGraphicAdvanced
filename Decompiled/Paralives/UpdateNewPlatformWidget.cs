using Setting;
using UnityEngine;

public class UpdateNewPlatformWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetMoveUpDown = Settings.Get<Widgets>().WidgetMoveUpDown;
		WidgetProfile widgetAdd = Settings.Get<Widgets>().WidgetAdd;
		ZoneWallPlatformObject platformSelected = player.PlatformSelected;
		bool flag = platformSelected != null && !platformSelected.IsCeiling && platformSelected.gameObject.activeInHierarchy && !platformSelected.DisabledButVisible;
		if (platformSelected != null && flag)
		{
			ZoneWallObject wallZone = platformSelected.WallZone;
			int num = 0;
			foreach (ZoneWallPlatformObject platform in wallZone.Platforms)
			{
				if (platform.gameObject.activeInHierarchy)
				{
					num++;
				}
			}
			if (num > 2 && !InputManager.ControlOrCommand)
			{
				flag = false;
			}
		}
		WidgetVisual widgetVisual = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetAdd.GUID);
		bool flag2 = widgetVisual != null;
		if (widgetVisual != null && (widgetVisual as NewPlatformWidget).Platform != player.PlatformSelected)
		{
			flag = false;
		}
		if (flag && !flag2)
		{
			widgetVisual = CreateWidget(player.PlayerIndex, platformSelected, widgetAdd, widgetMoveUpDown);
		}
		else if (!flag)
		{
			if (flag2)
			{
				Object.Destroy(widgetVisual.MeshRenderer.material);
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetAdd.GUID);
			}
			return;
		}
		WidgetVisualData widgetVisualData = widgetMoveUpDown.WidgetVisuals[0];
		float y = widgetVisualData.Offset.y;
		Vector3 position = platformSelected.transform.position;
		ZoneWallObject wallZone2 = platformSelected.WallZone;
		(widgetVisual as NewPlatformWidget).Platform = platformSelected;
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetPlatformPreview.GUID);
		if (widget != null)
		{
			position = widget.Transform.position;
		}
		if (widgetVisual.gameObject.activeInHierarchy && (platformSelected.Height < 0 || platformSelected.Height >= WallHeightManager.Instance.GetWallHeight(wallZone2.LotPlacedOnGUID, wallZone2.Cluster, wallZone2.Layer) - 1))
		{
			widgetVisual.gameObject.SetActive(value: false);
		}
		if (!widgetVisual.gameObject.activeInHierarchy && platformSelected.Height > 0 && platformSelected.Height < WallHeightManager.Instance.GetWallHeight(wallZone2.LotPlacedOnGUID, wallZone2.Cluster, wallZone2.Layer) - 1)
		{
			widgetVisual.gameObject.SetActive(value: true);
		}
		widgetVisual.Transform.position = new Vector3(wallZone2.AveragePosition.x, position.y, wallZone2.AveragePosition.z) + new Vector3(0f, y, 0f);
		float num2 = 1f;
		if (widgetVisualData.IsSameScaleWithZoomLevel)
		{
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			num2 = Vector3.Distance(platformSelected.transform.position, hybridPlayer.MainCameraTransform.position) / Settings.Get<Widgets>().ReferenceDistanceBetweenCameraAndItemForScale;
		}
		widgetVisual.Transform.localScale = widgetVisualData.Scale * num2;
	}

	private NewPlatformWidget CreateWidget(int playerIndex, ZoneWallPlatformObject platform, WidgetProfile widgetSetting, WidgetProfile visualSetting)
	{
		NewPlatformWidget newPlatformWidget = WidgetManager.Instance.CreateWidget<NewPlatformWidget>(playerIndex, widgetSetting.GUID, "WidgetNewPlatform");
		WidgetVisualData widgetVisualData = visualSetting.WidgetVisuals[0];
		Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
		newPlatformWidget.Transform.localScale = widgetVisualData.Scale;
		Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
			.BuildNew();
		Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
		if (texture != null)
		{
			material.mainTexture = texture;
		}
		newPlatformWidget.MeshRenderer.material = material;
		newPlatformWidget.MeshFilter.mesh = mesh;
		newPlatformWidget.Platform = platform;
		newPlatformWidget.AddCollider();
		newPlatformWidget.transform.localScale = widgetVisualData.Scale;
		newPlatformWidget.transform.localEulerAngles = widgetVisualData.RotationEuler;
		return newPlatformWidget;
	}
}
