using Setting;

public class ActionPerformedAloneNumberOfTimesSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		MustFlag = false;
		float timeSince = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		data.TimeSince = timeSince;
		return EvaluateSince(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID != null && socialGroupByGUID.CharactersInGroup.Count > 1)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num = 0;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && !(assetCharacterMemoryLogSaveData.EndTime >= ParaTime.TotalMinutes) && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction)
			{
				if (MustFlag)
				{
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TimeMultiplier;
				}
				num++;
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "";
		if (requirement.TimePeriodSinceInMinutes != 0f)
		{
			text = " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		if (requirement.RecentAction == 0L)
		{
			return $"Action [...] performed alone {requirement.Rule} {requirement.Value} times{text}";
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return $"Action [NULL] performed alone {requirement.Rule} {requirement.Value} times{text}";
		}
		return $"Action [{actionByGUID.DisplayName}] performed alone {requirement.Rule} {requirement.Value} times{text}";
	}
}
