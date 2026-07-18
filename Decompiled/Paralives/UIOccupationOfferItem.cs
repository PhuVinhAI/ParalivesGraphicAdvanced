using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIOccupationOfferItem : UIListItemBase
{
	public TranslatedText LabelPosition;

	public TranslatedText LabelCompany;

	public TooltipOpenerCompanyInfo TooltipOpenerCompanyInfo1;

	public TooltipOpenerCompanyInfo TooltipOpenerCompanyInfo2;

	public TranslatedText LabelPositionRank;

	public TranslatedText LabelSalary;

	public Image ImageLocation;

	public TooltipOpenerOccupationApplicationPoints TooltipOpenerOccupationApplicationPoints;

	public TooltipOpenerSimple TooltipCurrentSalary;

	public Color PositiveSalaryDifference;

	public Color NegativeSalaryDifference;

	public GameObject ImageNotQualified;

	public int OfferIndex { get; private set; }

	public UIOccupationOffers UIOccupationOffers { get; private set; }

	public OccupationOffer Offer { get; private set; }

	private void Update()
	{
		if (TooltipOpenerOccupationApplicationPoints.IsHovered)
		{
			UIOccupationOffers.OfferToDisplay = Offer;
			TooltipOpenerOccupationApplicationPoints.OccupationOffer = Offer;
			TooltipOpenerOccupationApplicationPoints.AssetCharacter = UIOccupationOffers?.Character;
		}
	}

	public void Refresh(UIOccupationOffers uiOccupationOffers, OccupationOffer offer, ulong genderGUID)
	{
		UIOccupationOffers = uiOccupationOffers;
		Occupations occupations = Settings.Get<Occupations>();
		Offer = offer;
		Occupation occupationByGUID = occupations.GetOccupationByGUID(Offer.Occupation);
		Company companyByGUID = occupations.GetCompanyByGUID(occupationByGUID.Company);
		AssetLot lotFromCompany = LotManager.Instance.GetLotFromCompany(companyByGUID.GUID);
		if (lotFromCompany != null && lotFromCompany.ThumbnailSprite != null)
		{
			ImageLocation.sprite = lotFromCompany.ThumbnailSprite;
		}
		LabelPosition.Key = "OccupationName_" + occupationByGUID.DisplayName;
		LabelPosition.SetGenderGUID(genderGUID);
		LabelPositionRank.SetParameters(Offer.StartingRank.ToString() ?? "");
		LabelCompany.Key = "CompanyName_" + companyByGUID.DisplayName;
		TooltipOpenerCompanyInfo1.CompanyGUID = companyByGUID.GUID;
		TooltipOpenerCompanyInfo2.CompanyGUID = companyByGUID.GUID;
		int startingSalary = OccupationsManager.Instance.GetStartingSalary(uiOccupationOffers.Character, occupationByGUID, Offer.StartingRank);
		(bool, int) differenceWithBestCurrentSalary = OccupationsManager.Instance.GetDifferenceWithBestCurrentSalary(uiOccupationOffers.Character, startingSalary);
		Color color = ((differenceWithBestCurrentSalary.Item2 >= 0) ? PositiveSalaryDifference : NegativeSalaryDifference);
		string text = ((differenceWithBestCurrentSalary.Item2 >= 0) ? "+" : "");
		string[] parameters = new string[4]
		{
			startingSalary.ToString(),
			ColorUtility.ToHtmlStringRGB(color),
			text,
			differenceWithBestCurrentSalary.Item2.ToString()
		};
		LabelSalary.Key = (OccupationsManager.Instance.HasAnyOccupation(uiOccupationOffers.Character, activeOnly: true, jobOnly: true) ? "UIOccupationOffers_PerDaySalary" : "UIOccupationOffers_PerDaySalaryNoWork");
		LabelSalary.SetParameters(parameters);
		if (UIOccupationOffers.Character.Data.Occupations != null)
		{
			string text2 = "";
			for (int i = 0; i < UIOccupationOffers.Character.Data.Occupations.Count; i++)
			{
				AssetCharacterOccupationData assetCharacterOccupationData = UIOccupationOffers.Character.Data.Occupations[i];
				if (assetCharacterOccupationData.IsActive)
				{
					Occupation occupationByGUID2 = occupations.GetOccupationByGUID(assetCharacterOccupationData.Occupation);
					string text3 = TranslationManager.Get("OccupationName_" + occupationByGUID2.DisplayName, genderGUID);
					text2 = text2 + TranslationManager.Get("UIOccupationOffers_CurrentSalaryFor", text3) + ": ";
					text2 += OccupationsManager.Instance.GetTotalSalaryForOccupation(UIOccupationOffers.Character, i);
					text2 += "\n";
				}
			}
			TooltipCurrentSalary.TextToShow = text2;
		}
		int characterTotalApplicationPoints = OccupationsManager.Instance.GetCharacterTotalApplicationPoints(UIOccupationOffers.Character, occupationByGUID, Offer);
		ImageNotQualified.SetActive(characterTotalApplicationPoints < Offer.RequiredApplicationPoints);
	}

	public void OnClickOnItem()
	{
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(Offer.Occupation);
		if (OccupationsManager.Instance.GetCharacterTotalApplicationPoints(UIOccupationOffers.Character, occupationByGUID, Offer) < Offer.RequiredApplicationPoints)
		{
			UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileLoseMoney, TranslationManager.Get("UIProfileError_NotQualifiedForJob"));
		}
		else
		{
			OccupationsManager.Instance.TryEnrollToOccupationWithoutConflictingSchedule(Offer.Occupation, UIOccupationOffers.Character, UIOccupationOffers.PlayerOwnerIndex, UIOccupationOffers, Offer.StartingRank);
		}
	}

	public void OnClickPinCompany()
	{
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(Offer.Occupation);
		AssetLot lotFromCompany = LotManager.Instance.GetLotFromCompany(occupationByGUID.Company);
		if (lotFromCompany != null)
		{
			LotManager.Instance.ZoomToMiddleOfLot(lotFromCompany, UIOccupationOffers.PlayerOwnerIndex);
		}
	}
}
