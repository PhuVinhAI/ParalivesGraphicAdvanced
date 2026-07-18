using Setting;

public class EquipmentWornMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.EquipmentGUID == newMemory.EquipmentGUID;
	}

	public override bool IsBaseTriggerMet(BrainTrigger trigger, MemoryLogTrigger logTrigger, MemoryData data)
	{
		if (trigger.EquipmentGUID != 0L && data.EquipmentGUID != trigger.EquipmentGUID)
		{
			return false;
		}
		return logTrigger != trigger.MemoryLogTrigger;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		EquipmentItem equipmentByGUID = Settings.Get<Equipment>().GetEquipmentByGUID(trigger.EquipmentGUID);
		if (equipmentByGUID != null)
		{
			text = equipmentByGUID.DisplayName;
		}
		return trigger.MemoryLogTrigger.ToString() + " Equipment " + text + " worn";
	}
}
