using Setting;

public class SetIsRelievingNeedProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.NeedToAffect == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(data.CharacterGUID), MemoryLogType.IsRelievingNeed, new MemoryData
		{
			NeedGUID = outcome.NeedToAffect
		});
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.NeedToAffect == 0L)
		{
			return "Set [No Need Set] to relieving";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(outcome.NeedToAffect);
		if (needByGUID == null)
		{
			return "Set [Null] to relieving";
		}
		return "Set " + needByGUID.DisplayName + " to relieving";
	}
}
