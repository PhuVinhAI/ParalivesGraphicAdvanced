namespace Setting;

public class CalendarEvents : SettingBase
{
	public CalendarEvent[] AllCalendarEvents;

	public CalendarEvent GetCalendarEventByGUID(ulong GUID)
	{
		CalendarEvent[] allCalendarEvents = AllCalendarEvents;
		foreach (CalendarEvent calendarEvent in allCalendarEvents)
		{
			if (calendarEvent.GUID == GUID)
			{
				return calendarEvent;
			}
		}
		return null;
	}
}
