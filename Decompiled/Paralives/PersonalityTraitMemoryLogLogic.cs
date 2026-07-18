using System.Collections.Generic;
using Setting;
using UnityEngine;

public class PersonalityTraitMemoryLogLogic : MemoryLogLogic
{
	public override bool ShouldRefresh(AssetCharacterMemoryLogSaveData memory)
	{
		return true;
	}

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.PersonalityTraitGUID == newMemory.PersonalityTraitGUID)
		{
			return oldMemory.Value == newMemory.Value;
		}
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.PersonalityTraitGUID != 0L)
		{
			return data.PersonalityTraitGUID == trigger.PersonalityTraitGUID;
		}
		return true;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		Sprite item = null;
		PersonalityTrait personalityTraitByGUID = Settings.Get<Personalities>().GetPersonalityTraitByGUID(memory.Data.PersonalityTraitGUID);
		list.Add((personalityTraitByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("Trait_" + personalityTraitByGUID.DisplayName));
		list.Add(memory.Data.Value.ToString());
		if (personalityTraitByGUID != null)
		{
			item = AssetManager.Instance.GetSprite(personalityTraitByGUID.Icon);
		}
		return ("UIMemories_PersonalityTrait", list, item);
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		PersonalityTrait personalityTraitByGUID = Settings.Get<Personalities>().GetPersonalityTraitByGUID(trigger.PersonalityTraitGUID);
		if (personalityTraitByGUID != null)
		{
			text = personalityTraitByGUID.DisplayName;
		}
		return "Personality trait " + text + " " + trigger.MemoryLogValueTrigger.ToString() + " " + trigger.Value;
	}
}
