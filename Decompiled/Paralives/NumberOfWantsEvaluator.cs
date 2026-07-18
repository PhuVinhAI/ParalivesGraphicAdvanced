public class NumberOfWantsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		return ComparaisonService.Compare(requirement.Rule, character.Data.Wants.Count, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Has {requirement.Rule} {requirement.Value} active wants";
	}
}
