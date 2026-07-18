using System.Collections.Generic;

public class LeaveSocialGroupProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		List<AssetCharacterDataInteraction> currentInteractionsInQueue = character.Data.CurrentInteractionsInQueue;
		for (int i = 0; i < currentInteractionsInQueue.Count; i++)
		{
			if (currentInteractionsInQueue[i].State == AssetCharacterDataInteractionState.Running && currentInteractionsInQueue[i].SocialGroupGUID != 0L)
			{
				SocialGroupManager.Instance.RemoveCharacterFromSocialGroup(currentInteractionsInQueue[i].SocialGroupGUID, data.CharacterGUID, outcome.StayInCurrentInteraction);
				currentInteractionsInQueue[i].SocialGroupGUID = 0uL;
				return _normalResult;
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Leave social group";
	}
}
