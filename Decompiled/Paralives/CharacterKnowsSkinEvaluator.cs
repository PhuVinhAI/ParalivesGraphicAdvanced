public class CharacterKnowsSkinEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID)?.Data.KnownSkins.Contains(data.SkinGUID) ?? false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character knows skin";
	}
}
