using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdatePrefabEditorSelectionWidget : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.PrefabEditor || ItemManager.Instance.ItemInEdition == null)
		{
			return;
		}
		bool flag = false;
		if (player.State == GameStates.PrefabEditor && ItemManager.Instance.ItemInEdition != null)
		{
			flag = true;
		}
		WidgetProfile widgetPrefabSelectedRoot = Settings.Get<Widgets>().WidgetPrefabSelectedRoot;
		WidgetProfile widgetPrefabSelected = Settings.Get<Widgets>().WidgetPrefabSelected;
		WidgetProfile widgetMovementRotationScale = Settings.Get<Widgets>().WidgetMovementRotationScale;
		List<WidgetVisual> widgets = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetPrefabSelectedRoot.GUID);
		List<WidgetVisual> widgets2 = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetPrefabSelected.GUID);
		MovementRotationScaleWidget movementRotationScaleWidget = (MovementRotationScaleWidget)WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetMovementRotationScale.GUID);
		WidgetProfile widgetLightIcon = Settings.Get<Widgets>().WidgetLightIcon;
		List<WidgetVisual> widgets3 = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetLightIcon.GUID);
		bool flag2 = widgets != null || widgets2 != null || movementRotationScaleWidget != null;
		if (!flag)
		{
			if (flag2)
			{
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetPrefabSelectedRoot.GUID);
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetPrefabSelected.GUID);
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetLightIcon.GUID);
			}
			return;
		}
		float num = 0.005f;
		float num2 = 1f;
		Vector3[] array = new Vector3[12]
		{
			new Vector3(num, num, num2),
			new Vector3(num, num, num2),
			new Vector3(num, num, num2),
			new Vector3(num, num, num2),
			new Vector3(num2, num, num),
			new Vector3(num2, num, num),
			new Vector3(num2, num, num),
			new Vector3(num2, num, num),
			new Vector3(num, num2, num),
			new Vector3(num, num2, num),
			new Vector3(num, num2, num),
			new Vector3(num, num2, num)
		};
		if (!flag2)
		{
			for (int i = 0; i < 12; i++)
			{
				if (widgetPrefabSelectedRoot.IsVisible)
				{
					WidgetVisualData widgetVisualData = widgetPrefabSelectedRoot.WidgetVisuals[0];
					WidgetVisual widgetVisual = WidgetManager.Instance.CreateWidget(player.PlayerIndex, widgetPrefabSelectedRoot.GUID, "parentSelectedWidget" + i);
					widgetVisual.MeshFilter.mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
					widgetVisual.MeshRenderer.material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(widgetVisualData.Color)
						.BuildNew();
				}
				if (widgetPrefabSelected.IsVisible)
				{
					WidgetVisualData widgetVisualData2 = widgetPrefabSelected.WidgetVisuals[0];
					WidgetVisual widgetVisual2 = WidgetManager.Instance.CreateWidget(player.PlayerIndex, widgetPrefabSelected.GUID, "SelectedWidget" + i);
					widgetVisual2.MeshFilter.mesh = AssetManager.Instance.GetMesh(widgetVisualData2.MeshGUID);
					widgetVisual2.MeshRenderer.material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData2.ShaderDefiner).WithColor(widgetVisualData2.Color)
						.BuildNew();
					widgetVisual2.MeshRenderer.material.renderQueue = 3001;
				}
			}
		}
		if (ItemManager.Instance.ItemInEdition.TryGetComponent<ItemCubeTransform>(out var component))
		{
			if (movementRotationScaleWidget != null && movementRotationScaleWidget.CubeTransform != component)
			{
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetMovementRotationScale.GUID);
				SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
				{
					PlayerIndex = player.PlayerIndex,
					OnItemCubeTransform = component
				});
			}
			else if (movementRotationScaleWidget == null)
			{
				SystemManager.Instance.RegisterMessage(new MessageSetMovementRotationScaleWidgetTarget
				{
					PlayerIndex = player.PlayerIndex,
					OnItemCubeTransform = component
				});
			}
		}
		List<WidgetVisual> widgets4 = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetPrefabSelectedRoot.GUID);
		List<WidgetVisual> widgets5 = WidgetManager.Instance.GetWidgets(player.PlayerIndex, widgetPrefabSelected.GUID);
		ItemObjectRoot itemInEditionRoot = ItemManager.Instance.ItemInEditionRoot;
		GameObject itemInEdition = ItemManager.Instance.ItemInEdition;
		bool flag3 = itemInEdition.transform.parent != null;
		Vector3 vector = (flag3 ? itemInEdition.transform.parent.GetComponent<ItemCubeTransform>().FinalSize : itemInEdition.GetComponent<ItemCubeTransform>().FinalSize);
		Vector3 vector2 = vector / 2f;
		Vector3 vector3 = new Vector3(0f, vector2.y, 0f);
		if (itemInEditionRoot.IsWallItem && !itemInEditionRoot.IsResizable)
		{
			vector3 = new Vector3(0f, 0f, itemInEditionRoot.IsResizable ? 0f : vector2.z);
		}
		else if (itemInEditionRoot.IsCeilingItem)
		{
			vector3 = new Vector3(0f, 0f - vector2.y, 0f);
		}
		Vector3[] array2 = new Vector3[12]
		{
			new Vector3(0f - vector2.x, vector2.y, 0f),
			new Vector3(vector2.x, vector2.y, 0f),
			new Vector3(0f - vector2.x, 0f - vector2.y, 0f),
			new Vector3(vector2.x, 0f - vector2.y, 0f),
			new Vector3(0f, vector2.y, 0f - vector2.z),
			new Vector3(0f, vector2.y, vector2.z),
			new Vector3(0f, 0f - vector2.y, 0f - vector2.z),
			new Vector3(0f, 0f - vector2.y, vector2.z),
			new Vector3(0f - vector2.x, 0f, 0f - vector2.z),
			new Vector3(vector2.x, 0f, 0f - vector2.z),
			new Vector3(0f - vector2.x, 0f, vector2.z),
			new Vector3(vector2.x, 0f, vector2.z)
		};
		Vector3[] array3 = new Vector3[12]
		{
			new Vector3(1f, 1f, vector2.z),
			new Vector3(1f, 1f, vector2.z),
			new Vector3(1f, 1f, vector2.z),
			new Vector3(1f, 1f, vector2.z),
			new Vector3(vector2.x, 1f, 1f),
			new Vector3(vector2.x, 1f, 1f),
			new Vector3(vector2.x, 1f, 1f),
			new Vector3(vector2.x, 1f, 1f),
			new Vector3(1f, vector2.y, 1f),
			new Vector3(1f, vector2.y, 1f),
			new Vector3(1f, vector2.y, 1f),
			new Vector3(1f, vector2.y, 1f)
		};
		if (widgetPrefabSelectedRoot.IsVisible)
		{
			for (int j = 0; j < 12; j++)
			{
				WidgetVisual widgetVisual3 = widgets4[j];
				widgetVisual3.ChangeVisibility(flag3);
				if (flag3)
				{
					widgetVisual3.Transform.position = itemInEdition.transform.parent.position + array2[j] + vector3;
					widgetVisual3.Transform.position -= Vector3.up * (itemInEditionRoot.IsWallItem ? (vector.y / 2f) : 0f);
					widgetVisual3.Transform.localScale = new Vector3(array[j].x * array3[j].x, array[j].y * array3[j].y, array[j].z * array3[j].z);
				}
			}
		}
		vector2 = itemInEdition.GetComponent<ItemCubeTransform>().FinalSize / 2f;
		vector3 = new Vector3(0f, vector2.y, 0f);
		if (itemInEditionRoot.IsWallItem)
		{
			vector3 = new Vector3(0f, 0f, itemInEditionRoot.IsResizable ? 0f : vector2.z);
		}
		else if (itemInEditionRoot.IsCeilingItem)
		{
			vector3 = new Vector3(0f, 0f - vector2.y, 0f);
		}
		array2 = new Vector3[12]
		{
			new Vector3(0f - vector2.x, vector2.y, 0f),
			new Vector3(vector2.x, vector2.y, 0f),
			new Vector3(0f - vector2.x, 0f - vector2.y, 0f),
			new Vector3(vector2.x, 0f - vector2.y, 0f),
			new Vector3(0f, vector2.y, 0f - vector2.z),
			new Vector3(0f, vector2.y, vector2.z),
			new Vector3(0f, 0f - vector2.y, 0f - vector2.z),
			new Vector3(0f, 0f - vector2.y, vector2.z),
			new Vector3(0f - vector2.x, 0f, 0f - vector2.z),
			new Vector3(vector2.x, 0f, 0f - vector2.z),
			new Vector3(0f - vector2.x, 0f, vector2.z),
			new Vector3(vector2.x, 0f, vector2.z)
		};
		array3 = new Vector3[12]
		{
			new Vector3(1f, 1f, vector2.z),
			new Vector3(1f, 1f, vector2.z),
			new Vector3(1f, 1f, vector2.z),
			new Vector3(1f, 1f, vector2.z),
			new Vector3(vector2.x, 1f, 1f),
			new Vector3(vector2.x, 1f, 1f),
			new Vector3(vector2.x, 1f, 1f),
			new Vector3(vector2.x, 1f, 1f),
			new Vector3(1f, vector2.y, 1f),
			new Vector3(1f, vector2.y, 1f),
			new Vector3(1f, vector2.y, 1f),
			new Vector3(1f, vector2.y, 1f)
		};
		if (widgetPrefabSelected.IsVisible)
		{
			for (int k = 0; k < 12; k++)
			{
				WidgetVisual widgetVisual4 = widgets5[k];
				widgetVisual4.Transform.position = itemInEdition.transform.position + vector3;
				widgetVisual4.Transform.localEulerAngles = itemInEdition.transform.localEulerAngles;
				widgetVisual4.Transform.Translate(array2[k]);
				widgetVisual4.Transform.localScale = new Vector3(array[k].x * array3[k].x, array[k].y * array3[k].y, array[k].z * array3[k].z);
			}
		}
		WidgetProfile widgetPointLightRadius = Settings.Get<Widgets>().WidgetPointLightRadius;
		WidgetVisual widget = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetPointLightRadius.GUID);
		WidgetProfile widgetSpotLightRadius = Settings.Get<Widgets>().WidgetSpotLightRadius;
		WidgetVisual widget2 = WidgetManager.Instance.GetWidget(player.PlayerIndex, widgetSpotLightRadius.GUID);
		bool flag4 = widget != null || widget2 != null;
		if (widgets3 == null)
		{
			foreach (ItemObjectLight child in itemInEditionRoot.GetChildren<ItemObjectLight>())
			{
				PrefabEditorIconWidget prefabEditorIconWidget = WidgetManager.Instance.CreateWidget<PrefabEditorIconWidget>(player.PlayerIndex, widgetLightIcon.GUID, "LightIcon_Widget");
				WidgetVisualData visualData = widgetLightIcon.WidgetVisuals[0];
				prefabEditorIconWidget.Parent = child.transform;
				prefabEditorIconWidget.CreateWidgetVisual(visualData, child.Light.color);
			}
		}
		if (itemInEdition.TryGetComponent<ItemObjectLight>(out var component2))
		{
			switch (component2.LightType)
			{
			case LightType.Spot:
				if (!flag4)
				{
					SpotLightRangeWidget spotLightRangeWidget = WidgetManager.Instance.CreateWidget<SpotLightRangeWidget>(player.PlayerIndex, widgetSpotLightRadius.GUID, "SpotLight_RadiusWidget");
					spotLightRangeWidget.Light = component2;
					spotLightRangeWidget.transform.localPosition = component2.transform.position;
					spotLightRangeWidget.transform.forward = component2.transform.forward;
					spotLightRangeWidget.CreateWidgetVisual(widgetSpotLightRadius.WidgetVisuals);
				}
				break;
			case LightType.Point:
				if (!flag4)
				{
					PointLightRangeWidget pointLightRangeWidget = WidgetManager.Instance.CreateWidget<PointLightRangeWidget>(player.PlayerIndex, widgetPointLightRadius.GUID, "PointLight_RadiusWidget");
					pointLightRangeWidget.Light = component2;
					pointLightRangeWidget.transform.localPosition = component2.transform.position;
					pointLightRangeWidget.CreateWidgetVisual(widgetPointLightRadius.WidgetVisuals);
				}
				break;
			}
		}
		else if (flag4)
		{
			if (widget2 != null)
			{
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetSpotLightRadius.GUID);
			}
			if (widget != null)
			{
				WidgetManager.Instance.DestroyWidgets(player.PlayerIndex, widgetPointLightRadius.GUID);
			}
		}
	}
}
