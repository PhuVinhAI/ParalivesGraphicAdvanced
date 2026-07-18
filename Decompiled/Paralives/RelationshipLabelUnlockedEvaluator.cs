using Setting;

public class RelationshipLabelUnlockedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return false;
		}
		if (data.CharacterGUID == 0L || (!requirement.WithAnyCharacter && data.OtherCharacterGUID == 0L))
		{
			data.LogStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg("Character GUID or Other Character GUID not provided, cannot evaluate relationship label requirement", 2178, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
			return false;
		}
		if (requirement.WithAnyCharacter)
		{
			foreach (AssetCharacterRelationshipData relationship in CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID).Data.Relationships)
			{
				foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
				{
					if (relationshipLabelDatum.LabelGUID == requirement.RelationshipLabel)
					{
						return true;
					}
					RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(relationshipLabelDatum.LabelGUID);
					if (requirement.RelationshipLabelUseEquivalences && labelByGUID.IsEquivalentTo(requirement.RelationshipLabel))
					{
						return true;
					}
				}
			}
			data.LogStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"Relationship label {requirement.RelationshipLabel} not found with any character", 2197, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
			return false;
		}
		bool num = RelationshipManager.Instance.IsRelationshipLabelPresent(data.CharacterGUID, data.OtherCharacterGUID, requirement.RelationshipLabel, requirement.RelationshipLabelUseEquivalences);
		if (!num)
		{
			LogStringBuilder logStringBuilder = data.LogStringBuilder;
			if (logStringBuilder == null)
			{
				return num;
			}
			logStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"Relationship label {requirement.RelationshipLabel} not found between character {data.CharacterGUID} and other character {data.OtherCharacterGUID}", 2204, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		}
		return num;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RelationshipLabel == 0L)
		{
			return base.GetControlPanelDisplayName(requirement);
		}
		string text = (requirement.WithAnyCharacter ? " with any character " : " with other character ");
		return "[" + Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel).DisplayName + "] unlocked" + text;
	}
}
