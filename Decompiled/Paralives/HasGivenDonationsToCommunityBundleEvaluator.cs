public class HasGivenDonationsToCommunityBundleEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int numberOfCommunityBundleDonationsByCharacter = DonationsManager.Instance.GetNumberOfCommunityBundleDonationsByCharacter(data.CharacterGUID);
		return ComparaisonService.Compare(requirement.Rule, numberOfCommunityBundleDonationsByCharacter, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		int numberOfCommunityBundleDonationsByCharacter = DonationsManager.Instance.GetNumberOfCommunityBundleDonationsByCharacter(data.CharacterGUID);
		bool item = ComparaisonService.Compare(requirement.Rule, numberOfCommunityBundleDonationsByCharacter, requirement.Value);
		float item2 = (float)numberOfCommunityBundleDonationsByCharacter / requirement.Value;
		return (evaluatesTrue: item, progress: item2);
	}
}
