using Setting;
using UnityEngine;

public class CreatePlacementSlotWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetPlacementSlot = Settings.Get<Widgets>().WidgetPlacementSlot;
		if (player.ItemInPlacement == null || WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetPlacementSlot.GUID) != null)
		{
			return;
		}
		ItemObjectRoot item = player.ItemInPlacement.Item;
		if (!item.ItemCanStackOnOther)
		{
			return;
		}
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			foreach (ItemObjectPlacementSlot itemPlacementSlot in currentPlayerHouseholdLot.ItemPlacementSlots)
			{
				if (!(itemPlacementSlot == null) && itemPlacementSlot.isActiveAndEnabled && !(itemPlacementSlot.CubeTransform == null) && !itemPlacementSlot.PlacementSlotForAnimation && (itemPlacementSlot.ItemOnInstanceID == -1 || itemPlacementSlot.ItemOnInstanceID == item.InstanceID) && itemPlacementSlot.CompareValidTags(itemByGUID.Tag))
				{
					CreateWidget(itemPlacementSlot, widgetPlacementSlot);
				}
			}
		}
	}

	public WidgetVisual CreateWidget(ItemObjectPlacementSlot slot, WidgetProfile widgetSettings)
	{
		WidgetVisualData widgetVisualData = widgetSettings.WidgetVisuals[0];
		Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
		PlacementSlotWidget placementSlotWidget = WidgetManager.Instance.CreateWidget<PlacementSlotWidget>(0, widgetSettings.GUID, $"Widget_{slot.name}_{slot.Item.Root.InstanceID}");
		placementSlotWidget.Slot = slot;
		Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(new Color(widgetVisualData.Color.r, widgetVisualData.Color.g, widgetVisualData.Color.b, 0.75f))
			.BuildNew();
		Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
		if (texture != null)
		{
			material.mainTexture = texture;
		}
		placementSlotWidget.MeshRenderer.material = material;
		placementSlotWidget.MeshFilter.mesh = mesh;
		placementSlotWidget.gameObject.layer = HybridReferences.Instance.LayerResizeWidget;
		placementSlotWidget.Transform = slot.transform;
		placementSlotWidget.transform.rotation = slot.transform.rotation;
		placementSlotWidget.transform.position = slot.transform.position + slot.transform.rotation * widgetVisualData.Offset;
		_ = slot.CubeTransform.FinalSize;
		placementSlotWidget.transform.localScale = slot.CubeTransform.FinalSize;
		return placementSlotWidget;
	}
}
