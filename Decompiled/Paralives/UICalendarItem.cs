using Setting;
using UnityEngine;

public class UICalendarItem : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransformOfParentContainer;

	public RectTransform RectTransform;

	public TranslatedText TranslatedTextEventName;

	public void InitPreProgrammedEvent(CalendarEvent calendarEvent)
	{
		TranslatedTextEventName.Key = "CalendarEvent_" + calendarEvent.DisplayName;
		Init(calendarEvent.StartTime, calendarEvent.DefaultDuration);
	}

	public void InitSavedGameEvent(AssetSavedGameCalendarEvent savedGameCalendarEvent, CalendarEvent calendarEvent)
	{
		TranslatedTextEventName.Key = "CalendarEvent_" + calendarEvent.DisplayName;
		Init(savedGameCalendarEvent.StartParaTime % 1440f, savedGameCalendarEvent.Duration);
	}

	private void Init(float startTime, float duration)
	{
		RectTransform.sizeDelta = new Vector2(RectTransformOfParentContainer.sizeDelta.x, RectTransformOfParentContainer.sizeDelta.y * duration / 1440f);
		float num = startTime / 1440f;
		RectTransform.anchoredPosition = new Vector2(0f, RectTransformOfParentContainer.sizeDelta.y * 0.5f - RectTransformOfParentContainer.sizeDelta.y * num);
	}

	protected override void OnListItemClicked()
	{
	}
}
