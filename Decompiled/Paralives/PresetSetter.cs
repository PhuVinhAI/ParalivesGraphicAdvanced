using System.Collections.Generic;
using Setting;

public class PresetSetter : SetterBase
{
	public PresetSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Preset>();
		Type = typeof(Preset);
	}

	public PresetItemSetter Presets_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Presets", typeof(PresetItem[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Presets", typeof(PresetItem), index, guid));
		return new PresetItemSetter
		{
			Setter = this
		};
	}

	public void Presets_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Presets", typeof(PresetItem[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Presets_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Presets", typeof(PresetItem[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public PresetResetterSetter PresetResetters_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PresetResetters", typeof(PresetResetter[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("PresetResetters", typeof(PresetResetter), index, guid));
		return new PresetResetterSetter
		{
			Setter = this
		};
	}

	public void PresetResetters_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PresetResetters", typeof(PresetResetter[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void PresetResetters_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PresetResetters", typeof(PresetResetter[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public PresetSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
