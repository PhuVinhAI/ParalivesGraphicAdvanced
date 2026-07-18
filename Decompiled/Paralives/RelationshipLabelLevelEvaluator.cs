using Setting;

public class RelationshipLabelLevelEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return EvaluateSince(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (requirement.RelationshipLabel == 0L)
		{
			if (requirement.WithAnyCharacter)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
				float num = 0f;
				float item = 0f;
				foreach (AssetCharacterRelationshipData relationship in characterByGUID.Data.Relationships)
				{
					foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
					{
						if ((float)relationshipLabelDatum.Level > num)
						{
							num = relationshipLabelDatum.Level;
							item = (float)relationshipLabelDatum.Level / requirement.Value;
						}
						if (ComparaisonService.Compare(requirement.Rule, relationshipLabelDatum.Level, requirement.Value))
						{
							return (evaluatesTrue: true, progress: 1f);
						}
					}
				}
				return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
			}
			AssetCharacterRelationshipData relationshipBetweenCharacters = RelationshipManager.Instance.GetRelationshipBetweenCharacters(data.CharacterGUID, data.OtherCharacterGUID);
			if (relationshipBetweenCharacters == null)
			{
				return (evaluatesTrue: false, progress: 0f);
			}
			float num2 = 0f;
			float item2 = 0f;
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum2 in relationshipBetweenCharacters.RelationshipLabelData)
			{
				if ((float)relationshipLabelDatum2.Level > num2)
				{
					num2 = relationshipLabelDatum2.Level;
					item2 = (float)relationshipLabelDatum2.Level / requirement.Value;
				}
				if (ComparaisonService.Compare(requirement.Rule, relationshipLabelDatum2.Level, requirement.Value))
				{
					return (evaluatesTrue: true, progress: 1f);
				}
			}
			return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num2, requirement.Value), progress: item2);
		}
		if (requirement.WithAnyCharacter)
		{
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
			float num3 = 0f;
			float item3 = 0f;
			foreach (AssetCharacterRelationshipData relationship2 in characterByGUID2.Data.Relationships)
			{
				foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum3 in relationship2.RelationshipLabelData)
				{
					RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(relationshipLabelDatum3.LabelGUID);
					if (relationshipLabelDatum3.LabelGUID == requirement.RelationshipLabel && (!requirement.RelationshipLabelUseEquivalences || labelByGUID.IsEquivalentTo(requirement.RelationshipLabel)))
					{
						if (ComparaisonService.Compare(requirement.Rule, relationshipLabelDatum3.Level, requirement.Value))
						{
							return (evaluatesTrue: true, progress: 1f);
						}
						if ((float)relationshipLabelDatum3.Level > num3)
						{
							num3 = relationshipLabelDatum3.Level;
							item3 = (float)relationshipLabelDatum3.Level / requirement.Value;
						}
					}
				}
			}
			return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num3, requirement.Value), progress: item3);
		}
		AssetCharacterRelationshipLabelData relationshipLabel = RelationshipManager.Instance.GetRelationshipLabel(data.CharacterGUID, data.OtherCharacterGUID, requirement.RelationshipLabel, requirement.RelationshipLabelUseEquivalences);
		if (relationshipLabel == null)
		{
			if (requirement.RelationshipLabel == Settings.Get<RelationshipLabels>().StrangerLabel)
			{
				if (ComparaisonService.Compare(requirement.Rule, 0f, requirement.Value))
				{
					return (evaluatesTrue: true, progress: 1f);
				}
				return (evaluatesTrue: false, progress: 0f);
			}
			return (evaluatesTrue: false, progress: 0f);
		}
		float item4 = (float)relationshipLabel.Level / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, relationshipLabel.Level, requirement.Value), progress: item4);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = (requirement.WithAnyCharacter ? " with any character " : " with other data character ");
		if (requirement.RelationshipLabel == 0L)
		{
			return "[Any] relationship label level " + requirement.Rule.ToString() + " " + requirement.Value + text;
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		if (labelByGUID == null)
		{
			return "[Null] relationship label level " + requirement.Rule.ToString() + " " + requirement.Value + text;
		}
		return "[" + labelByGUID.DisplayName + "] relationship label level " + requirement.Rule.ToString() + " " + requirement.Value + text;
	}
}
