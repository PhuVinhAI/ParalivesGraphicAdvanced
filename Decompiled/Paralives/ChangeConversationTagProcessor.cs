using Setting;

public class ChangeConversationTagProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		ulong num = 0uL;
		for (int i = 0; i < character.Data.CurrentInteractionsInQueue.Count; i++)
		{
			if (character.Data.CurrentInteractionsInQueue[i].State == AssetCharacterDataInteractionState.Running && character.Data.CurrentInteractionsInQueue[i].SocialGroupGUID != 0L)
			{
				num = character.Data.CurrentInteractionsInQueue[i].SocialGroupGUID;
				break;
			}
		}
		if (num == 0L)
		{
			return _errorResult;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(num);
		if (socialGroupByGUID == null)
		{
			return _errorResult;
		}
		socialGroupByGUID.SetCurrentConversationTag(outcome.ConversationTag);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Change conversation tag: " + (Settings.Get<Together>().GetConversationTagByGUID(outcome.ConversationTag)?.DisplayName ?? "[Not set]");
	}
}
