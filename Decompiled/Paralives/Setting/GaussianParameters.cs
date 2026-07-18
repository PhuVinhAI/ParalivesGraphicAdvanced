using System;
using UnityEngine;

namespace Setting;

[Serializable]
public class GaussianParameters
{
	[Tooltip("The maximum value of the function.")]
	public float Amplitude;

	public float AmplitudeIncreasePerGroupMember;

	[Tooltip("Mean of the Gaussian distribution. The value at which the function is at its maximum.")]
	[Min(0f)]
	public float Mean;

	[Tooltip("Increase in mean for each group member. The higher the value, the more the mean increases. The lower the value, the less the mean increases. A value of 0 means that the mean will not change.")]
	[Min(0f)]
	public float MeanIncreasePerGroupMember;

	[Min(0f)]
	[Tooltip("Range of value around the mean. The higher the value, the wider the scoring. The lower the value, the narrower the scoring.")]
	public float Width;

	[Tooltip("Increase in width for each group member. The higher the value, the more the width increases. The lower the value, the less the width increases. A value of 0 means that the width will not change.")]
	[Min(0f)]
	public float WidthIncreasePerGroupMember;

	public static GaussianParameters Zero => new GaussianParameters
	{
		Amplitude = 0f,
		Mean = 0f,
		Width = 0f
	};

	public static GaussianParameters Infinite(float amplitude = 1f)
	{
		return new GaussianParameters
		{
			Amplitude = amplitude,
			Mean = 0f,
			Width = float.MaxValue
		};
	}

	public float Score(float value, int groupSize)
	{
		float gaussianAmplitude = Amplitude + AmplitudeIncreasePerGroupMember * (float)groupSize;
		float gaussianMean = Mean + MeanIncreasePerGroupMember * (float)groupSize;
		float gaussianWidth = Width + WidthIncreasePerGroupMember * (float)groupSize;
		return GaussianScore(value, gaussianAmplitude, gaussianMean, gaussianWidth);
	}

	public static float GaussianScore(float value, float gaussianAmplitude, float gaussianMean, float gaussianWidth)
	{
		return gaussianAmplitude * Mathf.Exp((0f - Mathf.Pow(value - gaussianMean, 2f)) / (2f * Mathf.Pow(gaussianWidth, 2f)));
	}
}
