using Setting;
using UnityEngine;

public class UIOccupationsSchedule : MonoBehaviour
{
	public UIList UIListScheduleDays;

	public TranslatedText ScheduleHours;

	public void Refresh(AssetCharacter character, int occupationIndex)
	{
		AssetCharacterOccupationData occupationData = character.Data.Occupations[occupationIndex];
		(ScheduleDaysOfWeek, OccupiedHours) scheduleModifiedWithExtras = OccupationsManager.Instance.GetScheduleModifiedWithExtras(character, occupationIndex);
		for (int i = 0; i < 7; i++)
		{
			ScheduleDaysOfWeek scheduleDaysOfWeek = (ScheduleDaysOfWeek)(1 << i);
			bool isWorked = scheduleModifiedWithExtras.Item1.HasFlag(scheduleDaysOfWeek);
			UIListScheduleDays.GetOrReplaceItemAtIndex<UIOccupationsScheduleItem>(i).Refresh(occupationData, i, isWorked);
		}
		UIListScheduleDays.DeactivateAndPoolAllItemsAtIndexAndAfter(7);
		string formattedTime = ParaTime.GetFormattedTime(scheduleModifiedWithExtras.Item2.StartTime);
		string formattedTime2 = ParaTime.GetFormattedTime(scheduleModifiedWithExtras.Item2.StartTime + scheduleModifiedWithExtras.Item2.Duration);
		ScheduleHours.SetParameters(formattedTime, formattedTime2);
	}
}
