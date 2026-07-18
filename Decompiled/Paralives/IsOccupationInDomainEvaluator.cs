using Setting;

public class IsOccupationInDomainEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		UlongAndGuid[] domains;
		if (requirement.OnlyCheckActiveOccupations)
		{
			Occupations occupations = Settings.Get<Occupations>();
			foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
			{
				if (!occupation.IsActive)
				{
					continue;
				}
				Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation.Occupation);
				if (occupationByGUID == null || occupationByGUID.Domains == null)
				{
					continue;
				}
				domains = occupationByGUID.Domains;
				for (int i = 0; i < domains.Length; i++)
				{
					if (domains[i] == requirement.Domain)
					{
						return true;
					}
				}
			}
			return false;
		}
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, data.OccupationIndex);
		if (occupationByIndex == null || occupationByIndex.Domains == null)
		{
			return false;
		}
		domains = occupationByIndex.Domains;
		for (int i = 0; i < domains.Length; i++)
		{
			if (domains[i] == requirement.Domain)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "Has ever had an";
		if (requirement.OnlyCheckActiveOccupations)
		{
			text = "Currently has an";
		}
		if (requirement.Domain == 0L)
		{
			return text + " occupation in domain [not set]";
		}
		OccupationDomain domainByGUID = Settings.Get<Occupations>().GetDomainByGUID(requirement.Domain);
		if (domainByGUID == null)
		{
			return text + " occupation in domain [NULL]";
		}
		return text + " occupation in domain [" + domainByGUID.DisplayName + "]";
	}
}
