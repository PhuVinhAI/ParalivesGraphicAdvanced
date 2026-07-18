using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class AstronomyManager : MonoBehaviour
{
	[Header("Positions")]
	public Transform Sun;

	public Transform EarthRevolution;

	public Transform EarthSystem;

	public Transform EarthRotation;

	public Transform EarthDistanceFromSun;

	public Transform Planet;

	public Transform PlanetRevolution;

	public Transform PlanetDistanceFromSun;

	public Transform GameWorldPlane;

	public Transform Latitude;

	public Transform Longitude;

	public Transform MoonRevolution;

	public Transform MoonDistanceFromEarth;

	public Transform Moon;

	public static AstronomyManager Instance { get; set; }

	public List<StarVisual> StarVisuals { get; private set; } = new List<StarVisual>();

	private void Awake()
	{
		Instance = this;
	}

	public StarVisual CreateStar(Star starData)
	{
		GameObject gameObject = new GameObject(starData.StarType.ToString());
		StarVisual starVisual = gameObject.AddComponent<StarVisual>();
		starVisual.transform.SetParent(base.transform);
		starVisual.Transform = starVisual.transform;
		starVisual.MeshFilter = gameObject.AddComponent<MeshFilter>();
		starVisual.MeshRenderer = gameObject.AddComponent<MeshRenderer>();
		starVisual.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		starVisual.StarData = starData;
		GameObject gameObject2 = new GameObject("Light");
		starVisual.LightTransform = gameObject2.transform;
		gameObject2.transform.SetParent(starVisual.transform);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localEulerAngles = Vector3.zero;
		starVisual.Light = gameObject2.AddComponent<Light>();
		starVisual.Light.type = LightType.Directional;
		starVisual.Light.cullingMask = starVisual.Light.cullingMask & -32769;
		StarVisuals.Add(starVisual);
		return starVisual;
	}

	public void ClearStars()
	{
		foreach (StarVisual starVisual in StarVisuals)
		{
			Object.Destroy(starVisual.gameObject);
		}
		StarVisuals = new List<StarVisual>();
	}

	public float3 GetStarPosition(double timePassed, StarType starType, float revolutionDistance, float starOrbitDuration, float offsetRevolution, float offsetRotation)
	{
		Astronomy astronomy = Settings.Get<Astronomy>();
		float earthInclination = astronomy.EarthInclination;
		float earthRotationDuration = astronomy.EarthRotationDuration;
		float earthRevolutionDuration = astronomy.EarthRevolutionDuration;
		float earthLatitude = astronomy.EarthLatitude;
		float earthLongitude = astronomy.EarthLongitude;
		Latitude.localEulerAngles = new Vector3(90f - earthLatitude, 0f, 0f);
		Longitude.localEulerAngles = new Vector3(0f, earthLongitude, 0f);
		float num = starOrbitDuration / 360f;
		double num2 = timePassed / (double)earthRevolutionDuration % 1.0;
		ComputeAngles(EarthRevolution, new Vector3(0f, (float)(num2 * 360.0) + astronomy.EarthRevolutionOffset, 0f));
		double num3 = timePassed / (double)earthRotationDuration % 1.0;
		ComputeAngles(EarthRotation, new Vector3(0f, (float)(num3 * 360.0) + astronomy.EarthRotationOffset, 0f));
		Vector3 vector = new Vector3(0f, 0f, earthInclination);
		Quaternion rotation = EarthRotation.rotation;
		EarthRotation.rotation = rotation * Quaternion.Euler(Quaternion.Inverse(rotation) * vector);
		float3 result = float3.zero;
		switch (starType)
		{
		case StarType.Planet:
			PlanetDistanceFromSun.localPosition = new Vector3(revolutionDistance, 0f, 0f);
			ComputeAngles(PlanetRevolution, new Vector3(0f, (float)(timePassed / (double)num % 360.0), 0f));
			result = GameWorldPlane.InverseTransformDirection(Planet.position - GameWorldPlane.position).normalized * astronomy.DistanceScale;
			break;
		case StarType.Sun:
			EarthDistanceFromSun.localPosition = new Vector3(revolutionDistance, 0f, 0f);
			result = GameWorldPlane.InverseTransformDirection(Sun.position - GameWorldPlane.position).normalized * astronomy.DistanceScale;
			break;
		case StarType.Moon:
			MoonDistanceFromEarth.localPosition = new Vector3(revolutionDistance, 0f, 0f);
			ComputeAngles(MoonRevolution, new Vector3(0f, (float)(timePassed / (double)num % 360.0), 0f));
			result = GameWorldPlane.InverseTransformDirection(Moon.position - GameWorldPlane.position).normalized * astronomy.DistanceScale;
			break;
		}
		return result;
	}

	private void ComputeAngles(Transform transform, Vector3 timedRotation)
	{
		transform.localEulerAngles = timedRotation;
	}
}
