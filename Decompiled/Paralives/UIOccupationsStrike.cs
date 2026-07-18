using TMPro;
using UnityEngine;

public class UIOccupationsStrike : UIListItemBase
{
	public TextMeshProUGUI StrikeText;

	public TooltipOpenerSimple Tooltip;

	public Color ActiveStrikeColor;

	public Color InactiveStrikeColor;

	public void Refresh(bool activeStrike, float expiresIn)
	{
		StrikeText.color = (activeStrike ? ActiveStrikeColor : InactiveStrikeColor);
		Tooltip.TranslationKeyOfTextToShow = (activeStrike ? "UIOccupations_Strikes" : "");
		Tooltip.SetTranslationParameters(FormatService.GetElapsedTimeFromMinutes(expiresIn));
	}
}
