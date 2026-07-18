using Setting;

public class UpdateCharacterGrowingUp : ParaSystemBase
{
	public override void LateUpdate()
	{
		LifeStages lifeStages = Settings.Get<LifeStages>();
		LifeStageManager instance = LifeStageManager.Instance;
		instance.Setting = lifeStages;
		if (ParaTime.IsPaused)
		{
			return;
		}
		Storyteller currentStoryteller = StorytellerManager.Instance.CurrentStoryteller;
		if (!currentStoryteller.HouseholdCharactersAge && !currentStoryteller.NonHouseholdCharactersAge)
		{
			return;
		}
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.IsDummy && !assetCharacter.Data.IsDeadOrTakenAway && !assetCharacter.DoNotLoadVisual && (!assetCharacter.IsInHousehold || currentStoryteller.HouseholdCharactersAge) && (assetCharacter.IsInHousehold || currentStoryteller.NonHouseholdCharactersAge))
			{
				LifeStage currentLifeStageOfCharacter = instance.GetCurrentLifeStageOfCharacter(assetCharacter);
				float lifeStageDurationInYears = instance.GetLifeStageDurationInYears(currentLifeStageOfCharacter, assetCharacter.Data.CurrentSpeciesGUID);
				float num = (lifeStages.ActivateDebugLifeStageDuration ? lifeStages.DebugLifeStageDurationInMinutes : (currentLifeStageOfCharacter.StageDurationInMinutes * instance.GetLifestageDurationMultiplier()));
				if (ParaTime.DeltaMinute > 0f && num > 0f)
				{
					assetCharacter.Data.Age += ParaTime.DeltaMinute / num * lifeStageDurationInYears;
					assetCharacter.IsSaveDirty = true;
				}
				if (CharacterManager.Instance.RefreshCharacterLifestage(assetCharacter))
				{
					MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.LifeStageIncrease, new MemoryData
					{
						LifeStageGUID = instance.GetCurrentLifeStageOfCharacter(assetCharacter).GUID
					});
					PersonalityManager.Instance.RefreshLifestagePersonality(assetCharacter);
				}
			}
		}
	}
}
