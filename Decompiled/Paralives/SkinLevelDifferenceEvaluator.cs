using Setting;

public class SkinLevelDifferenceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		ulong num = data.SkinGUID;
		if (num == 0L && data.ItemInstanceID != 0)
		{
			num = ItemManager.Instance.GetItemByInstanceID(data.ItemInstanceID).CurrentSkinGUID;
		}
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(num);
		if (skinByGUID == null)
		{
			return false;
		}
		SkinProperty[] properties = skinByGUID.GetProperties();
		if (properties == null)
		{
			return false;
		}
		SkinProperty[] array = properties;
		foreach (SkinProperty skinProperty in array)
		{
			if (skinProperty.SkillRequirement != 0L)
			{
				int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(characterByGUID, skinProperty.SkillRequirement);
				return ComparaisonService.Compare(requirement.Rule, skinProperty.SkillLevelRequirement - characterSkillLevel, requirement.Value);
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Difference of skin level to character level {requirement.Rule} {requirement.Value}";
	}
}
