using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIStoryboardsAddNewElementItem : UIListItemBase
{
	[Header("References")]
	public TooltipOpenerSimple TooltipOpener;

	public Image ImageIcon;

	private StoryboardElementType _type;

	public void Init(UIStoryboards uiStoryboards, StoryboardElementType type)
	{
		_type = type;
		TooltipOpener.TranslationKeyOfTextToShow = "UIStoryboard_Tooltip" + type;
		ImageIcon.sprite = uiStoryboards.GetElementIcon(type);
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		StoryboardManager.Instance.CreateNewStoryboardElementOfType(_type);
	}
}
