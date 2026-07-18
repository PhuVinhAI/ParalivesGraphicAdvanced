using Setting;

public class IsWithRelationshipLabelForDurationEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(data.CharacterGUID);
		if (characterCurrentSocialGroup == null || characterCurrentSocialGroup.CharactersInGroup.Count == 0)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = ParaTime.TotalMinutes - characterCurrentSocialGroup.TimestampCreated;
		foreach (ulong item2 in characterCurrentSocialGroup.CharactersInGroup)
		{
			if (item2 != data.CharacterGUID && (requirement.RelationshipLabel == 0L || RelationshipManager.Instance.IsRelationshipLabelPresent(data.CharacterGUID, data.OtherCharacterGUID, requirement.RelationshipLabel, requirement.RelationshipLabelUseEquivalences)))
			{
				float item = num / requirement.Value;
				return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		string arg = ((labelByGUID == null) ? "[NULL]" : ((requirement.RelationshipLabel == 0L) ? "[RELATIONSHIP]" : labelByGUID.DisplayName));
		return $"Has been with character with relation {arg} for {requirement.Rule} {requirement.Value} minutes";
	}
}
