using System;
using System.Collections.Generic;
using System.Text;
using Setting;

public sealed class NotificationManager
{
	private static readonly Lazy<NotificationManager> lazy = new Lazy<NotificationManager>(() => new NotificationManager());

	private List<NotificationData> _activeNotifications = new List<NotificationData>();

	public static NotificationManager Instance => lazy.Value;

	private NotificationManager()
	{
	}

	public void ShowNotification(NotificationData notificationData, bool ignoreNonHouseholdCharacters = true)
	{
		Notification notificationByGUID = Settings.Get<Notifications>().GetNotificationByGUID(notificationData.NotificationGUID);
		if (notificationByGUID == null)
		{
			return;
		}
		Notifications notifications = Settings.Get<Notifications>();
		if ((!notifications.EnableCenterOfScreenNotifications && notificationByGUID.DisplayType == NotificationDisplayType.CenterOfScreen) || (!notifications.EnableSideNotifications && notificationByGUID.DisplayType != NotificationDisplayType.CenterOfScreen) || (ignoreNonHouseholdCharacters && (!HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.Data.Characters == null || HouseholdManager.Instance.CurrentHousehold.Data.Characters.Count == 0 || (notificationData.CharacterGUIDs != null && notificationData.CharacterGUIDs.Length != 0 && !HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(notificationData.CharacterGUIDs[0])))))
		{
			return;
		}
		if (notificationByGUID.CanBeCombined)
		{
			foreach (NotificationData activeNotification in _activeNotifications)
			{
				if (activeNotification.IsDoneBeingDisplayed || notificationData.NotificationGUID != activeNotification.NotificationGUID || notificationData.SkillGUID != activeNotification.SkillGUID || notificationData.OccupationGUID != activeNotification.OccupationGUID)
				{
					continue;
				}
				List<ulong> list = new List<ulong>();
				list.AddRange(activeNotification.CharacterGUIDs);
				bool flag = false;
				ulong[] characterGUIDs = notificationData.CharacterGUIDs;
				foreach (ulong item in characterGUIDs)
				{
					if (!list.Contains(item))
					{
						list.Add(item);
						flag = true;
					}
				}
				if (flag)
				{
					activeNotification.CharacterGUIDs = list.ToArray();
					activeNotification.WasCombined = true;
					activeNotification.IsVisualDirty = true;
					return;
				}
			}
		}
		notificationData.NotificationDisplayType = notificationByGUID.DisplayType;
		_activeNotifications.Add(notificationData);
	}

	public NotificationData PullNotificationToStartDisplaying(bool isCenterOfScreenNotification)
	{
		if (_activeNotifications.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < _activeNotifications.Count; i++)
		{
			if (_activeNotifications[i].IsDoneBeingDisplayed)
			{
				_activeNotifications.RemoveAt(i);
				i--;
			}
		}
		NotificationData notificationData = null;
		foreach (NotificationData activeNotification in _activeNotifications)
		{
			if ((isCenterOfScreenNotification && activeNotification.NotificationDisplayType == NotificationDisplayType.CenterOfScreen) || (!isCenterOfScreenNotification && !activeNotification.IsCurrentlyBeingDisplayed && activeNotification.NotificationDisplayType != NotificationDisplayType.CenterOfScreen))
			{
				notificationData = activeNotification;
				break;
			}
		}
		if (notificationData == null)
		{
			return null;
		}
		if (!notificationData.IsCurrentlyBeingDisplayed)
		{
			notificationData.IsCurrentlyBeingDisplayed = true;
			return notificationData;
		}
		return null;
	}

	public void ClearAllNotifications()
	{
		_activeNotifications.Clear();
	}

