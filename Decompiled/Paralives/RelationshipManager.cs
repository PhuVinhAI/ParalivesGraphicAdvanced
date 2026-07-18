using System;
using System.Collections.Generic;
using System.Linq;
using Setting;

public class RelationshipManager
{
	private static readonly Lazy<RelationshipManager> lazy = new Lazy<RelationshipManager>(() => new RelationshipManager());

	private RelationshipLabels _setting;

	public static RelationshipManager Instance => lazy.Value;

	private RelationshipManager()
	{
		_setting = Settings.Get<RelationshipLabels>();
	}

	public List<AssetCharacterRelationshipLabelData> GetLabelsBetweenCharacters(ulong from, ulong to)
	{
		if (from == to)
		{
			return null;
		}
		return GetRelationshipBetweenCharacters(from, to)?.RelationshipLabelData;
	}

	public bool IsRelationshipLabelPresent(ulong from, ulong to, ulong labelGUID, bool usesEquivalences = false)
	{
		if (from == to)
		{
			return false;
		}
		AssetCharacterRelationshipData relationshipBetweenCharacters = GetRelationshipBetweenCharacters(from, to);
		if (relationshipBetweenCharacters == null)
		{
			return labelGUID == _setting.StrangerLabel;
		}
		foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationshipBetweenCharacters.RelationshipLabelData)
		{
			RelationshipLabel labelByGUID = _setting.GetLabelByGUID(relationshipLabelDatum.LabelGUID);
			if (relationshipLabelDatum.LabelGUID == labelGUID)
			{
				return true;
			}
			if (labelByGUID != null && usesEquivalences && labelByGUID.IsEquivalentTo(labelGUID))
			{
				return true;
			}
		}
		return false;
	}

	public AssetCharacterRelationshipLabelData GetRelationshipLabel(ulong from, ulong to, ulong labelGUID, bool usesEquivalences = false)
	{
		if (from == to)
		{
			return null;
		}
		AssetCharacterRelationshipData relationshipBetweenCharacters = GetRelationshipBetweenCharacters(from, to);
		if (relationshipBetweenCharacters == null)
		{
			return null;
		}
		foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationshipBetweenCharacters.RelationshipLabelData)
		{
			if (relationshipLabelDatum.LabelGUID == labelGUID)
			{
				return relationshipLabelDatum;
			}
			RelationshipLabel labelByGUID = _setting.GetLabelByGUID(relationshipLabelDatum.LabelGUID);
			if (labelByGUID != null && usesEquivalences && labelByGUID.IsEquivalentTo(labelGUID))
			{
				return relationshipLabelDatum;
			}
		}
		return null;
	}

	public AssetCharacterRelationshipData GetRelationshipBetweenCharacters(ulong from, ulong to)
	{
		if (from == to)
		{
			return null;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(from);
		if (character == null)
		{
			return null;
		}
		foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
		{
			if (relationship.With == to)
			{
				return relationship;
			}
		}
		return null;
	}

	public void RemoveRelationshipLabel(ulong from, ulong to, ulong labelGUID, bool canRemoveSymmetricalLabel = false)
	{
		if (AssetManager.Instance.GetCharacter(from) == null)
		{
			return;
		}
		RelationshipLabel labelByGUID = _setting.GetLabelByGUID(labelGUID);
		AssetCharacterRelationshipData relationshipBetweenCharacters = GetRelationshipBetweenCharacters(from, to);
		if (relationshipBetweenCharacters == null)
		{
			return;
		}
		for (int num = relationshipBetweenCharacters.RelationshipLabelData.Count - 1; num >= 0; num--)
		{
			if (relationshipBetweenCharacters.RelationshipLabelData[num].LabelGUID == labelGUID)
			{
				if (labelByGUID != null && canRemoveSymmetricalLabel && labelByGUID.ExtraLabelsToAdd != null)
				{
					SymmetricalLabelOutcome[] extraLabelsToAdd = labelByGUID.ExtraLabelsToAdd;
					foreach (SymmetricalLabelOutcome symmetricalLabelOutcome in extraLabelsToAdd)
					{
						if (symmetricalLabelOutcome.Type == SymmetricalLabelOutcomeType.AddInverseRelationshipLabel)
						{
							RemoveRelationshipLabel(to, from, symmetricalLabelOutcome.LabelToAdd);
						}
					}
				}
				relationshipBetweenCharacters.RelationshipLabelData.RemoveAt(num);
				break;
			}
		}
	}

	public AssetCharacterRelationshipData CreateNewRelationship(ulong from, ulong to)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(from);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(to);
		if (character == null || character2 == null)
		{
			return null;
		}
		AssetCharacterRelationshipData assetCharacterRelationshipData = new AssetCharacterRelationshipData
		{
			With = to
		};
		assetCharacterRelationshipData.RelationshipLabelData = new List<AssetCharacterRelationshipLabelData>();
		AddDefaultLabelsToRelationship(from, to, assetCharacterRelationshipData);
		character.Data.Relationships.Add(assetCharacterRelationshipData);
		AssetCharacterRelationshipData assetCharacterRelationshipData2 = new AssetCharacterRelationshipData
		{
			With = from
		};
		assetCharacterRelationshipData2.RelationshipLabelData = new List<AssetCharacterRelationshipLabelData>();
		AddDefaultLabelsToRelationship(to, from, assetCharacterRelationshipData2);
		character2.Data.Relationships.Add(assetCharacterRelationshipData2);
		return assetCharacterRelationshipData;
	}

	private void AddDefaultLabelsToRelationship(ulong from, ulong to, AssetCharacterRelationshipData relationshipData)
	{
		DefaultRelationshipLabel[] defaultRelationshipLabels = _setting.DefaultRelationshipLabels;
		foreach (DefaultRelationshipLabel defaultRelationshipLabel in defaultRelationshipLabels)
		{
			bool flag = true;
			if (defaultRelationshipLabel.Requirements != null)
			{
				ContextRequirement[] requirements = defaultRelationshipLabel.Requirements;
				foreach (ContextRequirement requirement in requirements)
				{
					flag &= ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
					{
						CharacterGUID = from,
						OtherCharacterGUID = to
					});
				}
			}
			if (flag)
			{
				AddLabelData(relationshipData, from, to, defaultRelationshipLabel.Label);
			}
		}
	}

	public bool UnlockLabel(ulong from, ulong to, ulong labelGUID, bool canAddInverseLabels = false, bool canAddOtherRelativeLabels = false)
	{
		if (from == to)
		{
			return false;
		}
		AssetCharacterRelationshipData assetCharacterRelationshipData = GetRelationshipBetweenCharacters(from, to);
		if (assetCharacterRelationshipData == null)
		{
			assetCharacterRelationshipData = CreateNewRelationship(from, to);
		}
		bool flag = false;
		foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in assetCharacterRelationshipData.RelationshipLabelData)
		{
			if (relationshipLabelDatum.LabelGUID == labelGUID)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			AddLabelData(assetCharacterRelationshipData, from, to, labelGUID);
		}
		RelationshipLabel labelByGUID = _setting.GetLabelByGUID(labelGUID);
		if (labelByGUID == null || labelByGUID.ExtraLabelsToAdd == null)
		{
			return !flag;
		}
		if (canAddInverseLabels && labelByGUID.NotificationsWhenUnlocked != null)
		{
			UlongAndGuid[] notificationsWhenUnlocked = labelByGUID.NotificationsWhenUnlocked;
			foreach (UlongAndGuid ulongAndGuid in notificationsWhenUnlocked)
			{
				NotificationData notificationData = new NotificationData();
				notificationData.NotificationGUID = ulongAndGuid;
				notificationData.RelationshipLabelGUID = labelGUID;
				notificationData.CharacterGUIDs = new ulong[2] { from, to };
				NotificationData notificationData2 = notificationData;
				NotificationManager.Instance.ShowNotification(notificationData2, ignoreNonHouseholdCharacters: false);
			}
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(to);
		SymmetricalLabelOutcome[] extraLabelsToAdd = labelByGUID.ExtraLabelsToAdd;
		foreach (SymmetricalLabelOutcome symmetricalLabelOutcome in extraLabelsToAdd)
		{
			if (canAddInverseLabels && symmetricalLabelOutcome.Type == SymmetricalLabelOutcomeType.AddInverseRelationshipLabel)
			{
				UnlockLabel(to, from, symmetricalLabelOutcome.LabelToAdd);
			}
			else
			{
				if (!canAddOtherRelativeLabels || symmetricalLabelOutcome.Type != SymmetricalLabelOutcomeType.AddRelationshipLabelWithOtherCharactersRelative)
				{
					continue;
				}
				foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
				{
					if (relationship.With == from)
					{
						continue;
					}
					foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum2 in relationship.RelationshipLabelData)
					{
						if (relationshipLabelDatum2.LabelGUID == symmetricalLabelOutcome.LabelWithOtherCharacter)
						{
							UnlockLabel(from, relationship.With, symmetricalLabelOutcome.LabelToAdd, canAddInverseLabels: true);
						}
					}
				}
			}
		}
		return !flag;
	}

	public void AddLabelData(AssetCharacterRelationshipData relationship, ulong from, ulong to, ulong labelGUID)
	{
		relationship.RelationshipLabelData.Add(new AssetCharacterRelationshipLabelData
		{
			LabelGUID = labelGUID,
			Level = 1
		});
		MemoryManager.Instance.WriteMemory(CharacterManager.Instance.GetCharacterByGUID(from), MemoryLogType.RelationshipLabelUnlocked, new MemoryData
		{
			RelationshipLabelGUID = labelGUID,
			OtherCharacterGUID = to
		}, forceEvenPaused: true);
	}

	public int IncrementLabelLevel(ulong from, ulong to, ulong labelGUID, int increment = 1, bool canLevelSymmetricalRelationship = false)
	{
		if (from == to)
		{
			return 0;
		}
		MemoryManager.Instance.WriteMemory(CharacterManager.Instance.GetCharacterByGUID(from), MemoryLogType.RelationshipLabelLeveled, new MemoryData
		{
			RelationshipLabelGUID = labelGUID,
			OtherCharacterGUID = to
		}, forceEvenPaused: true);
		RelationshipLabel labelByGUID = _setting.GetLabelByGUID(labelGUID);
		AssetCharacter character = AssetManager.Instance.GetCharacter(from);
		AssetCharacterRelationshipData relationshipBetweenCharacters = GetRelationshipBetweenCharacters(from, to);
		if (relationshipBetweenCharacters == null || labelByGUID == null)
		{
			return 0;
		}
		int result = 0;
		foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationshipBetweenCharacters.RelationshipLabelData)
		{
			if (relationshipLabelDatum.LabelGUID == labelGUID)
			{
				relationshipLabelDatum.Level += increment;
				character.IsSaveDirty = true;
				result = relationshipLabelDatum.Level;
			}
		}
		if (canLevelSymmetricalRelationship && labelByGUID.ExtraLabelsToAdd != null)
		{
			SymmetricalLabelOutcome[] extraLabelsToAdd = labelByGUID.ExtraLabelsToAdd;
			foreach (SymmetricalLabelOutcome symmetricalLabelOutcome in extraLabelsToAdd)
			{
				if (symmetricalLabelOutcome.Type == SymmetricalLabelOutcomeType.AddInverseRelationshipLabel)
				{
					IncrementLabelLevel(to, from, symmetricalLabelOutcome.LabelToAdd, increment);
				}
			}
		}
		return result;
	}

	public void RefreshHouseholdRelationships(ulong characterGUID)
	{
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			if (character != characterGUID && GetRelationshipBetweenCharacters(characterGUID, character) == null)
			{
				CreateNewRelationship(characterGUID, character);
			}
		}
	}

	public (ulong character, ulong label)[] GetRelationshipsWithFilteredBy(AssetCharacter assetCharacter, RelationshipType relationshipType)
	{
		UlongAndGuid[] array = null;
		switch (relationshipType)
		{
		case RelationshipType.Family:
			array = _setting.FamilySituationLabels;
			break;
		case RelationshipType.Romantic:
			array = _setting.RomanticSituationLabels;
			break;
		}
		if (array == null)
		{
			return null;
		}
		List<(ulong, ulong)> list = new List<(ulong, ulong)>();
		foreach (AssetCharacterRelationshipData relationship in assetCharacter.Data.Relationships)
		{
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				if (array.Contains(relationshipLabelDatum.LabelGUID))
				{
					list.Add((relationship.With, relationshipLabelDatum.LabelGUID));
					break;
				}
			}
		}
		return list.ToArray();
	}

	public string GetStringOfKnownInformation(KnownInformationOnCharacter knownInformation, AssetCharacter character)
	{
		string fullName = character.Data.FullName;
		if (knownInformation.HasFlag(KnownInformationOnCharacter.Nickname))
		{
			if (character.Data.HasNickName && character.Data.NickName != "")
			{
				return fullName + "'s nickname is " + character.Data.NickName;
			}
			return fullName + " has no nickname.";
		}
		if (knownInformation.HasFlag(KnownInformationOnCharacter.Age))
		{
			return fullName + " is " + character.Data.Age.ToString("0") + " years old.";
		}
		if (knownInformation.HasFlag(KnownInformationOnCharacter.RomanticSituation))
		{
			string text = "";
			foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
			{
				foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
				{
					UlongAndGuid[] romanticSituationLabels = _setting.RomanticSituationLabels;
					foreach (UlongAndGuid ulongAndGuid in romanticSituationLabels)
					{
						if (relationshipLabelDatum.LabelGUID == ulongAndGuid)
						{
							text = text + fullName + "'s " + _setting.GetLabelByGUID(relationshipLabelDatum.LabelGUID).DisplayName.ToLower() + " is " + AssetManager.Instance.GetCharacter(relationship.With).Data.FullName + ".\n";
						}
					}
				}
			}
			if (!(text == ""))
			{
				return text;
			}
			return fullName + " has no romantic situation.";
		}
		if (knownInformation.HasFlag(KnownInformationOnCharacter.FamilySituation))
		{
			List<UlongAndGuid> list = _setting.LabelsChild.ToList();
			list.AddRange(_setting.LabelsParent);
			list.AddRange(_setting.LabelsSibling);
			string text2 = "";
			foreach (AssetCharacterRelationshipData relationship2 in character.Data.Relationships)
			{
				foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum2 in relationship2.RelationshipLabelData)
				{
					foreach (UlongAndGuid item in list)
					{
						if (relationshipLabelDatum2.LabelGUID == item)
						{
							text2 = text2 + fullName + "'s " + _setting.GetLabelByGUID(relationshipLabelDatum2.LabelGUID).DisplayName.ToLower() + " is " + AssetManager.Instance.GetCharacter(relationship2.With).Data.FullName + ".\n";
						}
					}
				}
			}
			if (!(text2 == ""))
			{
				return text2;
			}
			return fullName + " has no known family.";
		}
		knownInformation.HasFlag(KnownInformationOnCharacter.Address);
		if (knownInformation.HasFlag(KnownInformationOnCharacter.Occupation))
		{
			string text3 = "";
			if (character.Data.Occupations != null && character.Data.Occupations.Count != 0)
			{
				Occupations occupations = Settings.Get<Occupations>();
				text3 += ((character.Data.Occupations.Count > 1) ? (fullName + "'s occupation is ") : (fullName + "'s occupations are "));
				foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
				{
					text3 = text3 + occupations.GetOccupationByGUID(occupation.Occupation).DisplayName + ", ";
				}
				return text3.Remove(text3.Length - 2) + ".";
			}
			return text3 + fullName + " has no occupation \n";
		}
		if (knownInformation.HasFlag(KnownInformationOnCharacter.Wants))
		{
			string text4 = "";
			Wants wants = Settings.Get<Wants>();
			if (character.Data.Wants != null && character.Data.Wants.Count != 0)
			{
				foreach (AssetCharacterWantData want in character.Data.Wants)
				{
					text4 = text4 + wants.GetWantByGUID(want.WantGUID).DisplayName + ", ";
				}
				return text4.Remove(text4.Length - 2) + ".";
			}
			return text4 + fullName + " has no wants.";
		}
		if (knownInformation.HasFlag(KnownInformationOnCharacter.Skills))
		{
			string text5 = "";
			if (character.Data.Skills != null && character.Data.Skills.Count != 0)
			{
				Skills skills = Settings.Get<Skills>();
				text5 = text5 + fullName + "'s skills: ";
				foreach (AssetCharacterSkillData skill in character.Data.Skills)
				{
					text5 = text5 + skills.GetSkillByGUID(skill.Skill).DisplayName + " level " + skill.Level + ", ";
				}
				return text5.Remove(text5.Length - 2);
			}
			return text5 + fullName + " has no skills.";
		}
		if (knownInformation.HasFlag(KnownInformationOnCharacter.Secret))
		{
			return character.Data.FullName + " has a secret! ";
		}
		return "";
	}

	public bool DoAllCharactersInGroupHaveRelationshipLabelOfSameLevel(ulong[] characters, ulong labelGUID)
	{
		int num = -1;
		for (int i = 0; i < characters.Length - 1; i++)
		{
			for (int j = i + 1; j < characters.Length; j++)
			{
				AssetCharacterRelationshipLabelData relationshipLabel = GetRelationshipLabel(characters[i], characters[j], labelGUID);
				if (relationshipLabel == null)
				{
					return false;
				}
				if (num == -1)
				{
					num = relationshipLabel.Level;
				}
				else if (num != relationshipLabel.Level)
				{
					return false;
				}
			}
		}
		return true;
	}

	public void CleanRelationshipLabelsForLifestage(AssetCharacter character)
	{
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(relationship.With);
			if (characterByGUID == null)
			{
				continue;
			}
			LifeStage currentLifeStageOfCharacter2 = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID);
			for (int num = relationship.RelationshipLabelData.Count - 1; num >= 0; num--)
			{
				ulong labelGUID = relationship.RelationshipLabelData[num].LabelGUID;
				if (relationshipLabels.RomanticSituationLabels.Contains(labelGUID) && (!currentLifeStageOfCharacter.IsRomanceAppropriate || !currentLifeStageOfCharacter.RomanticallyAppropriatePartnerLifeStages.Contains(currentLifeStageOfCharacter2.GUID)))
				{
					RemoveRelationshipLabel(character.GUID, characterByGUID.GUID, labelGUID, canRemoveSymmetricalLabel: true);
				}
			}
		}
		UIRelationshipsPicker orNull = UI.GetOrNull<UIRelationshipsPicker>(0);
		if (orNull != null)
		{
			orNull.Refresh();
		}
	}

	public void UpdateFamilyMemberLabelsFor(AssetCharacter character)
	{
		List<ulong> list = new List<ulong>();
		foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
		{
			UlongAndGuid[] familySituationLabels = _setting.FamilySituationLabels;
			foreach (UlongAndGuid ulongAndGuid in familySituationLabels)
			{
				if (IsRelationshipLabelPresent(character.GUID, relationship.With, ulongAndGuid.Value) && !list.Contains(relationship.With))
				{
					list.Add(relationship.With);
				}
			}
		}
		foreach (ulong item in list)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			if (characterByGUID == null)
			{
				continue;
			}
			foreach (AssetCharacterRelationshipData relationship2 in characterByGUID.Data.Relationships)
			{
				UlongAndGuid[] familySituationLabels = _setting.FamilySituationLabels;
				foreach (UlongAndGuid ulongAndGuid2 in familySituationLabels)
				{
					if (IsRelationshipLabelPresent(characterByGUID.GUID, relationship2.With, ulongAndGuid2.Value) && !IsRelationshipLabelPresent(character.GUID, relationship2.With, _setting.FamilyMemberLabel) && !list.Contains(relationship2.With))
					{
						UnlockLabel(character.GUID, relationship2.With, _setting.FamilyMemberLabel, canAddInverseLabels: true);
					}
				}
			}
		}
	}

	private bool IsBloodRelated(AssetCharacter characterA, AssetCharacter characterB)
	{
		UlongAndGuid[] familySituationLabels = _setting.FamilySituationLabels;
		foreach (UlongAndGuid ulongAndGuid in familySituationLabels)
		{
			if (IsRelationshipLabelPresent(characterA.GUID, characterB.GUID, ulongAndGuid.Value))
			{
				return true;
			}
		}
		List<ulong> list = new List<ulong>();
		List<ulong> list2 = new List<ulong>();
		foreach (AssetCharacterRelationshipData relationship in characterA.Data.Relationships)
		{
			familySituationLabels = _setting.FamilySituationLabels;
			foreach (UlongAndGuid ulongAndGuid2 in familySituationLabels)
			{
				if (IsRelationshipLabelPresent(characterA.GUID, relationship.With, ulongAndGuid2.Value) || !list.Contains(relationship.With))
				{
					list.Add(relationship.With);
				}
			}
		}
		foreach (AssetCharacterRelationshipData relationship2 in characterB.Data.Relationships)
		{
			familySituationLabels = _setting.FamilySituationLabels;
			foreach (UlongAndGuid ulongAndGuid3 in familySituationLabels)
			{
				if (IsRelationshipLabelPresent(characterB.GUID, relationship2.With, ulongAndGuid3.Value) || !list2.Contains(relationship2.With))
				{
					list2.Add(relationship2.With);
				}
			}
		}
		foreach (ulong item in list)
		{
			familySituationLabels = _setting.FamilySituationLabels;
			foreach (UlongAndGuid ulongAndGuid4 in familySituationLabels)
			{
				if (IsRelationshipLabelPresent(item, characterB.GUID, ulongAndGuid4.Value))
				{
					return true;
				}
			}
		}
		foreach (ulong item2 in list2)
		{
			familySituationLabels = _setting.FamilySituationLabels;
			foreach (UlongAndGuid ulongAndGuid5 in familySituationLabels)
			{
				if (IsRelationshipLabelPresent(item2, characterA.GUID, ulongAndGuid5.Value))
				{
					return true;
				}
			}
		}
		foreach (ulong item3 in list)
		{
			foreach (ulong item4 in list2)
			{
				familySituationLabels = _setting.FamilySituationLabels;
				foreach (UlongAndGuid ulongAndGuid6 in familySituationLabels)
				{
					if (IsRelationshipLabelPresent(item3, item4, ulongAndGuid6.Value))
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
