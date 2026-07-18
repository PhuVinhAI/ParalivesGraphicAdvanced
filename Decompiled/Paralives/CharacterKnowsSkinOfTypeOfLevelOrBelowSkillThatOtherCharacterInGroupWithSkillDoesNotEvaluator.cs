using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CharacterKnowsSkinOfTypeOfLevelOrBelowSkillThatOtherCharacterInGroupWithSkillDoesNotEvaluator : ContextEvaluator
{
	public override (bool, ulong) EvaluateSkin(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || requirement.ItemSkinType == 0L || requirement.Skill == 0L || data.SocialGroupGUID == 0L)
		{
			return (false, 0uL);
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		Skins skins = Settings.Get<Skins>();
		List<ulong> list = new List<ulong>();
		int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, requirement.Skill);
		List<AssetCharacter> list2 = new List<AssetCharacter>();
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			if (item != character.GUID)
			{
				list2.Add(_assetManager.GetCharacter(item));
			}
		}
		foreach (ulong knownSkin in character.Data.KnownSkins)
		{
			Skin skinByGUID = skins.GetSkinByGUID(knownSkin);
			if (skinByGUID == null || skinByGUID.SkinType != requirement.ItemSkinType)
			{
				continue;
			}
			SkinProperty property = skinByGUID.GetProperty(requirement.SkinSkillRequirementProperty);
			if (property == null || property.SkillLevelRequirement > characterSkillLevel)
			{
				continue;
			}
			foreach (AssetCharacter item2 in list2)
			{
				if (!item2.Data.KnownSkins.Contains(knownSkin))
				{
					list.Add(knownSkin);
					break;
				}
			}
		}
		if (list.Count == 0)
		{
			return (false, 0uL);
		}
		return (true, list[Random.Range(0, list.Count)]);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "...";
		if (requirement.ItemSkinType != 0L)
		{
			SkinType skinTypeByGUID = Settings.Get<Skins>().GetSkinTypeByGUID(requirement.ItemSkinType);
			text = ((skinTypeByGUID != null) ? skinTypeByGUID.DisplayName : "NULL");
		}
		string text2 = "...";
		if (requirement.Skill != 0L)
		{
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
			text2 = ((skillByGUID != null) ? skillByGUID.DisplayName : "NULL");
		}
		return "Character knows skin of type [" + text + "] with level or bellow that at least one character in group with skill [" + text2 + "] does not know";
	}
}
