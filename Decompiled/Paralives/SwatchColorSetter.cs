using UnityEngine;

public class SwatchColorSetter : SetterAdHoc
{
	public SwatchColorSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetPaletteColor(ulong paletteColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PaletteColor", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(paletteColor);
	}

	public void SetColor(Color color)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Color", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(color);
	}

	public void SetSurfaceOverride(ulong surfaceOverride)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SurfaceOverride", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(surfaceOverride);
	}
}
