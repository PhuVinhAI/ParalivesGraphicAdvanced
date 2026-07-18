public class AutoEquipSliderDeltaLogicSetter : SetterAdHoc
{
	public AutoEquipSliderDeltaLogicSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetSlider1(ulong slider1)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Slider1", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(slider1);
	}

	public void SetSlider2(ulong slider2)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Slider2", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(slider2);
	}

	public void SetSliderDeltaThreshold(float sliderDeltaThreshold)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SliderDeltaThreshold", typeof(float), -1, 0uL));
		Setter.SetFieldValue(sliderDeltaThreshold);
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
