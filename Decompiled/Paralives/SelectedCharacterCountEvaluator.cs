public class SelectedCharacterCountEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int count = PlayerManager.Instance.Players[data.PlayerIndex].SelectedCharactersGUID.Count;
		return ComparaisonService.Compare(requirement.Rule, count, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Selected Character Count is {requirement.Rule} {requirement.Value}";
	}
}
