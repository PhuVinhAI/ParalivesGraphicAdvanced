using Setting;
using UnityEngine;

public class UpdateMovePlatformWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		ZoneWallPlatformObject platformSelected = player.PlatformSelected;
		bool flag = platformSelected != null && !platformSelected.IsCeiling && platformSelected.gameObject.activeInHierarchy && !platformSelected.DisabledButVisible && platformSelected.Height != 0;
		WidgetVisual widgetVisual = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetMoveUpDown.GUID);
		bool flag2 = widgetVisual != null;
		if (widgetVisual != null && (widgetVisual as MovePlatformWidget).Platform != player.PlatformSelected)
		{
			flag = false;
		}
		if (platformSelected != null && flag && (platformSelected.WallZone.Platforms.Count == 2 || InputManager.ControlOrCommand))
		{
			flag = false;
		}
		if (flag && !flag2)
		{
			widgetVisual = CreateWidget(player.PlayerIndex, platformSelected);
		}
		else if (!flag)
		{
			if (flag2)
			{
				Object.Destroy(widgetVisual.MeshRenderer.material);
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetMoveUpDown.GUID);
			}
			return;
		}
		WidgetProfile widgetMoveUpDown = Settings.Get<Widgets>().WidgetMoveUpDown;
		float num = 1f;
		if (widgetMoveUpDown.WidgetVisuals[0].IsSameScaleWithZoomLevel)
		{
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
			num = Vector3.Distance(platformSelected.transform.position, hybridPlayer.MainCameraTransform.position) / Settings.Get<Widgets>().ReferenceDistanceBetweenCameraAndItemForScale;
		}
		float y = widgetMoveUpDown.WidgetVisuals[0].Offset.y;
		Vector3 position = platformSelected.transform.position;
		ZoneWallObject wallZone = platformSelected.WallZone;
		(widgetVisual as MovePlatformWidget).Platform = platformSelected;
		widgetVisual.gameObject.SetActive(platformSelected.Height > 0);
		widgetVisual.Transform.position = new Vector3(wallZone.AveragePosition.x, position.y, wallZone.AveragePosition.z) + new Vector3(0f, y, 0f);
		widgetVisual.Transform.localScale = widgetMoveUpDown.WidgetVisuals[0].Scale * num;
	}

	private MovePlatformWidget CreateWidget(int playerIndex, ZoneWallPlatformObject platform)
	{
		WidgetProfile widgetMoveUpDown = Settings.Get<Widgets>().WidgetMoveUpDown;
		MovePlatformWidget movePlatformWidget = WidgetManager.Instance.CreateWidget<MovePlatformWidget>(playerIndex, widgetMoveUpDown.GUID, "WidgetMovePlatform");
		WidgetVisualData widgetVisualData = widgetMoveUpDown.WidgetVisuals[0];
		Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
		movePlatformWidget.Transform.localScale = widgetVisualData.Scale;
		Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
			.BuildNew();
		Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
		if (texture != null)
		{
			material.mainTexture = texture;
		}
		movePlatformWidget.MeshRenderer.material = material;
		movePlatformWidget.MeshFilter.mesh = mesh;
		movePlatformWidget.Platform = platform;
		movePlatformWidget.AddCollider();
		movePlatformWidget.transform.localScale = widgetVisualData.Scale;
		movePlatformWidget.transform.localEulerAngles = widgetVisualData.RotationEuler;
		return movePlatformWidget;
	}
}
