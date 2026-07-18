using Setting;

public class JobPerformanceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = 0;
		foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
		{
			if (Settings.Get<Occupations>().GetOccupationByGUID(occupation.Occupation).Type != SchoolJobTypes.School && occupation.IsActive)
			{
				num = occupation.JobPerformance;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Job performance is {requirement.Rule} {requirement.Value}";
	}
}
