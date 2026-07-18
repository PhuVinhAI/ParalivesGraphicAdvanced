using Setting;

public class RemoveRelationshipLabelProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.LabelToAffect == 0L || data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		RelationshipManager.Instance.RemoveRelationshipLabel(data.CharacterGUID, data.OtherCharacterGUID, outcome.LabelToAffect, canRemoveSymmetricalLabel: true);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.LabelToAffect == 0L)
		{
			return "Remove relationship label [No Relationship Label Set]";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(outcome.LabelToAffect);
		if (labelByGUID == null)
		{
			return "Remove relationship label [Null]";
		}
		return "Remove relationship label " + labelByGUID.DisplayName;
	}
}
