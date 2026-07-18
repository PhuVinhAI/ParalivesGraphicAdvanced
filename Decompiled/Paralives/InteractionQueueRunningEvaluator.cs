using Setting;

public class InteractionQueueRunningEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Interaction))
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.InteractionSettingGUID == requirement.Interaction && item.State == AssetCharacterDataInteractionState.Running)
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
			return "Interaction [not set] Running";
		}
		return "Interaction " + interactionByGUID.DisplayName + " Running";
	}
}
