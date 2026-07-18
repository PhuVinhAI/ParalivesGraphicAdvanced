using Setting;

public class HasNeedRelatedOutcomeInQueueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Interactions interactions = Settings.Get<Interactions>();
		Actions actions = Settings.Get<Actions>();
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(item.InteractionSettingGUID);
			ActionUnit actionByGUID = actions.GetActionByGUID(interactionByGUID.ActionGUID);
			if (actionByGUID == null || actionByGUID.Outcomes == null)
			{
				continue;
			}
			Outcome[] outcomes = actionByGUID.Outcomes;
			foreach (Outcome outcome in outcomes)
			{
				if (outcome.Type == requirement.OutcomeType && outcome.NeedToAffect == requirement.Need)
				{
					return true;
				}
			}
		}
		return false;
	}
}
