using Setting;

public class HasSameTraitFromCategoryEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = _assetManager.GetCharacter(data.OtherCharacterGUID);
		if (character == null || character2 == null)
		{
			return false;
		}
		Personalities personalities = Settings.Get<Personalities>();
		ulong num = 0uL;
		ulong num2 = 0uL;
		foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
		{
			PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(personalityTrait.PersonalityTrait);
			if (personalityTraitByGUID != null && personalityTraitByGUID.PersonalityTraitCategory == requirement.PersonalityTraitCategory)
			{
				num = personalityTrait.PersonalityTrait;
			}
		}
		foreach (PersonalityTraitSaveData personalityTrait2 in character2.Data.Personality.PersonalityTraits)
		{
			PersonalityTrait personalityTraitByGUID2 = personalities.GetPersonalityTraitByGUID(personalityTrait2.PersonalityTrait);
			if (personalityTraitByGUID2 != null && personalityTraitByGUID2.PersonalityTraitCategory == requirement.PersonalityTraitCategory)
			{
				num2 = personalityTrait2.PersonalityTrait;
			}
		}
		if (num == 0L || num2 == 0L)
		{
			return false;
		}
		if (num == num2)
		{
			return true;
		}
		return false;
	}

	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = _assetManager.GetCharacter(data.OtherCharacterGUID);
		if (character == null || character2 == null)
		{
			return 0f;
		}
		Personalities personalities = Settings.Get<Personalities>();
		ulong num = 0uL;
		ulong num2 = 0uL;
		foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
		{
			PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(personalityTrait.PersonalityTrait);
			if (personalityTraitByGUID != null && personalityTraitByGUID.PersonalityTraitCategory == requirement.PersonalityTraitCategory)
			{
				num = personalityTrait.PersonalityTrait;
			}
		}
		foreach (PersonalityTraitSaveData personalityTrait2 in character2.Data.Personality.PersonalityTraits)
		{
			PersonalityTrait personalityTraitByGUID2 = personalities.GetPersonalityTraitByGUID(personalityTrait2.PersonalityTrait);
			if (personalityTraitByGUID2 != null && personalityTraitByGUID2.PersonalityTraitCategory == requirement.PersonalityTraitCategory)
			{
				num2 = personalityTrait2.PersonalityTrait;
			}
		}
		if (num == 0L || num2 == 0L)
		{
			return 0f;
		}
		if (num == num2)
		{
			return requirement.Score;
		}
		return 0f;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.PersonalityTraitCategory == 0L)
		{
			return $"If both characters have same trait from category [NOT SET]: {requirement.Score}%";
		}
		PersonalityTraitCategory personalityTraitCategoryByGUID = Settings.Get<Personalities>().GetPersonalityTraitCategoryByGUID(requirement.PersonalityTraitCategory);
		if (personalityTraitCategoryByGUID == null)
		{
			return $"If both characters have same trait from category [NULL]: {requirement.Score}%";
		}
		return $"If both characters have same trait from category [{personalityTraitCategoryByGUID.DisplayName}]: {requirement.Score}%";
	}
}
