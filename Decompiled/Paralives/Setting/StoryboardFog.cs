using UnityEngine;

namespace Setting;

public class StoryboardFog
{
	public float FogIntensity;

	public bool OverrideFogColor;

	[VisibilityBasedOnBoolField("OverrideFogColor", true)]
	public Color FogColor;
}
