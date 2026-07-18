using Setting;

public class HasGoalOrHasCompletedGoalEvaluator : ContextEvaluator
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
		foreach (AssetCharacterGoalData goalsSaveDatum in characterByGUID.Data.GoalsSaveData)
		{
			if (goalsSaveDatum.GoalGUID == requirement.Goal)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(requirement.Goal);
		string text = ((requirement.Goal == 0L) ? "[GOAL]" : ((goalByGUID != null) ? goalByGUID.DisplayName : "[NULL]"));
		return "Character has or has completed " + text;
	}
}
