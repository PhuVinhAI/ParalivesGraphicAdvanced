using System.Collections.Generic;
using Setting;

public class GenerateOffersUIFromCurrentLotProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		Occupations occupations = Settings.Get<Occupations>();
		ulong[] occupationsOfLot = OccupationsManager.Instance.GetOccupationsOfLot(data.LotGUID);
		List<OccupationOffer> list = new List<OccupationOffer>();
		if (occupationsOfLot != null)
		{
			ulong[] array = occupationsOfLot;
			foreach (ulong guid in array)
			{
				Company companyByGUID = occupations.GetCompanyByGUID(guid);
				list.AddRange(OccupationsManager.Instance.GenerateOccupationOffersFromCompany(companyByGUID));
			}
		}
		UIOccupationOffers uIOccupationOffers = UI.Get<UIOccupationOffers>(data.PlayerIndex);
		uIOccupationOffers.Init(data.CharacterGUID, list.ToArray());
		uIOccupationOffers.Show();
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Generate offers UI from current lot";
	}
}
