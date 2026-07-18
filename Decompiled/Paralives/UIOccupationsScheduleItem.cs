using UnityEngine;
using UnityEngine.UI;

public class UIOccupationsScheduleItem : UIListItemBase
{
	public Image BackgroundImage;

	public Sprite WorkedDayImage;

	public Sprite FreeDayImage;

	public TranslatedText LabelDay;

	public RectTransform ArrowIsCurrentDay;

	public RectTransform DayItemRect;

	public Color TextColorWorkedDay;

	public Color TextColorFreeDay;

	public Color ImageColorWorkedDay;

	public Color ImageColorFreeDay;

	public Color ImageColorSkippedDay;

	public Image ImageDayOff;

	public Sprite SpriteDayOff;

	public Sprite SpriteVacationDay;

	public TooltipOpenerSimple TooltipDayOff;

	public void Refresh(AssetCharacterOccupationData occupationData, int day, bool isWorked)
	{
		BackgroundImage.sprite = (isWorked ? WorkedDayImage : FreeDayImage);
		ArrowIsCurrentDay.gameObject.SetActive(ParaTime.DayOfWeek == day);
		LabelDay.Key = "UIOccupations_ScheduleDay_" + (day + 1);
		float num = (0f - DayItemRect.sizeDelta.x) / 2f;
		float num2 = 0f - num;
		float x = ParaTime.MinutesOfDay / 1440f * (num2 - num) + num;
		ArrowIsCurrentDay.anchoredPosition = new Vector2(x, ArrowIsCurrentDay.anchoredPosition.y);
		LabelDay.Text.color = (isWorked ? TextColorWorkedDay : TextColorFreeDay);
		BackgroundImage.color = (isWorked ? ImageColorWorkedDay : ImageColorFreeDay);
		if (!isWorked)
		{
			TooltipDayOff.TranslationKeyOfTextToShow = "UIOccupations_ScheduleDayOff";
			ImageDayOff.gameObject.SetActive(value: false);
			return;
		}
		bool flag = false;
		for (int i = ParaTime.DayOfWeek; i < ParaTime.DayOfWeek + 7; i++)
		{
			if (i % 7 != day)
			{
				continue;
			}
			int num3 = i - ParaTime.DayOfWeek;
			foreach (NextSkippedDay nextSkippedDay in occupationData.NextSkippedDays)
			{
				if (nextSkippedDay.NextDay == num3)
				{
					flag = true;
					if (nextSkippedDay.NextDay == 0 && OccupationsManager.Instance.HasBeenHiredToday(occupationData))
					{
						ImageDayOff.sprite = SpriteDayOff;
						TooltipDayOff.TranslationKeyOfTextToShow = "UIOccupations_ScheduleWorkDontStartToday";
					}
					else if (nextSkippedDay.IsPaid)
					{
						ImageDayOff.sprite = SpriteVacationDay;
						TooltipDayOff.TranslationKeyOfTextToShow = "UIOccupations_ScheduleVacationDay";
					}
					else
					{
						ImageDayOff.sprite = SpriteDayOff;
						TooltipDayOff.TranslationKeyOfTextToShow = "UIOccupations_ScheduleUnpaidVacationDay";
					}
				}
			}
		}
		if (!flag)
		{
			TooltipDayOff.TranslationKeyOfTextToShow = "UIOccupations_ScheduleWorkedDay";
		}
		ImageDayOff.gameObject.SetActive(flag);
	}
}
