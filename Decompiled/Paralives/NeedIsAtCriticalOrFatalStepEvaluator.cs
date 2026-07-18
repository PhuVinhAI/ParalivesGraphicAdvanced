public class NeedIsAtCriticalOrFatalStepEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Need))
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (!character.IsInHousehold)
		{
			return false;
		}
		return _needManager.GetNeedValue(requirement.Need, character) <= 0f;
	}
}
