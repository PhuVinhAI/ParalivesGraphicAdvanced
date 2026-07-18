using Setting;

public class IsInMandatorySchoolLifestageEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
		Occupations occupations = Settings.Get<Occupations>();
		if (occupations.SchoolIsMandatoryForLifestages == null)
		{
			return false;
		}
		UlongAndGuid[] schoolIsMandatoryForLifestages = occupations.SchoolIsMandatoryForLifestages;
		foreach (UlongAndGuid ulongAndGuid in schoolIsMandatoryForLifestages)
		{
			if (currentLifeStageOfCharacter.GUID == ulongAndGuid)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Is in lifestage where school is mandatory";
	}
}
