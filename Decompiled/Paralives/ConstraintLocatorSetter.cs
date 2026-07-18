using Setting;
using Unity.Mathematics;

public class ConstraintLocatorSetter : SetterAdHoc
{
	public ConstraintLocatorSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetType(ConstraintLocatorType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(ConstraintLocatorType), -1, 0uL));
		Setter.SetFieldValue(type);
	}

	public void SetCharacterLocatorGUID(ulong characterLocatorGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterLocatorGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterLocatorGUID);
	}

	public void SetItemLocatorGUID(ulong itemLocatorGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ItemLocatorGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(itemLocatorGUID);
	}

	public void SetConstraintName(string constraintName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ConstraintName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(constraintName);
	}

	public void SetPosition(float3 position)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Position", typeof(float3), -1, 0uL));
		Setter.SetFieldValue(position);
	}

	public void SetRotation(float3 rotation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Rotation", typeof(float3), -1, 0uL));
		Setter.SetFieldValue(rotation);
	}
}
