using Setting;
using UnityEngine;

public class CreateItemFootprintWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State == GameStates.Photo || (player.ItemInPlacement == null && player.ItemSelected == null))
		{
			return;
		}
		ItemObjectRoot itemObjectRoot = ((player.ItemSelected == null) ? player.ItemInPlacement.Item : player.ItemSelected);
		WidgetProfile widgetItemFootprint = Settings.Get<Widgets>().WidgetItemFootprint;
		if (widgetItemFootprint.IsVisible && !(WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetItemFootprint.GUID) != null))
		{
			WidgetVisualData widgetVisualData = widgetItemFootprint.WidgetVisuals[0];
			ItemFootprintWidget itemFootprintWidget = WidgetManager.Instance.CreateWidget<ItemFootprintWidget>(player.PlayerIndex, widgetItemFootprint.GUID, "ItemFootprintWidget");
			Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
			Material material = MaterialBuilder.Init().IsUnlit().IsTransparent()
				.WithColor(widgetVisualData.Color)
				.BuildNew();
			if (itemObjectRoot.IsWallItem && itemObjectRoot.CenterToWallThickness)
			{
				material.SetFloat("_AClip", 0.5f);
			}
			else
			{
				material.SetFloat("_AClip", 0f);
			}
			material.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
			itemFootprintWidget.ItemSize = Vector3.one;
			itemFootprintWidget.MeshFilter.mesh = mesh;
			itemFootprintWidget.MeshRenderer.material = material;
			itemFootprintWidget.gameObject.layer = HybridReferences.Instance.LayerResizeWidget;
			WidgetVisualData widgetVisualData2 = widgetItemFootprint.WidgetVisuals[1];
			GameObject gameObject = new GameObject("DirectionArrow");
			GameObject gameObject2 = new GameObject("DirectionArrowVisual");
			Material material2 = MaterialBuilder.Init().IsUnlit().IsTransparent()
				.WithColor(widgetVisualData2.Color)
				.BuildNew();
			material2.mainTexture = AssetManager.Instance.GetTexture(widgetVisualData2.TextureGUID);
			gameObject2.AddComponent<MeshRenderer>().material = material2;
			gameObject2.AddComponent<MeshFilter>().mesh = AssetManager.Instance.GetMesh(widgetVisualData2.MeshGUID);
			gameObject2.gameObject.layer = HybridReferences.Instance.LayerResizeWidget;
			gameObject2.transform.parent = gameObject.transform;
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject.transform.parent = itemFootprintWidget.transform;
			itemFootprintWidget.DirectionArrow = gameObject;
		}
	}
}
