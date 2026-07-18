using Unity.Mathematics;

public class Float2AndGuidSetter : SetterAdHoc
{
	public Float2AndGuidSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetValue(float2 value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(float2), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
