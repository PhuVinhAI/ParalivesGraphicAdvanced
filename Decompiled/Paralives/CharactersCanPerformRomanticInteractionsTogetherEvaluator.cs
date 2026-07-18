using Setting;

public class CharactersCanPerformRomanticInteractionsTogetherEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID);
		if (characterByGUID == null || characterByGUID2 == null)
		{
			return false;
		}
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID);
		LifeStage currentLifeStageOfCharacter2 = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID2);
		if (currentLifeStageOfCharacter == null || currentLifeStageOfCharacter2 == null)
		{
			return false;
		}
		if (!currentLifeStageOfCharacter.IsRomanceAppropriate || !currentLifeStageOfCharacter2.IsRomanceAppropriate)
		{
			return false;
		}
		if (!currentLifeStageOfCharacter.RomanticallyAppropriatePartnerLifeStages.Contains(currentLifeStageOfCharacter2.GUID))
		{
			return false;
		}
		if (!currentLifeStageOfCharacter2.RomanticallyAppropriatePartnerLifeStages.Contains(currentLifeStageOfCharacter.GUID))
		{
			return false;
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Characters can perform romantic interactions together";
	}
}
