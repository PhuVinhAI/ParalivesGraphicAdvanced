using Setting;

public class SomeoneIsInMyAuraMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.AuraGUID == newMemory.AuraGUID)
		{
			return oldMemory.OtherCharacterGUID == newMemory.OtherCharacterGUID;
		}
		return false;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.AuraGUID != 0L)
		{
			return data.AuraGUID == trigger.AuraGUID;
		}
		return true;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		Aura auraByGUID = Settings.Get<Auras>().GetAuraByGUID(trigger.AuraGUID);
		if (auraByGUID != null)
		{
			text = auraByGUID.DisplayName;
		}
		return trigger.MemoryLogTrigger.ToString() + " SomeoneIsInMyAura " + text;
	}
}
