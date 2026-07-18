using Setting;

public class RelationshipLabelLevelScoreRatioEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return 0f;
		}
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		RelationshipLabel labelByGUID = relationshipLabels.GetLabelByGUID(requirement.RelationshipLabel);
		int num = relationshipLabels.DefaultLabelMaxLevel;
		if (labelByGUID.OverrideMaxLevel > 0)
		{
			num = labelByGUID.OverrideMaxLevel;
		}
		AssetCharacterRelationshipLabelData relationshipLabel = RelationshipManager.Instance.GetRelationshipLabel(data.CharacterGUID, data.OtherCharacterGUID, requirement.RelationshipLabel, requirement.RelationshipLabelUseEquivalences);
		if (relationshipLabel == null)
		{
			return 0f;
		}
		return (float)relationshipLabel.Level / (float)num * requirement.Score;
	}
}
