using Setting;

public class GivePaidVacationForAllOccupationsTodayProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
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
				assetCharacterOccupationData.NextSkippedDays.Add(new NextSkippedDay
				{
					NextDay = 0,
					IsPaid = true
				});
				MemoryManager.Instance.WriteMemory(character, MemoryLogType.RequestVacation, new MemoryData
				{
					OccupationGUID = assetCharacterOccupationData.Occupation,
					OccupationIndex = i
				});
				character.IsSaveDirty = true;
			}
		}
		return _normalResult;
	}
}
