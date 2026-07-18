public class AutoEquipSliderLogicSetter : SetterAdHoc
{
	public AutoEquipSliderLogicSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetSlider(ulong slider)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Slider", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(slider);
	}

	public void SetSliderThreshold(float sliderThreshold)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SliderThreshold", typeof(float), -1, 0uL));
		Setter.SetFieldValue(sliderThreshold);
	}

	public void SetSliderThresholdOperation(ComparaisonOperator sliderThresholdOperation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SliderThresholdOperation", typeof(ComparaisonOperator), -1, 0uL));
		Setter.SetFieldValue(sliderThresholdOperation);
	}

	public void SetFadeRange(float fadeRange)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FadeRange", typeof(float), -1, 0uL));
		Setter.SetFieldValue(fadeRange);
	}
}
