using Setting;
using UnityEngine;

public class CreateVisualNodeCircle : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetNodeCircle = Settings.Get<Widgets>().WidgetNodeCircle;
		if (player.State != GameStates.PlaceSegment || player.CatalogueOpened || !widgetNodeCircle.IsVisible)
		{
			return;
		}
		_ = Settings.Get<NodeSegment>().VisualNodeTransparentDistance;
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, Settings.Get<Widgets>().WidgetNodeCursor.GUID);
		if (!(widget == null))
		{
			_ = widget.Transform.localPosition;
			if (WidgetManager.Instance.GetWidgets(player.PlayerIndex, Settings.Get<Widgets>().WidgetNodeCircle.GUID) == null)
			{
				CreateWidget(-1, player.PlayerIndex, null, null);
			}
		}
	}

	private VisualNodeCircleWidget CreateWidget(int layer, int playerIndex, Transform parent, NodeObject node)
	{
		WidgetProfile widgetNodeCircle = Settings.Get<Widgets>().WidgetNodeCircle;
		WidgetVisualData widgetVisualData = widgetNodeCircle.WidgetVisuals[0];
		Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
		Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
			.BuildNew();
		VisualNodeCircleWidget visualNodeCircleWidget = WidgetManager.Instance.CreateWidget<VisualNodeCircleWidget>(playerIndex, widgetNodeCircle.GUID);
		visualNodeCircleWidget.Layer = layer;
		visualNodeCircleWidget.Node = node;
		visualNodeCircleWidget.Transform.SetParent(parent);
		visualNodeCircleWidget.Transform.localPosition = new Vector3(0f, 0.11f, 0f);
		visualNodeCircleWidget.Transform.rotation = Quaternion.Euler(widgetVisualData.RotationEuler);
		visualNodeCircleWidget.Transform.localScale = widgetVisualData.Scale;
		visualNodeCircleWidget.MeshRenderer.material = material;
		visualNodeCircleWidget.MeshFilter.mesh = mesh;
		return visualNodeCircleWidget;
	}
}
