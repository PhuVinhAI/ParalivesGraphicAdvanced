using Unity.Mathematics;

public class BoneAnchorSetter : SetterAdHoc
{
	public BoneAnchorSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetName(string name)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Name", typeof(string), -1, 0uL));
		Setter.SetFieldValue(name);
	}

	public void SetOffset(float3 offset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Offset", typeof(float3), -1, 0uL));
		Setter.SetFieldValue(offset);
	}
}
