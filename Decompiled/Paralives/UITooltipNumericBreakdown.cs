using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITooltipNumericBreakdown : UIWindow
{
	[Header("References")]
	public TranslatedText TranslatedTextTitle;

	public RectTransformPlacement TooltipPlacement;

	public UIList UIListBreakdownItems;

	public Image TotalAmountImageBackground;

	public Image TotalAmountImageBackgroundOutline;

	public TextMeshProUGUI TotalAmountLabel;

	[Header("Layout Rebuilding for ContentSizeFitters")]
	public RectTransform PanelRectTransform;

	[Header("Themes")]
	public UITooltipNumericBreakdownColorTheme ThemeNeutral;

	public UITooltipNumericBreakdownColorTheme ThemeBlue;

	public UITooltipNumericBreakdownColorTheme ThemeGreen;

	public UITooltipNumericBreakdownColorTheme ThemeRed;

	private int _lastTotalAmountTheme = -1;

	public void RefreshHeader(string totalAmount, UITooltipNumericBreakdownColorThemeType totalAmountTheme)
	{
		TotalAmountLabel.text = totalAmount;
		if (totalAmountTheme != (UITooltipNumericBreakdownColorThemeType)_lastTotalAmountTheme)
		{
			SetTheme(totalAmountTheme, TotalAmountImageBackground, TotalAmountImageBackgroundOutline, TotalAmountLabel);
			_lastTotalAmountTheme = (int)totalAmountTheme;
		}
	}

	public void SetTheme(UITooltipNumericBreakdownColorThemeType themeType, Image imageBackground, Image imageBackgroundOutline, TextMeshProUGUI label)
	{
		UITooltipNumericBreakdownColorTheme uITooltipNumericBreakdownColorTheme = null;
		switch (themeType)
		{
		case UITooltipNumericBreakdownColorThemeType.Neutral:
			uITooltipNumericBreakdownColorTheme = ThemeNeutral;
			break;
		case UITooltipNumericBreakdownColorThemeType.Blue:
			uITooltipNumericBreakdownColorTheme = ThemeBlue;
			break;
		case UITooltipNumericBreakdownColorThemeType.Green:
		case UITooltipNumericBreakdownColorThemeType.GreenMultiplier:
			uITooltipNumericBreakdownColorTheme = ThemeGreen;
			break;
		case UITooltipNumericBreakdownColorThemeType.Red:
			uITooltipNumericBreakdownColorTheme = ThemeRed;
			break;
		}
		if (uITooltipNumericBreakdownColorTheme != null)
		{
			imageBackground.color = uITooltipNumericBreakdownColorTheme.ColorBackground;
			imageBackgroundOutline.color = uITooltipNumericBreakdownColorTheme.ColorBackgroundOutline;
			label.color = uITooltipNumericBreakdownColorTheme.ColorText;
		}
	}
}
