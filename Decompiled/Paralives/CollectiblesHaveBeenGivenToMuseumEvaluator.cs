public class CollectiblesHaveBeenGivenToMuseumEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int numberOfMuseumDonations = DonationsManager.Instance.GetNumberOfMuseumDonations();
		return ComparaisonService.Compare(requirement.Rule, numberOfMuseumDonations, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		int numberOfMuseumDonations = DonationsManager.Instance.GetNumberOfMuseumDonations();
		bool item = ComparaisonService.Compare(requirement.Rule, numberOfMuseumDonations, requirement.Value);
		float item2 = (float)numberOfMuseumDonations / requirement.Value;
		return (evaluatesTrue: item, progress: item2);
	}
}
