using Setting;

public class HasTraitPairEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = _assetManager.GetCharacter(data.OtherCharacterGUID);
		if (character == null || character2 == null)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait.PersonalityTrait == requirement.PersonalityTrait)
			{
				flag = true;
			}
			if (personalityTrait.PersonalityTrait == requirement.OtherPersonalityTrait)
			{
				flag2 = true;
			}
		}
		foreach (PersonalityTraitSaveData personalityTrait2 in character2.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait2.PersonalityTrait == requirement.PersonalityTrait)
			{
				flag3 = true;
			}
			if (personalityTrait2.PersonalityTrait == requirement.OtherPersonalityTrait)
			{
				flag4 = true;
			}
		}
		if ((flag && flag4) || (flag2 && flag3))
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
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait.PersonalityTrait == requirement.PersonalityTrait)
			{
				flag = true;
			}
			if (personalityTrait.PersonalityTrait == requirement.OtherPersonalityTrait)
			{
				flag2 = true;
			}
		}
		foreach (PersonalityTraitSaveData personalityTrait2 in character2.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait2.PersonalityTrait == requirement.PersonalityTrait)
			{
				flag3 = true;
			}
			if (personalityTrait2.PersonalityTrait == requirement.OtherPersonalityTrait)
			{
				flag4 = true;
			}
		}
		if ((flag && flag4) || (flag2 && flag3))
		{
			return requirement.Score;
		}
		return 0f;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string arg = "NOT SET";
		string arg2 = "NOT SET";
		Personalities personalities = Settings.Get<Personalities>();
		if (requirement.PersonalityTrait != 0L)
		{
			PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(requirement.PersonalityTrait);
			arg = ((personalityTraitByGUID != null) ? personalityTraitByGUID.DisplayName : "NULL");
		}
		if (requirement.OtherPersonalityTrait != 0L)
		{
			PersonalityTrait personalityTraitByGUID2 = personalities.GetPersonalityTraitByGUID(requirement.OtherPersonalityTrait);
			arg2 = ((personalityTraitByGUID2 != null) ? personalityTraitByGUID2.DisplayName : "NULL");
		}
		return $"If both characters have trait pair [{arg}] and [{arg2}]: {requirement.Score}%";
	}
}
