using System;
using UnityEngine;
using UnityEngine.Rendering;

public class MovementRotationScaleWidgetPart : WidgetVisual
{
	private MeshRenderer _renderer;

	private MeshFilter _filter;

	private Color _baseColor;

	private MeshCollider _collider;

	private float _alpha = 1f;

	public Action OnClickCallback;

	public Vector3 VisualOffset;

	public void Init(Color color, MovementRotationScaleWidgetPartType widgetPartType, Mesh mesh, Material material)
	{
		_renderer = base.gameObject.AddComponent<MeshRenderer>();
		_filter = base.gameObject.AddComponent<MeshFilter>();
		_collider = base.gameObject.AddComponent<MeshCollider>();
		_collider.sharedMesh = mesh;
		_baseColor = color;
		if (widgetPartType == MovementRotationScaleWidgetPartType.TranslationPlane)
		{
			_baseColor.a = 0.75f;
			_alpha = 0.75f;
		}
		_filter.mesh = mesh;
		_renderer.material = material;
		_renderer.shadowCastingMode = ShadowCastingMode.Off;
		_renderer.material.color = new Color(color.r, color.g, color.b, _alpha);
	}

	public void Clicked()
	{
		OnClickCallback();
	}
}
