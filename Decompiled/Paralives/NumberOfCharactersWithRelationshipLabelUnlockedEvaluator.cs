using Setting;

public class NumberOfCharactersWithRelationshipLabelUnlockedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return EvaluateSince(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num = 0;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int i = 0; i < character.Data.Relationships.Count; i++)
		{
			for (int j = 0; j < character.Data.Relationships[i].RelationshipLabelData.Count; j++)
			{
				if (character.Data.Relationships[i].RelationshipLabelData[j].LabelGUID == requirement.RelationshipLabel)
				{
					num++;
				}
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string arg = "";
		if (requirement.RelationshipLabel != 0L)
		{
			arg = "Null";
			RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
			if (labelByGUID != null)
			{
				arg = labelByGUID.DisplayName;
			}
		}
		return $"Has relationship label [{arg}] with {requirement.Rule} {requirement.Value} characters";
	}
}
