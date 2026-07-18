using Setting;
using UnityEngine;

public class PregnancyStepEvaluator : ContextEvaluator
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
		Pregnancy pregnancy = Settings.Get<Pregnancy>();
		float num = StorytellerManager.Instance.CurrentStoryteller.PregnancyTrimesterDuration * 3f;
		int num2 = Mathf.RoundToInt((1f - characterByGUID.Data.Pregnancy.TimeLeftInMinutes / num) * (float)pregnancy.UpdateCharacterVisualStepsCount);
		return ComparaisonService.Compare(requirement.Rule, num2, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Pregnancy progress index is {requirement.Rule} {requirement.Value}";
	}
}
