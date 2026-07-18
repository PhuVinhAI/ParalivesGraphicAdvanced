using UnityEngine;

namespace Setting;

public class Townies : SettingBase
{
	[Header("First time town Patreon character generation")]
	[Dangerous(false, 0f)]
	public bool EnableTownFirstTimePatreonGeneration = true;

	[VisibilityBasedOnBoolField("EnableTownFirstTimePatreonGeneration", true)]
	public int PatronsToGenerate = 5;

	[VisibilityBasedOnBoolField("EnableTownFirstTimePatreonGeneration", true)]
	[Minutes(false)]
	public float MinutesToStagger = 30f;

	[Header("Townie Generation Over Time")]
	[Dangerous(true, 0f)]
	public bool EnableTownPopulationAutoRefilling;

	[VisibilityBasedOnBoolField("EnableTownPopulationAutoRefilling", true)]
	public int TargetTownPopulation = 150;
}
