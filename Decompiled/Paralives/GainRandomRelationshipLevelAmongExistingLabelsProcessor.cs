using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GainRandomRelationshipLevelAmongExistingLabelsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.LabelToAffect == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		List<ulong> list = new List<ulong>();
		foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
		{
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				if (relationshipLabelDatum.LabelGUID == outcome.LabelToAffect)
				{
					list.Add(relationship.With);
					break;
				}
			}
		}
		if (list.Count != 0)
		{
			int index = Random.Range(0, list.Count - 1);
			RelationshipManager.Instance.IncrementLabelLevel(data.CharacterGUID, list[index], outcome.LabelToAffect, 1, canLevelSymmetricalRelationship: true);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.LabelToAffect == 0L)
		{
			return "Gain random [No Relationship Label Set] relationship label between characters in group";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(outcome.LabelToAffect);
		if (labelByGUID == null)
		{
			return "Gain random [null] relationship label between characters in group";
		}
		return "Gain random " + labelByGUID.DisplayName + " relationship label between characters in group";
	}
}
