using UnityEngine;

public class UICalendarWeek : UIListItemBase
{
	[Header("References")]
	public UIList UIListDays;

	public void Init(CalendarMode calendarMode, int observedDayIndex, int startDayIndex)
	{
		int index = 0;
		int num = ((calendarMode == CalendarMode.Day) ? 1 : 7);
		for (int i = 0; i < num; i++)
		{
			UIListDays.GetItemAtIndex<UICalendarDay>(index++).Init(calendarMode, observedDayIndex, startDayIndex + i);
		}
		UIListDays.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}
}
