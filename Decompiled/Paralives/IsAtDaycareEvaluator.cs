public class IsAtDaycareEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || character.Data == null)
		{
			return false;
		}
		return character.Data.IsAtDaycare;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Is at daycare";
	}
}
