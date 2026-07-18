using Setting;

public class EnrollToOccupationProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Occupation == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		OccupationsManager.Instance.TryEnrollToOccupationWithoutConflictingSchedule(outcome.Occupation, AssetManager.Instance.GetCharacter(data.CharacterGUID), 0);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Occupation == 0L)
		{
			return "Enroll to occupation [No Occupation Set]";
		}
		Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(outcome.Occupation);
		if (occupationByGUID == null)
		{
			return "Enroll to occupation [Null]";
		}
		return "Enroll to occupation " + occupationByGUID.DisplayName;
	}
}
