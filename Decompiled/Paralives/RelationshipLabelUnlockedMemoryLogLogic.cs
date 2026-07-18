using System.Collections.Generic;
using Setting;
using UnityEngine;

public class RelationshipLabelUnlockedMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.RelationshipLabelGUID == newMemory.RelationshipLabelGUID)
		{
			return oldMemory.OtherCharacterGUID == newMemory.OtherCharacterGUID;
		}
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.RelationshipLabelGUID != 0L)
		{
			return data.RelationshipLabelGUID == trigger.RelationshipLabelGUID;
		}
		return true;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(memory.Data.RelationshipLabelGUID);
		list.Add((labelByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("RelationshipLabel_" + labelByGUID.DisplayName));
		AssetCharacter character = AssetManager.Instance.GetCharacter(memory.Data.OtherCharacterGUID);
		list.Add((character == null) ? GetUnknownSubject() : character.Data.FullName);
		return ("UIMemories_RelationshipLabelUnlocked", list, null);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(trigger.RelationshipLabelGUID);
		if (labelByGUID != null)
		{
			text = labelByGUID.DisplayName;
		}
		return "Relationship Label " + text + " unlocked";
	}
}
