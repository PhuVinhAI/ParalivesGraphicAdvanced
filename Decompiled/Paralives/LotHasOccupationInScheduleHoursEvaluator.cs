using Setting;

public class LotHasOccupationInScheduleHoursEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || data.LotGUID == 0L)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(data.LotGUID);
		if (characterByGUID == null || lotByGUID == null || lotByGUID.Data.Companies == null || lotByGUID.Data.Companies.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < characterByGUID.Data.Occupations.Count; i++)
		{
			if (!OccupationsManager.Instance.ShouldBeWorkingNow(characterByGUID, i))
			{
				continue;
			}
			Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(characterByGUID.Data.Occupations[i].Occupation);
			ulong[] companies = lotByGUID.Data.Companies;
			for (int j = 0; j < companies.Length; j++)
			{
				if (companies[j] == occupationByGUID.Company)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Has occupation in lot currently in scheduled hours";
	}
}
