using System.Collections.Generic;
using Setting;
using UnityEngine;

public class LotBillPayedMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		return logTrigger == MemoryLogTrigger.OnEnd;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		BillableElement billableElementByGUID = Settings.Get<Bills>().GetBillableElementByGUID(memory.Data.BillElementGUID);
		list.Add((billableElementByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("BillableElement_" + billableElementByGUID.DisplayName));
		list.Add(memory.Data.Value.ToString());
		return ("UIMemories_LotBillPayed", list, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		return "Bill Paid";
	}
}
