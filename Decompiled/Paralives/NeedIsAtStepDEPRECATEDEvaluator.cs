public class NeedIsAtStepDEPRECATEDEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.Need == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float needValue = _needManager.GetNeedValue(requirement.Need, character);
		return ComparaisonService.Compare(requirement.Rule, needValue, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "USE NEED VALUE EVALUATOR INSTEAD";
	}
}
