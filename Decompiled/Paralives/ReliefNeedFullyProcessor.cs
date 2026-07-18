using Setting;

public class ReliefNeedFullyProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (outcome.NeedToAffect == 0L)
		{
			Need[] allNeeds = Settings.Get<Needs>().AllNeeds;
			foreach (Need need in allNeeds)
			{
				NeedManager.Instance.ChangeNeedByValue(need.GUID, character, NeedManager.Instance.GetNeedCap(need.GUID, character));
			}
		}
		else
		{
			NeedManager.Instance.ChangeNeedByValue(outcome.NeedToAffect, character, NeedManager.Instance.GetNeedCap(outcome.NeedToAffect, character));
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.NeedToAffect == 0L)
		{
			return "Fully relieve all needs";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(outcome.NeedToAffect);
		if (needByGUID == null)
		{
			return "Fully relieve [Null] need";
		}
		return "Fully relieve [" + needByGUID.DisplayName + "] need";
	}
}
