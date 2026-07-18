public class IsCarryingTargetCharacterEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		if (_assetManager.GetCharacter(data.OtherCharacterGUID) == null)
		{
			return false;
		}
		return character.Data.CarryingCharacterGUID == data.OtherCharacterGUID;
	}
}
