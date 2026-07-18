public class PregnancyEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return _assetManager.GetCharacter(data.CharacterGUID).Data.Pregnancy.IsPregnant;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Is character pregnant?";
	}
}
