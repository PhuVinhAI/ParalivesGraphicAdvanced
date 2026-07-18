using Setting;

public class ItemSkinVisibilityRequirementsAreMetEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null || item.CurrentSkinGUID == 0L)
		{
			return false;
		}
		ContextRequirement[] visibilityRequirements = Settings.Get<Skins>().GetSkinByGUID(item.CurrentSkinGUID).GetVisibilityRequirements();
		data.SkinGUID = item.CurrentSkinGUID;
		return ContextEvaluationManager.Instance.Evaluate(visibilityRequirements, data);
	}
}
