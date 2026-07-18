using Setting;
using UnityEngine;

public class NeedDifferenceFromMaxEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || requirement.Need == 0L)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		int num = Mathf.RoundToInt(_needManager.GetNeedValue(requirement.Need, characterByGUID));
		float needCap = _needManager.GetNeedCap(requirement.Need, characterByGUID);
		float value = Mathf.Abs((float)num - needCap);
		return ComparaisonService.Compare(requirement.Rule, value, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Need == 0L)
		{
			return $"Difference between [Not Set] max and value {requirement.Rule} {requirement.Value}";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(requirement.Need);
		if (needByGUID == null)
		{
			return $"Difference between [Null] max and value {requirement.Rule} {requirement.Value}";
		}
		return $"Difference between [{needByGUID.DisplayName}] max and value {requirement.Rule} {requirement.Value}";
	}
}
