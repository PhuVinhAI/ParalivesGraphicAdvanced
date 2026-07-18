using System.Collections.Generic;
using UnityEngine;

public class GainRandomRelationshipLabelLevelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		List<AssetCharacterRelationshipLabelData> labelsBetweenCharacters = RelationshipManager.Instance.GetLabelsBetweenCharacters(data.CharacterGUID, data.OtherCharacterGUID);
		if (labelsBetweenCharacters.Count > 0)
		{
			RelationshipManager.Instance.IncrementLabelLevel(data.CharacterGUID, data.OtherCharacterGUID, labelsBetweenCharacters[Random.Range(0, labelsBetweenCharacters.Count)].LabelGUID, 1, canLevelSymmetricalRelationship: true);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Gain a random relationship label level";
	}
}
