using Setting;

public class AverageSchoolGradeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		int num = 0;
		foreach (AssetCharacterOccupationData occupation in characterByGUID.Data.Occupations)
		{
			if (!occupation.IsActive)
			{
				continue;
			}
			Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(occupation.Occupation);
			if (occupationByGUID.Type == SchoolJobTypes.School)
			{
				int averageGrade = OccupationsManager.Instance.GetAverageGrade(characterByGUID, occupationByGUID);
				if (averageGrade > num)
				{
					num = averageGrade;
				}
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}
}
