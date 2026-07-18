using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CreateItemResizeWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetResize = Settings.Get<Widgets>().WidgetResize;
		if (player.ItemSelected == null || WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetResize.GUID) != null || !player.ItemSelected.Item.Root.IsResizable)
		{
			return;
		}
		ItemObjectRoot root = player.ItemSelected.Item.Root;
		ItemCubeTransform cubeTransform = root.CubeTransform;
		WidgetVisualData widgetVisualData = widgetResize.WidgetVisuals[0];
		if (root.IsWallItem)
		{
			widgetVisualData = Settings.Get<Widgets>().WidgetResizeWallItem.WidgetVisuals[0];
		}
		List<Object> children = root.GetChildren<ItemObjectFitToRoomHeight>();
		bool flag = false;
		bool flag2 = false;
		if (children.Count > 0)
		{
			ItemObjectFitToRoomHeight obj = children[0] as ItemObjectFitToRoomHeight;
			flag = obj.XRatio > 0f;
			flag2 = obj.ZRatio > 0f;
		}
		Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
		Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
			.BuildNew();
		Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
		if (texture != null)
		{
			material.mainTexture = texture;
		}
		for (int i = 0; i < 6; i++)
		{
			WidgetSide widgetSide = (WidgetSide)i;
			if ((!flag || (widgetSide != WidgetSide.Left && widgetSide != WidgetSide.Right)) && (!flag2 || (widgetSide != WidgetSide.Back && widgetSide != WidgetSide.Front)) && (root.ResizableAxes.x || (widgetSide != WidgetSide.Left && widgetSide != WidgetSide.Right)) && (root.ResizableAxes.y || (widgetSide != WidgetSide.Up && widgetSide != WidgetSide.Down)) && (root.ResizableAxes.z || (widgetSide != WidgetSide.Back && widgetSide != WidgetSide.Front)) && (!root.HasMaxSize || ((root.MinSizes.x != root.MaxSizes.x || (widgetSide != WidgetSide.Left && widgetSide != WidgetSide.Right)) && (root.MinSizes.y != root.MaxSizes.y || (widgetSide != WidgetSide.Up && widgetSide != WidgetSide.Down)) && (root.MinSizes.z != root.MaxSizes.z || (widgetSide != WidgetSide.Back && widgetSide != WidgetSide.Front)))) && (widgetSide != WidgetSide.Down || (cubeTransform.Pivot.y != 0f && (root.IsWallItem || root.IsCeilingItem))) && (widgetSide != WidgetSide.Up || (cubeTransform.Pivot.y != 1f && !root.IsCeilingItem)) && (widgetSide != WidgetSide.Left || cubeTransform.Pivot.x != 0f) && (widgetSide != WidgetSide.Right || cubeTransform.Pivot.x != 1f) && (widgetSide != WidgetSide.Front || cubeTransform.Pivot.z != 1f) && (widgetSide != WidgetSide.Back || cubeTransform.Pivot.z != 0f) && (!root.CenterToWallThickness || (widgetSide != WidgetSide.Front && widgetSide != WidgetSide.Back)))
			{
				ItemResizeWidget itemResizeWidget = WidgetManager.Instance.CreateWidget<ItemResizeWidget>(player.PlayerIndex, widgetResize.GUID, "ItemResizeWidget_" + widgetSide);
				itemResizeWidget.Side = widgetSide;
				itemResizeWidget.InstanceID = root.InstanceID;
				itemResizeWidget.MeshRenderer.material = material;
				itemResizeWidget.MeshFilter.mesh = mesh;
				itemResizeWidget.AddCollider();
			}
		}
	}
}
