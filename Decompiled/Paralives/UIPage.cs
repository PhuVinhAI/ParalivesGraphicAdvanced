using Setting;
using UnityEngine;

public class UIPage : MonoBehaviour
{
	[Header("References")]
	public UIList UIListPageElements;

	public Page CurrentPage { get; set; }

	public int LastUsedPageVideoRenderTextureIndex { get; set; }

	public void Update()
	{
		Pages pagesSettings = Settings.Get<Pages>();
		int index = 0;
		LastUsedPageVideoRenderTextureIndex = -1;
		if (CurrentPage != null && CurrentPage.Elements != null)
		{
			PageElement[] elements = CurrentPage.Elements;
			foreach (PageElement pageElement in elements)
			{
				UIListPageElements.GetItemAtIndex<UIPageElement>(index++).Init(this, pageElement, pagesSettings);
			}
		}
		UIListPageElements.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}
}
