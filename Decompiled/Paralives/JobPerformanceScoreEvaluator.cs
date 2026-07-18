using Setting;

public class JobPerformanceScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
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
		return num;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Job performance";
	}
}
