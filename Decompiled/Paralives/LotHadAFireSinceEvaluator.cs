using Setting;

public class LotHadAFireSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		for (int num = characterByGUID.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = characterByGUID.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.LotHadFire)
			{
				float num2 = ParaTime.TotalMinutes - assetCharacterMemoryLogSaveData.EndTime;
				if ((!FireManager.Instance.ItemsOnFirePerLot.ContainsKey(assetCharacterMemoryLogSaveData.Data.LotGUID) || FireManager.Instance.ItemsOnFirePerLot[assetCharacterMemoryLogSaveData.Data.LotGUID].Count <= 0) && (!FireManager.Instance.FireObjects.ContainsKey(assetCharacterMemoryLogSaveData.Data.LotGUID) || FireManager.Instance.FireObjects[assetCharacterMemoryLogSaveData.Data.LotGUID].Count <= 0) && num2 <= requirement.TimePeriodSinceInMinutes)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Lot had a fire in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
	}
}
