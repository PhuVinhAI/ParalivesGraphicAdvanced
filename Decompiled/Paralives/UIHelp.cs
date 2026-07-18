using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIHelp : UIWindow
{
	[Header("References")]
	public UIList UIListHelpSectionTags;

	public UIPage UIPage;

	public ScrollRect PageScrollRect;

	private List<ulong> _expandedPages = new List<ulong>();

	private void Update()
	{
		Pages pageSettings;
		int index;
		ulong rootPage;
		if (base.IsVisible)
		{
			pageSettings = Settings.Get<Pages>();
			index = 0;
			rootPage = pageSettings.HelpMenuRootPage;
			if (pageSettings.AllPages != null)
			{
				InitPages(rootPage, 0);
			}
			UIListHelpSectionTags.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		}
		void InitPages(ulong parentPage, int indentation)
		{
			Page[] allPages = pageSettings.AllPages;
			foreach (Page page in allPages)
			{
				if (page.ParentPage == parentPage && (parentPage == rootPage || _expandedPages.Contains(parentPage)))
				{
					UIListHelpSectionTags.GetItemAtIndex<UIHelpPageItem>(index++).Init(this, page, indentation);
					InitPages(page.GUID, indentation + 1);
				}
			}
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
		if (_expandedPages == null || _expandedPages.Count == 0)
		{
			Pages pages = Settings.Get<Pages>();
			OnPageClicked(pages.GetPageByGUID(pages.HelpMenuDefaultPage));
		}
	}

	public void OnPageClicked(Page page)
	{
		if (_expandedPages.Contains(page.GUID))
		{
			if (page == UIPage.CurrentPage)
			{
				_expandedPages.Remove(page.GUID);
			}
		}
		else
		{
			_expandedPages.Add(page.GUID);
		}
		ExpandParent(page.ParentPage);
		UIPage.CurrentPage = page;
		PageScrollRect.verticalNormalizedPosition = 1f;
		void ExpandParent(ulong parentGUID)
		{
			Page pageByGUID = Settings.Get<Pages>().GetPageByGUID(parentGUID);
			if (pageByGUID != null)
			{
				_expandedPages.AddUnique(pageByGUID.GUID);
				ExpandParent(pageByGUID.ParentPage);
			}
		}
	}

	public override void Back()
	{
		Hide();
	}
}
