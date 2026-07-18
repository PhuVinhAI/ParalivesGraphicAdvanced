using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CalendarEventManager : MonoBehaviour
{
	public static CalendarEventManager Instance;

	private CalendarEvents _setting;

	private void Awake()
	{
		_setting = Settings.Get<CalendarEvents>();
		Instance = this;
	}

	private void Update()
	{
		_setting = Settings.Get<CalendarEvents>();
	}

	public void AddCalendarEventOnLot(ulong calendarEvent, ulong lot, float delay = 0f)
	{
		CalendarEvent calendarEventByGUID = _setting.GetCalendarEventByGUID(calendarEvent);
		if (calendarEventByGUID != null)
		{
			Logger<CalendarEventManager>.GetLogger()?.LogLot(lot, $"Adding calendar event {calendarEventByGUID.DisplayName} to lot {lot} with delay of {delay} minutes.", "AddCalendarEventOnLot", 27, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\CalendarEventManager.cs");
			List<AssetSavedGameCalendarEvent> calendarEvents = SavedGameManager.Instance.CurrentSavedGame.Data.CalendarEvents;
			calendarEvents.Add(new AssetSavedGameCalendarEvent
			{
				InstanceID = ((calendarEvents.Count == 0) ? 1 : (calendarEvents[calendarEvents.Count - 1].InstanceID + 1)),
				CalendarEventGUID = calendarEventByGUID.GUID,
				StartParaTime = ParaTime.TotalMinutes + delay,
				Duration = calendarEventByGUID.DefaultDuration,
				Lot = lot
			});
		}
	}

	public bool HasTicketForLotAndEvent(ulong calendarEventGUID, ulong lotGUID)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return false;
		}
		CalendarEvent calendarEventByGUID = _setting.GetCalendarEventByGUID(calendarEventGUID);
		foreach (AssetSavedGameCalendarEvent calendarEvent in SavedGameManager.Instance.CurrentSavedGame.Data.CalendarEvents)
		{
			if (calendarEvent.CalendarEventGUID == calendarEventGUID && calendarEvent.Lot == lotGUID && ParaTime.TotalMinutes >= calendarEvent.StartParaTime && ParaTime.TotalMinutes < calendarEvent.StartParaTime + calendarEvent.Duration)
			{
				if (!calendarEventByGUID.IsLimitedTicketCountEvent)
				{
					return true;
				}
				if (calendarEvent.ClaimedTickets < calendarEventByGUID.TicketCount)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int ClaimTicketForEventAtLot(ulong calendarEventGUID, ulong lotGUID)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return -1;
		}
		CalendarEvent calendarEventByGUID = _setting.GetCalendarEventByGUID(calendarEventGUID);
		foreach (AssetSavedGameCalendarEvent calendarEvent in SavedGameManager.Instance.CurrentSavedGame.Data.CalendarEvents)
		{
			if (calendarEvent.CalendarEventGUID == calendarEventGUID && calendarEvent.Lot == lotGUID && ParaTime.TotalMinutes >= calendarEvent.StartParaTime && ParaTime.TotalMinutes < calendarEvent.StartParaTime + calendarEvent.Duration)
			{
				if (!calendarEventByGUID.IsLimitedTicketCountEvent)
				{
					calendarEvent.ClaimedTickets++;
					return calendarEvent.InstanceID;
				}
				if (calendarEvent.ClaimedTickets < calendarEventByGUID.TicketCount)
				{
					calendarEvent.ClaimedTickets++;
					return calendarEvent.InstanceID;
				}
			}
		}
		return -1;
	}
}
