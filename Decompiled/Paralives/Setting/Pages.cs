using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Pages : SettingBase
{
	[Header("Pages")]
	public Page[] AllPages;

	[SettingItemReference(typeof(Pages), "AllPages", true)]
	public ulong HelpMenuRootPage;

	[SettingItemReference(typeof(Pages), "AllPages", true)]
	public ulong HelpMenuDefaultPage;

	[Header("Font styles")]
	public PageFontStyle[] AllFontSizes;

	[SettingItemReference(typeof(Pages), "AllFontSizes", true)]
	public ulong DefaultFontStyle;

	[SettingItemReference(typeof(Pages), "AllFontSizes", true)]
	public ulong DefaultImageLegendFontStyle;

	public Page GetPageByGUID(ulong guid)
	{
		if (AllPages == null)
		{
			return null;
		}
		Page[] allPages = AllPages;
		foreach (Page page in allPages)
		{
			if (page.GUID == guid)
			{
				return page;
			}
		}
		return null;
	}

	public Page GetPageByDisplayName(string displayName)
	{
		if (AllPages == null)
		{
			return null;
		}
		Page[] allPages = AllPages;
		foreach (Page page in allPages)
		{
			if (page.DisplayName == displayName)
			{
				return page;
			}
		}
		if (ulong.TryParse(displayName.Trim(), out var result))
		{
			allPages = AllPages;
			foreach (Page page2 in allPages)
			{
				if (page2.GUID == result)
				{
					return page2;
				}
			}
		}
		return null;
	}

	public PageFontStyle GetFontStyleByGUID(ulong guid)
	{
		if (AllFontSizes == null)
		{
			return null;
		}
		if (guid != 0L)
		{
			PageFontStyle[] allFontSizes = AllFontSizes;
			foreach (PageFontStyle pageFontStyle in allFontSizes)
			{
				if (pageFontStyle.GUID == guid)
				{
					return pageFontStyle;
				}
			}
		}
		return null;
	}
}
