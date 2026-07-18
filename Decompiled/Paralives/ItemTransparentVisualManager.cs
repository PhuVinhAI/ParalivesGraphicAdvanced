using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.Rendering;

public class ItemTransparentVisualManager
{
	private static readonly Lazy<ItemTransparentVisualManager> lazy = new Lazy<ItemTransparentVisualManager>(() => new ItemTransparentVisualManager());

	public bool ShowTransparentItems;

	public List<ItemObjectRoot> TransparentItems = new List<ItemObjectRoot>();

	public Dictionary<int, WidgetVisual> WidgetItemReference = new Dictionary<int, WidgetVisual>();

	public static ItemTransparentVisualManager Instance => lazy.Value;

	public void ToggleShowTransparentItems()
	{
		ShowTransparentItems = !ShowTransparentItems;
		WidgetProfile widgetTransparentCube = Settings.Get<Widgets>().WidgetTransparentCube;
		if (ShowTransparentItems)
		{
			foreach (ItemObjectRoot transparentItem in TransparentItems)
			{
				if (transparentItem != null)
				{
					CreateWidget(0, transparentItem, widgetTransparentCube);
				}
			}
			return;
		}
		WidgetManager.Instance.DestroyWidgets(0, widgetTransparentCube.GUID);
		WidgetItemReference.Clear();
	}

	public WidgetVisual CreateWidget(int playerIndex, ItemObjectRoot item, WidgetProfile widgetSettings)
	{
		WidgetVisualData widgetVisualData = widgetSettings.WidgetVisuals[0];
		Mesh mesh = AssetManager.Instance.GetMesh(widgetVisualData.MeshGUID);
		WidgetVisual widgetVisual = WidgetManager.Instance.CreateWidget<WidgetVisual>(0, widgetSettings.GUID, $"WidgetTransparentCube_{item.name}_{item.InstanceID}");
		Material material = MaterialBuilder.Init().WithShaderDefiner(widgetVisualData.ShaderDefiner).WithColor(new Color(widgetVisualData.Color.r, widgetVisualData.Color.g, widgetVisualData.Color.b, 0.75f))
			.BuildNew();
		Texture2D texture = AssetManager.Instance.GetTexture(widgetVisualData.TextureGUID);
		if (texture != null)
		{
			material.mainTexture = texture;
		}
		widgetVisual.MeshRenderer.material = material;
		widgetVisual.MeshFilter.mesh = mesh;
		widgetVisual.AddCollider();
		widgetVisual.Transform = item.transform;
		widgetVisual.transform.position = item.transform.position;
		widgetVisual.transform.localScale = item.CubeTransform.FinalSize;
		widgetVisual.transform.localEulerAngles = item.transform.eulerAngles;
		WidgetVisualData widgetVisualData2 = widgetSettings.WidgetVisuals[1];
		Mesh mesh2 = AssetManager.Instance.GetMesh(widgetVisualData2.MeshGUID);
		GameObject gameObject = new GameObject("arrow");
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		gameObject.AddComponent<MeshFilter>().mesh = mesh2;
		meshRenderer.material = material;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		gameObject.transform.parent = widgetVisual.transform;
		gameObject.transform.localPosition = widgetVisualData2.Offset;
		gameObject.transform.localEulerAngles = widgetVisualData2.RotationEuler;
		gameObject.transform.localScale = widgetVisualData2.Scale;
		if (!WidgetItemReference.ContainsKey(item.InstanceID))
		{
			WidgetItemReference.Add(item.InstanceID, widgetVisual);
		}
		else
		{
			WidgetItemReference[item.InstanceID] = widgetVisual;
		}
		return widgetVisual;
	}
}
