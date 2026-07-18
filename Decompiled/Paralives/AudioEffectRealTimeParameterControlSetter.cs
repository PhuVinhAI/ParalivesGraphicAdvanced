using Paralives.UIAnimations;
using Setting;

public class AudioEffectRealTimeParameterControlSetter : SetterAdHoc
{
	public ParaAnimationCurveSetter Curve
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Curve", typeof(ParaAnimationCurve), -1, 0uL));
			return new ParaAnimationCurveSetter
			{
				Setter = Setter
			};
		}
	}

	public AudioEffectRealTimeParameterControlSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetParameter(RealTimeParameterControlTypes parameter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Parameter", typeof(RealTimeParameterControlTypes), -1, 0uL));
		Setter.SetFieldValue(parameter);
	}

	public void SetVariable(AudioVariableTypes variable)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Variable", typeof(AudioVariableTypes), -1, 0uL));
		Setter.SetFieldValue(variable);
	}

	public void SetMustBeInAllTheseModes(AudioSystemGameMode mustBeInAllTheseModes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustBeInAllTheseModes", typeof(AudioSystemGameMode), -1, 0uL));
		Setter.SetFieldValue(mustBeInAllTheseModes);
	}

	public void SetMustBeInAnyOfTheseModes(AudioSystemGameMode mustBeInAnyOfTheseModes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustBeInAnyOfTheseModes", typeof(AudioSystemGameMode), -1, 0uL));
		Setter.SetFieldValue(mustBeInAnyOfTheseModes);
	}

	public void SetMustBeInNoneOfTheseModes(AudioSystemGameMode mustBeInNoneOfTheseModes)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustBeInNoneOfTheseModes", typeof(AudioSystemGameMode), -1, 0uL));
		Setter.SetFieldValue(mustBeInNoneOfTheseModes);
	}

	public void SetExpectedValueRangeStart(float expectedValueRangeStart)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExpectedValueRangeStart", typeof(float), -1, 0uL));
		Setter.SetFieldValue(expectedValueRangeStart);
	}

	public void SetExpectedValueRangeEnd(float expectedValueRangeEnd)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExpectedValueRangeEnd", typeof(float), -1, 0uL));
		Setter.SetFieldValue(expectedValueRangeEnd);
	}

	public void SetCurveType(CurveType curveType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CurveType", typeof(CurveType), -1, 0uL));
		Setter.SetFieldValue(curveType);
	}

	public void SetEaseType(AnimationEasing.EaseType easeType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EaseType", typeof(AnimationEasing.EaseType), -1, 0uL));
		Setter.SetFieldValue(easeType);
	}

	public void SetStartVolume(float startVolume)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartVolume", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startVolume);
	}

	public void SetEndVolume(float endVolume)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndVolume", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endVolume);
	}

	public void SetStartPitch(float startPitch)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartPitch", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startPitch);
	}

	public void SetEndPitch(float endPitch)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndPitch", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endPitch);
	}

	public void SetStartLowPassCutoffFrenquency(float startLowPassCutoffFrenquency)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartLowPassCutoffFrenquency", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startLowPassCutoffFrenquency);
	}

	public void SetEndLowPassCutoffFrenquency(float endLowPassCutoffFrenquency)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndLowPassCutoffFrenquency", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endLowPassCutoffFrenquency);
	}

	public void SetStartLowPassResonanceQ(float startLowPassResonanceQ)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartLowPassResonanceQ", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startLowPassResonanceQ);
	}

	public void SetEndLowPassResonanceQ(float endLowPassResonanceQ)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndLowPassResonanceQ", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endLowPassResonanceQ);
	}

	public void SetStartHighPassCutoffFrenquency(float startHighPassCutoffFrenquency)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartHighPassCutoffFrenquency", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startHighPassCutoffFrenquency);
	}

	public void SetEndHighPassCutoffFrenquency(float endHighPassCutoffFrenquency)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndHighPassCutoffFrenquency", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endHighPassCutoffFrenquency);
	}

	public void SetStartHighPassResonanceQ(float startHighPassResonanceQ)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartHighPassResonanceQ", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startHighPassResonanceQ);
	}

	public void SetEndHighPassResonanceQ(float endHighPassResonanceQ)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndHighPassResonanceQ", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endHighPassResonanceQ);
	}

	public void SetStartStereoPan(float startStereoPan)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartStereoPan", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startStereoPan);
	}

	public void SetEndStereoPan(float endStereoPan)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndStereoPan", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endStereoPan);
	}

	public void SetStartSpatialBlend(float startSpatialBlend)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartSpatialBlend", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startSpatialBlend);
	}

	public void SetEndSpatialBlend(float endSpatialBlend)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndSpatialBlend", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endSpatialBlend);
	}
}
