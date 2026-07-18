using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class MuseumDonationReward
{
	public ulong GUID;

	public string DisplayName;

	public int NumberOfDonationsRequired;

	[Header("Rewards")]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemRewarded;

	public int MoneyAmountRewarded;
}
