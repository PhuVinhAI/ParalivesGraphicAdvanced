using System.Collections.Generic;
using Setting;

public class SwatchesSetter : SetterBase
{
	public SwatchesSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Swatches>();
		Type = typeof(Swatches);
	}

	public SwatchGroupSetter SwatchGroups_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGroups", typeof(SwatchGroup[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGroups", typeof(SwatchGroup), index, guid));
		return new SwatchGroupSetter
		{
			Setter = this
		};
	}

	public void SwatchGroups_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGroups", typeof(SwatchGroup[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void SwatchGroups_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGroups", typeof(SwatchGroup[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public SwatchSetter AllSwatches_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSwatches", typeof(Swatch[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSwatches", typeof(Swatch), index, guid));
		return new SwatchSetter
		{
			Setter = this
		};
	}

	public void AllSwatches_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSwatches", typeof(Swatch[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllSwatches_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSwatches", typeof(Swatch[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public PaletteSetter Palettes_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Palettes", typeof(Palette[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Palettes", typeof(Palette), index, guid));
		return new PaletteSetter
		{
			Setter = this
		};
	}

	public void Palettes_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Palettes", typeof(Palette[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Palettes_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Palettes", typeof(Palette[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public PaletteColorSetter PaletteColors_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PaletteColors", typeof(PaletteColor[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("PaletteColors", typeof(PaletteColor), index, guid));
		return new PaletteColorSetter
		{
			Setter = this
		};
	}

	public void PaletteColors_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PaletteColors", typeof(PaletteColor[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void PaletteColors_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PaletteColors", typeof(PaletteColor[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ColorZoneNameSetter ColorZoneNames_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneNames", typeof(ColorZoneName[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneNames", typeof(ColorZoneName), index, guid));
		return new ColorZoneNameSetter
		{
			Setter = this
		};
	}

	public void ColorZoneNames_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneNames", typeof(ColorZoneName[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ColorZoneNames_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ColorZoneNames", typeof(ColorZoneName[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public AutoRecoloringRuleSetter AutoColoingRules_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutoColoingRules", typeof(AutoRecoloringRule[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutoColoingRules", typeof(AutoRecoloringRule), index, guid));
		return new AutoRecoloringRuleSetter
		{
			Setter = this
		};
	}

	public void AutoColoingRules_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutoColoingRules", typeof(AutoRecoloringRule[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AutoColoingRules_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutoColoingRules", typeof(AutoRecoloringRule[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetSwatchListModDirty(bool swatchListModDirty)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchListModDirty", typeof(bool), -1, 0uL));
		SetFieldValue(swatchListModDirty);
	}

	public void SetPaletteModDirty(bool paletteModDirty)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PaletteModDirty", typeof(bool), -1, 0uL));
		SetFieldValue(paletteModDirty);
	}

	public void SetAutoColoringModDirty(bool autoColoringModDirty)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutoColoringModDirty", typeof(bool), -1, 0uL));
		SetFieldValue(autoColoringModDirty);
	}

	public SwatchesSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
