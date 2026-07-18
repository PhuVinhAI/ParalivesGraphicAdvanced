public class NumberOfCharactersInGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		SocialGroup socialGroup = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroup == null)
		{
			socialGroup = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID).SocialGroup;
		}
		if (socialGroup == null)
		{
			return false;
		}
		return ComparaisonService.Compare(requirement.Rule, socialGroup.CharactersInGroup.Count, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Number of characters in social group {requirement.Rule} {requirement.Value}";
	}
}
