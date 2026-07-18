using Setting;

public class NeedLevelAllowsToPerformUsualTasksEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		ulong need = requirement.Need;
		if (need == 0L)
		{
			Need[] allNeeds = Settings.Get<Needs>().AllNeeds;
			foreach (Need needToCheck in allNeeds)
			{
				if (!IsNeedLevelOk(needToCheck))
				{
					return false;
				}
			}
			return true;
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(need);
		return IsNeedLevelOk(needByGUID);
		bool IsNeedLevelOk(Need need2)
		{
			if (need2 == null)
			{
				return true;
			}
			return !_needManager.IsNeedCritical(need2.GUID, character);
		}
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Need == 0L)
		{
			return "All needs must allow to perform usual tasks";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(requirement.Need);
		if (needByGUID == null)
		{
			return "Need [null] must allow to perform usual tasks";
		}
		return "Need " + needByGUID.DisplayName + " must allow to perform usual tasks";
	}
}
