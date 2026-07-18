public class HasTownAutonomyDestinationStateEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		return requirement.TownAutonomyDestinationState == characterByGUID.Data.TownAutonomyDestinationState;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Has town autonomy destination state " + requirement.TownAutonomyDestinationState;
	}
}
