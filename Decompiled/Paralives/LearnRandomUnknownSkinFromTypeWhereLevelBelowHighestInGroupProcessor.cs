using System.Collections.Generic;
using Setting;
using UnityEngine;

public class LearnRandomUnknownSkinFromTypeWhereLevelBelowHighestInGroupProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.ItemSkinType == 0L)
		{
			return _errorResult;
		}
		List<AssetCharacter> list = new List<AssetCharacter>();
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			if (data.CharacterGUID != 0L)
			{
				socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupManager.Instance.GetCurrentSocialGroup(CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID)));
			}
			if (socialGroupByGUID == null)
			{
				list.Add(AssetManager.Instance.GetCharacter(data.CharacterGUID));
			}
		}
		if (socialGroupByGUID != null)
		{
			foreach (ulong item in socialGroupByGUID.CharactersInGroup)
			{
				list.Add(AssetManager.Instance.GetCharacter(item));
			}
		}
		float num = float.MinValue;
		foreach (AssetCharacter item2 in list)
		{
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(item2, outcome.Skill);
			if ((float)characterSkillLevel > num)
			{
				num = characterSkillLevel;
			}
		}
		List<ulong> list2 = new List<ulong>();
		Skin[] allSkins = Settings.Get<Skins>().AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (!skin.IsVisibleInSkinSelectionMenu || skin.SkinType != outcome.ItemSkinType)
			{
				continue;
			}
			SkinProperty property = skin.GetProperty(outcome.SkinSkillRequirementProperty);
			if (property == null || (float)property.SkillLevelRequirement > num)
			{
				continue;
			}
			foreach (AssetCharacter item3 in list)
			{
				if (!item3.Data.KnownSkins.Contains(skin.GUID))
				{
					list2.Add(skin.GUID);
					break;
				}
			}
		}
		if (list2.Count == 0)
		{
			NotificationData notificationData = new NotificationData
			{
				NotificationGUID = outcome.NotificationNoMoreSkins
			};
			NotificationManager.Instance.ShowNotification(notificationData);
			return _normalResult;
		}
		if (socialGroupByGUID != null)
		{
			Random.InitState((int)socialGroupByGUID.GUID);
		}
		else
		{
			Random.InitState((int)data.CharacterGUID);
		}
		ulong num2 = list2[Random.Range(0, list2.Count)];
		Random.InitState(ParaTime.DateTimeNowTicks);
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character.Data.KnownSkins.Contains(num2))
		{
			NotificationData notificationData2 = new NotificationData
			{
				NotificationGUID = outcome.NotificationAlreadyKnown
			};
			ulong[] characterGUIDs = new ulong[1] { data.CharacterGUID };
			notificationData2.CharacterGUIDs = characterGUIDs;
			notificationData2.SkinGUID = num2;
			NotificationManager.Instance.ShowNotification(notificationData2);
			return _normalResult;
		}
		character.Data.KnownSkins.Add(num2);
		NotificationData notificationData3 = new NotificationData
		{
			NotificationGUID = outcome.Notification
		};
		ulong[] characterGUIDs2 = new ulong[1] { data.CharacterGUID };
		notificationData3.CharacterGUIDs = characterGUIDs2;
		notificationData3.SkinTypeGUID = outcome.ItemSkinType;
		notificationData3.SkinGUID = num2;
		NotificationManager.Instance.ShowNotification(notificationData3);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "...";
		if (outcome.ItemSkinType != 0L)
		{
			SkinType skinTypeByGUID = Settings.Get<Skins>().GetSkinTypeByGUID(outcome.ItemSkinType);
			text = ((skinTypeByGUID != null) ? skinTypeByGUID.DisplayName : "NULL");
		}
		string text2 = "...";
		if (outcome.Skill != 0L)
		{
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(outcome.Skill);
			text2 = ((skillByGUID != null) ? skillByGUID.DisplayName : "NULL");
		}
		return "Everyone in the group learns the same random skin of type [" + text + "] of a level lesser or equal than the highest level [" + text2 + "] in the group";
	}
}
