using System;
using UnityEngine;

namespace TriLibCore.Extensions;

public static class CameraExtensions
{
	public static void FitToBounds(this Camera camera, GameObject gameObject, float distance)
	{
		Bounds bounds = gameObject.CalculateBounds();
		camera.FitToBounds(bounds, distance);
	}

	public static void FitToBounds(this Camera camera, Bounds bounds, float distance)
	{
		float num = bounds.extents.magnitude / (2f * Mathf.Tan(0.5f * camera.fieldOfView * ((float)Math.PI / 180f))) * distance;
		if (!float.IsNaN(num))
		{
			camera.transform.position = new Vector3(bounds.center.x, bounds.center.y, bounds.center.z + num);
			camera.transform.LookAt(bounds.center);
		}
	}
}
