using Setting;

public class AnySkillLeveledAfterLevelSinceEvaluator : ContextEvaluator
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
			if (!(assetCharacterMemoryLogSaveData.StartTime < num) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.SkillLevelUp)
			{
				int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(characterByGUID, assetCharacterMemoryLogSaveData.Data.SkillGUID);
				if (ComparaisonService.Compare(requirement.Rule, characterSkillLevel, requirement.Value))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Leveled any skill that is {requirement.Rule} to level {requirement.Value} in the last {FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes)}";
	}
}
