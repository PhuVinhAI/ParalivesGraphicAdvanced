using Setting;

public class HasDiedInTheLastEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null || !characterByGUID.Data.IsDead)
		{
			return false;
		}
		for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Died)
			{
				return ParaTime.TotalMinutes <= assetCharacterMemoryLogSaveData.StartTime + requirement.TimePeriodSinceInMinutes;
			}
		}
		return false;
	}
}
