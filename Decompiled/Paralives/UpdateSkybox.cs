using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateSkybox : ParaSystemBase
{
	public override void LateUpdate()
	{
		Astronomy astronomy = Settings.Get<Astronomy>();
		float fogColorMultiplier = astronomy.FogColorMultiplier;
		float sunriseStartAngle = astronomy.SunriseStartAngle;
		float sunriseEndAngle = astronomy.SunriseEndAngle;
		float sunsetStartAngle = astronomy.SunsetStartAngle;
		float sunsetEndAngle = astronomy.SunsetEndAngle;
		SkyColorSetup sunset = astronomy.Sunset;
		SkyColorSetup sunrise = astronomy.Sunrise;
		SkyColorSetup blueSky = astronomy.BlueSky;
		SkyColorSetup nightSky = astronomy.NightSky;
		bool flag = false;
		float num = 0f;
		foreach (StarVisual starVisual in AstronomyManager.Instance.StarVisuals)
		{
			if (starVisual.StarData.StarType == StarType.Sun)
			{
				flag = starVisual.IsRising;
				num = starVisual.AngleWithEarth;
			}
		}
		if (flag)
		{
			if (num < sunriseStartAngle)
			{
				SetSkyboxColor(nightSky, fogColorMultiplier);
				return;
			}
			if (num > sunriseEndAngle)
			{
				SetSkyboxColor(blueSky, fogColorMultiplier);
				return;
			}
			float num2 = sunriseStartAngle + (sunriseEndAngle - sunriseStartAngle) / 2f;
			if (num >= sunriseStartAngle && num <= num2)
			{
				float lerpValue = (num - sunriseStartAngle) / (num2 - sunriseStartAngle);
				SwitchSkyboxColor(nightSky, sunrise, fogColorMultiplier, lerpValue);
			}
			else if (num > num2 && num <= sunriseEndAngle)
			{
				float lerpValue2 = (num - num2) / (sunriseEndAngle - num2);
				SwitchSkyboxColor(sunrise, blueSky, fogColorMultiplier, lerpValue2);
			}
		}
		else if (num > sunsetStartAngle)
		{
			SetSkyboxColor(blueSky, fogColorMultiplier);
		}
		else if (num < sunsetEndAngle)
		{
			SetSkyboxColor(nightSky, fogColorMultiplier);
		}
		else
		{
			float num3 = sunsetStartAngle - (sunsetStartAngle - sunsetEndAngle) / 2f;
			if (num >= sunsetEndAngle && num <= num3)
			{
				float lerpValue3 = (num3 - num) / (num3 - sunsetEndAngle);
				SwitchSkyboxColor(sunset, nightSky, fogColorMultiplier, lerpValue3);
			}
			else if (num > num3 && num <= sunsetStartAngle)
			{
				float lerpValue4 = (sunsetStartAngle - num) / (sunsetStartAngle - num3);
				SwitchSkyboxColor(blueSky, sunset, fogColorMultiplier, lerpValue4);
			}
		}
	}

	private void SwitchSkyboxColor(SkyColorSetup from, SkyColorSetup to, float fogColorMultiplier, float lerpValue)
	{
		Color topColor = Color.Lerp(from.TopColor, to.TopColor, lerpValue);
		Color horizonColor = Color.Lerp(from.HorizonColor, to.HorizonColor, lerpValue);
		Color bottomColor = Color.Lerp(from.BottomColor, to.BottomColor, lerpValue);
		Color ambientLightColor = Color.Lerp(from.AmbientLightColor, to.AmbientLightColor, lerpValue);
		float ambientLightIntensity = math.lerp(from.AmbientLightIntensity, to.AmbientLightIntensity, lerpValue);
		SkyColorSetup colors = new SkyColorSetup
		{
			TopColor = topColor,
			HorizonColor = horizonColor,
			BottomColor = bottomColor,
			AmbientLightColor = ambientLightColor,
			AmbientLightIntensity = ambientLightIntensity
		};
		SetSkyboxColor(colors, fogColorMultiplier);
	}

	private void SetSkyboxColor(SkyColorSetup colors, float fogColorMultiplier)
	{
		RenderSettings.skybox.SetColor("_SkyColor1", colors.TopColor);
		RenderSettings.skybox.SetColor("_SkyColor2", colors.HorizonColor);
		RenderSettings.skybox.SetColor("_SkyColor3", colors.BottomColor);
		RenderSettings.ambientSkyColor = colors.AmbientLightColor * colors.AmbientLightIntensity;
		SetFog(colors.HorizonColor, fogColorMultiplier);
	}

	private void SetFog(Color horizonColor, float fogColorMultiplier)
	{
		if (StoryboardManager.Instance.CurrentlyPlayingStoryboardOverridesFogColor)
		{
			RenderSettings.fogColor = StoryboardManager.Instance.CurrentlyPlayingStoryboardFogColor;
			return;
		}
		Color.RGBToHSV(horizonColor, out var H, out var S, out var V);
		V = fogColorMultiplier * V;
		RenderSettings.fogColor = Color.HSVToRGB(H, S, V);
	}
}
