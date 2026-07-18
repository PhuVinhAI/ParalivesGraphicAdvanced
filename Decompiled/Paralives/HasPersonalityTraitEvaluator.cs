using Setting;

public class HasPersonalityTraitEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || character.Data == null || character.Data.Personality == null || character.Data.Personality.PersonalityTraits == null)
		{
			return false;
		}
		return PersonalityManager.Instance.CharacterHasTrait(character, requirement.PersonalityTrait);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.PersonalityTrait == 0L)
		{
			return "Has personality trait...";
		}
		return "Has personality trait " + Settings.Get<Personalities>().GetPersonalityTraitByGUID(requirement.PersonalityTrait).DisplayName;
	}
}
