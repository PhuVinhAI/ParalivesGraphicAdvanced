using System.Collections.Generic;
using Setting;

public class UnlockRelationshipLabelForAllPairsInGroupWithoutProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.LabelToAffect == 0L)
		{
			return _errorResult;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID.CharactersInGroup.Count < 2)
		{
			return _errorResult;
		}
		OutcomeResult result = default(OutcomeResult);
		if (ReturnOutcomeResults)
		{
			result.ResultType = OutcomeResultTypes.Normal;
			result.ResultData = new List<OutcomeResultData>();
		}
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count - 1; i++)
		{
			for (int j = i + 1; j < socialGroupByGUID.CharactersInGroup.Count; j++)
			{
				if (!RelationshipManager.Instance.IsRelationshipLabelPresent(socialGroupByGUID.CharactersInGroup[i], socialGroupByGUID.CharactersInGroup[j], outcome.LabelToAffect, usesEquivalences: true))
				{
					RelationshipManager.Instance.UnlockLabel(socialGroupByGUID.CharactersInGroup[i], socialGroupByGUID.CharactersInGroup[j], outcome.LabelToAffect, canAddInverseLabels: true, canAddOtherRelativeLabels: true);
					if (ReturnOutcomeResults)
					{
						result.ResultData.Add(new OutcomeResultData
						{
							CharacterGUID = socialGroupByGUID.CharactersInGroup[i],
							ResultType = OutcomeResultDataTypes.RelationshipLabel,
							RelationshipLabelGUID = outcome.LabelToAffect,
							RelationshipLabelLevels = 1f
						});
						result.ResultData.Add(new OutcomeResultData
						{
							CharacterGUID = socialGroupByGUID.CharactersInGroup[j],
							ResultType = OutcomeResultDataTypes.RelationshipLabel,
							RelationshipLabelGUID = outcome.LabelToAffect,
							RelationshipLabelLevels = 1f
						});
					}
				}
			}
		}
		if (ReturnOutcomeResults)
		{
			return result;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.LabelToAffect == 0L)
		{
			return "Unlock relationship label [No Relationship Label Set] for all pairs in group";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(outcome.LabelToAffect);
		if (labelByGUID == null)
		{
			return "Unlock relationship label [Null] for all pairs in group";
		}
		return "Unlock relationship label " + labelByGUID.DisplayName + " for all pairs in group";
	}
}
