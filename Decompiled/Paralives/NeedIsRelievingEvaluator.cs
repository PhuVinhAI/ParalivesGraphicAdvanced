using Setting;

public class NeedIsRelievingEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Need))
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (!character.IsInHousehold)
		{
			return false;
		}
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsRelievingNeed && (requirement.Need == 0L || assetCharacterMemoryLogSaveData.Data.NeedGUID == requirement.Need) && assetCharacterMemoryLogSaveData.EndTime >= ParaTime.LastTotalMinutes)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Need == 0L)
		{
			return "Any need is relieving";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(requirement.Need);
		if (needByGUID == null)
		{
			return "Need [NULL] is relieving";
		}
		return "Need " + needByGUID.DisplayName + " is relieving";
	}
}
