public class CharacterCanPerformRomanticInteractionsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		return LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID)?.IsRomanceAppropriate ?? false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character can perform romantic interactions";
	}
}
