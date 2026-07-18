using Setting;

public class CharacterConversationTagEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || data.SocialGroupGUID == 0L)
		{
			return false;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			return false;
		}
		return socialGroupByGUID.CurrentConversationTag == requirement.ConversationTag;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		ConversationTag conversationTagByGUID = Settings.Get<Together>().GetConversationTagByGUID(requirement.ConversationTag);
		if (conversationTagByGUID == null)
		{
			return "Character has conversation tag [null]";
		}
		return "Character has conversation tag " + conversationTagByGUID.DisplayName;
	}
}
