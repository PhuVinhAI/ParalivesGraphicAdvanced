using System.Collections.Generic;

public class CharacterHasRequestToTurnInToOtherCharacterInGroupEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: false);
		}
		List<ulong> list = new List<ulong>();
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			if (item != characterByGUID.GUID)
			{
				list.Add(item);
			}
		}
		foreach (AssetCharacterGoalData goalsSaveDatum in characterByGUID.Data.GoalsSaveData)
		{
			if (list.Contains(goalsSaveDatum.OfferedBy) && GoalsManager.Instance.IsGoalCompleted(characterByGUID, goalsSaveDatum.GoalGUID))
			{
				return (evaluatesTrue: true, characters: new List<ulong> { goalsSaveDatum.OfferedBy }, hasEvaluatedCharacters: true);
			}
		}
		return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: true);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character has request to turn in with other character in group";
	}
}
