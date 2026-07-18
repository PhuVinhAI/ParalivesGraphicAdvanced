using UnityEngine;

namespace TriLibCore.Interfaces;

public interface ICamera : IModel, IObject
{
	float AspectRatio { get; set; }

	bool Ortographic { get; set; }

	float OrtographicSize { get; set; }

	float FieldOfView { get; set; }

	float NearClipPlane { get; set; }

	float FarClipPlane { get; set; }

	float FocalLength { get; set; }

	Vector2 SensorSize { get; set; }

	Vector2 LensShift { get; set; }

	Camera.GateFitMode GateFitMode { get; set; }
}
