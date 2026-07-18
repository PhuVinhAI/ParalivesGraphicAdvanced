using System.Collections.Generic;
using Setting;

public class EquipmentSetter : SetterBase
{
	public EquipmentSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Equipment>();
		Type = typeof(Equipment);
	}

	public EquipmentItemSetter EquipmentItems_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentItems", typeof(EquipmentItem[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentItems", typeof(EquipmentItem), index, guid));
		return new EquipmentItemSetter
		{
			Setter = this
		};
	}

	public void EquipmentItems_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentItems", typeof(EquipmentItem[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void EquipmentItems_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentItems", typeof(EquipmentItem[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetSkinTagForDefaultOpacityOverrideCaculation(ulong skinTagForDefaultOpacityOverrideCaculation)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SkinTagForDefaultOpacityOverrideCaculation", typeof(ulong), -1, 0uL));
		SetFieldValue(skinTagForDefaultOpacityOverrideCaculation);
	}

	public EquipmentSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
