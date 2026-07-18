using Setting;

public class IsWorkDayEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex.NextSkippedDays != null)
		{
			foreach (NextSkippedDay nextSkippedDay in characterOccupationDataByIndex.NextSkippedDays)
			{
				if (nextSkippedDay.NextDay == 0 || OccupationsManager.Instance.HasBeenHiredToday(characterOccupationDataByIndex))
				{
					return false;
				}
			}
		}
		if (characterOccupationDataByIndex.ChosenScheduledDays.HasFlag((ScheduleDaysOfWeek)(1 << ParaTime.DayOfWeek)))
		{
			return true;
		}
		return false;
	}
}
