using System;
using TriLibCore.Extensions;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXCamera : FBXModel, ICamera, IModel, IObject
{
	public enum EAspectRatioMode
	{
		eWindowSize,
		eFixedRatio,
		eFixedResolution,
		eFixedWidth,
		eFixedHeight
	}

	public enum EApertureMode
	{
		eHorizAndVert,
		eHorizontal,
		eVertical,
		eFocalLength
	}

	public enum EApertureFormat
	{
		eCustomAperture,
		e16mmTheatrical,
		eSuper16mm,
		e35mmAcademy,
		e35mmTVProjection,
		e35mmFullAperture,
		e35mm185Projection,
		e35mmAnamorphic,
		e70mmProjection,
		eVistaVision,
		eDynaVision,
		eIMAX
	}

	public enum EGateFit
	{
		eFitNone,
		eFitVertical,
		eFitHorizontal,
		eFitFill,
		eFitOverscan,
		eFitStretch
	}

	public enum EProjectionType
	{
		ePerspective,
		eOrthogonal
	}

	public Vector3 UpVector;

	public EAspectRatioMode AspectRatioMode;

	public Vector3 InterestPosition;

	public Vector3 Position;

	public float AspectWidth;

	public float AspectHeight;

	public float FieldOfViewX;

	public float FieldOfViewY = 60f;

	public EApertureMode ApertureMode;

	public bool ViewCameraToLookAt;

	public float Roll;

	public float PixelAspectRatio = 1f;

	public float FieldOfViewDefault;

	public Color BackgroundColor;

	public Rect ViewportRect;

	public Camera.FieldOfViewAxis FieldOfViewAxis;

	public FBXModel LookAtProperty;

	public float AspectRatio { get; set; } = 1.333333f;

	public bool Ortographic { get; set; }

	public float OrtographicSize { get; set; } = 1f;

	public float FieldOfView { get; set; }

	public float NearClipPlane { get; set; } = 100f;

	public float FarClipPlane { get; set; } = 40000f;

	public float FocalLength { get; set; }

	public Vector2 SensorSize { get; set; }

	public Vector2 LensShift { get; set; }

	public Camera.GateFitMode GateFitMode { get; set; }

	public FBXCamera(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.Camera;
	}

	public void Setup()
	{
		Matrix4x4 globalMatrix = GetGlobalMatrix();
		Matrix4x4 inverse = globalMatrix.inverse;
		Vector3 value = Position;
		ApplyHandiness(ref value);
		ApplyScale(ref value);
		Vector3 value2 = UpVector;
		ApplyHandiness(ref value2);
		Vector3 value3;
		if (LookAtProperty != null)
		{
			value = globalMatrix.GetMatrixPosition();
			value3 = LookAtProperty.GetGlobalMatrix().GetMatrixPosition();
			value2 = Vector3.up;
		}
		else
		{
			value3 = InterestPosition;
			ApplyHandiness(ref value3);
			ApplyScale(ref value3);
		}
		Vector3 normalized = (value3 - value).normalized;
		Vector3 normalized2 = Vector3.Cross(normalized, value2).normalized;
		value2 = Vector3.Cross(normalized2, normalized).normalized;
		float f = Roll * ((float)Math.PI / 180f);
		value2 = value2 * Mathf.Cos(f) + normalized2 * Mathf.Sin(f);
		Matrix4x4 identity = Matrix4x4.identity;
		if (LookAtProperty == null)
		{
			identity *= Matrix4x4.Rotate(Quaternion.Euler(0f, 90f, 0f));
		}
		identity *= inverse;
		identity *= Matrix4x4.Rotate(Quaternion.LookRotation(normalized, value2));
		base.LocalRotation *= identity.GetMatrixRotation();
		NearClipPlane /= 100f;
		FarClipPlane /= 100f;
		FieldOfView = FieldOfViewY;
		void ApplyHandiness(ref Vector3 reference)
		{
			reference = base.Document.ConvertVector(reference);
		}
		void ApplyScale(ref Vector3 reference)
		{
			reference = base.Document.ScaleVector(reference, useFileScale: true, 1f);
		}
	}
}
