using Setting;

public class NeedValueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || requirement.Need == 0L)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		float needValue = _needManager.GetNeedValue(requirement.Need, characterByGUID);
		return ComparaisonService.Compare(requirement.Rule, needValue, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Need == 0L)
		{
			return $"Need [Not Set] {requirement.Rule} {requirement.Value}";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(requirement.Need);
		if (needByGUID == null)
		{
			return $"Need [Null] {requirement.Rule} {requirement.Value}";
		}
		return $"Need {needByGUID.DisplayName} {requirement.Rule} {requirement.Value}";
	}
}
