using System;
using System.Collections.Generic;

[Serializable]
public class AssetBillData
{
	public ulong GUID;

	public List<AssetBillableElementValue> BillableElements = new List<AssetBillableElementValue>();

	public float InvoicedTimestamp;

	public float CreatedTimestamp;

	public float PaymentDueTimestamp;

	public bool WasPaid;

	public bool WasSent;

	public bool Invoiced;
}
