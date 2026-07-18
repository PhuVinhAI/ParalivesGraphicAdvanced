using Setting;
using UnityEngine;

public class CreateNodeCursorExtensionLines : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetNodeCursorExtensionLine = Settings.Get<Widgets>().WidgetNodeCursorExtensionLine;
		WidgetVisualData widgetVisualData = widgetNodeCursorExtensionLine.WidgetVisuals[0];
		if (WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetNodeCursorExtensionLine.GUID) == null)
		{
			Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
			Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
				.BuildNew();
			material.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
			material.color = widgetVisualData.Color;
			for (int i = 0; i < 2; i++)
			{
				WidgetVisual widgetVisual = WidgetManager.Instance.CreateWidget(player.PlayerIndex, widgetNodeCursorExtensionLine.GUID, "NodeCursorExtensionLine_" + i);
				widgetVisual.Transform.rotation = Quaternion.identity;
				widgetVisual.Transform.localScale = Vector3.zero;
				widgetVisual.MeshRenderer.material = material;
				widgetVisual.MeshFilter.mesh = mesh;
			}
		}
	}
}
