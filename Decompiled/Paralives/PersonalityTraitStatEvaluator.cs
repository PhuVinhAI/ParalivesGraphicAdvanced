using Setting;

public class PersonalityTraitStatEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || character.Data == null || character.Data.Personality == null || character.Data.Personality.PersonalityTraits == null)
		{
			return false;
		}
		int characterTraitPoints = PersonalityManager.Instance.GetCharacterTraitPoints(character, requirement.PersonalityTrait);
		return ComparaisonService.Compare(requirement.Rule, characterTraitPoints, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.PersonalityTrait == 0L)
		{
			return "Has personality trait [no trait set]";
		}
		PersonalityTrait personalityTraitByGUID = Settings.Get<Personalities>().GetPersonalityTraitByGUID(requirement.PersonalityTrait);
		if (personalityTraitByGUID == null)
		{
			return "Has personality trait [null]" + requirement.Rule.ToString() + " " + requirement.Value;
		}
		return $"Has personality trait {personalityTraitByGUID.DisplayName} {requirement.Rule} {requirement.Value}";
	}
}
