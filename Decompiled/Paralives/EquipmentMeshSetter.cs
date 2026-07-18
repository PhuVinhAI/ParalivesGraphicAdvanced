using System;
using Setting;

public class EquipmentMeshSetter : SetterAdHoc
{
	public ActionSetter ActionTestDeformations
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionTestDeformations", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public EquipmentMeshSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetMeshGUID(ulong meshGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(meshGUID);
	}

	public void SetMeshTickness(MeshTickness meshTickness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshTickness", typeof(MeshTickness), -1, 0uL));
		Setter.SetFieldValue(meshTickness);
	}

	public void SetSide(BodySides side)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Side", typeof(BodySides), -1, 0uL));
		Setter.SetFieldValue(side);
	}

	public UlongAndGuidSetter MeshSlotGUIDs_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshSlotGUIDs", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshSlotGUIDs", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void MeshSlotGUIDs_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshSlotGUIDs", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void MeshSlotGUIDs_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MeshSlotGUIDs", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public SlotBasedVisibilityEntrySetter SlotBasedVisibilityEntries_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SlotBasedVisibilityEntries", typeof(SlotBasedVisibilityEntry[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SlotBasedVisibilityEntries", typeof(SlotBasedVisibilityEntry), index, guid));
		return new SlotBasedVisibilityEntrySetter
		{
			Setter = Setter
		};
	}

	public void SlotBasedVisibilityEntries_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SlotBasedVisibilityEntries", typeof(SlotBasedVisibilityEntry[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SlotBasedVisibilityEntries_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SlotBasedVisibilityEntries", typeof(SlotBasedVisibilityEntry[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
