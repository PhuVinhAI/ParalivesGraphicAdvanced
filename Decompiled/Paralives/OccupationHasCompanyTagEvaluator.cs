using Setting;

public class OccupationHasCompanyTagEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, data.OccupationIndex);
		if (occupationByIndex == null)
		{
			return false;
		}
		Company companyByGUID = Settings.Get<Occupations>().GetCompanyByGUID(occupationByIndex.Company);
		if (companyByGUID == null)
		{
			return false;
		}
		UlongAndGuid[] companyTags = companyByGUID.CompanyTags;
		for (int i = 0; i < companyTags.Length; i++)
		{
			if (companyTags[i] == requirement.CompanyTag)
			{
				return true;
			}
		}
		return false;
	}
}
