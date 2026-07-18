using UnityEngine;

public class PregnancyTrimesterEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		if (!characterByGUID.Data.Pregnancy.IsPregnant)
		{
			return false;
		}
		int num = Mathf.FloorToInt((StorytellerManager.Instance.CurrentStoryteller.PregnancyTrimesterDuration * 3f - characterByGUID.Data.Pregnancy.TimeLeftInMinutes) / StorytellerManager.Instance.CurrentStoryteller.PregnancyTrimesterDuration);
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Pregnancy trimester is {requirement.Rule} {requirement.Value}";
	}
}
