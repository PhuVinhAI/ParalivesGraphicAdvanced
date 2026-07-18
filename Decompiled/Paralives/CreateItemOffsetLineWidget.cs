using Setting;
using UnityEngine;

public class CreateItemOffsetLineWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ItemInPlacement != null)
		{
			WidgetProfile widgetOffsetLineExtension = Settings.Get<Widgets>().WidgetOffsetLineExtension;
			if (widgetOffsetLineExtension.IsVisible && WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetOffsetLineExtension.GUID) == null)
			{
				WidgetVisual widgetVisual = WidgetManager.Instance.CreateWidget(player.PlayerIndex, widgetOffsetLineExtension.GUID, "OffsetLineWidget");
				WidgetVisualData widgetVisualData = widgetOffsetLineExtension.WidgetVisuals[0];
				Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
				Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
					.BuildNew();
				material.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
				material.color = widgetVisualData.Color;
				widgetVisual.MeshFilter.mesh = mesh;
				widgetVisual.MeshRenderer.material = material;
			}
		}
	}
}
