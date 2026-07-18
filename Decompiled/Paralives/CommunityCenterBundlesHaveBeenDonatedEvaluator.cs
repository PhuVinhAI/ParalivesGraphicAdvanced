using Setting;

public class CommunityCenterBundlesHaveBeenDonatedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		Collectibles collectibles = Settings.Get<Collectibles>();
		int num = 0;
		CommunityBundle[] communityBundles = collectibles.CommunityBundles;
		foreach (CommunityBundle communityBundle in communityBundles)
		{
			if (DonationsManager.Instance.IsBundleCompleted(communityBundle.GUID, data.CharacterGUID))
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		Collectibles collectibles = Settings.Get<Collectibles>();
		int num = 0;
		CommunityBundle[] communityBundles = collectibles.CommunityBundles;
		foreach (CommunityBundle communityBundle in communityBundles)
		{
			if (DonationsManager.Instance.IsBundleCompleted(communityBundle.GUID, data.CharacterGUID))
			{
				num++;
			}
		}
		bool item = ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
		float item2 = (float)num / requirement.Value;
		return (evaluatesTrue: item, progress: item2);
	}
}
