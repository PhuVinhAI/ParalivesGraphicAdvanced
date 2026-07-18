using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateStarOrbit : ParaSystemBase
{
	public static bool DebugTimeOfDay;

	public static float DebugTimeOfDayInMinutes;

	public static Vector3 MainLightDirection;

	public override void Update()
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.HybridPlayer1;
		Player player = hybridPlayer.Player;
		Astronomy astronomy = Settings.Get<Astronomy>();
		if (player.State == GameStates.LiveMode || player.State == GameStates.CharacterCreator)
		{
			DebugTimeOfDay = false;
		}
		float earthRotationOffset = astronomy.EarthRotationOffset;
		float earthRevolutionOffset = astronomy.EarthRevolutionOffset;
		float num = 0f;
		float num2 = ParaTime.MinutesOfDay;
		if (StoryboardManager.Instance.IsCurrentlyPlayingStoryboards && StoryboardManager.Instance.CurrentlyPlayingStoryboardTimeOfDay > -1f)
		{
			num2 = StoryboardManager.Instance.CurrentlyPlayingStoryboardTimeOfDay;
		}
		else if (player.State == GameStates.CharacterCreator && Settings.Get<CharacterCreatorCamera>().ForceTimeOfDayInTheCharacterCreator)
		{
			num2 = Settings.Get<CharacterCreatorCamera>().TimeOfDayInMinutes;
		}
		else if (DebugTimeOfDay)
		{
			num2 = DebugTimeOfDayInMinutes;
		}
		if (UI.GetOrNull<UIPhotoMode>(0) != null && UI.Get<UIPhotoMode>(0).PhotoModeActive && UI.Get<UIPhotoMode>(0).OverrideTime != -1f)
		{
			num2 = UI.Get<UIPhotoMode>(0).OverrideTime;
		}
		foreach (StarVisual starVisual in AstronomyManager.Instance.StarVisuals)
		{
			Star starData = starVisual.StarData;
			float3 starPosition = AstronomyManager.Instance.GetStarPosition(num2, starData.StarType, starData.RevolutionDistance, starData.OrbitRevolutionDuration, earthRevolutionOffset, earthRotationOffset);
			if (math.abs(starVisual.LastIsRisingPositionY - starPosition.y) > 1f)
			{
				starVisual.IsRising = starPosition.y > starVisual.LastIsRisingPositionY;
				starVisual.LastIsRisingPositionY = starPosition.y;
			}
			starVisual.Transform.position = starPosition;
			Vector3 position = starVisual.Transform.position;
			position.y = 0f;
			starVisual.AngleWithEarth = math.acos(math.clamp(math.dot(math.normalize(position), math.normalize(starVisual.Transform.position)), -1f, 1f)) * 57.29578f;
			if (starVisual.Transform.position.y < 0f)
			{
				starVisual.AngleWithEarth = 0f - starVisual.AngleWithEarth;
			}
			if (starData.StarType == StarType.Sun)
			{
				float angleWithEarth = starVisual.AngleWithEarth;
				_ = starData.RiseStartAngle;
				if (starVisual.IsRising)
				{
					_ = angleWithEarth < starVisual.StarData.RiseStartAngle;
				}
				else
					_ = 0;
				float setEndAngle = starData.SetEndAngle;
				float num3 = 0f;
				num = ((!(angleWithEarth > setEndAngle)) ? 0f : ((angleWithEarth < num3) ? ((angleWithEarth - setEndAngle) / (num3 - setEndAngle)) : 1f));
			}
		}
		ParaTime.DayNightRatio = num;
		foreach (StarVisual starVisual2 in AstronomyManager.Instance.StarVisuals)
		{
			Star starData2 = starVisual2.StarData;
			Vector3 forward = Vector3.zero - starVisual2.Transform.position;
			starVisual2.LightTransform.rotation = Quaternion.LookRotation(forward, Vector3.up);
			if (starData2.StarType == StarType.Sun)
			{
				Camera camera = hybridPlayer.HybridCamera.Camera;
				Vector3 position2 = hybridPlayer.HybridCamera.FreeCamera.LookTarget.position;
				Vector3 vector = camera.WorldToScreenPoint(position2 + starVisual2.LightTransform.forward) - camera.WorldToScreenPoint(position2);
				float value = Vector2.SignedAngle(Vector2.up, vector.normalized);
				Shader.SetGlobalFloat("_ScreenAngleOfSunInDegrees", value);
				MainLightDirection = starVisual2.LightTransform.forward;
			}
			float num4 = 1f;
			if (starData2.ProjectLightAtNightOnly && num > 0f)
			{
				num4 = 1f - num;
			}
			float angleWithEarth2 = starVisual2.AngleWithEarth;
			float shadowFadeAngleDown = starData2.ShadowFadeAngleDown;
			float shadowFadeAngleUp = starData2.ShadowFadeAngleUp;
			float num5 = ((!(angleWithEarth2 > shadowFadeAngleDown)) ? 0f : ((angleWithEarth2 < shadowFadeAngleUp) ? ((angleWithEarth2 - shadowFadeAngleDown) / (shadowFadeAngleUp - shadowFadeAngleDown)) : 1f));
			float shadowStrength = starData2.ShadowStrength * num5 * num4;
			starVisual2.Light.shadowStrength = shadowStrength;
			if (starVisual2.IsRising)
			{
				if (starVisual2.AngleWithEarth < starData2.RiseStartAngle)
				{
					UpdateStarMeshAndLightColor(starVisual2, starData2.Down, num4);
					continue;
				}
				if (starVisual2.AngleWithEarth > starData2.RiseEndAngle)
				{
					UpdateStarMeshAndLightColor(starVisual2, starData2.Up, num4);
					continue;
				}
				float num6 = starData2.RiseStartAngle + (starData2.RiseEndAngle - starData2.RiseStartAngle) / 2f;
				if (starVisual2.AngleWithEarth >= starData2.RiseStartAngle && starVisual2.AngleWithEarth <= num6)
				{
					float lerpValue = (starVisual2.AngleWithEarth - starData2.RiseStartAngle) / (num6 - starData2.RiseStartAngle);
					LerpStarMeshAndLightColor(starVisual2, starData2.Down, starData2.Rise, lerpValue, num4);
				}
				else if (starVisual2.AngleWithEarth > num6 && starVisual2.AngleWithEarth <= starData2.RiseEndAngle)
				{
					float lerpValue2 = (starVisual2.AngleWithEarth - num6) / (starData2.RiseEndAngle - num6);
					LerpStarMeshAndLightColor(starVisual2, starData2.Rise, starData2.Up, lerpValue2, num4);
				}
			}
			else if (starVisual2.AngleWithEarth > starData2.SetStartAngle)
			{
				UpdateStarMeshAndLightColor(starVisual2, starData2.Up, num4);
			}
			else if (starVisual2.AngleWithEarth < starData2.SetEndAngle)
			{
				UpdateStarMeshAndLightColor(starVisual2, starData2.Down, num4);
			}
			else
			{
				float num7 = starData2.SetStartAngle - (starData2.SetStartAngle - starData2.SetEndAngle) / 2f;
				if (starVisual2.AngleWithEarth >= starData2.SetEndAngle && starVisual2.AngleWithEarth <= num7)
				{
					float lerpValue3 = (num7 - starVisual2.AngleWithEarth) / (num7 - starData2.SetEndAngle);
					LerpStarMeshAndLightColor(starVisual2, starData2.Set, starData2.Down, lerpValue3, num4);
				}
				else if (starVisual2.AngleWithEarth > num7 && starVisual2.AngleWithEarth <= starData2.SetStartAngle)
				{
					float lerpValue4 = (starData2.SetStartAngle - starVisual2.AngleWithEarth) / (starData2.SetStartAngle - num7);
					LerpStarMeshAndLightColor(starVisual2, starData2.Up, starData2.Set, lerpValue4, num4);
				}
			}
		}
	}

	private void UpdateStarMeshAndLightColor(StarVisual star, StarColorSetup starColorSetup, float lightIntensityRatio)
	{
		star.MeshRenderer.material.color = starColorSetup.MaterialColor;
		star.MeshRenderer.material.SetColor("_EmissionColor", starColorSetup.EmissionColor * starColorSetup.EmissionIntensity);
		star.Light.intensity = starColorSetup.LightIntensity * lightIntensityRatio;
		star.Light.color = starColorSetup.LightColor;
	}

	private void LerpStarMeshAndLightColor(StarVisual star, StarColorSetup from, StarColorSetup to, float lerpValue, float lightIntensityRatio)
	{
		Color color = Color.Lerp(from.MaterialColor, to.MaterialColor, lerpValue);
		Color color2 = Color.Lerp(from.EmissionColor, to.EmissionColor, lerpValue);
		float num = math.lerp(from.EmissionIntensity, to.EmissionIntensity, lerpValue);
		star.MeshRenderer.material.color = color;
		star.MeshRenderer.material.SetColor("_EmissionColor", color2 * num);
		float num2 = math.lerp(from.LightIntensity, to.LightIntensity, lerpValue);
		Color color3 = Color.Lerp(from.LightColor, to.LightColor, lerpValue);
		star.Light.intensity = num2 * lightIntensityRatio;
		star.Light.color = color3;
	}
}
