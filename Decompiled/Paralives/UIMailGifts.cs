using Setting;
using UnityEngine;

public class UIMailGifts : MonoBehaviour
{
	public UIList GiftList;

	private MailboxLetterData _letterData;

	public void InitGifts(MailboxLetterData letterData)
	{
		_letterData = letterData;
		Letter letterByGUID = Settings.Get<Mailbox>().GetLetterByGUID(letterData.LetterGUID);
		int index = 0;
		UlongAndGuid[] gifts = letterByGUID.Gifts;
		foreach (UlongAndGuid ulongAndGuid in gifts)
		{
			bool isOpened = false;
			foreach (ulong openedGift in _letterData.OpenedGifts)
			{
				if (openedGift == ulongAndGuid)
				{
					isOpened = true;
				}
			}
			UIGiftItem itemAtIndex = GiftList.GetItemAtIndex<UIGiftItem>(index++);
			itemAtIndex.InitItem(ulongAndGuid, isOpened, 0uL);
			itemAtIndex.OnUIGiftItemOpened += RemoveFromData;
		}
		if (letterByGUID.MoneyGift != 0)
		{
			bool isOpened2 = false;
			foreach (ulong openedGift2 in _letterData.OpenedGifts)
			{
				if (openedGift2 == 0L)
				{
					isOpened2 = true;
				}
			}
			UIGiftItem itemAtIndex2 = GiftList.GetItemAtIndex<UIGiftItem>(index++);
			itemAtIndex2.InitMoney(letterByGUID.MoneyGift, isOpened2, 0uL);
			itemAtIndex2.OnUIGiftItemOpened += RemoveFromData;
		}
		GiftList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public void RemoveFromData(ulong itemGUID)
	{
		_letterData.OpenedGifts.Add(itemGUID);
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			if (currentPlayerHouseholdLot != null)
			{
				currentPlayerHouseholdLot.IsSaveDirty = true;
			}
		}
	}
}
