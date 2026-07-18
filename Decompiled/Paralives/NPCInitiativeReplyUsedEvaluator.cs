using Setting;

public class NPCInitiativeReplyUsedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return data.TogetherCardGUID == requirement.TogetherCard;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "None";
		if (requirement.TogetherCard != 0L)
		{
			TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(requirement.TogetherCard);
			text = ((cardByGUID != null) ? cardByGUID.DisplayName : "Null");
		}
		return "NPC Initiative Reply Used: " + text;
	}
}
