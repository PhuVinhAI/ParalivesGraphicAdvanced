public class CharacterIsRestrictedOnItemEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return _assetManager.GetCharacter(data.CharacterGUID)?.Data.RestrictedOnItem.IsSomeValue ?? false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character is restricted on item";
	}
}
