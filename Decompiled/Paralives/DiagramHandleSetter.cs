public class DiagramHandleSetter : SetterAdHoc
{
	public DiagramHandleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetXPosition(float xPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("XPosition", typeof(float), -1, 0uL));
		Setter.SetFieldValue(xPosition);
	}

	public void SetYPosition(float yPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("YPosition", typeof(float), -1, 0uL));
		Setter.SetFieldValue(yPosition);
	}

	public void SetHandleScale(float handleScale)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HandleScale", typeof(float), -1, 0uL));
		Setter.SetFieldValue(handleScale);
	}

	public void SetHandleIcon(ulong handleIcon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HandleIcon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(handleIcon);
	}

	public void SetBodySlider(ulong bodySlider)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BodySlider", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(bodySlider);
	}
}
