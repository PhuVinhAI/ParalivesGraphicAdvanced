using UnityEngine;

public class ColorAndGuidSetter : SetterAdHoc
{
	public ColorAndGuidSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetValue(Color value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
