using Setting;

public class GroupPerformingActionOfSkillEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.SocialGroupGUID == 0L)
		{
			return false;
		}
		Actions actions = Settings.Get<Actions>();
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		AssetCharacter character = _assetManager.GetCharacter(socialGroupByGUID.CharactersInGroup[0]);
		if (character.Data.CurrentInteractionsInQueue == null || character.Data.CurrentInteractionsInQueue.Count == 0)
		{
			return false;
		}
		AssetCharacterDataInteraction assetCharacterDataInteraction = character.Data.CurrentInteractionsInQueue[0];
		if (assetCharacterDataInteraction.CurrentActionList == null || assetCharacterDataInteraction.CurrentActionList.Count <= assetCharacterDataInteraction.CurrentActionListIndex)
		{
			return false;
		}
		CurrentAction currentAction = assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex];
		ActionUnit actionByGUID = actions.GetActionByGUID(currentAction.ActionSettingGUID);
		if (actionByGUID == null || actionByGUID.Outcomes == null || actionByGUID.Outcomes.Length == 0)
		{
			return false;
		}
		Outcome[] outcomes = actionByGUID.Outcomes;
		foreach (Outcome outcome in outcomes)
		{
			if (outcome.Type == OutcomeType.GainSkillExperience && outcome.Timing == ActionTiming.During && (requirement.Skill == 0L || requirement.Skill == outcome.Skill))
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Skill == 0L)
		{
			return "Group is performing an action that improves any skill";
		}
		return "Group is performing an action that improves the " + Settings.Get<Skills>().GetSkillByGUID(requirement.Skill).DisplayName + " skill";
	}
}
