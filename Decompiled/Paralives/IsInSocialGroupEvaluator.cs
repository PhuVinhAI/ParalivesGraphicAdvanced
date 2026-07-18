public class IsInSocialGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character.Data.CurrentInteractionsInQueue == null || character.Data.CurrentInteractionsInQueue.Count == 0)
		{
			return false;
		}
		AssetCharacterDataInteraction assetCharacterDataInteraction = character.Data.CurrentInteractionsInQueue[0];
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(assetCharacterDataInteraction.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			return false;
		}
		return socialGroupByGUID.CharactersInGroup.Count > 1;
	}
}
