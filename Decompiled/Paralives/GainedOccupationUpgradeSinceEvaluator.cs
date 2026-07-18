using Setting;

public class GainedOccupationUpgradeSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		float num = 0f;
		float num2 = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		for (int num3 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num3 >= 0; num3--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num3];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.AwardedOccupationUpgradePoints && assetCharacterMemoryLogSaveData.StartTime >= num2)
			{
				num += assetCharacterMemoryLogSaveData.Data.Value;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		float num = 0f;
		bool flag = false;
		for (int num2 = characterByGUID.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.AwardedOccupationUpgradePoints && assetCharacterMemoryLogSaveData.StartTime >= data.TimeSince)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num += assetCharacterMemoryLogSaveData.Data.Value;
				flag = true;
			}
		}
		if (!flag)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		bool num3 = ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
		return (evaluatesTrue: num3, progress: num3 ? 1f : 0f);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Has gained {requirement.Rule} {requirement.Value} occupation upgrades";
	}
}
