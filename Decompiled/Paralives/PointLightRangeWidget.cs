using System;
using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class PointLightRangeWidget : WidgetVisual
{
	public ItemObjectLight Light;

	public float CurrentRange;

	private GameObject _selectedHandle;

	private Transform _radiusTransform;

	private Transform _handlesTransform;

	private Dictionary<GameObject, WidgetVisualData> _widgetsData;

	public Vector3 StartingPositionOnAxisLine { get; set; }

	public float StartingRange { get; set; }

	public Vector3 PlaneNormal { get; set; }

	public Vector3 PlaneNormalAlternate { get; set; }

	public Vector3 TranslationDirection { get; set; }

	public bool IsChangingRange { get; set; }

	public void CreateWidgetVisual(WidgetVisualData[] widgetVisuals)
	{
		_widgetsData = new Dictionary<GameObject, WidgetVisualData>();
		_radiusTransform = CreatePartTransform("RadiusTransforms");
		_handlesTransform = CreatePartTransform("HandlesTransforms");
		for (int i = 0; i < 6; i++)
		{
			if (i < 3)
			{
				CreateWidgetHandles(widgetVisuals[i], _radiusTransform, isHandle: false);
			}
			CreateWidgetHandles(widgetVisuals[i + 3], _handlesTransform, isHandle: true);
		}
		Transform CreatePartTransform(string name)
		{
			Transform obj = new GameObject(name).transform;
			obj.SetParent(Transform);
			obj.localScale = Vector3.one;
			obj.localEulerAngles = Vector3.zero;
			obj.localPosition = Vector3.zero;
			return obj;
		}
	}

	private void CreateWidgetHandles(WidgetVisualData visualData, Transform parent, bool isHandle)
	{
		string obj = (isHandle ? "Handle_" : "Radius_");
		float3 offset = visualData.Offset;
		GameObject widgetObject = new GameObject(obj + offset.ToString() + "_" + visualData.WidgetAxes);
		widgetObject.layer = LayerMask.NameToLayer("ResizeWidget");
		widgetObject.transform.SetParent(parent);
		widgetObject.transform.localPosition = visualData.Offset;
		widgetObject.transform.localEulerAngles = visualData.RotationEuler;
		Mesh mesh = AssetManager.Instance.GetMesh(visualData.MeshGUID);
		Material material = MaterialBuilder.Init().WithShaderDefiner(visualData.ShaderDefiner).BuildNew();
		material.mainTexture = AssetManager.Instance.GetTexture(visualData.TextureGUID);
		MeshRenderer meshRenderer = widgetObject.AddComponent<MeshRenderer>();
		meshRenderer.material = material;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		widgetObject.AddComponent<MeshFilter>().mesh = mesh;
		if (isHandle)
		{
			meshRenderer.material.color = visualData.Color;
			RaycastTarget raycastTarget = widgetObject.AddComponent<RaycastTarget>();
			LightRadiusWidgetPart lightRadiusWidgetPart = widgetObject.AddComponent<LightRadiusWidgetPart>();
			raycastTarget.ColliderType = ColliderType.Widget;
			raycastTarget.RaycastObject = widgetObject;
			widgetObject.AddComponent<MeshCollider>().sharedMesh = mesh;
			widgetObject.transform.localScale = Vector3.one * (Light.Range * 0.05f);
			widgetObject.transform.localPosition *= Light.Range;
			widgetObject.transform.localPosition -= widgetObject.transform.up * (widgetObject.transform.localScale.x / 2f);
			widgetObject.transform.localPosition += widgetObject.transform.forward * (widgetObject.transform.localScale.x / 2f);
			_widgetsData.Add(widgetObject, visualData);
			bool isNegative = visualData.Offset.x < 0f || visualData.Offset.y < 0f || visualData.Offset.z < 0f;
			lightRadiusWidgetPart.OnClickCallback = (Action)Delegate.Combine(lightRadiusWidgetPart.OnClickCallback, (Action)delegate
			{
				StartChangeRange(widgetObject.transform, visualData.WidgetAxes, isNegative);
			});
		}
		else
		{
			meshRenderer.material.color = Light.Light.color;
			widgetObject.transform.localScale = Vector3.one * (Light.Range * 2f - Light.Range * 2f * 0.06f);
		}
	}

	public void UpdateVisual()
	{
		foreach (Transform item in _radiusTransform)
		{
			item.transform.localScale = Vector3.one * (Light.Range * 2f - Light.Range * 2f * 0.06f);
		}
		foreach (Transform item2 in _handlesTransform)
		{
			if (_widgetsData.ContainsKey(item2.gameObject))
			{
				WidgetVisualData widgetVisualData = _widgetsData[item2.gameObject];
				Vector3 localScale = Vector3.one * (Light.Range * 0.05f);
				item2.transform.localScale = localScale;
				item2.transform.localPosition = widgetVisualData.Offset * Light.Range;
				item2.transform.localPosition -= item2.transform.up * (localScale.x / 2f);
			}
		}
	}

	public void ResetSelected()
	{
		if (!(_selectedHandle == null) && _widgetsData.ContainsKey(_selectedHandle))
		{
			WidgetVisualData widgetVisualData = _widgetsData[_selectedHandle];
			_selectedHandle.GetComponent<MeshRenderer>().material.color = widgetVisualData.Color;
			_selectedHandle = null;
		}
	}

	private void StartChangeRange(Transform handle, WidgetAxes axis, bool isNegative)
	{
		IsChangingRange = true;
		if (axis == WidgetAxes.XAxis)
		{
			PlaneNormal = (isNegative ? base.transform.up : base.transform.up);
			PlaneNormalAlternate = (isNegative ? (-base.transform.forward) : base.transform.forward);
		}
		if (axis == WidgetAxes.YAxis)
		{
			PlaneNormal = (isNegative ? (-base.transform.right) : base.transform.right);
			PlaneNormalAlternate = (isNegative ? (-base.transform.forward) : base.transform.forward);
		}
		if (axis == WidgetAxes.ZAxis)
		{
			PlaneNormal = (isNegative ? (-base.transform.up) : base.transform.up);
			PlaneNormalAlternate = (isNegative ? (-base.transform.right) : base.transform.right);
		}
		if (axis == WidgetAxes.XAxis)
		{
			TranslationDirection = (isNegative ? (-base.transform.right) : base.transform.right);
		}
		if (axis == WidgetAxes.YAxis)
		{
			TranslationDirection = (isNegative ? (-base.transform.up) : base.transform.up);
		}
		if (axis == WidgetAxes.ZAxis)
		{
			TranslationDirection = (isNegative ? (-base.transform.forward) : base.transform.forward);
		}
		StartingPositionOnAxisLine = Vector3.zero;
		StartingRange = Light.Range;
		_selectedHandle = handle.gameObject;
		handle.GetComponent<MeshRenderer>().material.color = Color.red;
	}
}
