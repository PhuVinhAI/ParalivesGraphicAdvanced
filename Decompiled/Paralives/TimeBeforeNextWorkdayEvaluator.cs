using Setting;

public class TimeBeforeNextWorkdayEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		float num = float.PositiveInfinity;
		bool flag = false;
		Occupations occupations = Settings.Get<Occupations>();
		for (int i = 0; i < characterByGUID.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = characterByGUID.Data.Occupations[i];
			if (assetCharacterOccupationData.IsActive && characterByGUID.Data.CurrentOccupationIndex != i && characterByGUID.Data.OccupationIndexToGoTo != i && occupations.GetOccupationByGUID(assetCharacterOccupationData.Occupation) != null)
			{
				flag = true;
				int minutesUntilStart = OccupationsManager.Instance.GetMinutesUntilStart(characterByGUID, i);
				if ((float)minutesUntilStart < num)
				{
					num = minutesUntilStart;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.MinutesValue);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Time before next workday is {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.MinutesValue)}";
	}
}
