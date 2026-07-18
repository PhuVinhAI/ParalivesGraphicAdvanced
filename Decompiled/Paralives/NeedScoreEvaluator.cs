using Setting;
using UnityEngine;

public class NeedScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || requirement.Need == 0L)
		{
			return 0f;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		int num = Mathf.RoundToInt(_needManager.GetNeedValue(requirement.Need, characterByGUID));
		float num2 = requirement.Score;
		if (num2 == 0f)
		{
			num2 = 1f;
		}
		return (float)num * num2;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Need == 0L)
		{
			return "Get Rounded Need [Not Set] Value";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(requirement.Need);
		if (needByGUID == null)
		{
			return "Get Rounded Need [Null] Value";
		}
		return "Get Rounded Need [" + needByGUID.DisplayName + "] Value";
	}
}
