using Setting;
using UnityEngine;

public class CreateChairSlotWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetChairSlot = Settings.Get<Widgets>().WidgetChairSlot;
		if (player.ItemInPlacement == null || WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetChairSlot.GUID) != null)
		{
			return;
		}
		ItemObjectRoot item = player.ItemInPlacement.Item;
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			foreach (ItemObjectChairSlot itemChairSlot in currentPlayerHouseholdLot.ItemChairSlots)
			{
				if (!(itemChairSlot == null) && itemChairSlot.isActiveAndEnabled && itemChairSlot.Item.Root.isActiveAndEnabled && buildModeCatalogTags.CompareTagsToTags(itemChairSlot.ChairTags.ToArray(), itemByGUID.Tag) && (itemChairSlot.ItemInSlotInstanceID == -1 || itemChairSlot.ItemInSlotInstanceID == item.InstanceID) && !(itemChairSlot.Item.Root == item))
				{
					CreateWidget(itemChairSlot, widgetChairSlot);
				}
			}
		}
	}

	public WidgetVisual CreateWidget(ItemObjectChairSlot slot, WidgetProfile widgetSettings)
	{
		WidgetVisualData widgetVisualData = widgetSettings.WidgetVisuals[0];
		Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
		ChairSlotWidget chairSlotWidget = WidgetManager.Instance.CreateWidget<ChairSlotWidget>(0, widgetSettings.GUID, $"Widget_{slot.name}_{slot.Item.Root.InstanceID}");
		chairSlotWidget.Slot = slot;
		Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(new Color(widgetVisualData.Color.r, widgetVisualData.Color.g, widgetVisualData.Color.b, 0.75f))
			.BuildNew();
		Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
		if (texture != null)
		{
			material.mainTexture = texture;
		}
		chairSlotWidget.MeshRenderer.material = material;
		chairSlotWidget.MeshFilter.mesh = mesh;
		chairSlotWidget.gameObject.layer = HybridReferences.Instance.LayerResizeWidget;
		chairSlotWidget.Transform = slot.transform;
		chairSlotWidget.transform.rotation = slot.transform.rotation;
		chairSlotWidget.transform.position = slot.transform.position + slot.transform.rotation * widgetVisualData.Offset;
		_ = slot.CubeTransform.FinalSize;
		chairSlotWidget.transform.localScale = slot.CubeTransform.FinalSize;
		return chairSlotWidget;
	}
}
