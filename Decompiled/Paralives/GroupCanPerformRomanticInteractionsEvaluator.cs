using System.Collections.Generic;
using System.Linq;
using Setting;

public class GroupCanPerformRomanticInteractionsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID.CharactersInGroup.Count != 2)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(socialGroupByGUID.CharactersInGroup[0]);
		AssetCharacter character2 = _assetManager.GetCharacter(socialGroupByGUID.CharactersInGroup[1]);
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
		if (!currentLifeStageOfCharacter.IsRomanceAppropriate)
		{
			return false;
		}
		LifeStage currentLifeStageOfCharacter2 = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character2);
		if (!currentLifeStageOfCharacter2.IsRomanceAppropriate)
		{
			return false;
		}
		if (!currentLifeStageOfCharacter.RomanticallyAppropriatePartnerLifeStages.Contains(currentLifeStageOfCharacter2.GUID))
		{
			return false;
		}
		List<UlongAndGuid> list = Settings.Get<RelationshipLabels>().LabelsParent.ToList();
		list.AddRange(Settings.Get<RelationshipLabels>().LabelsChild);
		list.AddRange(Settings.Get<RelationshipLabels>().LabelsSibling);
		foreach (UlongAndGuid item in list)
		{
			if (RelationshipManager.Instance.IsRelationshipLabelPresent(socialGroupByGUID.CharactersInGroup[0], socialGroupByGUID.CharactersInGroup[1], item))
			{
				return false;
			}
		}
		return true;
	}
}
