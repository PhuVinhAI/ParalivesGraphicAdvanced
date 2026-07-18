using UnityEngine;

public class RemoveRandomOccupationExtraProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null)
		{
			return _errorResult;
		}
		if (characterOccupationDataByIndex.Extras == null || characterOccupationDataByIndex.Extras.Count == 0)
		{
			return _normalResult;
		}
		int index = Random.Range(0, characterOccupationDataByIndex.Extras.Count - 1);
		characterOccupationDataByIndex.Extras.RemoveAt(index);
		character.IsSaveDirty = true;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Remove random extra";
	}
}
