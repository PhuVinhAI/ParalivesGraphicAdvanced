using UnityEngine;

public class PaletteColorSetter : SetterAdHoc
{
	public PaletteColorSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetColor(Color color)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Color", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(color);
	}

	public void SetPalette(ulong palette)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Palette", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(palette);
	}
}
