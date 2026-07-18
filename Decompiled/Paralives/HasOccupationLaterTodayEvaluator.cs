using Setting;

public class HasOccupationLaterTodayEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character.Data.Occupations.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
			if (!assetCharacterOccupationData.IsActive || !assetCharacterOccupationData.ChosenScheduledDays.HasFlag((ScheduleDaysOfWeek)(1 << ParaTime.DayOfWeek)))
			{
				continue;
			}
			bool flag = false;
			if (assetCharacterOccupationData.NextSkippedDays != null)
			{
				foreach (NextSkippedDay nextSkippedDay in assetCharacterOccupationData.NextSkippedDays)
				{
					if (nextSkippedDay.NextDay == 0 || OccupationsManager.Instance.HasBeenHiredToday(assetCharacterOccupationData))
					{
						flag = true;
					}
				}
			}
			if (!flag && (assetCharacterOccupationData.ChosenScheduleHours.StartTime >= ParaTime.MinutesOfDay || (character.Data.OccupationIndexToGoTo == i && character.Data.CurrentOccupationIndex == -1)))
			{
				return true;
			}
		}
		return false;
	}
}
