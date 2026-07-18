using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdatePrefabEditorIconWidgets : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (ItemManager.Instance.ItemInEditionRoot == null)
		{
			return;
		}
		WidgetProfile widgetLightIcon = Settings.Get<Widgets>().WidgetLightIcon;
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetLightIcon.GUID);
		if (widgets == null)
		{
			return;
		}
		for (int i = 0; i < widgets.Count; i++)
		{
			PrefabEditorIconWidget prefabEditorIconWidget = (PrefabEditorIconWidget)widgets[i];
			if (prefabEditorIconWidget.Parent == null)
			{
				WidgetManager.Instance.DestroyWidget(player.PlayerIndex, widgetLightIcon.GUID, i);
				WidgetManager.Instance.CleanWidgetArray(player.PlayerIndex, widgetLightIcon.GUID);
				continue;
			}
			prefabEditorIconWidget.transform.forward = Camera.main.transform.forward;
			prefabEditorIconWidget.transform.position = prefabEditorIconWidget.Parent.position;
			if (prefabEditorIconWidget.Parent.TryGetComponent<ItemObjectLight>(out var component))
			{
				prefabEditorIconWidget.MeshRenderer.material.color = component.Light.color;
			}
		}
	}
}
