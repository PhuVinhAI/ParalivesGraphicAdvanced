using System;
using System.Collections.Generic;
using UnityEngine;

public class UICalendar : UIWindow
{
	[Header("References")]
	public UIList UIListWeeks;

	public RectTransform ButtonChangeCalendarMode;

	public TranslatedText TranslatedTextCalendarMode;

	public CalendarMode CalendarMode { get; private set; } = CalendarMode.Week;

	public int ObservedDayIndex { get; private set; }

	private void Update()
	{
		if (base.IsVisible)
		{
			int index = 0;
			int num = ((CalendarMode != CalendarMode.Month) ? 1 : 4);
			for (int i = 0; i < num; i++)
			{
				UIListWeeks.GetItemAtIndex<UICalendarWeek>(index++).Init(CalendarMode, ObservedDayIndex, i * 7);
			}
			UIListWeeks.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
			TranslatedTextCalendarMode.Key = "UICalendar_Mode" + CalendarMode;
		}
	}

	protected override void OnShow()
	{
		ObservedDayIndex = ParaTime.Day;
	}

	public void OnButtonChangeMode()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		foreach (CalendarMode type in Enum.GetValues(typeof(CalendarMode)))
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UICalendar_Mode" + type),
				ClickAction = delegate
				{
					SetCalendarMode(type);
				}
			});
		}
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(ButtonChangeCalendarMode, itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void SetCalendarMode(CalendarMode calendarMode)
	{
		CalendarMode = calendarMode;
	}

	public override void Back()
	{
		Hide();
	}
}
