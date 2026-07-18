using System.Collections.Generic;
using UnityEngine;

public class JoinTargetCharacterSocialGroupProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.OtherCharacterGUID);
		ulong num = 0uL;
		List<AssetCharacterDataInteraction> currentInteractionsInQueue = character.Data.CurrentInteractionsInQueue;
		for (int i = 0; i < currentInteractionsInQueue.Count; i++)
		{
			if (currentInteractionsInQueue[i].SocialGroupGUID != 0L)
			{
				num = currentInteractionsInQueue[i].SocialGroupGUID;
				break;
			}
		}
		if (num == 0L)
		{
			Debug.LogError("No social group found to join");
			return _errorResult;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(num);
		SocialGroupManager.Instance.JoinCharactersToSocialGroup(data.CharacterGUID, socialGroupByGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Join target character social group";
	}
}
