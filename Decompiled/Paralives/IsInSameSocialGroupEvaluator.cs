public class IsInSameSocialGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID);
		if (characterByGUID == null || characterByGUID2 == null)
		{
			return false;
		}
		ulong currentSocialGroup = SocialGroupManager.Instance.GetCurrentSocialGroup(characterByGUID);
		ulong currentSocialGroup2 = SocialGroupManager.Instance.GetCurrentSocialGroup(characterByGUID2);
		if (currentSocialGroup != 0L)
		{
			return currentSocialGroup == currentSocialGroup2;
		}
		return false;
	}
}
