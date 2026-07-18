using System.Collections.Generic;
using Setting;

public class HasRelationshipLabelWithAtLeastOneCharacterInGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return EvaluateCharacters(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RelationshipLabel))
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: true);
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID.CharactersInGroup.Count < 2)
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: true);
		}
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < socialGroupByGUID.CharactersInGroup.Count; i++)
		{
			ulong num = socialGroupByGUID.CharactersInGroup[i];
			if (num != data.CharacterGUID)
			{
				bool flag = HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(num);
				if ((!requirement.OtherCharacterMustBeInHousehold || flag) && !(requirement.OtherCharacterMustNotBeInHousehold && flag) && RelationshipManager.Instance.IsRelationshipLabelPresent(data.CharacterGUID, num, requirement.RelationshipLabel, requirement.RelationshipLabelUseEquivalences))
				{
					list.Add(num);
				}
			}
		}
		return (evaluatesTrue: list.Count > 0, characters: list, hasEvaluatedCharacters: true);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "anyone";
		if (requirement.OtherCharacterMustBeInHousehold)
		{
			text = "a household member";
		}
		if (requirement.OtherCharacterMustNotBeInHousehold)
		{
			text = "a npc";
		}
		if (requirement.RelationshipLabel == 0L)
		{
			return "Character has label [not set] with " + text + " in group";
		}
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		if (labelByGUID == null)
		{
			return "Character has label [NULL] with " + text + " in group";
		}
		return "Character has label [" + labelByGUID.DisplayName + "] with " + text + " in group";
	}
}
