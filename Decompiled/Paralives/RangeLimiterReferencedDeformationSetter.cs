public class RangeLimiterReferencedDeformationSetter : SetterAdHoc
{
	public RangeLimiterReferencedDeformationSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDeformationSliderGUID(ulong deformationSliderGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DeformationSliderGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(deformationSliderGUID);
	}

	public void SetWeight(float weight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Weight", typeof(float), -1, 0uL));
		Setter.SetFieldValue(weight);
	}

	public void SetStartValue(float startValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StartValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(startValue);
	}

	public void SetEndValue(float endValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EndValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(endValue);
	}
}
