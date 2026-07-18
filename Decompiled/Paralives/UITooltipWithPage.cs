using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UITooltipWithPage : UIWindow
{
	[Header("References")]
	public UIPage UIPage;

	public RectTransformPlacement TooltipPlacement;

	[Header("Layout Rebuilding for ContentSizeFitters")]
	public RectTransform PanelRectTransform;

	public void Show(RectTransform sourceRectTransform, Page page)
	{
		UIPage.CurrentPage = page;
		Show();
		UIPage.Update();
		LayoutRebuilder.ForceRebuildLayoutImmediate(PanelRectTransform);
		TooltipPlacement.Place(sourceRectTransform);
	}
}
