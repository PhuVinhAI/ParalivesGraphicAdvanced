using System.Collections.Generic;
using Setting;

public class UnlockOrLevelRelationshipLabelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.LabelToAffect == 0L || data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		if (RelationshipManager.Instance.GetRelationshipLabel(data.CharacterGUID, data.OtherCharacterGUID, outcome.LabelToAffect) != null)
		{
			RelationshipManager.Instance.IncrementLabelLevel(data.CharacterGUID, data.OtherCharacterGUID, outcome.LabelToAffect, 1, canLevelSymmetricalRelationship: true);
		}
		else
		{
			RelationshipManager.Instance.UnlockLabel(data.CharacterGUID, data.OtherCharacterGUID, outcome.LabelToAffect, canAddInverseLabels: true, canAddOtherRelativeLabels: true);
		}
		if (ReturnOutcomeResults)
		{
			RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(outcome.LabelToAffect);
			if (labelByGUID == null)
			{
				return _errorResult;
			}
			if (labelByGUID.IsHidden)
			{
				return _normalResult;
			}
			OutcomeResult result = default(OutcomeResult);
			result.ResultType = OutcomeResultTypes.Normal;
			result.ResultData = new List<OutcomeResultData>();
			result.ResultData.Add(new OutcomeResultData
			{
				CharacterGUID = data.CharacterGUID,
				ResultType = OutcomeResultDataTypes.RelationshipLabel,
				RelationshipLabelGUID = outcome.LabelToAffect,
				RelationshipLabelLevels = 1f
			});
			result.ResultData.Add(new OutcomeResultData
			{
				CharacterGUID = data.OtherCharacterGUID,
				ResultType = OutcomeResultDataTypes.RelationshipLabel,
				RelationshipLabelGUID = outcome.LabelToAffect,
				RelationshipLabelLevels = 1f
			});
			return result;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.LabelToAffect == 0L)
		{
			return "Unlock or level up relationship label [No Relationship Label Set]";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(outcome.LabelToAffect);
		if (labelByGUID == null)
		{
			return "Unlock or level up relationship label [Null]";
		}
		return "Unlock or level up relationship label " + labelByGUID.DisplayName;
	}
}
