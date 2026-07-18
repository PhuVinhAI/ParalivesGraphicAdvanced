using System.Collections.Generic;
using Setting;

public class UnlockRelationshipLabelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.LabelToAffect == 0L || data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		bool flag = RelationshipManager.Instance.UnlockLabel(data.CharacterGUID, data.OtherCharacterGUID, outcome.LabelToAffect, canAddInverseLabels: true, canAddOtherRelativeLabels: true);
		if (ReturnOutcomeResults && flag)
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
					RelationshipLabelGUID = outcome.LabelToAffect,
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
			return "Unlock relationship label [No Relationship Label Set]";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(outcome.LabelToAffect);
		if (labelByGUID == null)
		{
			return "Unlock relationship label [Null]";
		}
		return "Unlock relationship label " + labelByGUID.DisplayName;
	}
}
