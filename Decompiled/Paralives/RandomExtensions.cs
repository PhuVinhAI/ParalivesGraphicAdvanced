using System;
using UnityEngine;

public static class RandomExtensions
{
	public static float Range(this System.Random random, float min, float max)
	{
		return min + (float)random.NextDouble() * (max - min);
	}

	public static float Range(this System.Random random, Vector2 range)
	{
		return range.x + (float)random.NextDouble() * (range.y - range.x);
	}

	public static float NextGaussian(this System.Random generator, float mean, float stdDev)
	{
		float f = 1f - (float)generator.NextDouble();
		float num = 1f - (float)generator.NextDouble();
		float num2 = Mathf.Sqrt(-2f * Mathf.Log(f)) * Mathf.Sin((float)Math.PI * 2f * num);
		return mean + stdDev * num2;
	}
}
