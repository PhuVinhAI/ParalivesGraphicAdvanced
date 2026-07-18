using Setting;

public class RelationshipLabelLevelScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return 0f;
		}
		AssetCharacterRelationshipLabelData relationshipLabel = RelationshipManager.Instance.GetRelationshipLabel(data.CharacterGUID, data.OtherCharacterGUID, requirement.RelationshipLabel, requirement.RelationshipLabelUseEquivalences);
		if (relationshipLabel == null)
		{
			return 0f;
		}
		return (float)relationshipLabel.Level * requirement.Score;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RelationshipLabel == 0L)
		{
			return $"[Not Set] relationship label level * {requirement.Score}%";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		if (labelByGUID == null)
		{
			return $"[Null] relationship label level * {requirement.Score}%";
		}
		return $"[{labelByGUID.DisplayName}] relationship label level * {requirement.Score}%";
	}
}
