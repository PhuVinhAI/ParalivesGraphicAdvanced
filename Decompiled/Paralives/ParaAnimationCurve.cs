using UnityEngine;

public class ParaAnimationCurve
{
	public ParaKeyframe[] Keys;

	public WrapMode PreWrapMode;

	public WrapMode PostWrapMode;

	[Tooltip("The number of point in the cached curve. The higher the resolution, the smoother the cached curve will be and the closer it will be to the real curve.")]
	public int Resolution = 30;

	private AnimationCurve _cachedAnimationCurve;

	private Rect _cachedCurveBounds;

	public bool IsCachedAnimationCurveDirty { get; set; } = true;

	public Vector2[] CachedCurve { get; set; }

	public void RefreshCachedAnimationCurve()
	{
		if (Keys != null && (IsCachedAnimationCurveDirty || _cachedAnimationCurve == null))
		{
			IsCachedAnimationCurveDirty = false;
			if (_cachedAnimationCurve == null)
			{
				_cachedAnimationCurve = new AnimationCurve();
			}
			_cachedAnimationCurve.preWrapMode = PreWrapMode;
			_cachedAnimationCurve.postWrapMode = PostWrapMode;
			_cachedAnimationCurve.keys = new Keyframe[0];
			ParaKeyframe[] keys = Keys;
			foreach (ParaKeyframe paraKeyframe in keys)
			{
				_cachedAnimationCurve.AddKey(new Keyframe
				{
					time = paraKeyframe.Time,
					value = paraKeyframe.Value,
					inTangent = paraKeyframe.InTangent,
					outTangent = paraKeyframe.OutTangent,
					inWeight = paraKeyframe.InWeight,
					outWeight = paraKeyframe.OutWeight,
					weightedMode = paraKeyframe.WeightedMode
				});
			}
			int num = Mathf.Clamp(Resolution, 2, 1000);
			CachedCurve = new Vector2[num];
			_cachedCurveBounds = GetCurveBounds();
			for (int j = 0; j < num; j++)
			{
				float t = (float)j / ((float)num - 1f);
				float num2 = Mathf.Lerp(_cachedCurveBounds.xMin, _cachedCurveBounds.xMax, t);
				CachedCurve[j] = new Vector2(num2, _cachedAnimationCurve.Evaluate(num2));
			}
		}
	}

	public float Evaluate(float time, bool preciseMode = false)
	{
		RefreshCachedAnimationCurve();
		if (preciseMode)
		{
			return _cachedAnimationCurve.Evaluate(time);
		}
		return EvaluateFromCachedCurvePoints(time);
	}

	private float EvaluateFromCachedCurvePoints(float time)
	{
		time = Mathf.Clamp(time, _cachedCurveBounds.xMin, _cachedCurveBounds.xMax);
		float num = Remap(time, _cachedCurveBounds.xMin, _cachedCurveBounds.xMax, 0f, 1f);
		int num2 = CachedCurve.Length;
		if (num <= 0f)
		{
			return CachedCurve[0].y;
		}
		if (num >= 1f)
		{
			return CachedCurve[num2 - 1].y;
		}
		float num3 = 1f / ((float)num2 - 1f);
		int num4 = (int)(num / num3);
		int num5 = num4 + 1;
		float t = (num - (float)num4 * num3) / num3;
		return Mathf.Lerp(CachedCurve[num4].y, CachedCurve[num5].y, t);
		static float Remap(float value, float from1, float to1, float from2, float to2)
		{
			return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
		}
	}

	public Rect GetCurveBounds()
	{
		Rect result = new Rect(Vector2.zero, Vector2.zero);
		if (Keys == null)
		{
			return result;
		}
		bool flag = false;
		ParaKeyframe[] keys = Keys;
		foreach (ParaKeyframe obj in keys)
		{
			float time = obj.Time;
			float value = obj.Value;
			if (!flag || time > result.xMax)
			{
				result.xMax = time;
			}
			if (!flag || time < result.xMin)
			{
				result.xMin = time;
			}
			if (!flag || value > result.yMax)
			{
				result.yMax = value;
			}
			if (!flag || value < result.yMin)
			{
				result.yMin = value;
			}
			flag = true;
		}
		return result;
	}

	public AnimationCurve GetAnimationCurve()
	{
		RefreshCachedAnimationCurve();
		return _cachedAnimationCurve;
	}

	public void AddKey(float time, float value)
	{
		RefreshCachedAnimationCurve();
		_cachedAnimationCurve.AddKey(time, value);
		Keys = new ParaKeyframe[_cachedAnimationCurve.keys.Length];
		for (int i = 0; i < Keys.Length; i++)
		{
			Keyframe keyframe = _cachedAnimationCurve.keys[i];
			Keys[i] = new ParaKeyframe
			{
				Time = keyframe.time,
				Value = keyframe.value,
				InTangent = keyframe.inTangent,
				OutTangent = keyframe.outTangent,
				InWeight = keyframe.inWeight,
				OutWeight = keyframe.outWeight,
				WeightedMode = keyframe.weightedMode
			};
		}
		IsCachedAnimationCurveDirty = true;
	}
}
