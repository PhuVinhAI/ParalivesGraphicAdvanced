using Setting;

public class AnimationRiggingConstraintWeightSetter : SetterAdHoc
{
	public ParaAnimationCurveSetter WeightAnimationCurve
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WeightAnimationCurve", typeof(ParaAnimationCurve), -1, 0uL));
			return new ParaAnimationCurveSetter
			{
				Setter = Setter
			};
		}
	}

	public AnimationRiggingConstraintWeightSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetWeightFunction(AnimationRiggingConstraintsWeightValueType weightFunction)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WeightFunction", typeof(AnimationRiggingConstraintsWeightValueType), -1, 0uL));
		Setter.SetFieldValue(weightFunction);
	}

	public void SetConstantWeight(float constantWeight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstantWeight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(constantWeight);
	}

	public AnimationRiggingConstraintWeightFieldSetter ApplyOnFields_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyOnFields", typeof(AnimationRiggingConstraintWeightField[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyOnFields", typeof(AnimationRiggingConstraintWeightField), index, guid));
		return new AnimationRiggingConstraintWeightFieldSetter
		{
			Setter = Setter
		};
	}

	public void ApplyOnFields_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyOnFields", typeof(AnimationRiggingConstraintWeightField[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ApplyOnFields_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyOnFields", typeof(AnimationRiggingConstraintWeightField[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
