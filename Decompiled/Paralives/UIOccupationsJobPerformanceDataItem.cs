using UnityEngine;
using UnityEngine.UI;

public class UIOccupationsJobPerformanceDataItem : UIListItemBase
{
	public TooltipOpenerSimple Tooltip;

	public TranslatedText Label;

	public Image ImageThumbs;

	public Sprite ThumbsUp;

	public Sprite ThumbsDown;

	public void Refresh(string labelKey, string translationKey, bool isGood, string[] translationParameters = null)
	{
		Label.Key = labelKey;
		ImageThumbs.sprite = (isGood ? ThumbsUp : ThumbsDown);
		Tooltip.TranslationKeyOfTextToShow = translationKey;
		if (translationParameters != null)
		{
			Tooltip.SetTranslationParameters(translationParameters);
		}
	}
}
