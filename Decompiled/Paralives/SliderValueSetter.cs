public class SliderValueSetter : SetterAdHoc
{
	public SliderValueSetter Reset()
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

	public void SetValue(float value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(float), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
