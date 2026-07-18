using Setting;

public class RelationshipLabelCanLevelEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return false;
		}
		AssetCharacterRelationshipLabelData relationshipLabel = RelationshipManager.Instance.GetRelationshipLabel(data.CharacterGUID, data.OtherCharacterGUID, requirement.RelationshipLabel, requirement.RelationshipLabelUseEquivalences);
		if (relationshipLabel == null)
		{
			return false;
		}
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		RelationshipLabel labelByGUID = relationshipLabels.GetLabelByGUID(relationshipLabel.LabelGUID);
		if (relationshipLabel.Level == relationshipLabels.DefaultLabelMaxLevel || (labelByGUID.OverrideMaxLevel > 0 && relationshipLabel.Level == labelByGUID.OverrideMaxLevel))
		{
			return false;
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RelationshipLabel == 0L)
		{
			return base.GetControlPanelDisplayName(requirement);
		}
		return "Can level [" + Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel).DisplayName + "]";
	}
}
