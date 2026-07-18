using System.Collections.Generic;
using Setting;
using UnityEngine;

public class LotItemPurchasedMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.ItemGUID != 0L && data.ItemGUID != trigger.ItemGUID)
		{
			return false;
		}
		return logTrigger == MemoryLogTrigger.OnEnd;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(memory.Data.ItemGUID);
		list.Add((itemByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("Item_" + itemByGUID.DisplayName));
		list.Add(memory.Data.Value.ToString());
		return ("UIMemories_LotItemPurchased", list, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(trigger.ItemGUID);
		if (itemByGUID != null)
		{
			text = itemByGUID.DisplayName;
		}
		return "Item " + text + " purchased";
	}
}
