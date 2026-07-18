using Paralives.UIAnimations;

public class AudioSpatializationSetter : SetterAdHoc
{
	public ParaAnimationCurveSetter AudioAttenationBasedOnDistance
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioAttenationBasedOnDistance", typeof(ParaAnimationCurve), -1, 0uL));
			return new ParaAnimationCurveSetter
			{
				Setter = Setter
			};
		}
	}

	public ParaAnimationCurveSetter LowPassCuttoffFrenquencyBasedOnDistance
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LowPassCuttoffFrenquencyBasedOnDistance", typeof(ParaAnimationCurve), -1, 0uL));
			return new ParaAnimationCurveSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioSpatializationSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetMaxDistance(float maxDistance)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxDistance", typeof(float), -1, 0uL));
		Setter.SetFieldValue(maxDistance);
	}

	public void SetAudioCurveType(CurveType audioCurveType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioCurveType", typeof(CurveType), -1, 0uL));
		Setter.SetFieldValue(audioCurveType);
	}

	public void SetAudioEaseType(AnimationEasing.EaseType audioEaseType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioEaseType", typeof(AnimationEasing.EaseType), -1, 0uL));
		Setter.SetFieldValue(audioEaseType);
	}

	public void SetAffectLowPass(bool affectLowPass)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AffectLowPass", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(affectLowPass);
	}

	public void SetLowPassCutoffFrenquency(float lowPassCutoffFrenquency)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LowPassCutoffFrenquency", typeof(float), -1, 0uL));
		Setter.SetFieldValue(lowPassCutoffFrenquency);
	}

	public void SetLowPassCurveType(CurveType lowPassCurveType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LowPassCurveType", typeof(CurveType), -1, 0uL));
		Setter.SetFieldValue(lowPassCurveType);
	}

	public void SetLowPassEaseType(AnimationEasing.EaseType lowPassEaseType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LowPassEaseType", typeof(AnimationEasing.EaseType), -1, 0uL));
		Setter.SetFieldValue(lowPassEaseType);
	}
}
