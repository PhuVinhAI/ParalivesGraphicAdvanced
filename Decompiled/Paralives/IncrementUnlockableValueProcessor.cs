using Setting;
using UnityEngine;

public class IncrementUnlockableValueProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return _errorResult;
		}
		foreach (AssetCharacterOccupationUnlockableData extra in characterOccupationDataByIndex.Extras)
		{
			if (extra.OccupationUnlockable == outcome.Unlockable)
			{
				int num = outcome.Increment;
				if (outcome.BasedOnVariable)
				{
					num *= Mathf.RoundToInt(ContextEvaluationManager.Instance.EvaluateFloat(outcome.VariableRequirement, new ContextData
					{
						CharacterGUID = data.CharacterGUID,
						UnlockableGUID = outcome.Unlockable,
						OccupationIndex = data.OccupationIndex
					}) * outcome.Multiplier);
				}
				extra.Value += num;
				character.IsSaveDirty = true;
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(outcome.Unlockable);
		string arg = ((occupationUnlockableByGUID == null) ? "[No extra]" : occupationUnlockableByGUID.DisplayName);
		return $"Increment {arg} value by {outcome.Increment}";
	}
}
