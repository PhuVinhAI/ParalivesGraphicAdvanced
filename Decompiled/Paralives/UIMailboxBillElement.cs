using Setting;
using UnityEngine;

public class UIMailboxBillElement : UIListItemBase
{
	[Header("References")]
	public TranslatedText TranslatedTextName;

	public TranslatedText TranslatedTextUnit;

	public TranslatedText TranslatedTextCost;

	private ulong _billGUID;

	public void Init(AssetBillableElementValue billableElement)
	{
		Bills bills = Settings.Get<Bills>();
		BillableElement billableElementByGUID = bills.GetBillableElementByGUID(billableElement.GUID);
		_billGUID = billableElement.GUID;
		TranslatedTextName.Key = "BillableElement_" + billableElementByGUID.DisplayName;
		float num = 0f;
		if (billableElementByGUID.BillType == BillableElementType.ContextRequirement)
		{
			num = billableElement.EvaluatedValue;
			if (billableElementByGUID.BillLineFormat != null && billableElementByGUID.BillLineFormat.TrimEnd() != "")
			{
				TranslatedTextUnit.Key = "BillLine_" + billableElementByGUID.BillLineFormat;
			}
			string money = FormatService.GetMoney(Mathf.Abs(billableElementByGUID.ContextRequirement.Score));
			string text = Mathf.Abs(billableElementByGUID.ContextRequirement.Score * 100f).ToString();
			string money2 = FormatService.GetMoney(Mathf.FloorToInt(Mathf.Abs(num / billableElementByGUID.ContextRequirement.Score)));
			string text2 = Mathf.FloorToInt(Mathf.Abs(num / billableElementByGUID.ContextRequirement.Score)).ToString();
			TranslatedTextUnit.SetParameters(money, text, money2, text2);
		}
		else if (billableElementByGUID.BillType == BillableElementType.ItemUsage)
		{
			string text3 = TranslationManager.Get("BillUnit_" + billableElementByGUID.BillUnitDisplayName);
			num = (billableElement.ValueUsed + billableElement.ValueProduced) * billableElementByGUID.CostPerUnit;
			if (billableElement.ValueProduced == 0f)
			{
				TranslatedTextUnit.Key = "BillLine_" + bills.UsageConsumed;
				TranslatedTextUnit.SetParameters(Mathf.CeilToInt(Mathf.Abs(billableElement.ValueUsed)).ToString(), text3, FormatService.GetMoney(billableElementByGUID.CostPerUnit), text3);
			}
			else if (billableElement.ValueUsed == 0f)
			{
				TranslatedTextUnit.Key = "BillLine_" + bills.UsageProduced;
				TranslatedTextUnit.SetParameters(Mathf.CeilToInt(billableElement.ValueProduced).ToString(), text3, FormatService.GetMoney(billableElementByGUID.CostPerUnit), text3);
			}
			else
			{
				TranslatedTextUnit.Key = "BillLine_" + bills.UsageConsumedProduced;
				TranslatedTextUnit.SetParameters(Mathf.CeilToInt(Mathf.Abs(billableElement.ValueUsed)).ToString(), text3, Mathf.CeilToInt(billableElement.ValueProduced).ToString(), text3, FormatService.GetMoney(billableElementByGUID.CostPerUnit), text3);
			}
		}
		else if (billableElementByGUID.BillType == BillableElementType.SpontaneousUsage)
		{
			string text4 = TranslationManager.Get("BillUnit_" + billableElementByGUID.BillUnitDisplayName);
			string text5 = TranslationManager.Get(billableElementByGUID.BillUnitDescription);
			num = (billableElement.ValueUsed + billableElement.ValueProduced) * billableElementByGUID.CostPerUnit;
			TranslatedTextUnit.Key = "BillLine_SpontaneousUsage";
			TranslatedTextUnit.SetParameters(Mathf.CeilToInt(Mathf.Abs(billableElement.ValueUsed)).ToString(), text4, FormatService.GetMoney(billableElementByGUID.CostPerUnit), text5);
		}
		TranslatedTextCost.SetParameters(FormatService.GetMoney(Mathf.CeilToInt(num), includePlusSign: true, colorMoney: true));
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(_billGUID, base.OnF12SearchCompleted);
	}
}
