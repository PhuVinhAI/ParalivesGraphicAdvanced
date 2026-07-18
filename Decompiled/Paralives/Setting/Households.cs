using UnityEngine;

namespace Setting;

public class Households : SettingBase
{
	public int MaxCharactersInHousehold = 8;

	[Tooltip("If checked, characters must have a first name and a last name and all personality traits configured before players can leave the character creator")]
	[Dangerous(false, 0f)]
	public bool CheckNewCharacterValidity = true;

	[Tooltip("If checked, a household must have at least one character from a lifestage with the 'RequiredToExitCharacterCreation' flag")]
	[Dangerous(false, 0f)]
	public bool CheckNewHouseholdLifestages = true;

	[Tooltip("When a household purchases their first lot, this event is added to the calendar in OnFirstLotPurchasedEventAddedDelay minutes")]
	[SettingItemReference(typeof(CalendarEvents), "AllCalendarEvents", true)]
	public ulong OnFirstLotPurchasedEventAdded;

	[Minutes(true)]
	public float OnFirstLotPurchasedEventAddedDelay;

	[Header("Debug")]
	[Tooltip("If checked, adds a button to switch households above the build/live mode toggle button")]
	[Dangerous(true, 0f)]
	public bool CanSwitchHouseholdAtAllTimes;
}
