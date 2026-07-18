using Setting;

public class WantMemoryLogLogic : MemoryLogLogic
{
	public override bool IsValueMemory => false;

	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.WantGUID == newMemory.WantGUID;
	}

	public override bool IsActionTriggerMet(BrainTrigger trigger, MemoryLogTriggerWithCancelAndComplete actionTrigger, MemoryData data)
	{
		if (trigger.WantGUID != 0L && data.WantGUID != trigger.WantGUID)
		{
			return false;
		}
		if (trigger.WantGUID == 0L && Settings.Get<Wants>().GetWantByGUID(data.WantGUID).WantType == WantTypes.Reaction)
		{
			return false;
		}
		return actionTrigger == trigger.MemoryLogActionTrigger;
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "(any want)";
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(trigger.WantGUID);
		if (wantByGUID != null)
		{
			text = wantByGUID.DisplayName;
		}
		return trigger.MemoryLogActionTrigger.ToString() + " Want " + text;
	}
}
