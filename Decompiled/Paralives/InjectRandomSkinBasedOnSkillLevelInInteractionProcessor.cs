using Setting;

public class InjectRandomSkinBasedOnSkillLevelInInteractionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacterDataInteraction interaction = data.Interaction;
		ulong randomHighestLevelSkinOfTypeBySkill = Settings.Get<Skins>().GetRandomHighestLevelSkinOfTypeBySkill(outcome.ItemSkinType, outcome.SkinSkillRequirementProperty, data.CharacterGUID);
		interaction.OriginalSkinGUID = randomHighestLevelSkinOfTypeBySkill;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.ItemSkinType == 0L)
		{
			return "Inject random skin based on skill level for item type [...]";
		}
		SkinType skinTypeByGUID = Settings.Get<Skins>().GetSkinTypeByGUID(outcome.ItemSkinType);
		if (skinTypeByGUID == null)
		{
			return "Inject random skin based on skill level for item type [null]";
		}
		return "Inject random skin based on skill level for item type " + skinTypeByGUID.DisplayName;
	}
}
