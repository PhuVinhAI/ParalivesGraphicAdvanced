using Setting;

public class HasAtLeastOneOfAutonomyTagsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		return AutonomyManager.Instance.CharacterHasAtLeastOneAutonomyTag(characterByGUID, requirement.AutonomyTags);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Autonomy autonomy = Settings.Get<Autonomy>();
		string text = "Has at least one of these autonomy tags: ";
		if (requirement.AutonomyTags != null && requirement.AutonomyTags.Length != 0)
		{
			UlongAndGuid[] autonomyTags = requirement.AutonomyTags;
			foreach (UlongAndGuid ulongAndGuid in autonomyTags)
			{
				AutonomyTag autonomyTagByGUID = autonomy.GetAutonomyTagByGUID(ulongAndGuid);
				text = ((autonomyTagByGUID == null) ? (text + " [unknown] ") : (text + autonomyTagByGUID.DisplayName + " "));
			}
		}
		else
		{
			text += "[NOT SET]";
		}
		return text;
	}
}
