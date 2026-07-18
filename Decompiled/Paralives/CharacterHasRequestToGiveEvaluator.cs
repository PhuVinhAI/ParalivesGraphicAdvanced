public class CharacterHasRequestToGiveEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return false;
		}
		return GoalsManager.Instance.GetRequestFromCharacter(data.CharacterGUID) != 0;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character has request to give";
	}
}
