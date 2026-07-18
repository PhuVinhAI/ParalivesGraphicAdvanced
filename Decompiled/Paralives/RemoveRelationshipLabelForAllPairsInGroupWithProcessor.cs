using Setting;

public class RemoveRelationshipLabelForAllPairsInGroupWithProcessor : OutcomeProcessor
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
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count - 1; i++)
		{
			for (int j = i + 1; j < socialGroupByGUID.CharactersInGroup.Count; j++)
			{
				RelationshipManager.Instance.RemoveRelationshipLabel(socialGroupByGUID.CharactersInGroup[i], socialGroupByGUID.CharactersInGroup[j], outcome.LabelToAffect, canRemoveSymmetricalLabel: true);
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.LabelToAffect == 0L)
		{
			return "Remove relationship label [No Relationship Label Set] for all pairs in group";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(outcome.LabelToAffect);
		if (labelByGUID == null)
		{
			return "Remove relationship label [Null] for all pairs in group";
		}
		return "Remove relationship label " + labelByGUID.DisplayName + " for all pairs in group";
	}
}
