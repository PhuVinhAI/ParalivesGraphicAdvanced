using Setting;
using UnityEngine;

public class CreateItemRotationWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State == GameStates.Photo || player.ItemSelected == null || player.ItemSelected.IsWallItem)
		{
			return;
		}
		WidgetProfile widgetRotate = Settings.Get<Widgets>().WidgetRotate;
		if (widgetRotate.IsVisible && WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetRotate.GUID) == null)
		{
			WidgetVisualData widgetVisualData = widgetRotate.WidgetVisuals[0];
			ItemRotationWidget itemRotationWidget = WidgetManager.Instance.CreateWidget<ItemRotationWidget>(player.PlayerIndex, widgetRotate.GUID, "ItemRotationWidget");
			Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
			Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
				.BuildNew();
			Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
			if (texture != null)
			{
				material.mainTexture = texture;
			}
			if (itemRotationWidget.MeshRenderer.material != null)
			{
				Object.DestroyImmediate(itemRotationWidget.MeshRenderer.material);
			}
			itemRotationWidget.CurrentItem = player.ItemSelected;
			itemRotationWidget.MeshFilter.mesh = mesh;
			itemRotationWidget.MeshRenderer.material = material;
			itemRotationWidget.AddCollider();
		}
	}
}
