using System.Collections.Generic;
using Setting;

public class ShouldJogBecauseFarAwayEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
		if (!characterByGUID.IsInHousehold)
		{
			SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(characterByGUID.GUID);
			if (characterCurrentSocialGroup == null)
			{
				return false;
			}
			bool flag = false;
			foreach (ulong item in characterCurrentSocialGroup.CharactersInGroup)
			{
				if (charactersInCurrentHousehold.Contains(item))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		if (characterByGUID.Data.PathfindingData == null)
		{
			return false;
		}
		foreach (AssetCharacterDataInteraction item2 in characterByGUID.Data.CurrentInteractionsInQueue)
		{
			if (item2.State == AssetCharacterDataInteractionState.Running && characterByGUID.Data.PathfindingData.InteractionGUID == item2.GUID)
			{
				return characterByGUID.Data.PathfindingData.TotalPathDistance >= Settings.Get<CharacterLocomotion>().MinDistanceToUseWaypointsWhenPathfindingFails;
			}
		}
		return false;
	}
}
