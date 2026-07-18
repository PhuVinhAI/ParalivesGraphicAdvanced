using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UICreateCharacterFromGenetics : UIWindow
{
	[Header("References")]
	public ParaToggle TabCreateChild;

	public ParaToggle TabCreateSibling;

	public ParaToggle TabCreateHalfSibling;

	public ParaToggle TabCreateTwin;

	public ParaToggle TabCreateMother;

	public ParaToggle TabCreateFather;

	public ParaToggle SexButtonF;

	public ParaToggle SexButtonM;

	public GameObject ButtonRandomize;

	public ButtonSelectCharacter ButtonCharacter1;

	public ButtonSelectCharacter ButtonCharacter2;

	public TranslatedText LabelSelectCharacters;

	public UIList LifeStageList;

	private ParaToggle _lastSelectedTab;

	private ulong _currentCharacterGUID;

	private Sex _currentSex;

	private bool _justOpened;

	private ulong _lastSelectedButton1Character;

	private ulong _lastSelectedButton2Character;

	private ulong _lastSelectedCharacter;

	private ulong _childCharacter;

	public void ShowAndCreateCharacter(ulong modelGUID)
	{
		UI.Get<UICharacterCreator>(base.PlayerOwnerIndex).ClearCurrentCharacterName();
		_lastSelectedCharacter = PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex).Player.GetSelectedCharacterGUID();
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(modelGUID);
		AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(modelByGUID.DefaultPremade, HouseholdManager.Instance.CurrentHousehold, clearName: true);
		assetCharacter.GetCurrentCharacterModel().Outfits.Clear();
		CharacterManager.Instance.SelectCharacter(assetCharacter.GUID, base.PlayerOwnerIndex);
		if (assetCharacter.GUID == 0L)
		{
			Debug.LogError("Can't create new character for this model");
			return;
		}
		_currentCharacterGUID = assetCharacter.GUID;
		TabCreateChild.SetIsOnNoCallback(value: true);
		SexButtonF.SetIsOnNoCallback(value: true);
		(ulong, ulong) firstValidParentCharacters = GetFirstValidParentCharacters();
		if (firstValidParentCharacters.Item1 == 0L && firstValidParentCharacters.Item2 == 0L)
		{
			Debug.LogError("Need at least one valid parent characters");
			return;
		}
		ButtonCharacter1.CharacterGUID = firstValidParentCharacters.Item1;
		ButtonCharacter2.CharacterGUID = firstValidParentCharacters.Item2;
		_lastSelectedButton1Character = firstValidParentCharacters.Item1;
		_lastSelectedButton2Character = firstValidParentCharacters.Item2;
		LifeStage lifeStageByGUID = Settings.Get<LifeStages>().GetLifeStageByGUID(Settings.Get<Genetics>().DefaultLifestageOfChildCreatedInPAM);
		assetCharacter.Data.Age = lifeStageByGUID?.StartAge ?? 10;
		RandomizeCharacter();
		CharacterManager.Instance.RefreshCharacterLifestage(assetCharacter, doRefreshVisual: true);
		PersonalityManager.Instance.RefreshLifestagePersonality(assetCharacter);
		assetCharacter.Visual.Data.HasComputedGlobalColorsFromGenetics = true;
		_childCharacter = assetCharacter.GUID;
		Show();
	}

	public (ulong parent1, ulong parent2) GetFirstValidParentCharacters()
	{
		(ulong, ulong) result = (0uL, 0uL);
		List<AssetCharacter> list = new List<AssetCharacter>();
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
			if (!characterByGUID.IsDummy && !characterByGUID.DoNotLoadVisual && !characterByGUID.Data.IsDeadOrTakenAway && character != _currentCharacterGUID && !(characterByGUID.Data.Age < 18f))
			{
				list.Add(characterByGUID);
			}
		}
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		foreach (AssetCharacter item in list)
		{
			result.Item1 = item.GUID;
			foreach (AssetCharacter item2 in list)
			{
				if (item2.GUID == item.GUID)
				{
					continue;
				}
				List<AssetCharacterRelationshipLabelData> labelsBetweenCharacters = RelationshipManager.Instance.GetLabelsBetweenCharacters(item.GUID, item2.GUID);
				bool flag = false;
				foreach (AssetCharacterRelationshipLabelData item3 in labelsBetweenCharacters)
				{
					UlongAndGuid[] familySituationLabels = relationshipLabels.FamilySituationLabels;
					for (int i = 0; i < familySituationLabels.Length; i++)
					{
						if (familySituationLabels[i].Value == item3.LabelGUID)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					result.Item2 = item2.GUID;
					return result;
				}
			}
		}
		return result;
	}

	private List<ulong> GetCharactersFromOtherSpecies(ulong characterGUID)
	{
		List<ulong> list = new List<ulong>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.GUID != characterGUID)
			{
				continue;
			}
			SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
			foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
			{
				if (character2.GetCurrentCharacterModel() != currentCharacterModel)
				{
					list.Add(character2.GUID);
				}
			}
			break;
		}
		return list;
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		_currentSex = ((!SexButtonF.IsOn) ? Sex.Male : Sex.Female);
		ButtonCharacter2.gameObject.SetActive(TabCreateChild.IsOn);
		bool num = ButtonCharacter1.CharacterGUID != _lastSelectedButton1Character;
		bool flag = ButtonCharacter2.CharacterGUID != _lastSelectedButton2Character;
		if (num || flag)
		{
			RandomizeCharacter();
		}
		_lastSelectedButton1Character = ButtonCharacter1.CharacterGUID;
		_lastSelectedButton2Character = ButtonCharacter2.CharacterGUID;
		ParaToggle selectedTab = GetSelectedTab();
		if (selectedTab != _lastSelectedTab)
		{
			_lastSelectedTab = selectedTab;
			if (TabCreateChild.IsOn)
			{
				LabelSelectCharacters.Key = "UIGenetics_SelectParents";
			}
			else if (TabCreateSibling.IsOn || TabCreateHalfSibling.IsOn || TabCreateTwin.IsOn)
			{
				LabelSelectCharacters.Key = "UIGenetics_SelectSibling";
			}
			else if (TabCreateMother.IsOn || TabCreateFather.IsOn)
			{
				LabelSelectCharacters.Key = "UIGenetics_SelectChild";
			}
		}
		UpdateCharactersToExcludeFromSelectCharacters();
		LifeStages lifeStages = Settings.Get<LifeStages>();
		LifeStage lifeStage = null;
		if (TabCreateChild.IsOn)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(ButtonCharacter1.CharacterGUID);
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(ButtonCharacter2.CharacterGUID);
			if (characterByGUID != null || characterByGUID2 != null)
			{
				ulong characterSpecies = characterByGUID?.GetCurrentSpecies().SpeciesGUID ?? characterByGUID2.GetCurrentSpecies().SpeciesGUID;
				int num2 = 0;
				num2 = ((characterByGUID == null) ? ((int)characterByGUID2.Data.Age) : ((characterByGUID2 != null) ? Mathf.Min((int)characterByGUID.Data.Age, (int)characterByGUID2.Data.Age) : ((int)characterByGUID.Data.Age)));
				LifeStage lifeStageAtAge = LifeStageManager.Instance.GetLifeStageAtAge(num2, characterSpecies);
				lifeStage = LifeStageManager.Instance.GetPreviousLifeStage(lifeStageAtAge);
			}
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(base.PlayerOwner.Player.GetSelectedCharacterGUID());
		if (lifeStage != null && character.Data.Age > (float)lifeStage.StartAge)
		{
			character.Data.Age = lifeStage.StartAge;
			character.IsSaveDirty = true;
			CharacterManager.Instance.RefreshCharacterLifestage(character, doRefreshVisual: true);
			PersonalityManager.Instance.RefreshLifestagePersonality(character);
		}
		for (int i = 0; i < lifeStages.AllLifeStages.Length; i++)
		{
			LifeStage lifeStage2 = lifeStages.AllLifeStages[i];
			UICharacterLifeStageSelectionItem orReplaceItemAtIndex = LifeStageList.GetOrReplaceItemAtIndex<UICharacterLifeStageSelectionItem>(i);
			bool isGrayedOut = false;
			if (lifeStage != null)
			{
				isGrayedOut = lifeStage2.StartAge > lifeStage.StartAge;
			}
			orReplaceItemAtIndex.Refresh(lifeStage2, UI.Get<UICharacterCreator>(base.PlayerOwnerIndex), isGrayedOut);
		}
		LifeStageList.DeactivateAndPoolAllItemsAtIndexAndAfter(lifeStages.AllLifeStages.Length);
	}

	private void UpdateCharactersToExcludeFromSelectCharacters()
	{
		List<ulong> list = new List<ulong>();
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			if (CharacterManager.Instance.GetCharacterByGUID(character).Data.Age < 18f)
			{
				list.Add(character);
			}
		}
		List<ulong> list2 = new List<ulong> { _currentCharacterGUID };
		list2.AddRange(list);
		if (ButtonCharacter2.CharacterGUID != 0L)
		{
			list2.Add(ButtonCharacter2.CharacterGUID);
			list2.AddRange(FamilyCharactersToExcludeFrom(ButtonCharacter2.CharacterGUID));
		}
		ButtonCharacter1.SetCharactersToExclude(list2.ToArray());
		List<ulong> list3 = new List<ulong> { _currentCharacterGUID };
		list3.AddRange(list);
		if (ButtonCharacter1.CharacterGUID != 0L)
		{
			list3.Add(ButtonCharacter1.CharacterGUID);
			list3.AddRange(FamilyCharactersToExcludeFrom(ButtonCharacter1.CharacterGUID));
		}
		ButtonCharacter2.SetCharactersToExclude(list3.ToArray());
	}

	private List<ulong> FamilyCharactersToExcludeFrom(ulong characterGUID)
	{
		List<ulong> list = new List<ulong>();
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		foreach (AssetCharacterRelationshipData relationship in CharacterManager.Instance.GetCharacterByGUID(characterGUID).Data.Relationships)
		{
			bool flag = false;
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				UlongAndGuid[] familySituationLabels = relationshipLabels.FamilySituationLabels;
				for (int i = 0; i < familySituationLabels.Length; i++)
				{
					if (familySituationLabels[i].Value == relationshipLabelDatum.LabelGUID)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				list.Add(relationship.With);
			}
		}
		return list;
	}

	public ParaToggle GetSelectedTab()
	{
		if (TabCreateChild.IsOn)
		{
			return TabCreateChild;
		}
		if (TabCreateSibling.IsOn)
		{
			return TabCreateSibling;
		}
		if (TabCreateHalfSibling.IsOn)
		{
			return TabCreateHalfSibling;
		}
		if (TabCreateTwin.IsOn)
		{
			return TabCreateTwin;
		}
		if (TabCreateMother.IsOn)
		{
			return TabCreateMother;
		}
		if (TabCreateFather.IsOn)
		{
			return TabCreateFather;
		}
		return TabCreateChild;
	}

	public void RandomizeCharacter()
	{
		if (ButtonCharacter1.CharacterGUID != 0)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(base.PlayerOwner.Player.GetSelectedCharacterGUID());
			AssetCharacter character2 = AssetManager.Instance.GetCharacter(ButtonCharacter1.CharacterGUID);
			AssetCharacter assetCharacter = AssetManager.Instance.GetCharacter(ButtonCharacter2.CharacterGUID);
			_ = character2.GetCurrentSpecies().SpeciesGUID;
			Genome genome = new Genome();
			if (TabCreateChild.IsOn)
			{
				_ = character2.Visual;
				ulong gender = character2.Data.Gender;
				if (assetCharacter != null)
				{
					_ = assetCharacter.Visual;
				}
				else
				{
					_ = character2.Visual;
				}
				ulong parent1gender = assetCharacter?.Data.Gender ?? character2.Data.Gender;
				if (assetCharacter == null)
				{
					assetCharacter = character2;
				}
				genome = GeneticsManager.Instance.CreateChildGenomeFromParents(character2, gender, assetCharacter, parent1gender, _currentSex, forceRecreateParentsGenomeFromVisual: true);
			}
			else if (!TabCreateSibling.IsOn && !TabCreateHalfSibling.IsOn && !TabCreateTwin.IsOn && !TabCreateMother.IsOn)
			{
				_ = TabCreateFather.IsOn;
			}
			character.Visual.Data.HasComputedGlobalColorsFromGenetics = false;
			character.GetCurrentSpecies().Genome = genome;
			GeneticsManager.Instance.PhenotypeToPAM(genome, character, base.PlayerOwnerIndex);
			character.Visual.Data.HasComputedGlobalColorsFromGenetics = true;
			character.Visual.Data.LastGenomeToEquipmentDirtyIndex++;
			character.Visual.Data.IsTextureDirty = true;
			character.Visual.IsSaveDirty = true;
			character.Visual.Data.IsCreatedFromGenetics = true;
			character.Visual.Data.HasComputedGlobalColorsFromGenetics = true;
		}
		else
		{
			UI.Get<UIFloatingText>(base.PlayerOwnerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIPrompt_ChooseYourCharacter"));
		}
	}

	public void OnClickSexButtonF()
	{
		_currentSex = Sex.Female;
		RandomizeCharacter();
	}

	public void OnClickSexButtonM()
	{
		_currentSex = Sex.Male;
		RandomizeCharacter();
	}

	public void OnClickCancel()
	{
		Hide();
		CharacterManager.Instance.DeleteCharacter(base.PlayerOwnerIndex, _currentCharacterGUID);
		CharacterManager.Instance.SelectCharacter(_lastSelectedCharacter, base.PlayerOwnerIndex);
	}

	public void OnClickValidate()
	{
		PregnancyManager.Instance.UnlockFamilyLabels(_childCharacter, ButtonCharacter1.CharacterGUID, ButtonCharacter2.CharacterGUID);
		CharacterThumbnailManager.Instance.CreateRequest(_currentCharacterGUID, 0uL, 0uL, 0uL, null, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
		Hide();
	}
}
