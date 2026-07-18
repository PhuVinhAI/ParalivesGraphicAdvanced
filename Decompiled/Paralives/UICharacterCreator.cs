using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterCreator : UIWindow
{
	[Header("References")]
	public UIGenericCategories GenericUI;

	public UICharacterName UICharacterName;

	public UICharacterCreatorContextualList UICharacterCreatorContextualList;

	public RectTransform ContextualListContent;

	public UICharacterCreatorHouseholdBiography UICharacterCreatorHouseholdBiography;

	public UIContainer UICharacterCreatorPersonality;

	public UIProfile UIProfile;

	public UIAdvancedPersonality UIAdvancedPersonality;

	public UICharacterOutfits UICharacterOutfits;

	public GameObject ButtonEditPremadeTag;

	public GameObject ButtonRandomizePersonality;

	public Sprite[] TagItemContainerSprites;

	[Header("Info on identity train ticket")]
	public GameObject UITrainTicket;

	public TMP_InputField InputFieldCurrentFirstName;

	public TMP_InputField InputFieldCurrentLastName;

	public GameObject LabelNameless;

	public TMP_InputField InputFieldPatreonKey;

	public GameObject LifestageContainer;

	public GameObject ButtonPremadeCharacterTag;

	public GameObject LabelVoices;

	public UIList LifeStageItemList;

	public UIList VoiceItemList;

	public UIList GenderList;

	private ulong _selectedCharacterGUIDWhenShown;

	private Dictionary<ulong, CharacterCancelData> _previousCharacterData = new Dictionary<ulong, CharacterCancelData>();

	private bool _canceled;

	private List<CharacterCreatorTag> _childTags = new List<CharacterCreatorTag>();

	private List<UIGenericCategoriesData> _data = new List<UIGenericCategoriesData>();

	private ulong _previousCharacter;

	private AssetCharacter _currentCharacter;

	private int _previousAge;

	private ulong _selectedCharacterOnIntroLeave;

	protected override void OnShow()
	{
		Player player = base.PlayerOwner.Player;
		_previousCharacter = 0uL;
		_previousAge = 0;
		_selectedCharacterOnIntroLeave = 0uL;
		if (_selectedCharacterGUIDWhenShown == 0L)
		{
			_selectedCharacterGUIDWhenShown = player.GetSelectedCharacterGUID();
		}
		_canceled = false;
		_previousCharacterData.Clear();
		foreach (ulong item in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			string characterData = JsonUtility.ToJson(characterByGUID.Data, prettyPrint: false);
			string visualData = JsonUtility.ToJson(characterByGUID.Visual.Data, prettyPrint: false);
			_previousCharacterData.Add(characterByGUID.GUID, new CharacterCancelData
			{
				CharacterData = characterData,
				VisualData = visualData
			});
			if (!HouseholdManager.Instance.CurrentHousehold.Data.WasPlayedOnce)
			{
				CharacterHeightManager.Instance.ResetHeight(characterByGUID.Visual.GUID);
			}
		}
		if (player.LimitedCharacterCreatorAccess != 0L)
		{
			for (int i = 0; i < 4; i++)
			{
				player.CharacterCreatorTags[i] = 0uL;
			}
			player.CharacterCreatorCurrentTagGUIDs = new ulong[0];
		}
		RefreshMainSectionTags();
		int playerIndex = player.PlayerIndex;
		HybridCameraCharacterCreator characterCreatorCamera = PlayerManager.Instance.GetHybridPlayer(playerIndex).HybridCamera.CharacterCreatorCamera;
		float y = 0f;
		if (LotManager.Instance.CurrentSpecialLot != null)
		{
			y = LotManager.Instance.GetCurrentSpecialLotData().CharacterLookAtAngle;
		}
		characterCreatorCamera.LookTarget.rotation = Quaternion.Euler(new Vector3(characterCreatorCamera.LookTarget.rotation.x, y, characterCreatorCamera.LookTarget.rotation.z));
		UICharacterCreatorHouseholdBiography.IsVisible = false;
		UIAdvancedPersonality.PlayerOwner = base.PlayerOwner;
		UICharacterName.PlayerOwner = base.PlayerOwner;
		UICharacterOutfits.PlayerOwner = base.PlayerOwner;
		InputFieldPatreonKey.gameObject.SetActive(Application.isEditor);
		ButtonEditPremadeTag.SetActive(value: false);
	}

	public void UpdateUIForPlayer(AssetCharacter character)
	{
		if (base.IsVisible)
		{
			if (UICharacterName.IsVisible)
			{
				UICharacterName.UpdateUIForPlayer(character);
			}
			bool flag = base.PlayerOwner.Player.CharacterCreatorTags[0] == Settings.Get<CharacterCreatorTags>().CharacterCreatorIdentityTag;
			LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(base.PlayerOwner.Player.LimitedCharacterCreatorAccess);
			UITrainTicket.SetActive(limitedCreatorAccessByGUID?.ShowTrainTicket ?? true);
			LifestageContainer.SetActive(limitedCreatorAccessByGUID == null);
			UICharacterCreatorPersonality.IsVisible = flag;
			UICharacterOutfits.IsVisible = !flag && !UI.Get<UICharacterCreatorBodyPartDiagram>(base.PlayerOwnerIndex).IsVisible && !UI.Get<UIDecalPlacement>(base.PlayerOwnerIndex).IsVisible;
			if (UICharacterOutfits.IsVisible)
			{
				UICharacterOutfits.Show(base.PlayerOwner.Player.GetSelectedCharacterGUID());
			}
			ButtonRandomizePersonality.SetActive(limitedCreatorAccessByGUID == null);
			if (UICharacterCreatorPersonality.IsVisible)
			{
				UIProfile.Refresh(base.PlayerOwnerIndex);
			}
		}
	}

	public void UpdateUILifeStageChange()
	{
		Player player = base.PlayerOwner.Player;
		if (player.CharacterCreatorTags[0] == Settings.Get<CharacterCreatorTags>().CharacterCreatorIdentityTag)
		{
			return;
		}
		CharacterRequirements characterRequirements = Settings.Get<CharacterRequirements>();
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		bool flag = false;
		for (int i = 0; i < player.CharacterCreatorTags.Length && player.CharacterCreatorTags[i] != 0L; i++)
		{
			if (flag)
			{
				player.CharacterCreatorTags[i] = 0uL;
				continue;
			}
			CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(player.CharacterCreatorTags[i]);
			bool flag2 = true;
			if (tagByGUID.CharacterRequirements != null && tagByGUID.CharacterRequirements.Length != 0)
			{
				UlongAndGuid[] characterRequirements2 = tagByGUID.CharacterRequirements;
				foreach (UlongAndGuid ulongAndGuid in characterRequirements2)
				{
					CharacterRequirement characterRequirementByGUID = characterRequirements.GetCharacterRequirementByGUID(ulongAndGuid);
					if (characterRequirementByGUID != null)
					{
						flag2 = ContextEvaluationManager.Instance.Evaluate(characterRequirementByGUID.ContextRequirements, new ContextData
						{
							CharacterGUID = base.PlayerOwner.Player.GetSelectedCharacterGUID()
						});
						if (!flag2)
						{
							break;
						}
					}
				}
			}
			if (!flag2)
			{
				player.CharacterCreatorTags[i] = 0uL;
				flag = true;
			}
			else
			{
				SetCurrentTags(tagByGUID.GUID);
			}
		}
		player.ResetCreatorTagHash = true;
		RefreshMainSectionTags();
	}

	private void RefreshMainSectionTags()
	{
		Player player = base.PlayerOwner.Player;
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(base.PlayerOwner.Player.LimitedCharacterCreatorAccess);
		List<UIGenericCategoriesData> list = new List<UIGenericCategoriesData>();
		UlongAndGuid[] characterCreatorMainTags = characterCreatorTags.CharacterCreatorMainTags;
		foreach (UlongAndGuid tagGUID in characterCreatorMainTags)
		{
			ulong num = 0uL;
			if (limitedCreatorAccessByGUID != null)
			{
				UlongAndGuid[] tags = limitedCreatorAccessByGUID.Tags;
				foreach (UlongAndGuid ulongAndGuid in tags)
				{
					if (characterCreatorTags.IsTagOrChildOfRequiredTagRecursive(ulongAndGuid, tagGUID))
					{
						num = ulongAndGuid;
						break;
					}
				}
				if (num == 0L)
				{
					continue;
				}
			}
			CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(tagGUID);
			if (player.CharacterCreatorTags[0] == 0L)
			{
				player.CharacterCreatorTags[0] = tagByGUID.GUID;
				SetCurrentTags(player.CharacterCreatorTags[0]);
			}
			list.Add(new UIGenericCategoriesData
			{
				Tag = tagGUID,
				DisplayName = tagByGUID.DisplayName,
				Icon = tagByGUID.Icon,
				Action = delegate
				{
					SelectMainSectionTag(tagGUID);
				},
				IsOn = (player.CharacterCreatorTags[0] == tagGUID),
				AudioOnClick = Settings.Get<Audio>().CharacterCreator.AudioSelectMainTag,
				AudioOnHover = Settings.Get<Audio>().CharacterCreator.AudioItemTagHover,
				PlayerOwnerIndex = base.PlayerOwnerIndex,
				IsCharacterCreatorTag = true
			});
		}
		for (int num2 = 0; num2 < player.CharacterCreatorTags.Length && player.CharacterCreatorTags[num2] != 0L; num2++)
		{
			SetAnimationOfTag(player.CharacterCreatorTags[num2]);
		}
		GenericUI.FillList(0, list);
	}

	private void SelectMainSectionTag(ulong tagGUID)
	{
		Player player = base.PlayerOwner.Player;
		player.CharacterCreatorTags[0] = tagGUID;
		for (int i = 1; i < 4; i++)
		{
			player.CharacterCreatorTags[i] = 0uL;
		}
		SetCurrentTags(tagGUID);
		RefreshMainSectionTags();
		UI.GetOrNull<UIProfilePickPersonalityTrait>(0)?.Hide();
	}

	private void LeaveCharacterCreator()
	{
		UI.GetOrNull<UISwatchSelection>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UIStyleCreation>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UICreateCharacterFromGenetics>(base.PlayerOwnerIndex)?.Hide();
		UIAdvancedPersonality.Hide();
		UICharacterName.Hide();
		UICharacterOutfits.Hide();
		Player player = PlayerManager.Instance.Players[base.PlayerOwner.Player.PlayerIndex];
		player.State = GameStates.LiveMode;
		SystemManager.Instance.RegisterMessage(new MessageSetPlayerLiveMode
		{
			PlayerIndex = base.PlayerOwner.Player.PlayerIndex
		});
		Resources.UnloadUnusedAssets();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			character.Visual.Data.IsMeshCompositionDirty = true;
			character.Visual.Data.IsTextureDirty = true;
			character.Visual.Data.IsAutoEquipedDirty = true;
		}
		base.PlayerOwner.CharacterVisualInEdition.ResetObjects();
		if (!_canceled)
		{
			ulong characterGUID = base.PlayerOwner.Player.GetSelectedCharacterGUID();
			if (base.PlayerOwner.Player.IsInIntro)
			{
				AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(_selectedCharacterGUIDWhenShown);
				if (householdOfCharacter == null)
				{
					householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(base.PlayerOwner.Player.GetSelectedCharacterGUID());
				}
				householdOfCharacter.IsTemporaryHousehold = false;
				characterGUID = _selectedCharacterOnIntroLeave;
				List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
				ulong defaultOutfitType = Settings.Get<CharacterOutfits>().DefaultOutfitType;
				foreach (ulong item in charactersInCurrentHousehold)
				{
					AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
					SaveDataCharacterOutfit currentOutfit = OutfitManager.Instance.GetCurrentOutfit(characterByGUID);
					if (currentOutfit.OutfitType != defaultOutfitType)
					{
						ulong firstOutfitOfType = OutfitManager.Instance.GetFirstOutfitOfType(characterByGUID, currentOutfit.OutfitLifeStage, defaultOutfitType);
						OutfitManager.Instance.ChangeCurrentOutfit(characterByGUID, firstOutfitOfType);
					}
				}
			}
			CharacterThumbnailManager.Instance.CreateRequest(characterGUID, 0uL, 0uL, 0uL, delegate
			{
				foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
				{
					character2.SetPreviousThumbnail();
				}
			}, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
		}
		else
		{
			AssetHousehold householdOfCharacter2 = HouseholdManager.Instance.GetHouseholdOfCharacter(_selectedCharacterGUIDWhenShown);
			if (householdOfCharacter2 != null && householdOfCharacter2.Data.CharacterCreatorShouldUnselectThisHouseholdAfterCancellingChanges)
			{
				householdOfCharacter2.Data.CharacterCreatorShouldUnselectThisHouseholdAfterCancellingChanges = false;
				SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = 0uL;
				CharacterManager.Instance.ClearCharacterSelection(base.PlayerOwnerIndex, force: true);
			}
			else if (CharacterManager.Instance.GetCharacterByGUID(_selectedCharacterGUIDWhenShown) != null)
			{
				CharacterManager.Instance.SelectCharacter(_selectedCharacterGUIDWhenShown, base.PlayerOwnerIndex);
			}
			else
			{
				CharacterManager.Instance.SelectCharacter(player.GetSelectedCharacterGUID(), player.PlayerIndex);
			}
		}
		_selectedCharacterGUIDWhenShown = 0uL;
		if (player.LimitedCharacterCreatorAccess != 0L)
		{
			for (int num = 1; num < 4; num++)
			{
				player.CharacterCreatorTags[num] = 0uL;
			}
			player.CharacterCreatorCurrentTagGUIDs = new ulong[0];
		}
		player.LimitedCharacterCreatorAccess = 0uL;
	}

	private bool CheckHouseholdValidity()
	{
		Households households = Settings.Get<Households>();
		Personalities personalities = Settings.Get<Personalities>();
		LifeStages lifeStages = Settings.Get<LifeStages>();
		Settings.Get<Genders>();
		List<ulong> list = new List<ulong>();
		LifeStage[] allLifeStages = lifeStages.AllLifeStages;
		foreach (LifeStage lifeStage in allLifeStages)
		{
			if (lifeStage.RequiredToExitCharacterCreation)
			{
				list.Add(lifeStage.GUID);
			}
		}
		bool flag = !households.CheckNewHouseholdLifestages;
		foreach (ulong character2 in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(character2);
			character.Data.LifestagePersonalityUnlocksAvailable.Clear();
			if (households.CheckNewCharacterValidity)
			{
				if ((character.Data.HasFirstName && character.Data.FirstName == "") || (character.Data.HasLastName && character.Data.LastName == ""))
				{
					UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowErrorOk(TranslationManager.Get("UIPrompt_CharacterMissingName_ParamakerError"), null, 0uL);
					return false;
				}
				PersonalityTraitCategory[] personalityTraitCategory = personalities.PersonalityTraitCategory;
				foreach (PersonalityTraitCategory personalityTraitCategory2 in personalityTraitCategory)
				{
					if (!personalityTraitCategory2.Required || !PersonalityManager.Instance.IsCategoryEnabledFromLifestage(personalityTraitCategory2, character))
					{
						continue;
					}
					if (personalityTraitCategory2.DisplayType == PersonalityTraitType.Stat)
					{
						int num = PersonalityManager.Instance.GetNumberOfPointsInCategory(personalityTraitCategory2, character);
						foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
						{
							if (personalities.GetPersonalityTraitByGUID(personalityTrait.PersonalityTrait).Type == PersonalityTraitType.Stat)
							{
								num -= personalityTrait.Points;
							}
						}
						if (num > 0)
						{
							UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowErrorOk(TranslationManager.Get("UIPrompt_CharacterMissingPersonalityStats_ParamakerError", character.Data.FullName), null, 0uL);
							return false;
						}
					}
					else if (!PersonalityManager.Instance.CharacterHasTraitInCategory(character, personalityTraitCategory2.GUID))
					{
						string text = TranslationManager.Get("TraitCategory_" + personalityTraitCategory2.DisplayName);
						UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowErrorOk(TranslationManager.Get("UIPrompt_CharacterMissingPersonalityTrait_ParamakerError", character.Data.FullName, text), null, 0uL);
						return false;
					}
				}
			}
			if (!flag)
			{
				LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
				if (list.Contains(currentLifeStageOfCharacter.GUID))
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			string text2 = "";
			allLifeStages = lifeStages.AllLifeStages;
			foreach (LifeStage lifeStage2 in allLifeStages)
			{
				if (lifeStage2.RequiredToExitCharacterCreation)
				{
					text2 = text2 + TranslationManager.Get("LifeStage_" + lifeStage2.DisplayName, 0uL) + "/";
				}
			}
			text2 = text2.Remove(text2.Length - 1);
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowErrorOk(TranslationManager.Get("UIPrompt_CharacterLifeStageMissingRequired_ParamakerError", text2), null, 0uL);
			return false;
		}
		return true;
	}

	public void ValidateAndExitCharacterCreator()
	{
		if (base.PlayerOwner.Player.LimitedCharacterCreatorAccess == 0L && !CheckHouseholdValidity())
		{
			return;
		}
		HouseholdManager.Instance.CurrentHousehold.Data.WasSavedOnce = true;
		Settings.Get<Audio>().CharacterCreator.AudioCharacterConfirm.Play();
		if (UICharacterName.IsVisible)
		{
			UICharacterName.IsVisible = false;
		}
		else
		{
			BrainTriggerAndLogic[] brainTriggersAndLogics = Settings.Get<BrainLogic>().BrainTriggersAndLogics;
			foreach (BrainTriggerAndLogic brainTriggerAndLogic in brainTriggersAndLogics)
			{
				if (!brainTriggerAndLogic.Enabled || !BrainLogicManager.Instance.CheckTriggers(brainTriggerAndLogic, new AssetCharacterMemoryLogSaveData
				{
					MemoryLogType = MemoryLogType.FinishedEdition
				}, MemoryLogTrigger.OnStart))
				{
					continue;
				}
				foreach (ulong item in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
				{
					BrainLogicManager.Instance.Process(brainTriggerAndLogic, CharacterManager.Instance.GetCharacterByGUID(item), null);
				}
			}
			UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(base.PlayerOwner.Player.PlayerIndex);
			uITransitionFade.ActionFadedIn = LeaveCharacterCreator;
			uITransitionFade.Show();
		}
		if (base.PlayerOwner.Player.IsInSelectHouseholdTutorial)
		{
			_selectedCharacterOnIntroLeave = base.PlayerOwner.Player.GetSelectedCharacterGUID();
			base.PlayerOwner.Player.IsInSelectHouseholdTutorial = false;
			EmotionsTutorialManager.Instance.StartTutorial();
		}
		UI.GetOrNull<UIRelationships>(base.PlayerOwnerIndex)?.Hide();
	}

	private void OnTagItemClicked(ulong tagGUID, int level)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		Player player = base.PlayerOwner.Player;
		bool flag = player.CharacterCreatorTags[level] == tagGUID && (level == 3 || player.CharacterCreatorTags[level + 1] == 0);
		List<ulong> list = new List<ulong>();
		for (int i = level; i < 4; i++)
		{
			if (player.CharacterCreatorTags[i] != 0L)
			{
				list.Add(player.CharacterCreatorTags[i]);
			}
			player.CharacterCreatorTags[i] = 0uL;
		}
		if (!flag)
		{
			player.CharacterCreatorTags[level] = tagGUID;
			base.PlayerOwner.Player.CharacterCreatorCurrentTagGUIDs = new ulong[1] { tagGUID };
		}
		else
		{
			ulong parent = characterCreatorTags.GetParent(tagGUID);
			player.CharacterCreatorCurrentTagGUIDs = new ulong[1] { parent };
		}
		CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(tagGUID);
		bool flag2 = false;
		foreach (ulong item in list)
		{
			CharacterCreatorTag tagByGUID2 = characterCreatorTags.GetTagByGUID(item);
			flag2 |= tagByGUID2.HideOtherEquipmentsWhenOpened != null && tagByGUID2.HideOtherEquipmentsWhenOpened.Length != 0;
		}
		if ((!flag && (tagByGUID.HideOtherEquipmentsWhenOpened != null && tagByGUID.HideOtherEquipmentsWhenOpened.Length != 0) != flag2) || (flag && (tagByGUID.HideOtherEquipmentsWhenOpened != null && tagByGUID.HideOtherEquipmentsWhenOpened.Length != 0) == flag2))
		{
			ulong selectedCharacterGUID = base.PlayerOwner.Player.GetSelectedCharacterGUID();
			AssetCharacterVisualData data = AssetManager.Instance.GetCharacter(selectedCharacterGUID).Visual.Data;
			data.IsMeshCompositionDirty = true;
			data.IsTextureDirty = true;
			data.IsAutoEquipedDirty = true;
			data.IsStandaloneItemsDirty = true;
		}
		SetAnimationOfTag(tagByGUID, flag);
		UI.GetOrNull<UISwatchSelection>(base.PlayerOwnerIndex)?.Hide();
		RefreshTagList();
	}

	private void SetCurrentTags(params ulong[] tagGUIDs)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		bool flag = false;
		ulong[] characterCreatorCurrentTagGUIDs;
		if (base.PlayerOwner.Player.CharacterCreatorCurrentTagGUIDs != null)
		{
			characterCreatorCurrentTagGUIDs = base.PlayerOwner.Player.CharacterCreatorCurrentTagGUIDs;
			foreach (ulong guid in characterCreatorCurrentTagGUIDs)
			{
				CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(guid);
				if (tagByGUID != null)
				{
					flag |= tagByGUID.HideOtherEquipmentsWhenOpened != null && tagByGUID.HideOtherEquipmentsWhenOpened.Length != 0;
				}
			}
		}
		bool flag2 = false;
		characterCreatorCurrentTagGUIDs = tagGUIDs;
		foreach (ulong guid2 in characterCreatorCurrentTagGUIDs)
		{
			CharacterCreatorTag tagByGUID2 = characterCreatorTags.GetTagByGUID(guid2);
			if (tagByGUID2 != null)
			{
				flag2 |= tagByGUID2.HideOtherEquipmentsWhenOpened != null && tagByGUID2.HideOtherEquipmentsWhenOpened.Length != 0;
			}
		}
		if (flag != flag2)
		{
			ulong selectedCharacterGUID = base.PlayerOwner.Player.GetSelectedCharacterGUID();
			AssetCharacterVisualData data = AssetManager.Instance.GetCharacter(selectedCharacterGUID).Visual.Data;
			data.IsMeshCompositionDirty = true;
			data.IsTextureDirty = true;
			data.IsAutoEquipedDirty = true;
			data.IsStandaloneItemsDirty = true;
		}
		base.PlayerOwner.Player.CharacterCreatorSelectedParentTagGUIDs = tagGUIDs;
		base.PlayerOwner.Player.CharacterCreatorCurrentTagGUIDs = tagGUIDs;
		RefreshTagList();
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		bool flag = true;
		ulong selectedCharacterGUID = base.PlayerOwner.Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			return;
		}
		if (_previousCharacter == selectedCharacterGUID)
		{
			flag = false;
			AssetCharacter character = AssetManager.Instance.GetCharacter(_previousCharacter);
			if (Mathf.RoundToInt(character.Data.Age) != _previousAge)
			{
				_previousAge = Mathf.RoundToInt(character.Data.Age);
				flag = true;
			}
		}
		if (_currentCharacter == null || _currentCharacter.Data == null || _currentCharacter.GUID != selectedCharacterGUID)
		{
			_currentCharacter = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		}
		PauseTimeWhenShown = LotManager.Instance.CurrentSpecialLot == null || !LotManager.Instance.GetCurrentSpecialLotData().IgnoreTimePauseWhenEditingCharacter;
		UpdateLifestages();
		UpdateVoices();
		UpdateGenders(_currentCharacter);
		if (flag)
		{
			UpdateUILifeStageChange();
			_previousCharacter = selectedCharacterGUID;
			RefreshTagList();
		}
	}

	public void RefreshTagList()
	{
		Player player = base.PlayerOwner.Player;
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		CharacterRequirements characterRequirements = Settings.Get<CharacterRequirements>();
		LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(base.PlayerOwner.Player.LimitedCharacterCreatorAccess);
		int num = 0;
		for (int i = 0; i < player.CharacterCreatorTags.Length - 1; i++)
		{
			ulong num2 = player.CharacterCreatorTags[i];
			if (num2 == 0L)
			{
				break;
			}
			CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(num2);
			if (tagByGUID == null || tagByGUID.ChildrenTagsInCharacterCreatorUI == null)
			{
				break;
			}
			_childTags.Clear();
			UlongAndGuid[] childrenTagsInCharacterCreatorUI = tagByGUID.ChildrenTagsInCharacterCreatorUI;
			foreach (UlongAndGuid ulongAndGuid in childrenTagsInCharacterCreatorUI)
			{
				if (limitedCreatorAccessByGUID != null)
				{
					bool flag = false;
					UlongAndGuid[] tags = limitedCreatorAccessByGUID.Tags;
					foreach (UlongAndGuid ulongAndGuid2 in tags)
					{
						if (characterCreatorTags.IsTagOrChildOfRequiredTagRecursive(ulongAndGuid, ulongAndGuid2))
						{
							if (ulongAndGuid == ulongAndGuid2 && player.CharacterCreatorTags[1] == 0L)
							{
								player.CharacterCreatorTags[1] = ulongAndGuid2;
								base.PlayerOwner.Player.CharacterCreatorCurrentTagGUIDs = new ulong[1] { ulongAndGuid2 };
							}
							flag = true;
						}
					}
					if (!flag)
					{
						continue;
					}
				}
				CharacterCreatorTag tagByGUID2 = characterCreatorTags.GetTagByGUID(ulongAndGuid);
				if (tagByGUID2.CharacterRequirements != null && tagByGUID2.CharacterRequirements.Length != 0)
				{
					bool flag2 = true;
					UlongAndGuid[] tags = tagByGUID2.CharacterRequirements;
					foreach (UlongAndGuid ulongAndGuid3 in tags)
					{
						CharacterRequirement characterRequirementByGUID = characterRequirements.GetCharacterRequirementByGUID(ulongAndGuid3);
						if (characterRequirementByGUID != null)
						{
							flag2 = ContextEvaluationManager.Instance.Evaluate(characterRequirementByGUID.ContextRequirements, new ContextData
							{
								CharacterGUID = base.PlayerOwner.Player.GetSelectedCharacterGUID()
							});
							if (!flag2)
							{
								break;
							}
						}
					}
					if (!flag2)
					{
						continue;
					}
				}
				_childTags.Add(tagByGUID2);
			}
			if (_childTags.Count == 0)
			{
				break;
			}
			int level = i + 1;
			foreach (CharacterCreatorTag childTag in _childTags)
			{
				_data.Add(new UIGenericCategoriesData
				{
					Tag = childTag.GUID,
					DisplayName = childTag.DisplayName,
					Icon = childTag.Icon,
					IsOn = (childTag.GUID == player.CharacterCreatorTags[i + 1]),
					Action = delegate
					{
						OnTagItemClicked(childTag.GUID, level);
					},
					PlayerOwnerIndex = base.PlayerOwnerIndex,
					IsCharacterCreatorTag = true
				});
			}
			GenericUI.FillList(i + 1, _data);
			_data.Clear();
			num = i + 1;
		}
		GenericUI.CleanupChildLists(num + 1, player.CharacterCreatorTags.Length);
		LayoutRebuilder.ForceRebuildLayoutImmediate(ContextualListContent);
	}

	public void ScrollToTag(ulong tagGUID)
	{
	}

	private void SetAnimationOfTag(ulong tagGUID, bool isFoldAction = false)
	{
		SetAnimationOfTag(Settings.Get<CharacterCreatorTags>().GetTagByGUID(tagGUID), isFoldAction);
	}

	private void SetAnimationOfTag(CharacterCreatorTag tag, bool isFoldAction = false)
	{
		Player player = base.PlayerOwner.Player;
		player.CharacterCreatorAnimationForCategory = 0uL;
		if (isFoldAction || tag.AnimationToPlayOnTagSelected == null || tag.AnimationToPlayOnTagSelected.AnimationToPlay == 0L)
		{
			return;
		}
		AnimationToPlayOnEquip animationToPlayOnTagSelected = tag.AnimationToPlayOnTagSelected;
		if (animationToPlayOnTagSelected.CharacterRequirements != 0L && !CharacterManager.Instance.CharacterHasCharacterRequirement(player.GetSelectedCharacterGUID(), animationToPlayOnTagSelected.CharacterRequirements))
		{
			return;
		}
		if (animationToPlayOnTagSelected.Requirements != null)
		{
			ContextRequirement[] requirements = animationToPlayOnTagSelected.Requirements;
			foreach (ContextRequirement requirement in requirements)
			{
				if (!ContextEvaluationManager.Instance.Evaluate(requirement, new ContextData
				{
					CharacterGUID = player.GetSelectedCharacterGUID()
				}))
				{
					return;
				}
			}
		}
		player.CharacterCreatorAnimationForCategory = animationToPlayOnTagSelected.AnimationToPlay;
	}

	public void ToggleHouseholdBiography()
	{
		bool isVisible = UICharacterCreatorHouseholdBiography.IsVisible;
		if (!isVisible)
		{
			UICharacterCreatorHouseholdBiography.SetBiographyToInputText();
		}
		UICharacterCreatorHouseholdBiography.IsVisible = !isVisible;
	}

	private void CancelChanges()
	{
		_canceled = true;
		List<ulong> list = new List<ulong>();
		foreach (ulong character2 in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			if (!_previousCharacterData.ContainsKey(character2))
			{
				list.Add(character2);
			}
		}
		foreach (ulong item in list)
		{
			CharacterManager.Instance.DeleteCharacter(base.PlayerOwnerIndex, item, fromCancel: true);
		}
		foreach (KeyValuePair<ulong, CharacterCancelData> previousCharacterDatum in _previousCharacterData)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(previousCharacterDatum.Key);
			if (character != null)
			{
				character.ResetThumbnail();
				AssetCharacterData prevData = JsonUtility.FromJson<AssetCharacterData>(previousCharacterDatum.Value.CharacterData);
				character.Data.TransferPreviousCharacterData(prevData);
				character.Visual.Data = JsonUtility.FromJson<AssetCharacterVisualData>(previousCharacterDatum.Value.VisualData);
				character.Visual.Data.IsMeshCompositionDirty = true;
				character.Visual.Data.IsTextureDirty = true;
				character.Visual.Data.IsStandaloneItemsDirty = true;
			}
		}
		LeaveCharacterCreator();
	}

	public void Cancel()
	{
		if (HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold && !HouseholdManager.Instance.CurrentHousehold.Data.WasSavedOnce)
		{
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_Exit", "UIPrompt_DiscardHouseholdWarning", delegate
			{
				_canceled = true;
				HouseholdManager.Instance.DiscardHousehold();
				LeaveCharacterCreator();
			}, defaultIsYes: true, null, Settings.Get<Audio>().CharacterCreator.AudioCharacterCancelChanges, 0uL);
		}
		else
		{
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_Exit", "UIPrompt_CancelChangesWarning", delegate
			{
				UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(base.PlayerOwner.Player.PlayerIndex);
				uITransitionFade.ActionFadedIn = CancelChanges;
				uITransitionFade.Show();
			}, defaultIsYes: true, null, Settings.Get<Audio>().CharacterCreator.AudioCharacterCancelChanges, 0uL);
		}
		UI.GetOrNull<UIRelationships>(base.PlayerOwnerIndex)?.Hide();
	}

	public void ResetPreviousCharacters()
	{
		_previousCharacterData.Clear();
		_previousCharacter = 0uL;
		foreach (ulong item in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			string characterData = JsonUtility.ToJson(characterByGUID.Data, prettyPrint: false);
			string visualData = JsonUtility.ToJson(characterByGUID.Visual.Data, prettyPrint: false);
			_previousCharacterData.Add(characterByGUID.GUID, new CharacterCancelData
			{
				CharacterData = characterData,
				VisualData = visualData
			});
		}
		_selectedCharacterGUIDWhenShown = base.PlayerOwner.Player.GetSelectedCharacterGUID();
	}

	public void RefreshEquipmentListEquipedSwatch(ulong equipmentGUID, Color[] colors = null, ulong patternGUID = 0uL)
	{
		UICharacterCreatorContextualList.EquipmentGrid.RefreshEquippedEquipmentThumbnails(equipmentGUID, colors, patternGUID);
	}

	public void ScrolledList()
	{
		UI.GetOrNull<UISwatchSelection>(base.PlayerOwnerIndex)?.Hide();
	}

	public void UpdateGenders(AssetCharacter assetCharacter)
	{
		ulong gender = assetCharacter.Data.Gender;
		int index = 0;
		Gender[] allGenders = Settings.Get<Genders>().AllGenders;
		foreach (Gender gender2 in allGenders)
		{
			UICharacterCreatorGenderItem orReplaceItemAtIndex = GenderList.GetOrReplaceItemAtIndex<UICharacterCreatorGenderItem>(index++);
			orReplaceItemAtIndex.Refresh(this, gender2);
			orReplaceItemAtIndex.IsOn = gender == gender2.GUID;
		}
		GenderList.GetOrReplaceItemAtIndex<UICharacterCreatorGenderItem>(index++).Refresh(this, null);
		if (UIAdvancedPersonality.IsVisible)
		{
			UIAdvancedPersonality.RefreshUI();
		}
		GenderList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public void UpdateVoices()
	{
		bool flag = _currentCharacter.Data.Age < (float)Settings.Get<LifeStages>().GetLifeStageByGUID(Settings.Get<LifeStages>().TeenLifeStage).StartAge;
		LabelVoices.SetActive(!flag);
		VoiceItemList.gameObject.SetActive(!flag);
		if (flag)
		{
			return;
		}
		VoiceOvers voiceOvers = Settings.Get<VoiceOvers>();
		int index = 0;
		Actor[] actors = voiceOvers.Actors;
		foreach (Actor actor in actors)
		{
			if (actor.ShowInPAM)
			{
				VoiceItemList.GetOrReplaceItemAtIndex<UICharacterVoiceSelectionItem>(index++).Refresh(actor);
			}
		}
		VoiceItemList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public void UpdateLifestages()
	{
		LifeStages lifeStages = Settings.Get<LifeStages>();
		for (int i = 0; i < lifeStages.AllLifeStages.Length; i++)
		{
			LifeStage lifeStage = lifeStages.AllLifeStages[i];
			LifeStageItemList.GetOrReplaceItemAtIndex<UICharacterLifeStageSelectionItem>(i).Refresh(lifeStage, this);
		}
		LifeStageItemList.DeactivateAndPoolAllItemsAtIndexAndAfter(lifeStages.AllLifeStages.Length);
	}

	public void ToggleEditNameDetails()
	{
		if (!UICharacterName.IsVisible)
		{
			UICharacterName.Show();
		}
		else
		{
			UICharacterName.Hide();
		}
		if (UIAdvancedPersonality.IsVisible)
		{
			UIAdvancedPersonality.Hide();
		}
	}

	public void ToggleAdvanceGenderPanel()
	{
		if (!UIAdvancedPersonality.IsVisible)
		{
			UIAdvancedPersonality.Show();
		}
		else
		{
			UIAdvancedPersonality.Hide();
		}
		if (UICharacterName.IsVisible)
		{
			UICharacterName.Hide();
		}
	}

	public void OnButtonPremadeCharacterTag()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		CharacterPremadeTag[] premadeCharacterTags = Settings.Get<CharacterPremadeTags>().PremadeCharacterTags;
		ulong[] premadeTags = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID()).PremadeTags;
		CharacterPremadeTag[] array = premadeCharacterTags;
		foreach (CharacterPremadeTag characterPremadeTag in array)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemGUID = characterPremadeTag.GUID,
				ItemName = characterPremadeTag.DisplayName,
				IsOn = (premadeTags?.Contains(characterPremadeTag.GUID) ?? false)
			});
		}
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>();
		uIContextMenuWidget.ShowInSelectionMode(ButtonPremadeCharacterTag.GetComponent<RectTransform>(), multiSelect: true, showSearchBox: false, ButtonPremadeCharacterTag.name, list.ToArray());
		uIContextMenuWidget.ActionUserSelectedItems += OnTagsSelected;
	}

	private void OnTagsSelected(UIContextMenuItemData[] selectedTags)
	{
		List<ulong> list = new List<ulong>();
		foreach (UIContextMenuItemData uIContextMenuItemData in selectedTags)
		{
			list.Add(uIContextMenuItemData.ItemGUID);
		}
		AssetManager.Instance.GetCharacter(base.PlayerOwner.Player.GetSelectedCharacterGUID()).PremadeTags = list.ToArray();
	}

	public void UpdateUI(AssetCharacter assetCharacter)
	{
		if (UIAdvancedPersonality.IsVisible)
		{
			UIAdvancedPersonality.Hide();
		}
		if (UICharacterName.IsVisible)
		{
			UICharacterName.UpdateUIForPlayer(assetCharacter);
		}
		SetCurrentCharacterName(assetCharacter);
		if (UICharacterOutfits.IsVisible)
		{
			UICharacterOutfits.ResetUI(assetCharacter);
		}
	}

	public void SetCurrentCharacterName(AssetCharacter assetCharacter)
	{
		if (assetCharacter == null)
		{
			InputFieldCurrentFirstName.text = "";
			InputFieldCurrentLastName.text = "";
			InputFieldPatreonKey.text = "";
			return;
		}
		InputFieldCurrentFirstName.text = assetCharacter.Data.FirstName.ToString();
		InputFieldCurrentLastName.text = assetCharacter.Data.LastName.ToString();
		InputFieldPatreonKey.text = assetCharacter.PatreonKey.ToString();
		LabelNameless.SetActive(!assetCharacter.Data.HasFirstName && !assetCharacter.Data.HasLastName);
		InputFieldCurrentFirstName.gameObject.SetActive(assetCharacter.Data.HasFirstName);
		InputFieldCurrentLastName.gameObject.SetActive(assetCharacter.Data.HasLastName);
		if (assetCharacter.Data.InvertFirstAndLastName)
		{
			InputFieldCurrentFirstName.transform.SetAsLastSibling();
		}
		else
		{
			InputFieldCurrentLastName.transform.SetAsLastSibling();
		}
	}

	public void ClearCurrentCharacterName()
	{
		InputFieldCurrentFirstName.text = string.Empty;
		InputFieldCurrentLastName.text = string.Empty;
		InputFieldPatreonKey.text = string.Empty;
	}

	public void RandomizeFirstName()
	{
		CharacterName randomCharacterName = CharacterManager.Instance.GetRandomCharacterName(_currentCharacter, useGender: true, _currentCharacter.Data.LastName != "");
		if (_currentCharacter.Data.LastName == "")
		{
			_currentCharacter.Data.LastName = randomCharacterName.LastName;
		}
		_currentCharacter.Data.FirstName = randomCharacterName.FirstName;
		SetCurrentCharacterName(_currentCharacter);
		Settings.Get<Audio>().CharacterCreator.AudioCreateCreatorRandomize.Play();
	}

	public void RandomizeLastName()
	{
		CharacterName randomCharacterName = CharacterManager.Instance.GetRandomCharacterName(_currentCharacter, _currentCharacter.Data.FirstName == "", _currentCharacter.Data.FirstName != "");
		if (_currentCharacter.Data.FirstName == "")
		{
			_currentCharacter.Data.FirstName = randomCharacterName.FirstName;
		}
		_currentCharacter.Data.LastName = randomCharacterName.LastName;
		SetCurrentCharacterName(_currentCharacter);
		Settings.Get<Audio>().CharacterCreator.AudioCreateCreatorRandomize.Play();
	}

	public void EditCurrentCharacterFirstName()
	{
		AssetManager.Instance.GetCharacter(base.PlayerOwner.Player.GetSelectedCharacterGUID()).Data.FirstName = InputFieldCurrentFirstName.text;
	}

	public void EditCurrentCharacterLastName()
	{
		AssetManager.Instance.GetCharacter(base.PlayerOwner.Player.GetSelectedCharacterGUID()).Data.LastName = InputFieldCurrentLastName.text;
	}

	public void EditCurrentCharacterPatreonKey()
	{
		AssetManager.Instance.GetCharacter(base.PlayerOwner.Player.GetSelectedCharacterGUID()).PatreonKey = InputFieldPatreonKey.text;
	}
}
