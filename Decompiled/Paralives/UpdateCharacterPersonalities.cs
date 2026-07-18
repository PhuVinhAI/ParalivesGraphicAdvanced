using Setting;

public class UpdateCharacterPersonalities : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		Personalities personalities = Settings.Get<Personalities>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.IsDummy || character.DoNotLoadVisual || character.Data.IsDeadOrTakenAway || !character.IsVisualLoaded)
			{
				continue;
			}
			foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
			{
				PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(personalityTrait.PersonalityTrait);
				if (personalityTraitByGUID == null)
				{
					continue;
				}
				int num = ((personalityTraitByGUID.Type != PersonalityTraitType.Simple) ? personalityTrait.Points : 0);
				MemoryManager.Instance.WriteMemory(character, MemoryLogType.PersonalityTrait, new MemoryData
				{
					PersonalityTraitGUID = personalityTrait.PersonalityTrait,
					Value = num
				});
				if (personalityTrait.Evolutions != null)
				{
					UlongAndGuid[] evolutions = personalityTrait.Evolutions;
					foreach (UlongAndGuid ulongAndGuid in evolutions)
					{
						MemoryManager.Instance.WriteMemory(character, MemoryLogType.PersonalityTrait, new MemoryData
						{
							PersonalityTraitGUID = ulongAndGuid,
							Value = 0f
						});
					}
				}
			}
		}
	}
}