	public string[] GetTranslationParametersOfNotification(NotificationData notificationData)
	{
		Notification notificationByGUID = Settings.Get<Notifications>().GetNotificationByGUID(notificationData.NotificationGUID);
		if (notificationByGUID == null)
		{
			return null;
		}
		if (notificationByGUID.CustomLocalizationParameterOrder)
		{
			if (notificationByGUID.LocalizationParametersOrder == null)
			{
				return null;
			}
			string[] array = new string[notificationByGUID.LocalizationParametersOrder.Length];
			for (int i = 0; i < notificationByGUID.LocalizationParametersOrder.Length; i++)
			{
				NotificationLocalizationParameter notificationLocalizationParameter = notificationByGUID.LocalizationParametersOrder[i];
				if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.CharacterFirstName)
				{
					if (notificationData.CharacterGUIDs.Length > notificationLocalizationParameter.CharacterIndex)
					{
						AssetCharacter character = AssetManager.Instance.GetCharacter(notificationData.CharacterGUIDs[notificationLocalizationParameter.CharacterIndex]);
						if (character != null)
						{
							array[i] = character.Data.FirstName;
						}
					}
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.CharacterSkillLevel)
				{
					AssetCharacter character2 = AssetManager.Instance.GetCharacter(notificationData.CharacterGUIDs[notificationLocalizationParameter.CharacterIndex]);
					array[i] = SkillManager.Instance.GetCharacterSkillLevel(character2, notificationData.SkillGUID).ToString();
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.SkillName)
				{
					Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(notificationData.SkillGUID);
					array[i] = ((skillByGUID == null) ? "UndefinedSkill" : TranslationManager.Get(skillByGUID.TranslationKey));
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.CustomString)
				{
					array[i] = notificationData.CustomString;
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.OccupationNextDay)
				{
					AssetCharacter character3 = AssetManager.Instance.GetCharacter(notificationData.CharacterGUIDs[notificationLocalizationParameter.CharacterIndex]);
					AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character3, notificationData.OccupationIndex);
					string text = TranslationManager.Get("DayOfWeek_" + OccupationsManager.Instance.GetNextDayOfOccupation(characterOccupationDataByIndex));
					array[i] = ((characterOccupationDataByIndex == null) ? "" : (text ?? ""));
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.DaySalary)
				{
					AssetCharacter character4 = AssetManager.Instance.GetCharacter(notificationData.CharacterGUIDs[notificationLocalizationParameter.CharacterIndex]);
					int occupationIndex = ((notificationData.OccupationIndex == -1) ? character4.Data.CurrentOccupationIndex : notificationData.OccupationIndex);
					array[i] = OccupationsManager.Instance.GetTotalSalaryForOccupation(character4, occupationIndex).ToString() ?? "";
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.Unlockable)
				{
					OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(notificationData.UnlockableGUID);
					if (occupationUnlockableByGUID != null)
					{
						array[i] = TranslationManager.Get("OccupationUnlockableName_" + occupationUnlockableByGUID.DisplayName);
					}
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.UnlockableGrade)
				{
					foreach (AssetCharacterOccupationUnlockableData occupationExpertise in AssetManager.Instance.GetCharacter(notificationData.CharacterGUIDs[notificationLocalizationParameter.CharacterIndex]).Data.OccupationExpertises)
					{
						if (occupationExpertise.OccupationUnlockable == notificationData.UnlockableGUID)
						{
							array[i] = TranslationManager.Get("UIOccupations_GradeLevel" + occupationExpertise.Level);
						}
					}
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.ListOfCharactersWithTheirSkillLevel)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int j = 0; j < notificationData.CharacterGUIDs.Length; j++)
					{
						ulong assetGuid = notificationData.CharacterGUIDs[j];
						AssetCharacter character5 = AssetManager.Instance.GetCharacter(assetGuid);
						stringBuilder.Append(character5.Data.FullName);
						stringBuilder.Append($" ({SkillManager.Instance.GetCharacterSkillLevel(character5, notificationData.SkillGUID)})");
						if (j < notificationData.CharacterGUIDs.Length - 1)
						{
							stringBuilder.Append(", ");
						}
					}
					array[i] = stringBuilder.ToString();
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.RelationshipLabelName)
				{
					RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(notificationData.RelationshipLabelGUID);
					array[i] = ((labelByGUID == null) ? "UndefinedLabel" : labelByGUID.DisplayName);
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.OldRelationshipLabelLevel)
				{
					array[i] = (notificationData.NewRelationshipLabelLevel - 1).ToString();
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.NewRelationshipLabelLevel)
				{
					array[i] = notificationData.NewRelationshipLabelLevel.ToString();
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.StatusEffectName)
				{
					StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(notificationData.StatusEffectGUID);
					array[i] = ((statusEffectByGUID == null) ? "UndefinedStatusEffect" : statusEffectByGUID.DisplayName);
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.InformationLearned)
				{
					AssetCharacter character6 = AssetManager.Instance.GetCharacter(notificationData.CharacterGUIDs[notificationLocalizationParameter.CharacterIndex]);
					array[i] = RelationshipManager.Instance.GetStringOfKnownInformation(notificationData.InformationLearned, character6);
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.WantName)
				{
					Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(notificationData.WantGUID);
					array[i] = WantsManager.Instance.GetWantFullName(wantByGUID, notificationData.SkillGUID, notificationData.SkinGUID, notificationData.CatalogueItemGUID, (notificationData.CharacterGUIDs.Length > 1) ? notificationData.CharacterGUIDs[1] : 0);
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.ListOfCharacters)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					for (int k = 0; k < notificationData.CharacterGUIDs.Length; k++)
					{
						ulong assetGuid2 = notificationData.CharacterGUIDs[k];
						AssetCharacter character7 = AssetManager.Instance.GetCharacter(assetGuid2);
						stringBuilder2.Append(character7.Data.FullName);
						if (k < notificationData.CharacterGUIDs.Length - 1)
						{
							stringBuilder2.Append(", ");
						}
					}
					array[i] = stringBuilder2.ToString();
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.CompanyName)
				{
					array[i] = "";
					Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(notificationData.OccupationGUID);
					if (occupationByGUID != null)
					{
						Company companyByGUID = Settings.Get<Occupations>().GetCompanyByGUID(occupationByGUID.Company);
						if (companyByGUID != null)
						{
							array[i] = TranslationManager.Get("CompanyName_" + companyByGUID.DisplayName);
						}
					}
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.ItemName)
				{
					CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(notificationData.CatalogueItemGUID);
					string displayName = itemByGUID.DisplayName;
					string text2 = TranslationManager.Get("Item_" + displayName);
					if (itemByGUID.CollectibleCollection != 0L)
					{
						CollectibleCollection collectibleCollectionByGUID = Settings.Get<Collectibles>().GetCollectibleCollectionByGUID(itemByGUID.CollectibleCollection);
						if (collectibleCollectionByGUID != null && collectibleCollectionByGUID.NeedsNameFormatting)
						{
							text2 = FormatService.ArtworkProperNounLocaleFormatting(text2);
						}
					}
					array[i] = text2;
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.CollectibleName)
				{
					array[i] = Settings.Get<Collectibles>().GetCollectibleElementByGUID(notificationData.CollectibleElementGUID).DisplayName;
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.SkinName)
				{
					Skins skins = Settings.Get<Skins>();
					string text3 = "";
					Skin skinByGUID = skins.GetSkinByGUID(notificationData.SkinGUID);
					if (skinByGUID != null)
					{
						text3 = skinByGUID.GetProperty(skins.SkinSelectionUITitlePropertyTag).StringValue;
					}
					array[i] = TranslationManager.Get("Skin_" + text3);
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.SkinTypeName)
				{
					array[i] = TranslationManager.Get(Settings.Get<Skins>().GetSkinTypeByGUID(notificationData.SkinTypeGUID).TitleLabel);
				}
				else if (notificationLocalizationParameter.Property == NotificationLocalizationProperty.RequesterName)
				{
					AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(notificationData.Requester);
					array[i] = ((characterByGUID == null) ? "" : characterByGUID.Data.FullName);
				}
			}
			return array;
		}
		string[] array2 = new string[(notificationData.CharacterGUIDs != null) ? notificationData.CharacterGUIDs.Length : 0];
		for (int l = 0; l < array2.Length; l++)
		{
			AssetCharacter character8 = AssetManager.Instance.GetCharacter(notificationData.CharacterGUIDs[l]);
			array2[l] = character8.Data.FirstName;
		}
		return array2;
	}
}
