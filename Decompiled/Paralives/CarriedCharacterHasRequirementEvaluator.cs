public class CarriedCharacterHasRequirementEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || character.Data.CarryingCharacterGUID == 0L)
		{
			return 0f;
		}
		data.CharacterGUID = character.Data.CarryingCharacterGUID;
		return ContextEvaluationManager.Instance.EvaluateFloat(requirement.Requirement, data);
	}

	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || character.Data.CarryingCharacterGUID == 0L)
		{
			return false;
		}
		data.CharacterGUID = character.Data.CarryingCharacterGUID;
		return ContextEvaluationManager.Instance.Evaluate(requirement.Requirement, data);
	}
}
