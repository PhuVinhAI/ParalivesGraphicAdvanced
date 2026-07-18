public class TargetCharacterIsBeingCarriedByAnotherCharacterEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.OtherCharacterGUID);
		if (character == null)
		{
			return false;
		}
		if (character.Data.CarriedByCharacterGUID != 0)
		{
			return character.Data.CarriedByCharacterGUID != data.CharacterGUID;
		}
		return false;
	}
}
