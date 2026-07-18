using Setting;

public class IsOccupationFromCompany : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
		if (characterOccupationDataByIndex == null || (requirement.OnlyCheckActiveOccupations && !characterOccupationDataByIndex.IsActive))
		{
			return false;
		}
		ulong company = Settings.Get<Occupations>().GetOccupationByGUID(characterOccupationDataByIndex.Occupation).Company;
		return requirement.Company == company;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "Not Set";
		string text2 = (requirement.OnlyCheckActiveOccupations ? " current " : "");
		if (requirement.Company != 0L)
		{
			text = "Null";
			Company companyByGUID = Settings.Get<Occupations>().GetCompanyByGUID(requirement.Company);
			if (companyByGUID != null)
			{
				text = companyByGUID.DisplayName;
			}
		}
		return "Is" + text2 + "occupation from company [" + text + "]";
	}
}
