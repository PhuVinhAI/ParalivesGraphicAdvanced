using Setting;

public class IsFirstWorkDayOfWeekEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return false;
		}
		int num = 7;
		for (int i = 0; i < 7; i++)
		{
			if (characterOccupationDataByIndex.ChosenScheduledDays.HasFlag((ScheduleDaysOfWeek)(1 << i % 7)) && i < num)
			{
				num = i;
			}
		}
		return ParaTime.DayOfWeek == num;
	}
}
