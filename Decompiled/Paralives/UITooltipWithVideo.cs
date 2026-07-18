using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class UITooltipWithVideo : UIWindow
{
	[Header("References")]
	public TranslatedText TranslatedText;

	public RectTransformPlacement TooltipPlacement;

	public VideoPlayer VideoPlayer;

	[Header("Layout Rebuilding for ContentSizeFitters")]
	public RectTransform PanelRectTransform;

	public RectTransform TextRectTransform;

	public void Show(RectTransform sourceRectTransform, VideoClip videoClip, string translationKey, params string[] TranslationParameters)
	{
		TranslatedText.Key = translationKey;
		if (TranslationParameters != null && TranslationParameters.Length != 0)
		{
			TranslatedText.SetParameters(TranslationParameters);
		}
		VideoPlayer.clip = videoClip;
		Show();
		LayoutRebuilder.ForceRebuildLayoutImmediate(TextRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(PanelRectTransform);
		TooltipPlacement.Place(sourceRectTransform);
	}
}
