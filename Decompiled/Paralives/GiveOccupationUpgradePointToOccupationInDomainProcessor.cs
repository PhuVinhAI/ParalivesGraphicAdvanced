using Setting;

public class GiveOccupationUpgradePointToOccupationInDomainProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			if (character.Data.Occupations[i].IsActive && OccupationsManager.Instance.GetOccupationByIndex(character, i).Domains.Contains(outcome.Domain))
			{
				int num = 0;
				for (int j = 0; j < outcome.NumberOfPoints; j++)
				{
					num += OccupationsManager.Instance.GrantOccupationUpgradeToCharacter(character, i, forceUpgrade: true).numberOfUpgrades;
				}
				if (num > 0)
				{
					return _normalResult;
				}
			}
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string arg = "not set";
		if (outcome.Domain != 0L)
		{
			OccupationDomain domainByGUID = Settings.Get<Occupations>().GetDomainByGUID(outcome.Domain);
			arg = ((domainByGUID != null) ? domainByGUID.DisplayName : "null");
		}
		return $"Give {outcome.NumberOfPoints} occupation upgrade points to first active occupation in domain [{arg}]";
	}
}
