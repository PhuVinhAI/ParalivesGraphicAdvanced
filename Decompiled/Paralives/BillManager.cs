using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class BillManager
{
	private static readonly Lazy<BillManager> lazy = new Lazy<BillManager>(() => new BillManager());

	public static BillManager Instance => lazy.Value;

	private BillManager()
	{
	}

	public AssetBillData GetBillByGUID(ulong billGUID)
	{
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			if (currentPlayerHouseholdLot == null)
			{
				continue;
			}
			foreach (AssetBillData bill in currentPlayerHouseholdLot.Data.Bills)
			{
				if (bill.GUID == billGUID)
				{
					return bill;
				}
			}
		}
		return null;
	}

	public AssetBillData GetMostRecentBillInLot(AssetLot lot)
	{
		List<AssetBillData> bills = lot.Data.Bills;
		if (bills != null && bills.Count > 0)
		{
			return bills[bills.Count - 1];
		}
		return AddBillToLot(lot);
	}

	public AssetBillData AddBillToLot(AssetLot lot)
	{
		Bills bills = Settings.Get<Bills>();
		AssetBillData assetBillData = new AssetBillData
		{
			GUID = AssetManager.GetNewGUID(),
			InvoicedTimestamp = ParaTime.TotalMinutes + (float)GetRemainingMinutesForPeriod(bills),
			CreatedTimestamp = ParaTime.TotalMinutes,
			BillableElements = new List<AssetBillableElementValue>()
		};
		BillableElement[] billableElements = bills.BillableElements;
		foreach (BillableElement billableElement in billableElements)
		{
			assetBillData.BillableElements.Add(new AssetBillableElementValue
			{
				GUID = billableElement.GUID,
				ValueUsed = 0f,
				ValueProduced = 0f
			});
		}
		lot.Data.Bills.Add(assetBillData);
		lot.IsSaveDirty = true;
		return assetBillData;
	}

	public void AddUsageToBill(AssetLot lot, BillableElement bill, UsageLevel usage)
	{
		AssetBillData mostRecentBillInLot = GetMostRecentBillInLot(lot);
		int count = mostRecentBillInLot.BillableElements.Count;
		for (int i = 0; i < count; i++)
		{
			AssetBillableElementValue assetBillableElementValue = mostRecentBillInLot.BillableElements[i];
			if (assetBillableElementValue.GUID == bill.GUID)
			{
				if (usage.UnitUsagePerMinute <= 0f)
				{
					assetBillableElementValue.ValueUsed += usage.UnitUsagePerMinute * ParaTime.DeltaMinute;
				}
				else
				{
					assetBillableElementValue.ValueProduced += usage.UnitUsagePerMinute * ParaTime.DeltaMinute;
				}
			}
		}
		lot.IsSaveDirty = true;
	}

	public void AddFlatUsageToBill(AssetLot lot, BillableElement bill, float value)
	{
		AssetBillData mostRecentBillInLot = GetMostRecentBillInLot(lot);
		int count = mostRecentBillInLot.BillableElements.Count;
		for (int i = 0; i < count; i++)
		{
			AssetBillableElementValue assetBillableElementValue = mostRecentBillInLot.BillableElements[i];
			if (assetBillableElementValue.GUID == bill.GUID)
			{
				if (value <= 0f)
				{
					assetBillableElementValue.ValueUsed += value;
				}
				else
				{
					assetBillableElementValue.ValueProduced += value;
				}
			}
		}
		lot.IsSaveDirty = true;
	}

	public void InvoiceBill(AssetLot lot)
	{
		AssetBillData mostRecentBillInLot = GetMostRecentBillInLot(lot);
		mostRecentBillInLot.Invoiced = true;
		foreach (AssetBillableElementValue billableElement in mostRecentBillInLot.BillableElements)
		{
			BillableElement billableElementByGUID = Settings.Get<Bills>().GetBillableElementByGUID(billableElement.GUID);
			if (billableElementByGUID.BillType == BillableElementType.ContextRequirement && billableElementByGUID.ContextRequirement != null && billableElementByGUID.ContextRequirement.Type != ContextRequirementType.Undefined)
			{
				billableElement.EvaluatedValue = ContextEvaluationManager.Instance.EvaluateFloat(billableElementByGUID.ContextRequirement, new ContextData
				{
					LotGUID = lot.GUID
				});
			}
		}
		mostRecentBillInLot.InvoicedTimestamp = ParaTime.TotalMinutes;
		AddBillToLot(lot);
	}

	public int GetBillAmount(ulong billGUID)
	{
		AssetBillData billByGUID = GetBillByGUID(billGUID);
		int num = 0;
		Bills bills = Settings.Get<Bills>();
		foreach (AssetBillableElementValue billableElement in billByGUID.BillableElements)
		{
			BillableElement billableElementByGUID = bills.GetBillableElementByGUID(billableElement.GUID);
			switch (billableElementByGUID.BillType)
			{
			case BillableElementType.ContextRequirement:
				num += Mathf.RoundToInt(billableElement.EvaluatedValue);
				break;
			case BillableElementType.ItemUsage:
				num += Mathf.RoundToInt(billableElement.ValueUsed * billableElementByGUID.CostPerUnit);
				num += Mathf.RoundToInt(billableElement.ValueProduced * billableElementByGUID.CostPerUnit);
				break;
			}
		}
		return num;
	}

	public bool PayBill(ulong billGUID, AssetLot lot)
	{
		AssetBillData billByGUID = GetBillByGUID(billGUID);
		int billAmount = GetBillAmount(billGUID);
		if (MoneyManager.Instance.Money < Mathf.Abs(billAmount))
		{
			return false;
		}
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(character), MemoryLogType.LotBillPayed, new MemoryData
			{
				LotGUID = lot.GUID,
				Value = billAmount
			});
		}
		MoneyManager.Instance.ChangeMoney(billAmount, 0, "PayBill", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\BillManager.cs", 142, showUI: false);
		UI.Get<UIMailbox>(0).UpdateMoney(billAmount);
		billByGUID.WasPaid = true;
		lot.IsSaveDirty = true;
		return true;
	}

	public AssetBillData GetInvoicedNonSentBill(AssetLot lot)
	{
		foreach (AssetBillData bill in lot.Data.Bills)
		{
			if (!bill.WasSent && bill.Invoiced)
			{
				return bill;
			}
		}
		return null;
	}

	public void InitializeMasterStateToLot(AssetLot lot, BillableElement billableElement = null)
	{
		List<MasterStateData> masterStates = lot.Data.MasterStates;
		if (billableElement != null && billableElement.IsMasterState)
		{
			masterStates.Add(new MasterStateData
			{
				GUID = billableElement.GUID
			});
			return;
		}
		BillableElement[] billableElements = Settings.Get<Bills>().BillableElements;
		foreach (BillableElement billableElement2 in billableElements)
		{
			if (billableElement2.IsMasterState)
			{
				masterStates.Add(new MasterStateData
				{
					GUID = billableElement2.GUID
				});
			}
		}
	}

	public void OutageToLot(AssetLot lot, bool isOutage)
	{
		BillableElement[] billableElements = Settings.Get<Bills>().BillableElements;
		List<MasterStateData> masterStates = lot.Data.MasterStates;
		if (masterStates.Count == 0)
		{
			InitializeMasterStateToLot(lot);
		}
		if (!CheckForDirtyMasterState(masterStates, isOutage))
		{
			return;
		}
		BillableElement[] array = billableElements;
		foreach (BillableElement billableElement in array)
		{
			foreach (MasterStateData item in masterStates)
			{
				if (item.GUID == billableElement.GUID && billableElement.IsMasterState)
				{
					item.HasBillOutage = isOutage;
				}
			}
		}
		if (isOutage)
		{
			NotificationData notificationData = new NotificationData
			{
				NotificationGUID = Settings.Get<Bills>().OutageNotification
			};
			NotificationManager.Instance.ShowNotification(notificationData);
		}
		foreach (ItemObjectRoot item2 in lot.ItemsWithUsageLevel)
		{
			ItemState[] states = Settings.Get<ItemStates>().States;
			foreach (ItemState itemState in states)
			{
				ItemManager.Instance.DirtyStates.AddUnique((item2, itemState.GUID, ItemStateEvent.OnEnter, 0f, false, true));
			}
		}
	}

	private int GetRemainingMinutesForPeriod(Bills billSettings)
	{
		int num = (int)(7 - (ParaTime.DayOfWeek - billSettings.DayOfWeekOfProcess));
		if (num > 7)
		{
			num %= 7;
		}
		int num2 = Mathf.FloorToInt(billSettings.TimeOfProcess - ParaTime.MinutesOfDay);
		return num * 60 * 24 + num2;
	}

	private bool CheckForDirtyMasterState(List<MasterStateData> masterStates, bool isOutage)
	{
		foreach (MasterStateData masterState in masterStates)
		{
			if (masterState.HasBillOutage != isOutage)
			{
				return true;
			}
		}
		return false;
	}
}
