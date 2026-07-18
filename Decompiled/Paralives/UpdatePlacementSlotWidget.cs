using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdatePlacementSlotWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		WidgetProfile widgetPlacementSlot = Settings.Get<Widgets>().WidgetPlacementSlot;
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetPlacementSlot.GUID);
		if (widgets == null)
		{
			return;
		}
		bool flag = false;
		foreach (PlacementSlotWidget item in widgets)
		{
			if (player.ItemInPlacement == null)
			{
				flag = true;
				Object.Destroy(item.MeshRenderer.material);
				break;
			}
			bool flag2 = item.Slot.Item.Root.Layer <= player.GetLotLayer(item.Slot.Item.Root.LotPlacedOnGUID);
			bool flag3 = item.Slot.ItemOnInstanceID != -1 && item.Slot.ItemOnInstanceID != player.ItemInPlacement.Item.InstanceID;
			item.gameObject.SetActive(!InputManager.Alt && flag2 && !flag3);
			if (!(InputManager.Alt || !flag2 || flag3))
			{
				WidgetVisualData widgetVisualData = widgetPlacementSlot.WidgetVisuals[0];
				float num = 0f;
				Texture2D texture2D = null;
				if (item.Slot.ItemOnInstanceID == player.ItemInPlacement.Item.InstanceID)
				{
					num = 1f;
				}
				else
				{
					texture2D = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
					num = 0.8f;
				}
				Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(new Color(widgetVisualData.Color.r, widgetVisualData.Color.g, widgetVisualData.Color.b, num))
					.BuildNew();
				item.MeshRenderer.material = material;
				if (texture2D != null)
				{
					material.mainTexture = texture2D;
				}
			}
		}
		if (flag)
		{
			WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetPlacementSlot.GUID);
		}
	}
}
