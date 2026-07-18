using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class UITooltipGenericSimple : UIWindow
{
	[Header("References")]
	public TranslatedText TranslatedText;

	public RectTransformPlacement TooltipPlacement;

	[Header("Layout Rebuilding for ContentSizeFitters")]
	public RectTransform PanelRectTransform;

	public RectTransform TextRectTransform;

	public TooltipOpenerBase TooltipOpener;

	public void Show(RectTransform sourceRectTransform, string translationKey, params string[] TranslationParameters)
	{
		TranslatedText.Key = translationKey;
		TranslatedText.SetBaseParametersOff();
		if (TranslationParameters != null && TranslationParameters.Length != 0)
		{
			TranslatedText.SetParameters(TranslationParameters);
		}
		Show();
		LayoutRebuilder.ForceRebuildLayoutImmediate(TextRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(PanelRectTransform);
		TooltipPlacement.Place(sourceRectTransform);
	}

	public void Show(RectTransform sourceRectTransform, string translationKey, float4 translationParameters, params string[] extraParameters)
	{
		TranslatedText.Key = translationKey;
		TranslatedText.SetBaseParameters(translationParameters);
		if (extraParameters != null && extraParameters.Length != 0)
		{
			TranslatedText.SetParameters(extraParameters);
		}
		Show();
		LayoutRebuilder.ForceRebuildLayoutImmediate(TextRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(PanelRectTransform);
		TooltipPlacement.Place(sourceRectTransform);
	}

	public void ShowWithoutKey(RectTransform sourceRectTransform, string textToShow)
	{
		TranslatedText.ForceTextOverride(textToShow);
		Show();
		LayoutRebuilder.ForceRebuildLayoutImmediate(TextRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(PanelRectTransform);
		TooltipPlacement.Place(sourceRectTransform);
	}

	public void UpdateText(string translationKey, params string[] TranslationParameters)
	{
		TranslatedText.Key = translationKey;
		if (TranslationParameters != null && TranslationParameters.Length != 0)
		{
			TranslatedText.SetParameters(TranslationParameters);
		}
	}

	public static string FormatGenericSimpleTooltipTitle(string title)
	{
		return "<size=150%><color=#FFB51F>" + title + "</color></size>";
	}
}
