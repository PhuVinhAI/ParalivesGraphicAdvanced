using System.Collections.Generic;

public class NumberOfCharactersInGroupOrSelectionEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[data.PlayerIndex].SelectedCharactersGUID;
		int num = 0;
		foreach (ulong item in selectedCharactersGUID)
		{
			if (currentHousehold.Data.Characters.Contains(item))
			{
				num++;
			}
		}
		if (ComparaisonService.Compare(requirement.Rule, num, requirement.Value))
		{
			return true;
		}
		SocialGroup socialGroup = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroup == null)
		{
			socialGroup = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID).SocialGroup;
		}
		if (socialGroup == null)
		{
			return false;
		}
		return ComparaisonService.Compare(requirement.Rule, socialGroup.CharactersInGroup.Count, requirement.Value);
	}
}
