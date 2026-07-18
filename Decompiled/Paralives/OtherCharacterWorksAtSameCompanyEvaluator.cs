using Setting;

public class OtherCharacterWorksAtSameCompanyEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = _assetManager.GetCharacter(data.OtherCharacterGUID);
		if (character == null || character2 == null)
		{
			return false;
		}
		Occupations occupations = Settings.Get<Occupations>();
		foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
		{
			if (!occupation.IsActive)
			{
				continue;
			}
			Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation.Occupation);
			foreach (AssetCharacterOccupationData occupation2 in character2.Data.Occupations)
			{
				if (occupation2.IsActive)
				{
					Occupation occupationByGUID2 = occupations.GetOccupationByGUID(occupation2.Occupation);
					if (occupationByGUID.Company == occupationByGUID2.Company)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Other character works at the same company";
	}
}
