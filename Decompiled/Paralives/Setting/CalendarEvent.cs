using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CalendarEvent : SettingBase
{
	public ulong GUID;

	[TranslatedText("CalendarEvent_", "")]
	public string DisplayName;

	[Minutes(false)]
	public float DefaultDuration = 300f;

	[Header("Player can add the event to the calendar")]
	[Tooltip("For example, they can organize a party by adding this event to their calendar but they can't add CleaningService to their calendar and have to go through the computer interaction")]
	public bool PlayerCanAddToCalendar;

	[Header("Pre-programmed event")]
	[Tooltip("Pre-programmed events are weekly events like a festival on sunday or garbage day every monday")]
	public bool PreProgrammed;

	[VisibilityBasedOnBoolField("PreProgrammed", true)]
	[Minutes(false)]
	public float StartTime;

	[VisibilityBasedOnBoolField("PreProgrammed", true)]
	public DayOfTheWeek DayOfTheWeek;

	[Header("Limited ticket count event")]
	[VisibilityBasedOnBoolField("PreProgrammed", false)]
	public bool IsLimitedTicketCountEvent;

	[Tooltip("Only a certain amount of characters will be able to go that an instance of that event when it's on the calendar")]
	[VisibilityBasedOnBoolField("IsLimitedTicketCountEvent", true)]
	public int TicketCount;
}
