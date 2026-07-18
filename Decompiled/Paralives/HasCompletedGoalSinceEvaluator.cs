using Setting;

public class HasCompletedGoalSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num2 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num2];
			if (!(assetCharacterMemoryLogSaveData.EndTime < num) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.GoalCompleted && (requirement.Goal == 0L || requirement.Goal == assetCharacterMemoryLogSaveData.Data.GoalGUID))
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(requirement.Goal);
		if (requirement.Goal == 0L)
		{
			return "Completed any goal in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		if (goalByGUID != null)
		{
			return "Completed the goal " + goalByGUID.DisplayName + " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		return "Completed the goal [NULL] in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
	}
}
