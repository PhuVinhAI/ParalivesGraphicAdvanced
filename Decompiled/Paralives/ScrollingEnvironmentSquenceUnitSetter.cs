public class ScrollingEnvironmentSquenceUnitSetter : SetterAdHoc
{
	public ScrollingEnvironmentSquenceUnitSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetScrollingEnvironmentUnit(ulong scrollingEnvironmentUnit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScrollingEnvironmentUnit", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(scrollingEnvironmentUnit);
	}

	public void SetOverideFliped(bool overideFliped)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverideFliped", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overideFliped);
	}

	public void SetFliped(bool fliped)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Fliped", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(fliped);
	}
}
