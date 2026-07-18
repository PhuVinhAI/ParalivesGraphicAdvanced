using Setting;

public class InteractionQueuePendingEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Interaction))
		{
			return false;
		}
		foreach (AssetCharacterDataInteraction item in _assetManager.GetCharacter(data.CharacterGUID).Data.CurrentInteractionsInQueue)
		{
			if (item.InteractionSettingGUID == requirement.Interaction && item.State == AssetCharacterDataInteractionState.Pending)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(requirement.Interaction);
		if (interactionByGUID == null)
		{
			return "Interaction [not set] Pending";
		}
		return "Interaction " + interactionByGUID.DisplayName + " Pending";
	}
}
