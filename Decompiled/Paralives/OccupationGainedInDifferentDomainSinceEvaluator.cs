using Setting;

public class OccupationGainedInDifferentDomainSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		Occupations occupations = Settings.Get<Occupations>();
		AssetCharacterOccupationData assetCharacterOccupationData = null;
		foreach (AssetCharacterOccupationData occupation in characterByGUID.Data.Occupations)
		{
			if (occupation.IsActive)
			{
				assetCharacterOccupationData = occupation;
				break;
			}
		}
		if (assetCharacterOccupationData == null || characterByGUID.Data.Occupations == null || characterByGUID.Data.Occupations.Count == 0)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		foreach (AssetCharacterOccupationData occupation2 in characterByGUID.Data.Occupations)
		{
			Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation2.Occupation);
			if (occupationByGUID == null || occupationByGUID.Domains == null || occupation2 == assetCharacterOccupationData || occupation2.EndTimestamp < data.TimeSince)
			{
				continue;
			}
			Occupation occupationByGUID2 = occupations.GetOccupationByGUID(assetCharacterOccupationData.Occupation);
			bool flag = false;
			UlongAndGuid[] domains = occupationByGUID2.Domains;
			foreach (UlongAndGuid value in domains)
			{
				if (occupationByGUID.Domains.Contains(value))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return (evaluatesTrue: true, progress: 1f);
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}
}
