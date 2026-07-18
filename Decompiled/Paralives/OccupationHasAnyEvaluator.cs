public class OccupationHasAnyEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
			if (!requirement.OnlyCheckActiveOccupations || assetCharacterOccupationData.IsActive)
			{
				if (requirement.WithOccupationRequirements == null)
				{
					return true;
				}
				if (ContextEvaluationManager.Instance.Evaluate(requirement.WithOccupationRequirements, new ContextData
				{
					CharacterGUID = character.GUID,
					OccupationIndex = i
				}))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = ((requirement.WithOccupationRequirements == null) ? "" : " with requirements ");
		if (requirement.OnlyCheckActiveOccupations)
		{
			return "Has a currently active occupation" + text;
		}
		return "Has had an occupation ever" + text;
	}
}
