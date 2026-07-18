using Unity.Mathematics;

public class EquipmentDecalSectionDataSetter : SetterAdHoc
{
	public EquipmentDecalSectionDataSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDecalSectionGUID(ulong decalSectionGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DecalSectionGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(decalSectionGUID);
	}

	public void SetDefaultPosition(int2 defaultPosition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultPosition", typeof(int2), -1, 0uL));
		Setter.SetFieldValue(defaultPosition);
	}

	public void SetDefaultScale(float defaultScale)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultScale", typeof(float), -1, 0uL));
		Setter.SetFieldValue(defaultScale);
	}

	public void SetDefaultRotation(float defaultRotation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultRotation", typeof(float), -1, 0uL));
		Setter.SetFieldValue(defaultRotation);
	}

	public void SetDefaultFlip(bool2 defaultFlip)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultFlip", typeof(bool2), -1, 0uL));
		Setter.SetFieldValue(defaultFlip);
	}
}
