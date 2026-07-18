public class GotAStrikeSinceEvaluator : VacationDaysInBankEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		foreach (AssetCharacterOccupationData occupation in characterByGUID.Data.Occupations)
		{
			if (!occupation.IsActive)
			{
				continue;
			}
			foreach (float timestampsOfStrike in occupation.TimestampsOfStrikes)
			{
				if (!(timestampsOfStrike < num))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Got a strike in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
	}
}
