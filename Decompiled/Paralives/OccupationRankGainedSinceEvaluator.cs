using System.Collections.Generic;
using Setting;

public class OccupationRankGainedSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Occupations occupations = Settings.Get<Occupations>();
		List<AssetCharacterOccupationData> list = new List<AssetCharacterOccupationData>();
		foreach (AssetCharacterOccupationData occupation in characterByGUID.Data.Occupations)
		{
			if (occupation.IsActive)
			{
				Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation.Occupation);
				if (requirement.Domain == 0L || (occupationByGUID.Domains != null && occupationByGUID.Domains.Contains(requirement.Domain)))
				{
					list.AddUnique(occupation);
				}
			}
		}
		if (list.Count == 0)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		if (requirement.IsUnlockableFromPresentOccupation)
		{
			for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
				if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
				{
					break;
				}
				if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.OccupationLevelUp && (requirement.Occupation == 0L || requirement.Occupation == assetCharacterMemoryLogSaveData.Data.OccupationGUID) && OccupationsManager.Instance.GetCharacterOccupationDataByIndex(characterByGUID, assetCharacterMemoryLogSaveData.Data.OccupationIndex).IsActive)
				{
					Occupation occupationByGUID2 = Settings.Get<Occupations>().GetOccupationByGUID(assetCharacterMemoryLogSaveData.Data.OccupationGUID);
					if (requirement.Domain == 0L || occupationByGUID2.Domains.Contains(requirement.Domain))
					{
						assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
						return (evaluatesTrue: true, progress: 1f);
					}
				}
			}
		}
		foreach (AssetCharacterOccupationData occupation2 in characterByGUID.Data.Occupations)
		{
			if (occupation2.EndTimestamp != 0f && occupation2.EndTimestamp < data.TimeSince)
			{
				continue;
			}
			foreach (AssetCharacterOccupationData item in list)
			{
				if (occupation2.Occupation != item.Occupation)
				{
					Occupation occupationByGUID3 = occupations.GetOccupationByGUID(occupation2.Occupation);
					if ((requirement.Domain == 0L || (occupationByGUID3.Domains != null && occupationByGUID3.Domains.Contains(requirement.Domain))) && occupation2.Level < item.Level)
					{
						return (evaluatesTrue: true, progress: 1f);
					}
				}
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Domain == 0L)
		{
			if (requirement.IsUnlockableFromPresentOccupation)
			{
				return "Gained a higher rank at current work";
			}
			return "Found an occupation with higher rank in any domain";
		}
		OccupationDomain domainByGUID = Settings.Get<Occupations>().GetDomainByGUID(requirement.Domain);
		if (domainByGUID == null)
		{
			return "Found an occupation with higher rank in [NULL] domain";
		}
		if (requirement.IsUnlockableFromPresentOccupation)
		{
			return "Gained a higher rank in [" + domainByGUID.DisplayName + "] domain";
		}
		return "Found an occupation with higher rank in [" + domainByGUID.DisplayName + "] domain";
	}
}
