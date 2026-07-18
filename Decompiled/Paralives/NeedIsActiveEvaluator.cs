using Setting;

public class NeedIsActiveEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Need))
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		return _needManager.IsNeedActive(requirement.Need, character);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(requirement.Need);
		if (needByGUID == null)
		{
			return "Need [null] is active";
		}
		return "Need " + needByGUID.DisplayName + " is active";
	}
}
