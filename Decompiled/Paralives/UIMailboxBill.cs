using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIMailboxBill : MonoBehaviour
{
	[Header("References")]
	public UIList UIListBillElements;

	public RectTransform BillableElementListContent;

	public TranslatedText TranslatedTextTotalCost;

	public GameObject PayButton;

	public GameObject PaidLabel;

	private int _lastBillableElementCount = -1;

	private ulong _currentBillGUID;

	private ulong _lotGUID;

	private UIMailbox _uiMail;

	public void Init(UIMailbox ui, ulong billGUID, ulong lotGUID)
	{
		_uiMail = ui;
		_currentBillGUID = billGUID;
		_lotGUID = lotGUID;
	}

	private void Update()
	{
		AssetBillData billByGUID = BillManager.Instance.GetBillByGUID(_currentBillGUID);
		UpdatePaidUI(billByGUID.WasPaid);
		int num = 0;
		Bills bills = Settings.Get<Bills>();
		List<ulong> ownedLots = HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots;
		int num2 = 0;
		foreach (AssetBillableElementValue billableElement in billByGUID.BillableElements)
		{
			BillableElement billableElementByGUID = bills.GetBillableElementByGUID(billableElement.GUID);
			if (billableElementByGUID != null && (!billableElementByGUID.UniquePerHousehold || ownedLots[0] == _lotGUID))
			{
				int num3 = 0;
				int num4 = 0;
				switch (billableElementByGUID.BillType)
				{
				case BillableElementType.ContextRequirement:
					num += Mathf.RoundToInt(billableElement.EvaluatedValue);
					break;
				case BillableElementType.ItemUsage:
				case BillableElementType.SpontaneousUsage:
					num3 = Mathf.RoundToInt(billableElement.ValueUsed * billableElementByGUID.CostPerUnit);
					num4 = Mathf.RoundToInt(billableElement.ValueProduced * billableElementByGUID.CostPerUnit);
					num += num3;
					num += num4;
					break;
				}
				if (num3 != 0 || num4 != 0 || billableElement.EvaluatedValue != 0f)
				{
					UIListBillElements.GetItemAtIndex<UIMailboxBillElement>(num2).Init(billableElement);
					num2++;
				}
			}
		}
		TranslatedTextTotalCost.SetParameters(FormatService.GetMoney(num, includePlusSign: true, colorMoney: true));
		UIListBillElements.DeactivateAndPoolAllItemsAtIndexAndAfter(num2);
		if (num2 != _lastBillableElementCount)
		{
			_lastBillableElementCount = num2;
			LayoutRebuilder.ForceRebuildLayoutImmediate(BillableElementListContent);
		}
	}

	public void OnPayClicked()
	{
		AssetLot lot = AssetManager.Instance.GetAsset(_lotGUID) as AssetLot;
		if (!BillManager.Instance.PayBill(_currentBillGUID, lot))
		{
			UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIProfileError_NotEnoughForBill"));
		}
		else
		{
			_uiMail.OnClickTutorialBillsOk();
		}
	}

	public void UpdatePaidUI(bool wasPaid)
	{
		PayButton.SetActive(!wasPaid);
		PaidLabel.SetActive(wasPaid);
	}
}
