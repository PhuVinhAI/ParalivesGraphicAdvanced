using TMPro;
using UnityEngine;

public class PageFontStyleSetter : SetterAdHoc
{
	public PageFontStyleSetter Reset()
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

	public void SetSize(float size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Size", typeof(float), -1, 0uL));
		Setter.SetFieldValue(size);
	}

	public void SetColor(Color color)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Color", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(color);
	}

	public void SetStyle(FontStyles style)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Style", typeof(FontStyles), -1, 0uL));
		Setter.SetFieldValue(style);
	}

	public void SetTextAlignment(TextAlignmentOptions textAlignment)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextAlignment", typeof(TextAlignmentOptions), -1, 0uL));
		Setter.SetFieldValue(textAlignment);
	}
}
