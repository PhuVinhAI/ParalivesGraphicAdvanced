using UnityEngine;
using UnityEngine.UI;

public class UITooltipWithImage : UIWindow
{
	[Header("References")]
	public TranslatedText TranslatedText;

	public RectTransformPlacement TooltipPlacement;

	public Image TooltipImage;

	[Header("Layout Rebuilding for ContentSizeFitters")]
	public RectTransform PanelRectTransform;

	public RectTransform TextRectTransform;

	public void Show(RectTransform sourceRectTransform, Sprite image, string translationKey, params string[] TranslationParameters)
	{
		TranslatedText.Key = translationKey;
		if (TranslationParameters != null && TranslationParameters.Length != 0)
		{
			TranslatedText.SetParameters(TranslationParameters);
		}
		TooltipImage.sprite = image;
		Show();
		LayoutRebuilder.ForceRebuildLayoutImmediate(TextRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(PanelRectTransform);
		TooltipPlacement.Place(sourceRectTransform);
	}
}
