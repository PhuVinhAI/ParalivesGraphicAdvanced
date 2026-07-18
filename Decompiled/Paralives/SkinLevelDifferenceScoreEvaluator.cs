using Setting;

public class SkinLevelDifferenceScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return 0f;
		}
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(data.SkinGUID);
		if (skinByGUID == null)
		{
			return 0f;
		}
		SkinProperty[] properties = skinByGUID.GetProperties();
		foreach (SkinProperty skinProperty in properties)
		{
			if (skinProperty.SkillRequirement != 0L)
			{
				int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(characterByGUID, skinProperty.SkillRequirement);
				return (float)(skinProperty.SkillLevelRequirement - characterSkillLevel) * requirement.Score;
			}
		}
		return 0f;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Difference between skin level and character skill level";
	}
}
