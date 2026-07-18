using Setting;

public class OtherCommunityBundleIsCompletedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return DonationsManager.Instance.IsBundleCompleted(requirement.CommunityBundle, 0uL);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "not set";
		if (requirement.CommunityBundle != 0L)
		{
			CommunityBundle communityBundleByGUID = Settings.Get<Collectibles>().GetCommunityBundleByGUID(requirement.CommunityBundle);
			text = ((communityBundleByGUID != null) ? communityBundleByGUID.DisplayName : "NULL");
		}
		return "Community bundle [" + text + "] is completed";
	}
}
