using System;
using TMPro;
using UnityEngine;

public class UIOccupationDayItem : MonoBehaviour
{
	[Header("References")]
	public TextMeshProUGUI LabelHours;

	public TextMeshProUGUI LabelDay;

	public void Init(int dayIndex)
	{
		LabelDay.text = Enum.GetName(typeof(DayOfTheWeek), dayIndex);
	}
}
