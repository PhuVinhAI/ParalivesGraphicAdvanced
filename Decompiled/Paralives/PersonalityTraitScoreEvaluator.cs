using Setting;

public class PersonalityTraitScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int characterTraitPoints = PersonalityManager.Instance.GetCharacterTraitPoints(character, requirement.PersonalityTrait);
		float score = requirement.Score;
		return (float)characterTraitPoints * score;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.PersonalityTrait == 0L)
		{
			return $"Multiply [...] value by {requirement.Score}";
		}
		PersonalityTrait personalityTraitByGUID = Settings.Get<Personalities>().GetPersonalityTraitByGUID(requirement.PersonalityTrait);
		if (personalityTraitByGUID == null)
		{
			return $"Multiply [Null] value by {requirement.Score}";
		}
		return $"Multiply [{personalityTraitByGUID.DisplayName}] value by {requirement.Score}";
	}
}
