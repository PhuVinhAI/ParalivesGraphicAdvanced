using System;
using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationEasing : MonoBehaviour
{
	public enum EaseType
	{
		linear = 0,
		easeInQuad = 1,
		easeOutQuad = 2,
		easeInOutQuad = 3,
		easeInCubic = 4,
		easeOutCubic = 5,
		easeInOutCubic = 6,
		easeInQuart = 7,
		easeOutQuart = 8,
		easeInOutQuart = 9,
		easeInQuint = 10,
		easeOutQuint = 11,
		easeInOutQuint = 12,
		easeInSine = 13,
		easeOutSine = 14,
		easeInOutSine = 15,
		easeInExpo = 16,
		easeOutExpo = 17,
		easeInOutExpo = 18,
		easeInCirc = 19,
		easeOutCirc = 20,
		easeInOutCirc = 21,
		easeInBounce = 22,
		easeOutBounce = 23,
		easeInOutBounce = 24,
		easeInBack = 25,
		easeOutBack = 26,
		easeInOutBack = 27,
		easeInElastic = 28,
		easeOutElastic = 29,
		easeInOutElastic = 30,
		spring = 31,
		customAnimationCurve = 100
	}

	public enum PulseType
	{
		punch = 0,
		sin = 1,
		cos = 2,
		step = 3,
		jump = 4,
		jumpAndBounce = 5,
		tan = 6,
		customAnimationCurve = 100
	}

	public static float CalculateEasing(EaseType easeType, float start, float end, float value)
	{
		return easeType switch
		{
			EaseType.easeInQuad => easeInQuad(start, end, value), 
			EaseType.easeOutQuad => easeOutQuad(start, end, value), 
			EaseType.easeInOutQuad => easeInOutQuad(start, end, value), 
			EaseType.easeInCubic => easeInCubic(start, end, value), 
			EaseType.easeOutCubic => easeOutCubic(start, end, value), 
			EaseType.easeInOutCubic => easeInOutCubic(start, end, value), 
			EaseType.easeInQuart => easeInQuart(start, end, value), 
			EaseType.easeOutQuart => easeOutQuart(start, end, value), 
			EaseType.easeInOutQuart => easeInOutQuart(start, end, value), 
			EaseType.easeInQuint => easeInQuint(start, end, value), 
			EaseType.easeOutQuint => easeOutQuint(start, end, value), 
			EaseType.easeInOutQuint => easeInOutQuint(start, end, value), 
			EaseType.easeInSine => easeInSine(start, end, value), 
			EaseType.easeOutSine => easeOutSine(start, end, value), 
			EaseType.easeInOutSine => easeInOutSine(start, end, value), 
			EaseType.easeInExpo => easeInExpo(start, end, value), 
			EaseType.easeOutExpo => easeOutExpo(start, end, value), 
			EaseType.easeInOutExpo => easeInOutExpo(start, end, value), 
			EaseType.easeInCirc => easeInCirc(start, end, value), 
			EaseType.easeOutCirc => easeOutCirc(start, end, value), 
			EaseType.easeInOutCirc => easeInOutCirc(start, end, value), 
			EaseType.linear => linear(start, end, value), 
			EaseType.easeInBounce => easeInBounce(start, end, value), 
			EaseType.easeOutBounce => easeOutBounce(start, end, value), 
			EaseType.easeInOutBounce => easeInOutBounce(start, end, value), 
			EaseType.easeInBack => easeInBack(start, end, value), 
			EaseType.easeOutBack => easeOutBack(start, end, value), 
			EaseType.easeInOutBack => easeInOutBack(start, end, value), 
			EaseType.easeInElastic => easeInElastic(start, end, value), 
			EaseType.easeOutElastic => easeOutElastic(start, end, value), 
			EaseType.easeInOutElastic => easeInOutElastic(start, end, value), 
			EaseType.spring => spring(start, end, value), 
			_ => 0f, 
		};
	}

	public static Keyframe[] GetCurve(EaseType easeType, float startTime = 0f, float startValue = 1f, float endTime = 1f, float endValue = 0f)
	{
		switch (easeType)
		{
		case EaseType.easeInSine:
			return EaseInSineCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeOutSine:
			return EaseOutSineCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInOutSine:
			return EaseInOutSineCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInQuad:
			return EaseInQuadCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeOutQuad:
			return EaseOutQuadCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInOutQuad:
			return EaseInOutQuadCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInCubic:
			return EaseInCubicCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeOutCubic:
			return EaseOutCubicCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInOutCubic:
			return EaseInOutCubicCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInQuart:
			return EaseInQuartCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeOutQuart:
			return EaseOutQuartCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInOutQuart:
			return EaseInOutQuartCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInQuint:
			return EaseInQuintCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeOutQuint:
			return EaseOutQuintCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInOutQuint:
			return EaseInOutQuintCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInExpo:
			return EaseInExpoCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeOutExpo:
			return EaseOutExpoCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInOutExpo:
			return EaseInOutExpoCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInCirc:
			return EaseInCircCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeOutCirc:
			return EaseOutCircCurve(startTime, startValue, endTime, endValue);
		case EaseType.easeInOutCirc:
			return EaseInOutCircCurve(startTime, startValue, endTime, endValue);
		case EaseType.linear:
		case EaseType.easeInBounce:
		case EaseType.easeOutBounce:
		case EaseType.easeInOutBounce:
		case EaseType.easeInBack:
		case EaseType.easeOutBack:
		case EaseType.easeInOutBack:
		case EaseType.easeInElastic:
		case EaseType.easeOutElastic:
		case EaseType.easeInOutElastic:
		case EaseType.spring:
			return LinearCurve(startTime, startValue, endTime, endValue);
		default:
			return null;
		}
	}

	private static Keyframe[] LinearCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, num * 1f, num * 1f, 1f / 3f, 1f / 3f),
			new Keyframe(endTime, endValue, num * 1f, num * 1f, 1f / 3f, 1f / 3f)
		};
	}

	private static Keyframe[] EaseInSineCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.1201f, 0.1201f),
			new Keyframe(endTime, endValue, num * ((float)Math.PI / 2f), num * ((float)Math.PI / 2f), 0.61f, 0.61f)
		};
	}

	private static Keyframe[] EaseOutSineCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, num * ((float)Math.PI / 2f), num * ((float)Math.PI / 2f), 0.61f, 0.61f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.1201f, 0.1201f)
		};
	}

	private static Keyframe[] EaseInOutSineCurve(float startTime, float startValue, float endTime, float endValue)
	{
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.37f, 0.37f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.37f, 0.37f)
		};
	}

	private static Keyframe[] EaseInQuadCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.11f, 0.11f),
			new Keyframe(endTime, endValue, num * 2f, num * 2f, 0.5f, 0.5f)
		};
	}

	private static Keyframe[] EaseOutQuadCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, num * 2f, num * 2f, 1f / 3f, 1f / 3f),
			new Keyframe(endTime, endValue, 0f, 0f, 1f / 3f, 1f / 3f)
		};
	}

	private static Keyframe[] EaseInOutQuadCurve(float startTime, float startValue, float endTime, float endValue)
	{
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.45f, 0.45f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.45f, 0.45f)
		};
	}

	private static Keyframe[] EaseInCubicCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.32f, 0.32f),
			new Keyframe(endTime, endValue, num * 3f, num * 3f, 0.33f, 0.33f)
		};
	}

	private static Keyframe[] EaseOutCubicCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, num * 3f, num * 3f, 0.33f, 0.33f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.32f, 0.32f)
		};
	}

	private static Keyframe[] EaseInOutCubicCurve(float startTime, float startValue, float endTime, float endValue)
	{
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.65f, 0.65f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.65f, 0.65f)
		};
	}

	private static Keyframe[] EaseInQuartCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.5f, 0.5f),
			new Keyframe(endTime, endValue, num * 4f, num * 4f, 0.25f, 0.25f)
		};
	}

	private static Keyframe[] EaseOutQuartCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, num * 4f, num * 4f, 0.25f, 0.25f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.5f, 0.5f)
		};
	}

	private static Keyframe[] EaseInOutQuartCurve(float startTime, float startValue, float endTime, float endValue)
	{
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.76f, 0.76f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.76f, 0.76f)
		};
	}

	private static Keyframe[] EaseInQuintCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.64f, 0.64f),
			new Keyframe(endTime, endValue, num * 5f, num * 5f, 0.22f, 0.22f)
		};
	}

	private static Keyframe[] EaseOutQuintCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, num * 5f, num * 5f, 0.22f, 0.22f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.64f, 0.64f)
		};
	}

	private static Keyframe[] EaseInOutQuintCurve(float startTime, float startValue, float endTime, float endValue)
	{
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.83f, 0.83f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.83f, 0.83f)
		};
	}

	private static Keyframe[] EaseInExpoCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.7f, 0.7f),
			new Keyframe(endTime, endValue, num * (10f * Mathf.Log(2f)), num * (10f * Mathf.Log(2f)), 0.16f, 0.16f)
		};
	}

	private static Keyframe[] EaseOutExpoCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, num * (10f * Mathf.Log(2f)), num * (10f * Mathf.Log(2f)), 0.16f, 0.16f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.7f, 0.7f)
		};
	}

	private static Keyframe[] EaseInOutExpoCurve(float startTime, float startValue, float endTime, float endValue)
	{
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.87f, 0.87f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.87f, 0.87f)
		};
	}

	private static Keyframe[] EaseInCircCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.55f, 0.55f),
			new Keyframe(endTime, endValue, num * 10f, 10f, 0f, 0f)
		};
	}

	private static Keyframe[] EaseOutCircCurve(float startTime, float startValue, float endTime, float endValue)
	{
		float num = 1f;
		if (startValue > endValue)
		{
			num = -1f;
		}
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, num * 10f, num * 10f, 0f, 0f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.55f, 0.55f)
		};
	}

	private static Keyframe[] EaseInOutCircCurve(float startTime, float startValue, float endTime, float endValue)
	{
		return new Keyframe[2]
		{
			new Keyframe(startTime, startValue, 0f, 0f, 0.85f, 0.85f),
			new Keyframe(endTime, endValue, 0f, 0f, 0.85f, 0.85f)
		};
	}

	public static float CalculatePulse(PulseType punchType, float amplitude, float value)
	{
		return punchType switch
		{
			PulseType.punch => punch(amplitude, value), 
			PulseType.sin => sin(amplitude, value), 
			PulseType.cos => cos(amplitude, value), 
			PulseType.step => step(amplitude, value), 
			PulseType.tan => tan(amplitude, value), 
			PulseType.jump => jump(amplitude, value), 
			PulseType.jumpAndBounce => jumpAndBounce(amplitude, value), 
			_ => 0f, 
		};
	}

	private static float linear(float start, float end, float value)
	{
		return Mathf.Lerp(start, end, value);
	}

	private static float clerp(float start, float end, float value)
	{
		float num = 0f;
		float num2 = 360f;
		float num3 = Mathf.Abs((num2 - num) * 0.5f);
		float num4 = 0f;
		float num5 = 0f;
		if (end - start < 0f - num3)
		{
			num5 = (num2 - start + end) * value;
			return start + num5;
		}
		if (end - start > num3)
		{
			num5 = (0f - (num2 - end + start)) * value;
			return start + num5;
		}
		return start + (end - start) * value;
	}

	private static float easeInQuad(float start, float end, float value)
	{
		end -= start;
		return end * value * value + start;
	}

	private static float easeOutQuad(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * value * (value - 2f) + start;
	}

	private static float easeInOutQuad(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value + start;
		}
		value -= 1f;
		return (0f - end) * 0.5f * (value * (value - 2f) - 1f) + start;
	}

	private static float easeInCubic(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value + start;
	}

	private static float easeOutCubic(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return end * (value * value * value + 1f) + start;
	}

	private static float easeInOutCubic(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value * value + start;
		}
		value -= 2f;
		return end * 0.5f * (value * value * value + 2f) + start;
	}

	private static float easeInQuart(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value * value + start;
	}

	private static float easeOutQuart(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return (0f - end) * (value * value * value * value - 1f) + start;
	}

	private static float easeInOutQuart(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value * value * value + start;
		}
		value -= 2f;
		return (0f - end) * 0.5f * (value * value * value * value - 2f) + start;
	}

	private static float easeInQuint(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value * value * value + start;
	}

	private static float easeOutQuint(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return end * (value * value * value * value * value + 1f) + start;
	}

	private static float easeInOutQuint(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value * value * value * value + start;
		}
		value -= 2f;
		return end * 0.5f * (value * value * value * value * value + 2f) + start;
	}

	private static float easeInSine(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * Mathf.Cos(value * ((float)Math.PI / 2f)) + end + start;
	}

	private static float easeOutSine(float start, float end, float value)
	{
		end -= start;
		return end * Mathf.Sin(value * ((float)Math.PI / 2f)) + start;
	}

	private static float easeInOutSine(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * 0.5f * (Mathf.Cos((float)Math.PI * value) - 1f) + start;
	}

	private static float easeInExpo(float start, float end, float value)
	{
		end -= start;
		return end * Mathf.Pow(2f, 10f * (value - 1f)) + start;
	}

	private static float easeOutExpo(float start, float end, float value)
	{
		end -= start;
		return end * (0f - Mathf.Pow(2f, -10f * value) + 1f) + start;
	}

	private static float easeInOutExpo(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
		}
		value -= 1f;
		return end * 0.5f * (0f - Mathf.Pow(2f, -10f * value) + 2f) + start;
	}

	private static float easeInCirc(float start, float end, float value)
	{
		end -= start;
		return (0f - end) * (Mathf.Sqrt(1f - value * value) - 1f) + start;
	}

	private static float easeOutCirc(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return end * Mathf.Sqrt(1f - value * value) + start;
	}

	private static float easeInOutCirc(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return (0f - end) * 0.5f * (Mathf.Sqrt(1f - value * value) - 1f) + start;
		}
		value -= 2f;
		return end * 0.5f * (Mathf.Sqrt(1f - value * value) + 1f) + start;
	}

	private static float easeInBounce(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		return end - easeOutBounce(0f, end, num - value) + start;
	}

	private static float easeOutBounce(float start, float end, float value)
	{
		value /= 1f;
		end -= start;
		if (value < 0.36363637f)
		{
			return end * (7.5625f * value * value) + start;
		}
		if (value < 0.72727275f)
		{
			value -= 0.54545456f;
			return end * (7.5625f * value * value + 0.75f) + start;
		}
		if ((double)value < 0.9090909090909091)
		{
			value -= 0.8181818f;
			return end * (7.5625f * value * value + 0.9375f) + start;
		}
		value -= 21f / 22f;
		return end * (7.5625f * value * value + 63f / 64f) + start;
	}

	private static float easeInOutBounce(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		if (value < num * 0.5f)
		{
			return easeInBounce(0f, end, value * 2f) * 0.5f + start;
		}
		return easeOutBounce(0f, end, value * 2f - num) * 0.5f + end * 0.5f + start;
	}

	private static float easeInBack(float start, float end, float value)
	{
		end -= start;
		value /= 1f;
		float num = 1.70158f;
		return end * value * value * ((num + 1f) * value - num) + start;
	}

	private static float easeOutBack(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value -= 1f;
		return end * (value * value * ((num + 1f) * value + num) + 1f) + start;
	}

	private static float easeInOutBack(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value /= 0.5f;
		if (value < 1f)
		{
			num *= 1.525f;
			return end * 0.5f * (value * value * ((num + 1f) * value - num)) + start;
		}
		value -= 2f;
		num *= 1.525f;
		return end * 0.5f * (value * value * ((num + 1f) * value + num) + 2f) + start;
	}

	private static float easeInElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		if (num4 == 0f || num4 < Mathf.Abs(end))
		{
			num4 = end;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
		}
		return 0f - num4 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) + start;
	}

	private static float easeOutElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		if (num4 == 0f || num4 < Mathf.Abs(end))
		{
			num4 = end;
			num3 = num2 * 0.25f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
		}
		return num4 * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) + end + start;
	}

	private static float easeInOutElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num * 0.5f) == 2f)
		{
			return start + end;
		}
		if (num4 == 0f || num4 < Mathf.Abs(end))
		{
			num4 = end;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
		}
		if (value < 1f)
		{
			return -0.5f * (num4 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2)) + start;
		}
		return num4 * Mathf.Pow(2f, -10f * (value -= 1f)) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) * 0.5f + end + start;
	}

	private static float spring(float start, float end, float value)
	{
		value = Mathf.Clamp01(value);
		value = (Mathf.Sin(value * (float)Math.PI * (0.2f + 2.5f * value * value * value)) * Mathf.Pow(1f - value, 2.2f) + value) * (1f + 1.2f * (1f - value));
		return start + (end - start) * value;
	}

	private static float punch(float amplitude, float value)
	{
		if (value == 0f || value == 1f)
		{
			return 0f;
		}
		float num = 9f;
		float num2 = 0.3f;
		num = num2 / ((float)Math.PI * 2f) * Mathf.Asin(0f);
		return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num) * ((float)Math.PI * 2f) / num2);
	}

	private static float sin(float amplitude, float value)
	{
		if (value == 0f || value == 1f)
		{
			return 0f;
		}
		return amplitude * Mathf.Sin(value * ((float)Math.PI * 2f));
	}

	private static float cos(float amplitude, float value)
	{
		return -1f * sin(amplitude, value);
	}

	private static float tan(float amplitude, float value)
	{
		return amplitude * Mathf.Tan(value * (float)Math.PI);
	}

	private static float step(float amplitude, float value)
	{
		return amplitude * Mathf.Sign(sin(amplitude, value));
	}

	private static float jump(float amplitude, float value)
	{
		return calculateParabola(value, 0f, 1f, amplitude);
	}

	private static float calculateParabola(float currentX, float startX, float endX, float height)
	{
		float num = (currentX - startX) / (endX - startX);
		num *= 4f;
		return height * (-0.25f * (num * num) + num);
	}

	private static float jumpAndBounce(float amplitude, float value)
	{
		if (value < 0.58f)
		{
			return calculateParabola(value, 0f, 0.58f, amplitude);
		}
		if (value < 0.82f)
		{
			return calculateParabola(value, 0.58f, 0.82f, amplitude * 0.37f);
		}
		return calculateParabola(value, 0.82f, 1f, amplitude * 0.2f);
	}
}
