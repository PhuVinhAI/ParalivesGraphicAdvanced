using System.Collections.Generic;
using Setting;

public class PagesSetter : SetterBase
{
	public PagesSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Pages>();
		Type = typeof(Pages);
	}

	public PageSetter AllPages_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllPages", typeof(Page[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllPages", typeof(Page), index, guid));
		return new PageSetter
		{
			Setter = this
		};
	}

	public void AllPages_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllPages", typeof(Page[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllPages_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllPages", typeof(Page[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetHelpMenuRootPage(ulong helpMenuRootPage)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("HelpMenuRootPage", typeof(ulong), -1, 0uL));
		SetFieldValue(helpMenuRootPage);
	}

	public void SetHelpMenuDefaultPage(ulong helpMenuDefaultPage)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("HelpMenuDefaultPage", typeof(ulong), -1, 0uL));
		SetFieldValue(helpMenuDefaultPage);
	}

	public PageFontStyleSetter AllFontSizes_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFontSizes", typeof(PageFontStyle[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFontSizes", typeof(PageFontStyle), index, guid));
		return new PageFontStyleSetter
		{
			Setter = this
		};
	}

	public void AllFontSizes_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFontSizes", typeof(PageFontStyle[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllFontSizes_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllFontSizes", typeof(PageFontStyle[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetDefaultFontStyle(ulong defaultFontStyle)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultFontStyle", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultFontStyle);
	}

	public void SetDefaultImageLegendFontStyle(ulong defaultImageLegendFontStyle)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultImageLegendFontStyle", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultImageLegendFontStyle);
	}

	public PagesSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
