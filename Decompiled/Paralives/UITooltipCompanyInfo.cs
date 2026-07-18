using Setting;
using UnityEngine;

public class UITooltipCompanyInfo : UIWindow
{
	[Header("References")]
	public RectTransformPlacement TooltipPlacement;

	public TranslatedText TranslatedTextCompanyName;

	private TooltipOpenerCompanyInfo _tooltipOpenerCompanyInfo;

	public void Show(TooltipOpenerCompanyInfo tooltipOpenerCompanyInfo, RectTransform sourceRectTransform)
	{
		_tooltipOpenerCompanyInfo = tooltipOpenerCompanyInfo;
		Show();
		TooltipPlacement.Place(sourceRectTransform);
		Company companyByGUID = Settings.Get<Occupations>().GetCompanyByGUID(_tooltipOpenerCompanyInfo.CompanyGUID);
		if (companyByGUID != null)
		{
			TranslatedTextCompanyName.Key = "CompanyName_" + companyByGUID.DisplayName;
		}
		else
		{
			TranslatedTextCompanyName.Key = "ERROR_COMPANY_NOT_FOUND";
		}
	}
}
