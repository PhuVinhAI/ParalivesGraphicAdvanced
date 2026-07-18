using System;
using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class SpotLightRangeWidget : WidgetVisual
{
	public ItemObjectLight Light;

	public float CurrentRange;

	public float CurrentAngle;

	private GameObject _selectedHandle;

	private Transform _radiusTransform;

	private Transform _handlesTransform;

	private Transform _cylindersTransform;

	private Dictionary<GameObject, (WidgetVisualData data, bool isAngle)> _widgetsData;

	public Vector3 StartingPositionOnAxisLine { get; set; }

	public float StartingRange { get; set; }

	public float StartingAngle { get; set; }

	public Vector3 PlaneNormal { get; set; }

	public Vector3 PlaneNormalAlternate { get; set; }

	public Vector3 TranslationDirection { get; set; }

	public bool IsChangingRange { get; set; }

	public bool IsChangingAngle { get; set; }

	public Transform CenterWidget { get; set; }

	public void CreateWidgetVisual(WidgetVisualData[] widgetVisuals)
	{
		_widgetsData = new Dictionary<GameObject, (WidgetVisualData, bool)>();
		_radiusTransform = CreatePartTransform("RadiusTransforms");
		_handlesTransform = CreatePartTransform("HandlesTransforms");
		_cylindersTransform = CreatePartTransform("CylindersTransforms");
		CreateWidgetHandles(widgetVisuals[0], _radiusTransform, isHandle: false, isAngle: false);
		CreateWidgetHandles(widgetVisuals[2], _handlesTransform, isHandle: true, isAngle: true);
		CreateWidgetHandles(widgetVisuals[3], _handlesTransform, isHandle: true, isAngle: true);
		CreateWidgetHandles(widgetVisuals[4], _handlesTransform, isHandle: true, isAngle: false);
		CreateWidgetHandles(widgetVisuals[5], _cylindersTransform, isHandle: false, isAngle: true);
		CreateWidgetHandles(widgetVisuals[6], _cylindersTransform, isHandle: false, isAngle: true);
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

	private void CreateWidgetHandles(WidgetVisualData visualData, Transform parent, bool isHandle, bool isAngle)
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
		widgetObject.AddComponent<MeshCollider>().sharedMesh = mesh;
		if (isHandle)
		{
			meshRenderer.material.color = visualData.Color;
			RaycastTarget raycastTarget = widgetObject.gameObject.AddComponent<RaycastTarget>();
			LightRadiusWidgetPart lightRadiusWidgetPart = widgetObject.gameObject.AddComponent<LightRadiusWidgetPart>();
			raycastTarget.ColliderType = ColliderType.Widget;
			raycastTarget.RaycastObject = widgetObject.gameObject;
			if (isAngle)
			{
				float num = Light.Range * Mathf.Sin((float)Math.PI / 180f * (Light.Angle / 2f));
				widgetObject.transform.localScale = Vector3.one * (num * 0.1f);
				widgetObject.transform.localPosition = new Vector3(visualData.Offset.x * num, (0f - widgetObject.transform.localScale.x) * 0.5f, Light.Range);
				lightRadiusWidgetPart.OnClickCallback = (Action)Delegate.Combine(lightRadiusWidgetPart.OnClickCallback, (Action)delegate
				{
					StartChangeAngle(widgetObject.transform, visualData.WidgetAxes, widgetObject.transform.position.z < 0f);
				});
			}
			else
			{
				widgetObject.transform.localScale = Vector3.one * 0.1f;
				widgetObject.transform.localPosition = new Vector3(0f, 0.05f, Light.Range);
				lightRadiusWidgetPart.OnClickCallback = (Action)Delegate.Combine(lightRadiusWidgetPart.OnClickCallback, (Action)delegate
				{
					StartChangeRange(widgetObject.transform, visualData.WidgetAxes, isNegative: true);
				});
				CenterWidget = widgetObject.transform;
			}
		}
		else
		{
			meshRenderer.material.color = Light.Light.color;
			if (isAngle)
			{
				float num2 = Light.Range * Mathf.Sin((float)Math.PI / 180f * (Light.Light.innerSpotAngle / 2f)) * 2f;
				widgetObject.transform.localScale = Vector3.one * (num2 - num2 * 0.06f);
				widgetObject.transform.localPosition = new Vector3(widgetObject.transform.localPosition.x, widgetObject.transform.localPosition.y, Light.Range * Mathf.Cos((float)Math.PI / 180f * Light.Light.innerSpotAngle / 2f));
			}
			else
			{
				float num3 = Light.Range * Mathf.Sin((float)Math.PI / 180f * (Light.Angle / 2f)) * 2f;
				widgetObject.transform.localScale = Vector3.one * (num3 - num3 * 0.06f);
				widgetObject.transform.localPosition = new Vector3(widgetObject.transform.localPosition.x, widgetObject.transform.localPosition.y, Light.Range);
			}
		}
		_widgetsData.Add(widgetObject, (visualData, isAngle));
	}

	public void UpdateVisual()
	{
		foreach (Transform item in _radiusTransform)
		{
			if (!_widgetsData.ContainsKey(item.gameObject))
			{
				continue;
			}
			if (_widgetsData[item.gameObject].isAngle)
			{
				float num = Light.Range * Mathf.Sin((float)Math.PI / 180f * (Light.Light.innerSpotAngle / 2f)) * 2f;
				item.transform.localScale = Vector3.one * (num - num * 0.06f);
				item.transform.localPosition = new Vector3(item.transform.localPosition.x, item.transform.localPosition.y, Light.Range * Mathf.Cos((float)Math.PI / 180f * Light.Light.innerSpotAngle / 2f));
				continue;
			}
			float num2 = Light.Angle;
			if (num2 >= 180f)
			{
				num2 = 179f;
			}
			float num3 = Light.Range * Mathf.Sin((float)Math.PI / 180f * (num2 / 2f)) * 2f;
			item.transform.localScale = Vector3.one * (num3 - num3 * 0.06f);
			item.transform.localPosition = new Vector3(item.transform.localPosition.x, item.transform.localPosition.y, Light.Range);
		}
		foreach (Transform item2 in _handlesTransform)
		{
			if (_widgetsData.ContainsKey(item2.gameObject))
			{
				(WidgetVisualData, bool) tuple = _widgetsData[item2.gameObject];
				if (tuple.Item2)
				{
					float num4 = Light.Range * Mathf.Sin((float)Math.PI / 180f * (Light.Angle / 2f));
					item2.transform.localScale = Vector3.one * (num4 * 0.05f);
					item2.transform.localPosition = new Vector3(tuple.Item1.Offset.x * num4, (0f - item2.transform.localScale.x) * 0.5f, Light.Range);
				}
				else
				{
					item2.transform.localScale = Vector3.one * (Light.Range * 0.05f);
					item2.transform.localPosition = new Vector3(0f, -0.05f, Light.Range);
				}
			}
		}
		foreach (Transform item3 in _cylindersTransform)
		{
			if (_widgetsData.ContainsKey(item3.gameObject))
			{
				(WidgetVisualData data, bool isAngle) tuple2 = _widgetsData[item3.gameObject];
				float num5 = Light.Range * Mathf.Sin((float)Math.PI / 180f * (Light.Angle / 2f)) * 2f;
				item3.localPosition = Vector3.zero;
				Transform child = _handlesTransform.GetChild(0);
				if (tuple2.data.Offset.x > 0f)
				{
					child = _handlesTransform.GetChild(1);
				}
				item3.LookAt(child.transform);
				item3.localEulerAngles = new Vector3(0f, item3.localEulerAngles.y, item3.localEulerAngles.z);
				item3.localScale = new Vector3(num5, num5, 2f * Mathf.Sqrt(Mathf.Pow(Light.Range, 2f) + Mathf.Pow(num5 / 2f, 2f)));
			}
		}
	}

	public void ResetSelected()
	{
		if (!(_selectedHandle == null) && _widgetsData.ContainsKey(_selectedHandle))
		{
			(WidgetVisualData, bool) tuple = _widgetsData[_selectedHandle];
			_selectedHandle.GetComponent<MeshRenderer>().material.color = tuple.Item1.Color;
			_selectedHandle = null;
		}
	}

	private void StartChangeRange(Transform handle, WidgetAxes axis, bool isNegative)
	{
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
		IsChangingRange = true;
		StartingPositionOnAxisLine = Vector3.zero;
		StartingRange = Light.Range;
		_selectedHandle = handle.gameObject;
		handle.GetComponent<MeshRenderer>().material.color = Color.red;
	}

	private void StartChangeAngle(Transform handle, WidgetAxes axis, bool isNegative)
	{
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
		IsChangingAngle = true;
		StartingPositionOnAxisLine = Vector3.zero;
		StartingAngle = Light.Angle;
		_selectedHandle = handle.gameObject;
		handle.GetComponent<MeshRenderer>().material.color = Color.red;
	}
}
