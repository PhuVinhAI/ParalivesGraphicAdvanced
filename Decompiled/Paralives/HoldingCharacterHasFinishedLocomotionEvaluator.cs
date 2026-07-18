public class HoldingCharacterHasFinishedLocomotionEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		_assetManager.GetCharacter(character.Data.CarriedByCharacterGUID);
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Holding character has finished locomotion";
	}
}
