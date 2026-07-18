public class StoryboardDepthOfFieldSetter : SetterAdHoc
{
	public StoryboardDepthOfFieldSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetFocusDistance(float focusDistance)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FocusDistance", typeof(float), -1, 0uL));
		Setter.SetFieldValue(focusDistance);
	}

	public void SetFocalLength(float focalLength)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FocalLength", typeof(float), -1, 0uL));
		Setter.SetFieldValue(focalLength);
	}

	public void SetAperture(float aperture)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Aperture", typeof(float), -1, 0uL));
		Setter.SetFieldValue(aperture);
	}
}
