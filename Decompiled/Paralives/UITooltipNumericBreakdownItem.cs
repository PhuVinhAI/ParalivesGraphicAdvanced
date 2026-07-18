using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITooltipNumericBreakdownItem : UIListItemBase
{
	[Header("References")]
	public Image ImageBackground;

	public Image ImageBackgroundOutline;

	public TextMeshProUGUI LabelAmount;

	public TextMeshProUGUI LabelDescription;

	public TranslatedText DescriptionTranslatedText;

	private int _lastAmount = int.MinValue;

	private int _lastAmountTheme = -1;

	public void Init(UITooltipNumericBreakdown UITooltipNumericBreakdown, int amount, string translationKey, UITooltipNumericBreakdownColorThemeType amountTheme)
	{
		if (amount != _lastAmount)
		{
			string arg = ((amountTheme == UITooltipNumericBreakdownColorThemeType.GreenMultiplier) ? "x" : "");
			string text = $"{arg}{amount}";
			LabelAmount.text = text;
			_lastAmount = amount;
		}
		if (amountTheme != (UITooltipNumericBreakdownColorThemeType)_lastAmountTheme)
		{
			UITooltipNumericBreakdown.SetTheme(amountTheme, ImageBackground, ImageBackgroundOutline, LabelAmount);
			_lastAmountTheme = (int)amountTheme;
		}
		DescriptionTranslatedText.Key = translationKey;
	}
}
