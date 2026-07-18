using Setting;
using UnityEngine;

public class CreateItemMoveWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State == GameStates.Photo || player.ItemSelected == null)
		{
			return;
		}
		WidgetProfile widgetItemMove = Settings.Get<Widgets>().WidgetItemMove;
		if (widgetItemMove.IsVisible && !(WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetItemMove.GUID) != null))
		{
			WidgetVisualData widgetVisualData = widgetItemMove.WidgetVisuals[0];
			ItemMoveWidget itemMoveWidget = WidgetManager.Instance.CreateWidget<ItemMoveWidget>(player.PlayerIndex, widgetItemMove.GUID, "ItemMoveWidget");
			Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
			Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
				.BuildNew();
			Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
			if (texture != null)
			{
				material.mainTexture = texture;
			}
			itemMoveWidget.transform.localScale = widgetVisualData.Scale;
			itemMoveWidget.CurrentItem = player.ItemSelected;
			itemMoveWidget.MeshFilter.mesh = mesh;
			itemMoveWidget.MeshRenderer.material = material;
			itemMoveWidget.AddCollider();
		}
	}
}
