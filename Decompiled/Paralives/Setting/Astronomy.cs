using UnityEngine;

namespace Setting;

public class Astronomy : SettingBase
{
	[Header("Earth")]
	public float EarthInclination;

	public float EarthRotationDuration;

	public float EarthRevolutionDuration;

	public float EarthLatitude;

	public float EarthLongitude;

	public float EarthRotationOffset;

	public float EarthRevolutionOffset;

	[Header("Skybox")]
	public float SunriseStartAngle;

	public float SunriseEndAngle;

	public float SunsetStartAngle;

	public float SunsetEndAngle;

	public float FogColorMultiplier;

	public SkyColorSetup Sunset;

	public SkyColorSetup Sunrise;

	public SkyColorSetup BlueSky;

	public SkyColorSetup NightSky;

	[Header("General")]
	public float DistanceScale;

	[Header("Fog")]
	public float NearZoomDistanceFogDensity;

	public float FarZoomDistanceFogDensity;

	[Header("UI to change time of day lighting")]
	public bool SnapToTimeIntervals = true;

	[Minutes(false)]
	[VisibilityBasedOnBoolField("SnapToTimeIntervals", true)]
	public float TimeInterval;

	[Header("Item lights")]
	[Tooltip("Lights are always on if false.")]
	public bool AutomaticalyTurnOnAtNight;

	public float DayNightRatioTreshold;

	public float DayNightRatioTresholdDelayBasedOnItemID;

	[Header("Stars")]
	public Star[] StarsInWorld;
}
