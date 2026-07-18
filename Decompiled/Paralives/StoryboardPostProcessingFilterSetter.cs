public class StoryboardPostProcessingFilterSetter : SetterAdHoc
{
	public StoryboardPostProcessingFilterSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetFilter(ulong filter)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Filter", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(filter);
	}

	public void SetFilterIntensity(float filterIntensity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FilterIntensity", typeof(float), -1, 0uL));
		Setter.SetFieldValue(filterIntensity);
	}
}
