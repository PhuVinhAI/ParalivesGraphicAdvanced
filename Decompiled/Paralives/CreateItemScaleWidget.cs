using Setting;
using UnityEngine;

public class CreateItemScaleWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetScale = Settings.Get<Widgets>().WidgetScale;
		if (!(player.ItemSelected == null) && !(WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetScale.GUID) != null) && player.ItemSelected.Item.Root.IsScalable)
		{
			ItemObjectRoot root = player.ItemSelected.Item.Root;
			WidgetVisualData widgetVisualData = widgetScale.WidgetVisuals[0];
			if (root.IsWallItem)
			{
				widgetVisualData = Settings.Get<Widgets>().WidgetScaleWallItem.WidgetVisuals[0];
			}
			Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
			Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
				.BuildNew();
			Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
			if (texture != null)
			{
				material.mainTexture = texture;
			}
			ItemScaleWidget itemScaleWidget = WidgetManager.Instance.CreateWidget<ItemScaleWidget>(player.PlayerIndex, widgetScale.GUID, "ItemScaleWidget");
			if (itemScaleWidget.MeshRenderer.material != null)
			{
				Object.Destroy(itemScaleWidget.MeshRenderer.material);
			}
			itemScaleWidget.MeshRenderer.material = material;
			itemScaleWidget.MeshFilter.mesh = mesh;
			itemScaleWidget.AddCollider();
		}
	}
}
