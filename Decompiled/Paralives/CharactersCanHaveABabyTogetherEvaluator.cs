using Setting;

public class CharactersCanHaveABabyTogetherEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID);
		if (characterByGUID == null || characterByGUID2 == null)
		{
			return false;
		}
		Personalities personalities = Settings.Get<Personalities>();
		if (!PersonalityManager.Instance.CharacterHasTrait(characterByGUID, personalities.CanGetPregnantTrait) || !PersonalityManager.Instance.CharacterHasTrait(characterByGUID2, personalities.CanGetOthersPregnantTrait))
		{
			if (PersonalityManager.Instance.CharacterHasTrait(characterByGUID, personalities.CanGetOthersPregnantTrait))
			{
				return PersonalityManager.Instance.CharacterHasTrait(characterByGUID2, personalities.CanGetPregnantTrait);
			}
			return false;
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Characters can have a baby together";
	}
}
