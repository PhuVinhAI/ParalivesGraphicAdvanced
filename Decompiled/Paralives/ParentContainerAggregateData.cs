using System;
using Paralives.UIAnimations;
using Setting;
using UnityEngine;

public struct ParentContainerAggregateData
{
	public float Volume;

	public float Pitch;

	public float StereoPan;

	public bool OverridingSpatialBlend;

	public float SpatialBlend;

	public bool UsingPassFilters;

	public float LowPassCuttoffFrequency;

	public float LowPassResonanceQ;

	public float HighPassCuttoffFrequency;

	public float HighPassResonanceQ;

	public void Aggregate(AudioUnit audioUnit, AudioUnitSolvingBranch branch, AudioChannel audioChannel)
	{
		AudioUserActionData userData = branch.UserData;
		float num = audioChannel?.Volume ?? 0f;
		Volume += audioUnit.Volume + num;
		if (audioUnit.Effects.HasFlag(AudioEffects.RandomVolume) && audioUnit.RandomVolume != null && audioUnit.RandomVolume.EnableRandomizeVolumeRange)
		{
			if (!branch.HasPickedRandomVolume)
			{
				branch.HasPickedRandomVolume = true;
				branch.RandomVolumeIncrease = UnityEngine.Random.Range(audioUnit.RandomVolume.RandomRangeStart, audioUnit.RandomVolume.RandomRangeEnd);
			}
			Volume += branch.RandomVolumeIncrease;
		}
		AudioManager instance = AudioManager.Instance;
		if (audioChannel != null && instance.ChannelDuckingData.ContainsKey(audioChannel.GUID))
		{
			AudioChannelDuckingData audioChannelDuckingData = instance.ChannelDuckingData[audioChannel.GUID];
			Volume += audioChannelDuckingData.CurrentDuckingVolumeChange;
		}
		float num2 = audioChannel?.Pitch ?? 0f;
		Pitch += audioUnit.Pitch + num2;
		if (audioUnit.Effects.HasFlag(AudioEffects.RandomPitch) && audioUnit.RandomPitch != null && audioUnit.RandomPitch.EnableRandomizePitchRange)
		{
			if (!branch.HasPickedRandomPitch)
			{
				branch.HasPickedRandomPitch = true;
				branch.RandomPitchIncrease = UnityEngine.Random.Range(audioUnit.RandomPitch.RandomRangeStart, audioUnit.RandomPitch.RandomRangeEnd);
			}
			Pitch += branch.RandomPitchIncrease;
		}
		UsingPassFilters |= audioUnit.Effects.HasFlag(AudioEffects.LowAndHighPassFilters);
		if (audioUnit.Effects.HasFlag(AudioEffects.LowAndHighPassFilters) && audioUnit.LowAndHighPassFilters != null)
		{
			float num3 = 0f;
			if (LowPassCuttoffFrequency != 0f)
			{
				num3 = Mathf.Abs(22000f - LowPassCuttoffFrequency);
			}
			LowPassCuttoffFrequency = audioUnit.LowAndHighPassFilters.LowPassCutoffFrenquency - num3;
			LowPassResonanceQ += audioUnit.LowAndHighPassFilters.LowPassResonanceQ;
			HighPassCuttoffFrequency += audioUnit.LowAndHighPassFilters.HighPassCutoffFrenquency;
			HighPassResonanceQ += audioUnit.LowAndHighPassFilters.HighPassResonanceQ;
		}
		if (!audioUnit.Effects.HasFlag(AudioEffects.RealTimeParameterControls) || audioUnit.RealTimeParameterControls == null)
		{
			return;
		}
		AudioEffectRealTimeParameterControl[] realTimeParameterControls = audioUnit.RealTimeParameterControls;
		foreach (AudioEffectRealTimeParameterControl audioEffectRealTimeParameterControl in realTimeParameterControls)
		{
			float num4 = 0f;
			if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.Float && userData != null)
			{
				num4 = userData.Float;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.Float2 && userData != null)
			{
				num4 = userData.Float2;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.DayNightRatio)
			{
				num4 = ParaTime.DayNightRatio;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.HourOfDay)
			{
				num4 = (UpdateStarOrbit.DebugTimeOfDay ? UpdateStarOrbit.DebugTimeOfDayInMinutes : ParaTime.MinutesOfDay) / 60f;
				if (audioEffectRealTimeParameterControl.ExpectedValueRangeEnd > 24f)
				{
					float num5 = audioEffectRealTimeParameterControl.ExpectedValueRangeEnd - 24f;
					if (num4 < num5)
					{
						num4 += 24f;
					}
				}
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.CameraZoomRatio)
			{
				num4 = PlayerManager.Instance.Players[0].AudioSystemCameraZoomRatio;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.CameraZoomDistance)
			{
				num4 = PlayerManager.Instance.Players[0].AudioSystemCameraZoomDistance;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.IsInsideHouse)
			{
				num4 = PlayerManager.Instance.Players[0].AudioSystemCameraIsInsideHouse;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.TimeSpeed)
			{
				num4 = PlayerManager.Instance.Players[0].AudioSystemTimeSpeed;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.DiegeticTransitionInStoryboards)
			{
				num4 = StoryboardManager.Instance.CurrentlyPlayingStoryboardSpatialBlendForAudioDiegeticTransition;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.CameraPositionX)
			{
				num4 = PlayerManager.Instance.Players[0].AudioSystemCameraPositionX;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.CameraPositionZ)
			{
				num4 = PlayerManager.Instance.Players[0].AudioSystemCameraPositionZ;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.IsMouseCursorMoving)
			{
				num4 = PlayerManager.Instance.Players[0].AudioSystemIsMouseCursorMoving;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.MouseCursorSpeed)
			{
				num4 = PlayerManager.Instance.Players[0].AudioSystemMouseCursorSpeed;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.MouseCursorXPositionRatio)
			{
				num4 = PlayerManager.Instance.Players[0].MouseCursorXPositionRatio;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.MouseCursorYPositionRatio)
			{
				num4 = PlayerManager.Instance.Players[0].MouseCursorYPositionRatio;
			}
			else if (audioEffectRealTimeParameterControl.Variable == AudioVariableTypes.GameMode)
			{
				bool flag = true;
				bool flag2 = false;
				bool flag3 = false;
				AudioSystemGameMode audioSystemGameMode = PlayerManager.Instance.Players[0].AudioSystemGameMode;
				foreach (AudioSystemGameMode value in Enum.GetValues(typeof(AudioSystemGameMode)))
				{
					if (value == AudioSystemGameMode.None)
					{
						continue;
					}
					if (audioEffectRealTimeParameterControl.MustBeInAllTheseModes.HasFlag(value) && !audioSystemGameMode.HasFlag(value))
					{
						flag = false;
						break;
					}
					if (audioEffectRealTimeParameterControl.MustBeInAnyOfTheseModes.HasFlag(value))
					{
						flag2 = true;
						if (audioSystemGameMode.HasFlag(value))
						{
							flag3 = true;
						}
					}
					if (audioEffectRealTimeParameterControl.MustBeInNoneOfTheseModes.HasFlag(value) && audioSystemGameMode.HasFlag(value))
					{
						flag = false;
						break;
					}
				}
				if (flag2 && !flag3)
				{
					flag = false;
				}
				num4 = (flag ? 1f : 0f);
			}
			float num6 = Mathf.InverseLerp(audioEffectRealTimeParameterControl.ExpectedValueRangeStart, audioEffectRealTimeParameterControl.ExpectedValueRangeEnd, num4);
			switch (audioEffectRealTimeParameterControl.CurveType)
			{
			case CurveType.CurvePresets:
				num6 = AnimationEasing.CalculateEasing(audioEffectRealTimeParameterControl.EaseType, audioEffectRealTimeParameterControl.ExpectedValueRangeStart, audioEffectRealTimeParameterControl.ExpectedValueRangeEnd, num6);
				break;
			case CurveType.CustomCurve:
				if (audioEffectRealTimeParameterControl.Curve != null)
				{
					num6 = audioEffectRealTimeParameterControl.Curve.Evaluate(num6);
				}
				break;
			}
			if (audioEffectRealTimeParameterControl.Parameter == RealTimeParameterControlTypes.Pitch)
			{
				Pitch += Mathf.Lerp(audioEffectRealTimeParameterControl.StartPitch, audioEffectRealTimeParameterControl.EndPitch, num6);
			}
			else if (audioEffectRealTimeParameterControl.Parameter == RealTimeParameterControlTypes.Volume)
			{
				Volume += Mathf.Lerp(audioEffectRealTimeParameterControl.StartVolume, audioEffectRealTimeParameterControl.EndVolume, num6);
			}
			else if (audioEffectRealTimeParameterControl.Parameter == RealTimeParameterControlTypes.StereoPan)
			{
				StereoPan += Mathf.Lerp(audioEffectRealTimeParameterControl.StartStereoPan, audioEffectRealTimeParameterControl.EndStereoPan, num6);
			}
			else if (audioEffectRealTimeParameterControl.Parameter == RealTimeParameterControlTypes.SpatialBlend)
			{
				OverridingSpatialBlend = true;
				SpatialBlend += Mathf.Lerp(audioEffectRealTimeParameterControl.StartSpatialBlend, audioEffectRealTimeParameterControl.EndSpatialBlend, num6);
			}
			else if (audioEffectRealTimeParameterControl.Parameter == RealTimeParameterControlTypes.LowPassFilter)
			{
				float num7 = 0f;
				if (LowPassCuttoffFrequency != 0f)
				{
					num7 = Mathf.Abs(22000f - LowPassCuttoffFrequency);
				}
				LowPassCuttoffFrequency += Mathf.Lerp(audioEffectRealTimeParameterControl.StartLowPassCutoffFrenquency, audioEffectRealTimeParameterControl.EndLowPassCutoffFrenquency, num6) - num7;
				LowPassResonanceQ += Mathf.Lerp(audioEffectRealTimeParameterControl.StartLowPassResonanceQ, audioEffectRealTimeParameterControl.EndLowPassResonanceQ, num6);
			}
			else if (audioEffectRealTimeParameterControl.Parameter == RealTimeParameterControlTypes.HighPassFilter)
			{
				HighPassCuttoffFrequency += Mathf.Lerp(audioEffectRealTimeParameterControl.StartHighPassCutoffFrenquency, audioEffectRealTimeParameterControl.EndHighPassCutoffFrenquency, num6);
				HighPassResonanceQ += Mathf.Lerp(audioEffectRealTimeParameterControl.StartHighPassResonanceQ, audioEffectRealTimeParameterControl.EndHighPassResonanceQ, num6);
			}
			UsingPassFilters |= audioEffectRealTimeParameterControl.Parameter == RealTimeParameterControlTypes.LowPassFilter || audioEffectRealTimeParameterControl.Parameter == RealTimeParameterControlTypes.HighPassFilter;
		}
	}

	public float GetLinearVolume()
	{
		float num = Mathf.Clamp(Volume, -96f, 12f);
		return Mathf.Pow(10f, num / 20f);
	}

	public float GetLinearPitch()
	{
		float pitch = Pitch;
		return Mathf.Pow(1.05946f, pitch);
	}
}
