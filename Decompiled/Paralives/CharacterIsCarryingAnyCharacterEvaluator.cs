public class CharacterIsCarryingAnyCharacterEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		return character.Data.CarryingCharacterGUID != 0;
	}
}
