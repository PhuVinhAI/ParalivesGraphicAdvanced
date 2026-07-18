using Setting;

public class HasCompletedGoalEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		if (requirement.Goal == 0L)
		{
			return false;
		}
		return GoalsManager.Instance.IsGoalCompleted(characterByGUID, requirement.Goal);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(requirement.Goal);
		string text = ((requirement.Goal == 0L) ? "[GOAL]" : ((goalByGUID != null) ? goalByGUID.DisplayName : "[NULL]"));
		return "Character has completed " + text;
	}
}
