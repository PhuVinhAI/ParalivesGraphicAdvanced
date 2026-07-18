using Setting;

public class OccupationScheduleContainsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return false;
		}
		bool result = true;
		for (int i = 0; i < 7; i++)
		{
			if (requirement.Days.HasFlag((ScheduleDaysOfWeek)(1 << i)) && !characterOccupationDataByIndex.ChosenScheduledDays.HasFlag((ScheduleDaysOfWeek)(1 << i)))
			{
				result = false;
			}
		}
		return result;
	}
}
