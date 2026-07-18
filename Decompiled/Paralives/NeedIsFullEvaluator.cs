using Setting;

public class NeedIsFullEvaluator : ContextEvaluator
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
			return true;
		}
		return _needManager.GetNeedValue(requirement.Need, character) == _needManager.GetNeedCap(requirement.Need, character);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(requirement.Need);
		if (needByGUID == null)
		{
			return "Need [null] is full";
		}
		return "Need " + needByGUID.DisplayName + " is full";
	}
}
