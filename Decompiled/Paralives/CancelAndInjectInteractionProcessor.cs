using Setting;

public class CancelAndInjectInteractionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacter targetOtherCharacter = AssetManager.Instance.GetCharacter(data.OtherCharacterGUID);
		if (outcome.InjectedInteraction.InjectToFirstCharacterOnly)
		{
			targetOtherCharacter = null;
		}
		bool flag = outcome.InjectedInteraction.InjectedInteraction != 0;
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.InteractionSettingGUID == outcome.InjectedInteraction.InjectedInteraction)
			{
				flag = false;
			}
		}
		ulong lotGUID = ((data.Interaction != null) ? data.Interaction.LotGUID : 0);
		if (flag)
		{
			InteractionManager.Instance.InjectInteraction(character, outcome.InjectedInteraction, targetOtherCharacter, isIdleAutonomous: false, isForcedAutonomous: false, outcome.InteractionSkinGUID, lotGUID);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.InjectedInteraction == null || outcome.InjectedInteraction.InjectedInteraction == 0L)
		{
			return "Cancel and inject interaction: [Not set]";
		}
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(outcome.InjectedInteraction.InjectedInteraction);
		if (interactionByGUID == null)
		{
			return "Cancel and inject interaction: [Null]";
		}
		return "Cancel and inject interaction: " + interactionByGUID.DisplayName;
	}
}
