using System.Collections.Generic;
using Setting;

public class OpenOccupationOffersUIProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.OccupationOffers == null || outcome.OccupationOffers.Length == 0 || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		UIOccupationOffers uIOccupationOffers = UI.Get<UIOccupationOffers>(data.PlayerIndex);
		List<OccupationOffer> list = new List<OccupationOffer>();
		Occupations occupations = Settings.Get<Occupations>();
		UlongAndGuid[] occupationOffers = outcome.OccupationOffers;
		foreach (UlongAndGuid ulongAndGuid in occupationOffers)
		{
			OccupationOffer occupationOfferByGUID = occupations.GetOccupationOfferByGUID(ulongAndGuid);
			if (occupationOfferByGUID != null)
			{
				list.Add(occupationOfferByGUID);
			}
		}
		uIOccupationOffers.Init(data.CharacterGUID, list.ToArray());
		uIOccupationOffers.Show();
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Open occupation offers UI";
	}
}
