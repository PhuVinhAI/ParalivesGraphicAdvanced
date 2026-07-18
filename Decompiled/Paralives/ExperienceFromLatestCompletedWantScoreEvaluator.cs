using Setting;

public class ExperienceFromLatestCompletedWantScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		Wants wants = Settings.Get<Wants>();
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Want && !assetCharacterMemoryLogSaveData.WasCancelled)
			{
				return wants.GetPersonalityExperienceForWant(assetCharacterMemoryLogSaveData.Data.WantGUID);
			}
		}
		return 0f;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Return experience from latest completed want";
	}
}
