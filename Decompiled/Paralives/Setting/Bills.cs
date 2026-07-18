using UnityEngine;

namespace Setting;

public class Bills : SettingBase
{
	[Dangerous(false, 0f)]
	public bool EnableBills = true;

	[Header("Bill Period")]
	[Tooltip("Day of the week in which the bill will be processed and invoiced for the next Mail")]
	public DayOfTheWeek DayOfWeekOfProcess;

	[Tooltip("Time of the day in which the bill will be procesed")]
	[Minutes(false)]
	public float TimeOfProcess;

	[Minutes(true)]
	public float TimeToPayBill;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong OutageNotification;

	[Header("Bills")]
	public BillableElement[] BillableElements;

	[Header("Usage Level")]
	public UsageLevel[] UsageLevels;

	[Header("Bill Formatting")]
	[TranslatedText("BillLine_", "")]
	public string UsageConsumed;

	[TranslatedText("BillLine_", "")]
	public string UsageProduced;

	[TranslatedText("BillLine_", "")]
	public string UsageConsumedProduced;

	[Header("Currency Format")]
	public Color MoneyColorPositive;

	public Color MoneyColorNegative;

	public BillableElement GetBillableElementByGUID(ulong guid)
	{
		BillableElement[] billableElements = BillableElements;
		foreach (BillableElement billableElement in billableElements)
		{
			if (billableElement.GUID == guid)
			{
				return billableElement;
			}
		}
		return null;
	}

	public UsageLevel GetUsageByGUID(ulong guid)
	{
		UsageLevel[] usageLevels = UsageLevels;
		foreach (UsageLevel usageLevel in usageLevels)
		{
			if (usageLevel.GUID == guid)
			{
				return usageLevel;
			}
		}
		return null;
	}
}
