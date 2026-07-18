using Setting;

public class InjectFallbackSkinBasedOnSkillLevelAndBaseSkinInInteractionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacterDataInteraction interaction = data.Interaction;
		ulong fallbackSkinBySkillAndBaseSkin = Settings.Get<Skins>().GetFallbackSkinBySkillAndBaseSkin(interaction.OriginalSkinGUID, outcome.SkinSkillRequirementProperty, character);
		interaction.FallbackSkinGUID = fallbackSkinBySkillAndBaseSkin;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.SkinSkillRequirementProperty == 0L)
		{
			return "Inject fallback skin based on skill level for property [...]";
		}
		SkinPropertyTag skinPropertyTagByGUID = Settings.Get<Skins>().GetSkinPropertyTagByGUID(outcome.SkinSkillRequirementProperty);
		if (skinPropertyTagByGUID == null)
		{
			return "Inject fallback skin based on skill level for property [null]";
		}
		return "Inject fallback skin based on skill level for property " + skinPropertyTagByGUID.DisplayName;
	}
}
