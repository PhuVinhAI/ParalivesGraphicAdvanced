using System.Collections.Generic;
using System.Linq;
using Setting;

public class GenerateOffersUIForAllCompaniesProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		Occupations occupations = Settings.Get<Occupations>();
		List<OccupationOffer> list = new List<OccupationOffer>();
		Company[] allCompanies = occupations.AllCompanies;
		foreach (Company company in allCompanies)
		{
			OccupationOffer[] array = OccupationsManager.Instance.GenerateOccupationOffersFromCompany(company);
			if (array != null)
			{
				list.AddRange(array.ToList());
			}
		}
		UIOccupationOffers uIOccupationOffers = UI.Get<UIOccupationOffers>(data.PlayerIndex);
		uIOccupationOffers.Init(data.CharacterGUID, list.ToArray(), showFilters: true);
		uIOccupationOffers.Show();
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Generate offers UI from all companies";
	}
}
