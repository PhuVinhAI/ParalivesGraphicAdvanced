public class InteractionQueueCountEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		return ComparaisonService.Compare(requirement.Rule, character.Data.CurrentInteractionsInQueue.Count, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Total Interactions Count is {requirement.Rule} than {requirement.Value}";
	}
}
