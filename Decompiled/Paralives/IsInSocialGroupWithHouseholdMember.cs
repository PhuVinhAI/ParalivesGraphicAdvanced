public class IsInSocialGroupWithHouseholdMember : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold == null)
		{
			return false;
		}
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
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			if (currentHousehold.Data.Characters.Contains(item))
			{
				return true;
			}
		}
		return false;
	}
}
