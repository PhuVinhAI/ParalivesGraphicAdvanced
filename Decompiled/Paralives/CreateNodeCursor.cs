using Setting;
using UnityEngine;

public class CreateNodeCursor : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.PlayerActionsAreAllowed && player.State == GameStates.PlaceSegment && !player.CatalogueOpened)
		{
			WidgetProfile widgetNodeCursor = Settings.Get<Widgets>().WidgetNodeCursor;
			if (!(WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetNodeCursor.GUID) != null))
			{
				WidgetVisualData widgetVisualData = widgetNodeCursor.WidgetVisuals[0];
				Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
				Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
					.BuildNew();
				material.color = widgetVisualData.Color;
				WidgetVisual widgetVisual = WidgetManager.Instance.CreateWidget(player.PlayerIndex, widgetNodeCursor.GUID, "NodeCursor");
				widgetVisual.transform.localScale = widgetVisualData.Scale;
				widgetVisual.MeshRenderer.material = material;
				widgetVisual.MeshFilter.mesh = mesh;
				player.NodeCursor = new NodeCursorData();
				BuildModeRefreshManager.IsSnappabilityRefreshed = false;
			}
		}
	}
}
