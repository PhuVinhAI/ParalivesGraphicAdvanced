using Setting;

public class MoneyGainedSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = -1f;
		float num2 = 0f;
		for (int num3 = character.Data.MemoryLogSaveData.Count - 1; num3 >= 0; num3--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num3];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.HouseholdMoneyBalance)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
				{
					if (assetCharacterMemoryLogSaveData.Data.Value < num)
					{
						num2 += num - assetCharacterMemoryLogSaveData.Data.Value;
					}
					break;
				}
				if (num == -1f || assetCharacterMemoryLogSaveData.Data.Value > num)
				{
					num = assetCharacterMemoryLogSaveData.Data.Value;
				}
				else
				{
					num2 += num - assetCharacterMemoryLogSaveData.Data.Value;
					num = assetCharacterMemoryLogSaveData.Data.Value;
				}
			}
		}
		float item = num2 / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num2, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Money balance changed by {requirement.Rule} {requirement.Value}";
	}
}
