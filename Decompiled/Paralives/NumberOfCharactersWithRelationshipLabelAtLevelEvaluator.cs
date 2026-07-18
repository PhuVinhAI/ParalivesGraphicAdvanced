using Setting;

public class NumberOfCharactersWithRelationshipLabelAtLevelEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return false;
		}
		int num = 0;
		foreach (AssetCharacterRelationshipData relationship in _assetManager.GetCharacter(data.CharacterGUID).Data.Relationships)
		{
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				if (relationshipLabelDatum.LabelGUID == requirement.RelationshipLabel && relationshipLabelDatum.Level >= requirement.Level)
				{
					num++;
				}
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num = 0;
		foreach (AssetCharacterRelationshipData relationship in _assetManager.GetCharacter(data.CharacterGUID).Data.Relationships)
		{
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				if (relationshipLabelDatum.LabelGUID == requirement.RelationshipLabel && relationshipLabelDatum.Level >= requirement.Level)
				{
					num++;
				}
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: (float)num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "[LABEL]";
		if (requirement.RelationshipLabel != 0L)
		{
			text = "[NULL]";
			RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
			if (labelByGUID != null)
			{
				text = labelByGUID.DisplayName;
			}
		}
		return $"Has relationship label {text} at level {requirement.Level} with {requirement.Rule} {requirement.Value} characters";
	}
}
