using UnityEngine;

namespace Setting;

public class Mailbox : SettingBase
{
	[Dangerous(false, 0f)]
	public bool EnableMailbox;

	public Letter[] Letters;

	[Header("Mail references")]
	[SettingItemReference(typeof(Mailbox), "Letters", true)]
	public ulong WelcomeLetter;

	[SettingItemReference(typeof(Mailbox), "Letters", true)]
	public ulong BillLetter;

	[Header("Mail Generation")]
	[Tooltip("The hours and minutes at which new mail is generated each day.")]
	[Minutes(false)]
	public float DeliveryTime;

	[Header("Visual")]
	[AssetInspector(AssetType.Texture)]
	public ulong ImageStamp;

	[AssetInspector(AssetType.Texture)]
	public ulong IconLetterOrPostcard;

	[AssetInspector(AssetType.Texture)]
	public ulong IconPackage;

	[AssetInspector(AssetType.Texture)]
	public ulong IconBill;

	[Header("Stamps")]
	[SettingItemReference(typeof(Collectibles), "Categories", true)]
	public ulong StampCategory;

	public Letter GetLetterByGUID(ulong guid)
	{
		Letter[] letters = Letters;
		foreach (Letter letter in letters)
		{
			if (letter.GUID == guid)
			{
				return letter;
			}
		}
		return null;
	}
}
