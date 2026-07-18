public class CharacterConversationRoleEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || data.SocialGroupGUID == 0L)
		{
			return false;
		}
		return SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID)?.CharacterHasConversationRole(data.CharacterGUID, requirement.CharacterConversationRole) ?? false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Character has conversation role {requirement.CharacterConversationRole}";
	}
}
