using System.Collections.Generic;
using Setting;

public class GainRelationshipLabelLevelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.LabelToAffect == 0L || data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		RelationshipManager.Instance.IncrementLabelLevel(data.CharacterGUID, data.OtherCharacterGUID, outcome.LabelToAffect, 1, canLevelSymmetricalRelationship: true);
		if (ReturnOutcomeResults)
		{
			RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(outcome.LabelToAffect);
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
			if (labelByGUID.ExtraLabelsToAdd != null)
			{
				result.ResultData.Add(new OutcomeResultData
				{
					CharacterGUID = data.OtherCharacterGUID,
					ResultType = OutcomeResultDataTypes.RelationshipLabel,
					RelationshipLabelGUID = labelByGUID.ExtraLabelsToAdd[0].LabelToAdd,
					RelationshipLabelLevels = 1f
				});
			}
			return result;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.LabelToAffect == 0L)
		{
			return "Gain relationship label [No Relationship Label Set] level";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(outcome.LabelToAffect);
		if (labelByGUID == null)
		{
			return "Gain relationship label [Null] level";
		}
		return "Gain relationship label " + labelByGUID.DisplayName + " level";
	}
}
