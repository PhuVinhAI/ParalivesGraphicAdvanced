using Setting;
using TMPro;
using UnityEngine;

public class UICalendarDay : UIListItemBase
{
	[Header("References")]
	public UIList UIListEventItems;

	public TranslatedText TranslatedTextDayOfWeek;

	public TextMeshProUGUI LabelDayIndex;

	public void Init(CalendarMode calendarMode, int observedDayIndex, int dayIndex)
	{
		TranslatedTextDayOfWeek.Key = $"DayOfWeek_{ParaTime.GetDayOfTheWeekIndex(dayIndex * 1440)}";
		LabelDayIndex.text = (dayIndex + 1).ToString();
		CalendarEvents calendarEvents = Settings.Get<CalendarEvents>();
		int index = 0;
		CalendarEvent[] allCalendarEvents = calendarEvents.AllCalendarEvents;
		foreach (CalendarEvent calendarEvent in allCalendarEvents)
		{
			if (calendarEvent.PreProgrammed && dayIndex == (int)calendarEvent.DayOfTheWeek)
			{
				UIListEventItems.GetItemAtIndex<UICalendarItem>(index++).InitPreProgrammedEvent(calendarEvent);
			}
		}
		foreach (AssetSavedGameCalendarEvent calendarEvent2 in SavedGameManager.Instance.CurrentSavedGame.Data.CalendarEvents)
		{
			if (calendarEvent2.StartParaTime >= 1440f * (float)dayIndex && calendarEvent2.StartParaTime < 1440f * (float)(dayIndex + 1))
			{
				UIListEventItems.GetItemAtIndex<UICalendarItem>(index++).InitSavedGameEvent(calendarEvent2, calendarEvents.GetCalendarEventByGUID(calendarEvent2.CalendarEventGUID));
			}
		}
		UIListEventItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}
}
