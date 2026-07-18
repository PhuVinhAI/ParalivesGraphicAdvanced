using System.Collections.Generic;
using Setting;

public class HasWantWithTargetInGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		foreach (ulong item in SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID).CharactersInGroup)
		{
			if (item == data.CharacterGUID)
			{
				continue;
			}
			foreach (AssetCharacterWantData want in character.Data.Wants)
			{
				if (want.Status == AssetCharacterWantStatus.Active && want.CharacterTargetGUID == item && (requirement.Want == 0L || want.WantGUID == requirement.Want))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		List<ulong> list = new List<ulong>();
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			if (item == data.CharacterGUID)
			{
				continue;
			}
			foreach (AssetCharacterWantData want in character.Data.Wants)
			{
				if (want.Status == AssetCharacterWantStatus.Active && want.CharacterTargetGUID == item && (requirement.Want == 0L || want.WantGUID == requirement.Want))
				{
					list.Add(item);
					break;
				}
			}
		}
		return (evaluatesTrue: list.Count > 0, characters: list, hasEvaluatedCharacters: true);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Want == 0L)
		{
			return "Has [any] want with the want target currently in the group";
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(requirement.Want);
		if (wantByGUID == null)
		{
			return "Has want [null] with the want target currently in the group";
		}
		return "Has want [" + wantByGUID.DisplayName + "] with the want target currently in the group";
	}
}
