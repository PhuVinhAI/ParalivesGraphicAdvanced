using System.Collections.Generic;
using Setting;

public class AddCalendarEventProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ulong num = data.LotGUID;
		if (num == 0L)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
			if (characterByGUID != null)
			{
				num = characterByGUID.Data.LastFrequentedLotGUID;
			}
			if (num == 0L)
			{
				List<ulong> ownedLotsOfCharacterHousehold = HouseholdManager.Instance.GetOwnedLotsOfCharacterHousehold(characterByGUID);
				if (ownedLotsOfCharacterHousehold.Count <= 0)
				{
					return _errorResult;
				}
				num = ownedLotsOfCharacterHousehold[0];
			}
		}
		CalendarEventManager.Instance.AddCalendarEventOnLot(outcome.CalendarEvent, num);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "Not Set";
		CalendarEvent calendarEventByGUID = Settings.Get<CalendarEvents>().GetCalendarEventByGUID(outcome.CalendarEvent);
		text = ((calendarEventByGUID != null) ? calendarEventByGUID.DisplayName : "Null");
		return "Add calendar event " + text;
	}
}
