using System;
using Setting;
using UnityEngine;

public class UpdateCameraShake : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.ActiveCameraShakeData.Count == 0)
		{
			player.CurrentCamereShakeX = 0f;
			player.CurrentCamereShakeY = 0f;
			return;
		}
		CameraShake cameraShake = Settings.Get<CameraShake>();
		ActiveCameraShakeData activeCameraShakeData = null;
		CameraShakeProfile cameraShakeProfile = null;
		for (int i = 0; i < player.ActiveCameraShakeData.Count; i++)
		{
			ActiveCameraShakeData activeCameraShakeData2 = player.ActiveCameraShakeData[i];
			CameraShakeProfile cameraShakeProfileByGUID = cameraShake.GetCameraShakeProfileByGUID(activeCameraShakeData2.CameraShakeProfile);
			if (Time.unscaledTime > activeCameraShakeData2.StartTime + cameraShakeProfileByGUID.Duration + cameraShakeProfileByGUID.FadeOutDurationOnEnd)
			{
				player.ActiveCameraShakeData.RemoveAt(i);
				i--;
			}
			if ((activeCameraShakeData == null || activeCameraShakeData2.StartTime > activeCameraShakeData.StartTime) && activeCameraShakeData2.StartTime < Time.unscaledTime)
			{
				activeCameraShakeData = activeCameraShakeData2;
				cameraShakeProfile = cameraShakeProfileByGUID;
			}
		}
		if (cameraShakeProfile != null && (!cameraShakeProfile.LowFrameRateEffect || !(Time.unscaledTime - activeCameraShakeData.LastUpdateTime < cameraShakeProfile.LowFrameRateEffectRefreshRateInSeconds)))
		{
			float num = cameraShakeProfile.Amplitude * Settings.Get<Accessibility>().CameraShakeIntensity;
			float num2 = ((Time.unscaledTime > activeCameraShakeData.StartTime + cameraShakeProfile.Duration) ? Mathf.Clamp((Time.unscaledTime - activeCameraShakeData.StartTime - cameraShakeProfile.Duration) / cameraShakeProfile.FadeOutDurationOnEnd, 0f, 1f) : 0f);
			num *= 1f - num2;
			float num3 = Mathf.PerlinNoise(Time.unscaledTime * cameraShakeProfile.DirectionVariation, 0f) * 180f;
			Vector2 vector = new Vector2(Mathf.Sin(num3 * ((float)Math.PI / 180f)), Mathf.Cos(num3 * ((float)Math.PI / 180f)));
			vector *= Mathf.Sin(Time.unscaledTime * cameraShakeProfile.Speed) * num;
			player.CurrentCamereShakeX = vector.x;
			player.CurrentCamereShakeY = vector.y;
			activeCameraShakeData.LastUpdateTime = Time.unscaledTime;
		}
	}
}
