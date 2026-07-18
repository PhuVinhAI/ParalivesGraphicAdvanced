using Setting;

public class HasCompletedNumberOfWorkdaysSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		int num = 0;
		float num2 = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num3 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num3 >= 0; num3--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num3];
			if (assetCharacterMemoryLogSaveData.StartTime < num2)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsAtOccupation && (requirement.Occupation == 0L || requirement.Occupation == assetCharacterMemoryLogSaveData.Data.OccupationGUID))
			{
				Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(assetCharacterMemoryLogSaveData.Data.OccupationGUID);
				if (occupationByGUID != null && (requirement.Domain == 0L || occupationByGUID.Domains.Contains(requirement.Domain)))
				{
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
					num++;
				}
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num = 0;
		for (int num2 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsAtOccupation && (requirement.Occupation == 0L || requirement.Occupation == assetCharacterMemoryLogSaveData.Data.OccupationGUID))
			{
				Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(assetCharacterMemoryLogSaveData.Data.OccupationGUID);
				if (occupationByGUID != null && (requirement.Domain == 0L || occupationByGUID.Domains.Contains(requirement.Domain)))
				{
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
					if (ParaTime.TotalMinutes - assetCharacterMemoryLogSaveData.EndTime > 1f)
					{
						num++;
					}
				}
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: (float)num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(requirement.Occupation);
		OccupationDomain domainByGUID = Settings.Get<Occupations>().GetDomainByGUID(requirement.Domain);
		string text = ((requirement.Occupation == 0L) ? "[OCCUPATION]" : ((occupationByGUID != null) ? ("in " + occupationByGUID.DisplayName) : "[NULL]"));
		string text2 = ((requirement.Domain == 0L) ? "[DOMAIN]" : ((domainByGUID != null) ? ("in " + domainByGUID.DisplayName + " domain") : "[NULL]"));
		return $"Has completed {requirement.Rule} {requirement.Value} workdays {((requirement.Occupation != 0L && requirement.Domain == 0L) ? text : text2)}";
	}
}
