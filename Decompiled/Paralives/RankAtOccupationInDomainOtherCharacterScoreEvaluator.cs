using Setting;
using UnityEngine;

public class RankAtOccupationInDomainOtherCharacterScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.OtherCharacterGUID);
		int num = 0;
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
			if (assetCharacterOccupationData.IsActive && OccupationsManager.Instance.GetOccupationByIndex(character, i).Domains.Contains(requirement.Domain))
			{
				num = Mathf.Max(num, assetCharacterOccupationData.Level);
			}
		}
		return (float)num * requirement.Score;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string arg = "not set";
		if (requirement.Domain != 0L)
		{
			OccupationDomain domainByGUID = Settings.Get<Occupations>().GetDomainByGUID(requirement.Domain);
			arg = ((domainByGUID != null) ? domainByGUID.DisplayName : "null");
		}
		return $"Occupation in domain [{arg}]'s rank * {requirement.Score}%";
	}
}
