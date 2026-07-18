using TriLibCore.General;
using UnityEngine;

namespace TriLibCore.Extensions;

public static class AnimationCurveExtensions
{
	public static void Simplify(this AnimationCurve animationCurve, float errorThreshold)
	{
		if (animationCurve.keys.Length < 3)
		{
			return;
		}
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int num = animationCurve.keys.Length - 1 - 1; num >= 1; num--)
			{
				Keyframe keyframe = animationCurve.keys[num - 1];
				Keyframe keyframe2 = animationCurve.keys[num];
				Keyframe keyframe3 = animationCurve.keys[num + 1];
				float num2 = animationCurve.Evaluate(keyframe2.time);
				float t = Mathf.InverseLerp(keyframe.time, keyframe3.time, keyframe2.time);
				if (Mathf.Abs(Mathf.Lerp(keyframe.value, keyframe3.value, t) - num2) < errorThreshold)
				{
					animationCurve.RemoveKey(num);
					flag = true;
				}
			}
		}
	}

	public static void SetTangents(this AnimationCurve animationCurve, TangentMode mode)
	{
		for (int i = 0; i < animationCurve.length; i++)
		{
			Keyframe keyframe = animationCurve[i];
			switch (mode)
			{
			case TangentMode.Linear:
			{
				float inTangent = 0f;
				if (i > 0)
				{
					Keyframe keyframe2 = animationCurve[i - 1];
					float value = keyframe2.value;
					float time = keyframe2.time;
					Keyframe keyframe3 = keyframe;
					float value2 = keyframe3.value;
					float time2 = keyframe3.time;
					inTangent = (value2 - value) / (time2 - time);
				}
				float outTangent = 0f;
				if (i < animationCurve.length - 1)
				{
					Keyframe keyframe4 = keyframe;
					float value3 = keyframe4.value;
					float time3 = keyframe4.time;
					Keyframe keyframe5 = animationCurve[i + 1];
					float value4 = keyframe5.value;
					float time4 = keyframe5.time;
					outTangent = (value3 - value4) / (time3 - time4);
				}
				keyframe.inTangent = inTangent;
				keyframe.outTangent = outTangent;
				break;
			}
			case TangentMode.Stepped:
				keyframe.inTangent = float.PositiveInfinity;
				keyframe.outTangent = float.PositiveInfinity;
				break;
			}
			animationCurve.MoveKey(i, keyframe);
		}
	}
}
