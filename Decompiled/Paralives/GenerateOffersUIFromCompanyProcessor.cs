using Setting;

public class GenerateOffersUIFromCompanyProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		Company companyByGUID = Settings.Get<Occupations>().GetCompanyByGUID(outcome.Company);
		if (companyByGUID == null)
		{
			return _errorResult;
		}
		OccupationOffer[] occupationOffers = OccupationsManager.Instance.GenerateOccupationOffersFromCompany(companyByGUID);
		UIOccupationOffers uIOccupationOffers = UI.Get<UIOccupationOffers>(data.PlayerIndex);
		uIOccupationOffers.Init(data.CharacterGUID, occupationOffers);
		uIOccupationOffers.Show();
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Company == 0L)
		{
			return "Generate offers UI from company [No Company Set]";
		}
		Company companyByGUID = Settings.Get<Occupations>().GetCompanyByGUID(outcome.Company);
		if (companyByGUID == null)
		{
			return "Generate offers UI from company [Null]";
		}
		return "Generate offers UI from company " + companyByGUID.DisplayName;
	}
}
