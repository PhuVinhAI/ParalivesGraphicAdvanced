public class SocialActivityCharacterStateEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		SocialGroupActivity.CharacterState socialActivityCharacterState = requirement.SocialActivityCharacterState;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (character == null || socialGroupByGUID == null)
		{
			return false;
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.State == AssetCharacterDataInteractionState.Running)
			{
				SocialGroupInteraction interactionByGUID = socialGroupByGUID.GetInteractionByGUID(item.GUID);
				if (interactionByGUID != null && interactionByGUID.CurrentActivity != null && interactionByGUID.CurrentActivity.GetCharacterState(data.CharacterGUID) == socialActivityCharacterState)
				{
					return true;
				}
			}
		}
		return false;
	}
}
