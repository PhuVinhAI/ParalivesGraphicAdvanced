using System;
using Setting;

public class PresetItemSetter : SetterAdHoc
{
	public ActionSetter ApplyPreset
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ApplyPreset", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter UpdatePreset
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UpdatePreset", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public PresetItemSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetCustomModGUID(ulong customModGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CustomModGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(customModGUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetCharacterModelGUID(ulong characterModelGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterModelGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterModelGUID);
	}

	public void SetCharacterCreatorTag(ulong characterCreatorTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterCreatorTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterCreatorTag);
	}

	public void SetThumbnailGUID(ulong thumbnailGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ThumbnailGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(thumbnailGUID);
	}

	public SliderValueSetter Sliders_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Sliders", typeof(Setting.SliderValue[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Sliders", typeof(Setting.SliderValue), index, guid));
		return new SliderValueSetter
		{
			Setter = Setter
		};
	}

	public void Sliders_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Sliders", typeof(Setting.SliderValue[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Sliders_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Sliders", typeof(Setting.SliderValue[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter EquipmentsToEquip_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentsToEquip", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentsToEquip", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void EquipmentsToEquip_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentsToEquip", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void EquipmentsToEquip_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EquipmentsToEquip", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter OtherPresetsToActivate_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherPresetsToActivate", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherPresetsToActivate", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void OtherPresetsToActivate_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherPresetsToActivate", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void OtherPresetsToActivate_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OtherPresetsToActivate", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetChangesGender(ulong changesGender)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChangesGender", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(changesGender);
	}

	public void SetSwatchToApply(ulong swatchToApply)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchToApply", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(swatchToApply);
	}
}
