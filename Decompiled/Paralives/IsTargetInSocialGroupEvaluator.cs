public class IsTargetInSocialGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.OtherCharacterGUID);
		if (character.Data.CurrentInteractionsInQueue == null || character.Data.CurrentInteractionsInQueue.Count == 0)
		{
			return false;
		}
		AssetCharacterDataInteraction assetCharacterDataInteraction = character.Data.CurrentInteractionsInQueue[0];
		if (SocialGroupManager.Instance.GetSocialGroupByGUID(assetCharacterDataInteraction.SocialGroupGUID) == null)
		{
			return false;
		}
		return true;
	}
}
