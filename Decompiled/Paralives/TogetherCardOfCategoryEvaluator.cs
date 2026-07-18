using Setting;

public class TogetherCardOfCategoryEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.TogetherCardGUID == 0L)
		{
			return false;
		}
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(data.TogetherCardGUID);
		if (cardByGUID == null)
		{
			return false;
		}
		return cardByGUID.Category == requirement.TogetherCardCategory;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "None";
		if (requirement.TogetherCardCategory != 0L)
		{
			TogetherCardCategory categoryByGUID = Settings.Get<Together>().GetCategoryByGUID(requirement.TogetherCardCategory);
			text = ((categoryByGUID != null) ? categoryByGUID.DisplayName : "Null");
		}
		return "Together card is of category " + text;
	}
}
