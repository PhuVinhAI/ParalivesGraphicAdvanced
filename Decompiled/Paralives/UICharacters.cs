using System.Collections;
using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacters : UIWindow
{
	public delegate void SelectCharacter(ulong characterGUID);

	public delegate void CancelSelectCharacter();

	[Header("References")]
	public GameObject AddCharacterButton;

	public RectTransform HorizontalLayoutGroupPanel;

	public ParaToggle ButtonBuildMode;

	public CanvasGroup ButtonBuildModeCanvas;

	public GameObject SelectAllCharactersButton;

	public UIList List;

	public GameObject DimmedBackground;

	public GameObject CenterCameraToLotButton;

	public ParaButtonAnimationSetActive AnimationSetActiveCenterCamera;

	public UIContainer TutorialOverlayGoToBuildMode;

	[Header("Spacing")]
	public float SpaceBetweenBuildModeAndFirstCharacter = 25f;

	public float SpaceBetweenGroups = 50f;

	public float SpaceBetweenCharactersInTogetherMode = 44f;

	public float SpaceBetweenNonGroupCharacters = 10f;

	[Header("Selection Mode")]
	public GameObject SelectionModeLabel;

	public GameObject CancelSelectionModeButton;

	[Header("Together Cards")]
	public GameObject TogetherCardStorytellerPanel;

	public RectTransform TogetherCardStorytellerPanelRect;

	public UIOfferedTogetherCards StorytellerOfferedCards;

	public GameObject TogetherCardsOKButton;

	[Header("NPC initiatives")]
	public GameObject NPCInitiatives;

	public RectTransform NPCInitiativesRect;

	public CharacterThumbnail NPCInitiativeThumbnail;

	public TranslatedText NPCInitiativeLabel;

	[Header("Household Change")]
	public GameObject ButtonChangeHousehold;

	public TranslatedText ChangeHouseholdText;

	private SelectCharacter _selectCharacterDelegate;

	private CancelSelectCharacter _cancelCallback;

	private List<ulong> _charactersThatCanBeSelected = new List<ulong>();

	private List<ulong> _charactersThatCannotBeSelected = new List<ulong>();

	private bool _hoveringSuccessChanceCard;

	private ulong _togetherCardsGroupGUID;

	private ulong _targettingCardGUID;

	private ulong _targettingSocialGroupGUID;

	private ulong _targettingCharacterUserGUID;

	private int _lastCharacterIndex;

	private UITogetherCard _lastCardClicked;

	private bool _fromBrainLogic;

	private bool _fromNewspapers;

	private bool _hasAtLeastOneLot;

	private bool _isInIntro;

	private List<ulong> _usedCharacters = new List<ulong>();

	private List<ulong> _standaloneNPCs = new List<ulong>();

	private List<ulong> _standaloneHouseholdMembers = new List<ulong>();

	public float TimeToRefreshLayout { get; set; } = 1f;

	public int PreviousSocialGroupCount { get; set; }

	public bool IsInTargetCharacterSelectionMode { get; set; }

	public bool IsTogetherCardsMode { get; set; }

	public bool IsShowingOutcomes { get; set; }

	protected override void OnShow()
	{
		base.OnShow();
		IsTogetherCardsMode = false;
		IsShowingOutcomes = false;
		TutorialOverlayGoToBuildMode.IsVisible = false;
		TutorialOverlayGoToBuildMode.gameObject.SetActive(value: true);
		foreach (UIListItemBase currentItem in List.CurrentItems)
		{
			if (currentItem is UICharacterListItem)
			{
				UICharacterListItem uICharacterListItem = currentItem as UICharacterListItem;
				if (uICharacterListItem.WidthOnTogethernessStart != -1f)
				{
					uICharacterListItem.Rect.sizeDelta = new Vector2(uICharacterListItem.WidthOnTogethernessStart, uICharacterListItem.Rect.sizeDelta.y);
				}
			}
		}
	}

	private void Update()
	{
		if (!base.IsVisible || GameLoadingManager.State != State.Game)
		{
			return;
		}
		GameStates state = base.PlayerOwner.Player.State;
		bool num = state == GameStates.CharacterCreator && base.PlayerOwner.Player.LimitedCharacterCreatorAccess != 0;
		ButtonBuildMode.gameObject.SetActive(state != GameStates.CharacterCreator);
		ButtonBuildMode.Interactable = !IsInTargetCharacterSelectionMode && !IsTogetherCardsMode;
		ButtonBuildModeCanvas.alpha = ((IsTogetherCardsMode || IsShowingOutcomes) ? 0f : 1f);
		if (HouseholdManager.Instance.HasAtLeastOneLot != _hasAtLeastOneLot || base.PlayerOwner.Player.IsInIntro != _isInIntro)
		{
			_hasAtLeastOneLot = HouseholdManager.Instance.HasAtLeastOneLot;
			_isInIntro = base.PlayerOwner.Player.IsInIntro;
			CenterCameraToLotButton.SetActive(_hasAtLeastOneLot);
			AnimationSetActiveCenterCamera.enabled = _hasAtLeastOneLot && !base.PlayerOwner.Player.IsInIntro;
		}
		if (ButtonBuildMode.gameObject.activeInHierarchy)
		{
			bool isOn = state != GameStates.LiveMode && state != GameStates.CharacterCreator;
			ButtonBuildMode.IsOn = isOn;
		}
		if (num)
		{
			UpdateCharacterListForLimitedAccess();
			return;
		}
		Households households = Settings.Get<Households>();
		int numberOfCharactersInHousehold = CharacterManager.Instance.GetNumberOfCharactersInHousehold();
		AddCharacterButton.SetActive((state == GameStates.CharacterCreator && numberOfCharactersInHousehold < households.MaxCharactersInHousehold) || numberOfCharactersInHousehold == 0);
		if (AddCharacterButton.activeInHierarchy)
		{
			AddCharacterButton.transform.SetAsLastSibling();
		}
		if (TimeToRefreshLayout > 0f)
		{
			TimeToRefreshLayout -= Time.unscaledDeltaTime;
			if (TogetherCardStorytellerPanel.activeInHierarchy)
			{
				UICharacterItem itemAtIndex = List.GetItemAtIndex<UICharacterItem>(_lastCharacterIndex);
				TogetherCardStorytellerPanelRect.anchoredPosition = new Vector2(itemAtIndex.Rect.anchoredPosition.x + itemAtIndex.Rect.sizeDelta.x, 0f);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(HorizontalLayoutGroupPanel);
		}
		DimmedBackground.gameObject.SetActive(IsInTargetCharacterSelectionMode || IsTogetherCardsMode);
		SelectionModeLabel.gameObject.SetActive(IsInTargetCharacterSelectionMode);
		CancelSelectionModeButton.gameObject.SetActive(IsInTargetCharacterSelectionMode);
		if (CancelSelectionModeButton.activeInHierarchy)
		{
			CancelSelectionModeButton.transform.SetAsLastSibling();
		}
		UpdateCharacterList();
		PauseTimeWhenShown = IsInTargetCharacterSelectionMode || IsTogetherCardsMode;
		if (!IsTogetherCardsMode)
		{
			if (!IsShowingOutcomes)
			{
				TogetherCardStorytellerPanel.SetActive(value: false);
			}
			TogetherCardsOKButton.SetActive(value: false);
			NPCInitiatives.SetActive(value: false);
		}
		ButtonChangeHousehold.SetActive(households.CanSwitchHouseholdAtAllTimes && state != GameStates.CharacterCreator);
		ChangeHouseholdText.Key = "UICharacters_ChangeHouseholdFromCurrent";
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold != null)
		{
			ChangeHouseholdText.SetParameters(currentHousehold.Data.GetHouseholdName());
		}
	}

	private void UpdateCharacterList()
	{
		if (IsShowingOutcomes)
		{
			return;
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			List.DeactivateAndPoolAllItems();
			return;
		}
		List<SocialGroup> allSocialGroups = SocialGroupManager.Instance.GetAllSocialGroups();
		_usedCharacters.Clear();
		int index = 0;
		int num = 0;
		UICharactersSpacer orReplaceItemAtIndex = List.GetOrReplaceItemAtIndex<UICharactersSpacer>(index);
		orReplaceItemAtIndex.SetWidth(SpaceBetweenBuildModeAndFirstCharacter);
		orReplaceItemAtIndex.transform.SetSiblingIndex(1);
		index++;
		List<ulong> householdCharacters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		if (base.PlayerOwner.Player.State != GameStates.CharacterCreator)
		{
			foreach (SocialGroup item in allSocialGroups)
			{
				SocialGroup socialGroup = item;
				if (socialGroup.CharactersInGroup.Count < 2 || (IsTogetherCardsMode && socialGroup.GUID != _togetherCardsGroupGUID))
				{
					continue;
				}
				bool flag = true;
				foreach (ulong item2 in socialGroup.CharactersInGroup)
				{
					if (flag && HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(item2))
					{
						flag = false;
					}
				}
				if (!flag)
				{
					if (!IsTogetherCardsMode && !IsShowingOutcomes)
					{
						UICharactersTogetherBar orReplaceItemAtIndex2 = List.GetOrReplaceItemAtIndex<UICharactersTogetherBar>(index);
						orReplaceItemAtIndex2.transform.SetSiblingIndex(index + (IsTogetherCardsMode ? 1 : 2));
						orReplaceItemAtIndex2.Init(socialGroup);
						index++;
					}
					_usedCharacters.AddRange(socialGroup.CharactersInGroup);
					LoopSocialGroupCharacters(socialGroup.CharactersInGroup, inHousehold: true);
					LoopSocialGroupCharacters(socialGroup.CharactersInGroup, inHousehold: false);
					num++;
					UICharactersSpacer orReplaceItemAtIndex3 = List.GetOrReplaceItemAtIndex<UICharactersSpacer>(index);
					orReplaceItemAtIndex3.SetWidth(SpaceBetweenGroups);
					orReplaceItemAtIndex3.transform.SetSiblingIndex(index + 2);
					index++;
				}
				void LoopSocialGroupCharacters(List<ulong> CharactersInGroup, bool inHousehold)
				{
					foreach (ulong item3 in CharactersInGroup)
					{
						if (householdCharacters.Contains(item3) == inHousehold)
						{
							AssetCharacter character3 = AssetManager.Instance.GetCharacter(item3);
							if (character3 != null)
							{
								var (flag3, uICharacterListItem) = CreateOrUpdateCharacterItem(index, character3, inHousehold, socialGroup.GUID);
								if (inHousehold && IsTogetherCardsMode && _togetherCardsGroupGUID == socialGroup.GUID)
								{
									((UICharacterItem)uICharacterListItem).OfferedTogetherCards.ShowOfferedCards(item3, socialGroup);
								}
								if (flag3)
								{
									TimeToRefreshLayout = 1f;
								}
								if (inHousehold)
								{
									_lastCharacterIndex = index;
								}
								index++;
								if (IsTogetherCardsMode)
								{
									if (inHousehold && uICharacterListItem.AnimateSize.enabled)
									{
										uICharacterListItem.AnimateSize.enabled = false;
										uICharacterListItem.AnimateSize2.enabled = false;
										uICharacterListItem.AnimateSize2.Target.sizeDelta = new Vector2(uICharacterListItem.AnimateSize2.Target.sizeDelta.x, inHousehold ? 148f : 112f);
									}
									if (uICharacterListItem.WidthOnTogethernessStart == -1f)
									{
										uICharacterListItem.WidthOnTogethernessStart = uICharacterListItem.Rect.sizeDelta.x;
									}
									uICharacterListItem.Rect.sizeDelta = new Vector2(Mathf.Lerp(uICharacterListItem.Rect.sizeDelta.x, uICharacterListItem.WidthOnTogethernessStart + SpaceBetweenCharactersInTogetherMode, Time.unscaledDeltaTime * 10f), inHousehold ? 148f : 112f);
								}
								else if (uICharacterListItem.WidthOnTogethernessStart != -1f)
								{
									uICharacterListItem.Rect.sizeDelta = new Vector2(Mathf.Lerp(uICharacterListItem.Rect.sizeDelta.x, uICharacterListItem.WidthOnTogethernessStart, Time.unscaledDeltaTime * 10f), inHousehold ? 148f : 112f);
									if (Mathf.Abs(uICharacterListItem.Rect.sizeDelta.x - uICharacterListItem.WidthOnTogethernessStart) <= 5f)
									{
										uICharacterListItem.Rect.sizeDelta = new Vector2(uICharacterListItem.WidthOnTogethernessStart, inHousehold ? 148f : 112f);
										uICharacterListItem.WidthOnTogethernessStart = -1f;
										if (inHousehold)
										{
											uICharacterListItem.AnimateSize.enabled = true;
											uICharacterListItem.AnimateSize2.enabled = true;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		_standaloneNPCs.Clear();
		_standaloneHouseholdMembers.Clear();
		if (!IsTogetherCardsMode)
		{
			foreach (ulong item4 in householdCharacters)
			{
				if (!_usedCharacters.Contains(item4))
				{
					_standaloneHouseholdMembers.Add(item4);
				}
			}
			if (base.PlayerOwner.Player.State != GameStates.CharacterCreator)
			{
				foreach (ulong item5 in base.PlayerOwner.Player.SelectedCharactersGUID)
				{
					if (!householdCharacters.Contains(item5) && !_usedCharacters.Contains(item5))
					{
						_standaloneNPCs.Add(item5);
					}
				}
			}
			foreach (ulong standaloneHouseholdMember in _standaloneHouseholdMembers)
			{
				AssetCharacter character = AssetManager.Instance.GetCharacter(standaloneHouseholdMember);
				CreateOrUpdateCharacterItem(index++, character, inHousehold: true, 0uL);
				UICharactersSpacer orReplaceItemAtIndex4 = List.GetOrReplaceItemAtIndex<UICharactersSpacer>(index);
				orReplaceItemAtIndex4.SetWidth(SpaceBetweenNonGroupCharacters);
				orReplaceItemAtIndex4.transform.SetSiblingIndex(index + 2);
				index++;
			}
		}
		bool flag2 = false;
		foreach (ulong standaloneNPC in _standaloneNPCs)
		{
			if (!flag2)
			{
				AssetCharacter character2 = AssetManager.Instance.GetCharacter(standaloneNPC);
				if (!CreateOrUpdateCharacterItem(index++, character2, inHousehold: false, 0uL, _standaloneNPCs.Count - index).Item1)
				{
					flag2 = true;
				}
				UICharactersSpacer orReplaceItemAtIndex5 = List.GetOrReplaceItemAtIndex<UICharactersSpacer>(index);
				orReplaceItemAtIndex5.SetWidth(SpaceBetweenNonGroupCharacters);
				orReplaceItemAtIndex5.transform.SetSiblingIndex(index + 2);
				index++;
			}
		}
		List.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		if (PreviousSocialGroupCount != num)
		{
			TimeToRefreshLayout = 1f;
			PreviousSocialGroupCount = num;
		}
	}

	private void UpdateCharacterListForLimitedAccess()
	{
		ulong selectedCharacterGUID = base.PlayerOwner.Player.GetSelectedCharacterGUID();
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupManager.Instance.GetCurrentSocialGroup(AssetManager.Instance.GetCharacter(selectedCharacterGUID)));
		List<AssetCharacter> list = new List<AssetCharacter>();
		if (socialGroupByGUID == null)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
			list.Add(characterByGUID);
		}
		else
		{
			foreach (ulong item in socialGroupByGUID.CharactersInGroup)
			{
				AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(item);
				if (characterByGUID2.IsInHousehold)
				{
					list.Add(characterByGUID2);
				}
			}
		}
		int num = 0;
		UICharactersSpacer orReplaceItemAtIndex = List.GetOrReplaceItemAtIndex<UICharactersSpacer>(num++);
		orReplaceItemAtIndex.SetWidth(SpaceBetweenBuildModeAndFirstCharacter);
		orReplaceItemAtIndex.transform.SetSiblingIndex(1);
		foreach (AssetCharacter item2 in list)
		{
			UICharacterItem orReplaceItemAtIndex2 = List.GetOrReplaceItemAtIndex<UICharacterItem>(num);
			orReplaceItemAtIndex2.gameObject.SetActive(value: true);
			orReplaceItemAtIndex2.transform.SetSiblingIndex(num + 2);
			orReplaceItemAtIndex2.PlayerIndex = base.PlayerOwnerIndex;
			orReplaceItemAtIndex2.CharacterGUID = item2.GUID;
			orReplaceItemAtIndex2.UpdateItem(item2, this);
			orReplaceItemAtIndex2.LabelName.text = item2.Data.ShortName;
			UICharactersSpacer orReplaceItemAtIndex3 = List.GetOrReplaceItemAtIndex<UICharactersSpacer>(++num);
			orReplaceItemAtIndex3.SetWidth(SpaceBetweenGroups);
			orReplaceItemAtIndex3.transform.SetSiblingIndex(num++ + 2);
		}
		List.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	public void SetSuccessChanceHovering(bool isHovered, List<ulong> charactersThatCanBeSelected, ulong socialGroupGUID, ulong cardGUID, ulong cardUserGUID)
	{
		if (!IsInTargetCharacterSelectionMode)
		{
			_hoveringSuccessChanceCard = isHovered;
			_charactersThatCanBeSelected = charactersThatCanBeSelected;
			_targettingSocialGroupGUID = socialGroupGUID;
			_targettingCardGUID = cardGUID;
			_targettingCharacterUserGUID = cardUserGUID;
			_fromBrainLogic = false;
		}
	}

	public void UnsetSuccessChanceHovering(ulong cardGUID)
	{
		if (_targettingCardGUID == cardGUID && !IsInTargetCharacterSelectionMode)
		{
			_hoveringSuccessChanceCard = false;
			_charactersThatCanBeSelected = new List<ulong>();
			_targettingSocialGroupGUID = 0uL;
			_targettingCardGUID = 0uL;
			_targettingCharacterUserGUID = 0uL;
		}
	}

	public (bool, UICharacterListItem) CreateOrUpdateCharacterItem(int characterIndex, AssetCharacter character, bool inHousehold, ulong socialGroupGUID, int nbCharactersLeft = 0)
	{
		if (character == null)
		{
			return (false, null);
		}
		UICharacterListItem uICharacterListItem = null;
		uICharacterListItem = ((!inHousehold) ? ((UICharacterListItem)List.GetOrReplaceItemAtIndex<UICharacterNPCItem>(characterIndex)) : ((UICharacterListItem)List.GetOrReplaceItemAtIndex<UICharacterItem>(characterIndex)));
		if (IsInTargetCharacterSelectionMode || _hoveringSuccessChanceCard)
		{
			if (socialGroupGUID != _targettingSocialGroupGUID && !_fromNewspapers)
			{
				uICharacterListItem.CanBeSelectedAnimation.Stop();
				uICharacterListItem.GreyedOut.SetActive(value: true);
			}
			else
			{
				bool flag = true;
				flag = ((_charactersThatCannotBeSelected.Count <= 0) ? _charactersThatCanBeSelected.Contains(character.GUID) : (!_charactersThatCannotBeSelected.Contains(character.GUID)));
				uICharacterListItem.GreyedOut.SetActive(!flag);
				if (flag && !uICharacterListItem.CanBeSelectedAnimation.IsPlaying())
				{
					uICharacterListItem.CanBeSelectedAnimation.Play();
				}
				if (!flag)
				{
					uICharacterListItem.CanBeSelectedAnimation.Stop();
				}
				if (flag && !_fromBrainLogic && !_fromNewspapers)
				{
					(bool, float, float, (float, string)[]) successChanceForSpecificTargetOnCard = TogetherManager.Instance.GetSuccessChanceForSpecificTargetOnCard(_targettingSocialGroupGUID, _targettingCardGUID, _targettingCharacterUserGUID, character.GUID);
					uICharacterListItem.SuccessChanceTooltip.enabled = successChanceForSpecificTargetOnCard.Item1;
					uICharacterListItem.SuccessChanceContainer.SetActive(successChanceForSpecificTargetOnCard.Item1);
					if (successChanceForSpecificTargetOnCard.Item1)
					{
						uICharacterListItem.InitSuccessChance(_targettingCardGUID, successChanceForSpecificTargetOnCard.Item2, successChanceForSpecificTargetOnCard.Item3, successChanceForSpecificTargetOnCard.Item4);
					}
				}
			}
		}
		else
		{
			uICharacterListItem.CanBeSelectedAnimation.Stop();
			uICharacterListItem.SuccessChanceTooltip.enabled = false;
			uICharacterListItem.SuccessChanceContainer.SetActive(value: false);
			uICharacterListItem.GreyedOut.SetActive(value: false);
		}
		uICharacterListItem.gameObject.SetActive(value: true);
		uICharacterListItem.transform.SetSiblingIndex(characterIndex + 2);
		uICharacterListItem.PlayerIndex = base.PlayerOwnerIndex;
		uICharacterListItem.CharacterGUID = character.GUID;
		if (uICharacterListItem.UpdateItem(character, this))
		{
			TimeToRefreshLayout = 1f;
		}
		if (IsTogetherCardsMode)
		{
			ulong mainEmotion = EmotionManager.Instance.GetMainEmotion(character);
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(mainEmotion);
			uICharacterListItem.MainEmotionObject.SetActive(emotionByGUID != null);
		}
		else
		{
			uICharacterListItem.MainEmotionObject.SetActive(value: false);
		}
		if (inHousehold)
		{
			uICharacterListItem.LabelName.text = character.Data.ShortName;
			return (true, uICharacterListItem);
		}
		(uICharacterListItem as UICharacterNPCItem).IsInTogetherCards = IsTogetherCardsMode;
		(uICharacterListItem as UICharacterNPCItem).CurrentSocialGroup = socialGroupGUID;
		float scaleFactor = base.PlayerOwner.UIManager.Canvas.scaleFactor;
		float num = 30f + List.GetComponent<RectTransform>().anchoredPosition.x + uICharacterListItem.GetComponent<RectTransform>().anchoredPosition.x;
		float num2 = UI.Get<UITime>().transform.FindGrandChild("ButtonTimeAndDate").GetComponent<RectTransform>().sizeDelta.x * scaleFactor;
		if (nbCharactersLeft > 0 && num * scaleFactor + 87f > (float)Screen.width - num2)
		{
			(uICharacterListItem as UICharacterNPCItem).IsOverflowIcon = true;
			uICharacterListItem.CharacterGUID = 0uL;
			uICharacterListItem.LabelName.text = nbCharactersLeft + " more";
			return (false, uICharacterListItem);
		}
		(uICharacterListItem as UICharacterNPCItem).IsOverflowIcon = false;
		uICharacterListItem.LabelName.text = "";
		return (true, uICharacterListItem);
	}

	public static Rect RectTransformToScreenSpace(RectTransform transform, Camera cam, bool cutDecimals = false)
	{
		Vector3[] array = new Vector3[4];
		Vector3[] array2 = new Vector3[4];
		transform.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			array2[i] = cam.WorldToScreenPoint(array[i]);
			if (cutDecimals)
			{
				array2[i].x = (int)array2[i].x;
				array2[i].y = (int)array2[i].y;
			}
		}
		return new Rect(array2[0].x, array2[0].y, array2[2].x - array2[0].x, array2[2].y - array2[0].y);
	}

	public void OnCharacterAddClicked()
	{
		CharacterModels setting = Settings.Get<CharacterModels>();
		Settings.Get<Audio>().CharacterCreator.AudioCharacterPopup.Play();
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		string itemName = TranslationManager.Get("UICharacters_CreateCharacter");
		list.Add(new UIContextMenuItemData
		{
			ItemName = itemName,
			ClickAction = delegate
			{
				OnCharacterModelSelected(setting.GetModelByGUID(setting.DefaultModel));
			}
		});
		itemName = TranslationManager.Get("UIGenetics_CreateCharacterFromGenetics");
		if (CanCreateFromGenetics())
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = itemName,
				ClickAction = delegate
				{
					CharacterManager.Instance.CreateNewCharacterInSavedGameFromGenetics(base.PlayerOwnerIndex, 3806612110279834793uL);
				}
			});
		}
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(AddCharacterButton.GetComponent<RectTransform>(), itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	private bool CanCreateFromGenetics()
	{
		int num = 0;
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
			if (!characterByGUID.IsDummy && !characterByGUID.Data.IsDeadOrTakenAway && !characterByGUID.DoNotLoadVisual && !(characterByGUID.Data.Age < 18f))
			{
				num++;
				if (num >= 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnCharacterModelSelected(CharacterModel model)
	{
		Settings.Get<Audio>().CharacterCreator.AudioCharacterCreate.Play();
		AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(CharacterManager.Instance.GetRandomPremadeCharacterGUID(model.GUID), HouseholdManager.Instance.CurrentHousehold, clearName: true, setPersonality: false, base.PlayerOwnerIndex);
		if (base.PlayerOwner.Player.GetSelectedCharacterGUID() != 0L)
		{
			CharacterThumbnailManager.Instance.CreateRequest(base.PlayerOwner.Player.GetSelectedCharacterGUID(), 0uL, 0uL, 0uL, null, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
		}
		CharacterManager.Instance.SelectCharacter(assetCharacter.GUID, base.PlayerOwnerIndex);
		ulong householdMemberLabel = Settings.Get<RelationshipLabels>().HouseholdMemberLabel;
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			if (character != assetCharacter.GUID)
			{
				RelationshipManager.Instance.CreateNewRelationship(assetCharacter.GUID, character);
				RelationshipManager.Instance.UnlockLabel(assetCharacter.GUID, character, householdMemberLabel, canAddInverseLabels: true);
			}
		}
		UI.Get<UICharacterCreator>(base.PlayerOwnerIndex).UpdateUI(assetCharacter);
		OpenCharacterCreator();
	}

	private void ShowPremadeUI()
	{
		UI.Get<UIPremadeCharacterSelection>(base.PlayerOwnerIndex).Show(OnPremadeSelected);
	}

	private void ShowCreateFromGenetics()
	{
	}

	private void OnPremadeSelected(ulong premadeGUID)
	{
		Settings.Get<Audio>().CharacterCreator.AudioCharacterCreate.Play();
		AssetCharacter assetCharacter = CharacterManager.Instance.CreateNewCharacterByPremadeGUID(premadeGUID, HouseholdManager.Instance.CurrentHousehold, clearName: false, setPersonality: false, base.PlayerOwnerIndex);
		CharacterManager.Instance.SelectCharacter(assetCharacter.GUID, base.PlayerOwnerIndex);
		UI.Get<UICharacterCreator>(base.PlayerOwnerIndex).UpdateUI(assetCharacter);
		ulong householdMemberLabel = Settings.Get<RelationshipLabels>().HouseholdMemberLabel;
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			if (character != assetCharacter.GUID)
			{
				RelationshipManager.Instance.CreateNewRelationship(assetCharacter.GUID, character);
				RelationshipManager.Instance.UnlockLabel(assetCharacter.GUID, character, householdMemberLabel, canAddInverseLabels: true);
			}
		}
		OpenCharacterCreator();
	}

	private void OpenCharacterCreator()
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex);
		if (hybridPlayer.Player.State != GameStates.CharacterCreator)
		{
			SystemManager.Instance.RegisterMessage(new MessageSetPlayerCharacterCreatorMode
			{
				PlayerIndex = base.PlayerOwnerIndex
			});
		}
		hybridPlayer.CharacterVisualInEdition.ResetObjects();
	}

	public void SelectAll()
	{
		if (base.PlayerOwner.Player.State != GameStates.LiveMode)
		{
			SystemManager.Instance.RegisterMessage(new MessageSetPlayerLiveMode
			{
				PlayerIndex = base.PlayerOwnerIndex
			});
		}
		CharacterManager.Instance.SelectAllCharactersInHousehold(base.PlayerOwnerIndex);
	}

	public void SetCharacterSelectionModeFromBrainLogic(List<ulong> charactersThatCanBeSelected, List<ulong> charactersThatCannotBeSelected, SelectCharacter callback, CancelSelectCharacter cancelCallback)
	{
		_charactersThatCanBeSelected = charactersThatCanBeSelected;
		_charactersThatCannotBeSelected = charactersThatCannotBeSelected;
		_selectCharacterDelegate = callback;
		_cancelCallback = cancelCallback;
		IsInTargetCharacterSelectionMode = true;
		_fromBrainLogic = true;
	}

	public void SetCharacterSelectionModeFromTogetherCard(ulong cardGUID, ulong socialGroupGUID, ulong characterUserGUID, List<ulong> charactersThatCanBeSelected, List<ulong> charactersThatCannotBeSelected, SelectCharacter callback, CancelSelectCharacter cancelCallback)
	{
		_targettingCardGUID = cardGUID;
		_targettingCharacterUserGUID = characterUserGUID;
		_targettingSocialGroupGUID = socialGroupGUID;
		_charactersThatCanBeSelected = charactersThatCanBeSelected;
		_charactersThatCannotBeSelected = charactersThatCannotBeSelected;
		_selectCharacterDelegate = callback;
		_cancelCallback = cancelCallback;
		IsInTargetCharacterSelectionMode = true;
		_fromBrainLogic = false;
	}

	public void SetCharacterSelectionModeFromNewspaper(List<ulong> charactersThatCanBeSelected, List<ulong> charactersThatCannotBeSelected, SelectCharacter callback, CancelSelectCharacter cancelCallback)
	{
		_charactersThatCanBeSelected = charactersThatCanBeSelected;
		_charactersThatCannotBeSelected = charactersThatCannotBeSelected;
		_selectCharacterDelegate = callback;
		_cancelCallback = cancelCallback;
		IsInTargetCharacterSelectionMode = true;
		_fromBrainLogic = false;
		_fromNewspapers = true;
	}

	public void OnCharacterSelection(ulong characterGUID)
	{
		_selectCharacterDelegate?.Invoke(characterGUID);
		IsInTargetCharacterSelectionMode = false;
	}

	public void OnCancelCharacterSelection()
	{
		if (IsInTargetCharacterSelectionMode)
		{
			_cancelCallback?.Invoke();
			IsInTargetCharacterSelectionMode = false;
		}
	}

	public void SetTogetherCardsMode(SocialGroup group)
	{
		CloseTogetherResults();
		StopAllCoroutines();
		_lastCardClicked = null;
		IsShowingOutcomes = false;
		IsTogetherCardsMode = true;
		_hoveringSuccessChanceCard = false;
		_togetherCardsGroupGUID = group.GUID;
		base.UIManager.RegisterActiveWindow(this, registerForEscapeButton: true);
		TogetherCardStorytellerPanel.SetActive(group.StorytellerChoices.Count > 0);
		if (group.StorytellerChoices.Count > 0)
		{
			StorytellerOfferedCards.ShowStorytellerCards(group);
		}
		int num = group.StorytellerChoices.Count;
		int num2 = 0;
		foreach (KeyValuePair<ulong, List<TogetherCardChoice>> characterChoice in group.CharacterChoices)
		{
			num += characterChoice.Value.Count;
			if (characterChoice.Value.Count > num2)
			{
				num2 = characterChoice.Value.Count;
			}
		}
		if (num == 0)
		{
			TogetherCardsOKButton.SetActive(value: true);
		}
		NPCInitiatives.SetActive(group.NPCInitiative.hasInitiative);
		if (group.NPCInitiative.hasInitiative)
		{
			NPCInitiativesRect.anchoredPosition = new Vector2(275f, 350f + (float)num2 * 150f);
			NPCInitiativeThumbnail.InitCharacter(group.NPCInitiative.npcGUID);
			if (group.NPCInitiative.initiative.RequestGUID == 0L)
			{
				NPCInitiativeLabel.Key = "TogetherCard_" + Settings.Get<Together>().GetCardByGUID(group.NPCInitiative.initiative.CardGUID).DisplayName;
			}
			else
			{
				NPCInitiativeLabel.Key = "GoalDescription_" + Settings.Get<Goals>().GetGoalByGUID(group.NPCInitiative.initiative.RequestGUID).Description;
			}
		}
	}

	private RectTransform GetChosenCardTransform(ulong characterGUID, ulong cardGUID)
	{
		foreach (UIListItemBase currentItem in List.CurrentItems)
		{
			if (!(currentItem is UICharacterItem))
			{
				continue;
			}
			UICharacterItem uICharacterItem = (UICharacterItem)currentItem;
			if (uICharacterItem.CharacterGUID != characterGUID)
			{
				continue;
			}
			foreach (UITogetherCard currentItem2 in uICharacterItem.OfferedTogetherCards.TogetherCardsList.CurrentItems)
			{
				if (currentItem2.CardGUID == cardGUID)
				{
					return currentItem2.GetComponent<RectTransform>();
				}
			}
		}
		return null;
	}

	private IEnumerator CheckForSuccessChanceWheel(ulong cardGUID, ulong characterUsingCardGUID, SocialGroup socialGroup, ulong targetGUID, List<ulong> charactersFromCard, ulong skinGUID, ulong initiativeReplyGUID = 0uL, ulong requestGUID = 0uL)
	{
		foreach (UIListItemBase currentItem in List.CurrentItems)
		{
			if (currentItem is UICharacterItem)
			{
				UICharacterItem uICharacterItem = (UICharacterItem)currentItem;
				bool hideAll = uICharacterItem.CharacterGUID != characterUsingCardGUID;
				StartCoroutine(uICharacterItem.OfferedTogetherCards.OnCardPicked(hideAll, cardGUID));
			}
		}
		var (flag, isSuccess, num, num2) = TogetherManager.Instance.IsTogetherCardSuccess(cardGUID, characterUsingCardGUID, socialGroup, targetGUID, charactersFromCard, skinGUID, 0uL, 0uL);
		if (flag && num > 0f && num < 100f && Settings.Get<Gameplay>().ShowSuccessChanceWheelSpinningAnimation)
		{
			TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(cardGUID);
			bool isDone = false;
			UI.Get<UISuccessChanceWheel>(base.PlayerOwnerIndex).Show(GetChosenCardTransform(characterUsingCardGUID, cardGUID), num2 / 100f, num / 100f, cardByGUID.IsImportant, delegate
			{
				isDone = true;
			});
			while (!isDone)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		TogetherCardOutcomeData outcome = TogetherManager.Instance.ProcessOutcomes(isSuccess, cardGUID, characterUsingCardGUID, socialGroup, targetGUID, charactersFromCard, skinGUID, initiativeReplyGUID, requestGUID);
		StartCoroutine(ProcessTogetherCardResults(socialGroup, characterUsingCardGUID, cardGUID, outcome));
	}

	private IEnumerator ProcessTogetherCardResults(SocialGroup socialGroup, ulong characterGUID, ulong cardGUID, TogetherCardOutcomeData outcome)
	{
		_hoveringSuccessChanceCard = false;
		IsShowingOutcomes = true;
		bool showTogetherCardsOkButton = Settings.Get<Gameplay>().ShowTogetherCardsOkButton;
		TogetherCardsOKButton.SetActive(showTogetherCardsOkButton);
		socialGroup.TogetherEnergy = 0f;
		socialGroup.NPCInitiative.hasInitiative = false;
		socialGroup.CharacterChoices.Clear();
		socialGroup.StorytellerChoices.Clear();
		Together together = Settings.Get<Together>();
		float num = 0f;
		float t = MathService.InverseLerp(together.CharactersForOutcomeLerpMin, together.CharactersForOutcomeLerpMax, socialGroup.CharactersInGroup.Count);
		float num2 = Mathf.Lerp(together.DelayBetweenOutcomesAppearingMin, together.DelayBetweenOutcomesAppearingMax, t);
		float delayAfterCards = Mathf.Lerp(together.HideTogetherCardsMenuAfterSecondsMin, together.HideTogetherCardsMenuAfterSecondsMax, t);
		Dictionary<ulong, List<OutcomeResultData>> perCharacterOutcomes = outcome.PerCharacterOutcomes;
		ResultCounter counter = new ResultCounter();
		foreach (UIListItemBase currentItem in List.CurrentItems)
		{
			if (currentItem is UICharacterItem)
			{
				UICharacterItem uICharacterItem = (UICharacterItem)currentItem;
				uICharacterItem.GreyedOut.SetActive(value: false);
				if (perCharacterOutcomes.ContainsKey(uICharacterItem.CharacterGUID))
				{
					StartCoroutine(uICharacterItem.TogetherCardResults.ShowResults(perCharacterOutcomes[uICharacterItem.CharacterGUID], num2, uICharacterItem.TogethernessContainer, num, counter));
					num += (float)perCharacterOutcomes[uICharacterItem.CharacterGUID].Count * num2;
				}
			}
			else if (currentItem is UICharacterNPCItem)
			{
				UICharacterNPCItem uICharacterNPCItem = (UICharacterNPCItem)currentItem;
				uICharacterNPCItem.GreyedOut.SetActive(value: false);
				if (perCharacterOutcomes.ContainsKey(uICharacterNPCItem.CharacterGUID))
				{
					StartCoroutine(uICharacterNPCItem.TogetherCardResults.ShowResults(perCharacterOutcomes[uICharacterNPCItem.CharacterGUID], num2, uICharacterNPCItem.TogethernessContainer, num, counter));
					num += (float)perCharacterOutcomes[uICharacterNPCItem.CharacterGUID].Count * num2;
				}
			}
		}
		StartCoroutine(StorytellerOfferedCards.OnCardPicked(characterGUID != 0, cardGUID));
		if (characterGUID != 0L)
		{
			TogetherCardStorytellerPanel.SetActive(value: false);
		}
		if (!showTogetherCardsOkButton)
		{
			IsTogetherCardsMode = false;
			base.UIManager.UnregisterWindowForBackButton(this);
			yield return new WaitForSecondsRealtime(num);
			yield return new WaitForSecondsRealtime(delayAfterCards);
			IsShowingOutcomes = false;
			CloseTogetherResults();
		}
	}

	public void OnTogetherCardClicked(UITogetherCard card, ulong cardGUID, ulong characterGUID, ulong socialGroupGUID, List<ulong> charactersForced, List<ulong> targets, ulong skinGUID, ulong requestGUID)
	{
		if (IsInTargetCharacterSelectionMode)
		{
			IsInTargetCharacterSelectionMode = false;
		}
		if (_lastCardClicked != null)
		{
			_lastCardClicked.IsOn = false;
		}
		_lastCardClicked = card;
		Together together = Settings.Get<Together>();
		TogetherCard cardByGUID = together.GetCardByGUID(cardGUID);
		SocialGroup socialGroup = SocialGroupManager.Instance.GetSocialGroupByGUID(socialGroupGUID);
		if (cardByGUID.TargetsAnotherCharacter)
		{
			Settings.Get<Audio>().LiveMode.AudioTogetherCardsPickedButNowNeedsToSelectTarget.Play();
			_lastCardClicked.IsOn = true;
			List<ulong> charactersThatCanBeSelected = targets;
			if (targets == null || targets.Count == 0)
			{
				charactersThatCanBeSelected = TogetherManager.Instance.GetCharactersThatCanBeTargettedForCard(socialGroupGUID, cardGUID, characterGUID);
			}
			SetCharacterSelectionModeFromTogetherCard(cardGUID, socialGroupGUID, characterGUID, charactersThatCanBeSelected, new List<ulong>(), delegate(ulong targetCharacterGUID)
			{
				OnTogetherCardTargetClicked(cardGUID, targetCharacterGUID, socialGroupGUID, characterGUID, skinGUID, requestGUID);
			}, delegate
			{
				foreach (ulong item in socialGroup.CharactersInGroup)
				{
					MemoryManager.Instance.SetMemoryAsCancelled(AssetManager.Instance.GetCharacter(item), MemoryLogType.TogetherCardChosen, new MemoryData
					{
						TogetherCardGUID = cardGUID,
						SocialGroupGUID = socialGroup.GUID
					});
				}
				card.RefreshVariantButton();
			});
		}
		else
		{
			if (cardByGUID.OverrideDefaultCardPickedAudio)
			{
				cardByGUID.CardPickedAudio.Play();
			}
			else if (together.GetCategoryByGUID(cardByGUID.Category).OverrideDefaultCardPickedAudio)
			{
				together.GetCategoryByGUID(cardByGUID.Category).CardPickedAudio.Play();
			}
			else
			{
				Settings.Get<Audio>().LiveMode.AudioTogetherCardsPicked.Play();
			}
			if (socialGroup.NPCInitiative.hasInitiative)
			{
				StartCoroutine(CheckForSuccessChanceWheel(socialGroup.NPCInitiative.initiative.CardGUID, socialGroup.NPCInitiative.npcGUID, socialGroup, characterGUID, charactersForced, skinGUID, cardGUID, socialGroup.NPCInitiative.initiative.RequestGUID));
			}
			else
			{
				StartCoroutine(CheckForSuccessChanceWheel(cardGUID, characterGUID, socialGroup, 0uL, charactersForced, skinGUID, requestGUID, 0uL));
			}
		}
	}

	public void OnTogetherCardTargetClicked(ulong cardGUID, ulong targetGUID, ulong socialGroupGUID, ulong characterUsingCardGUID, ulong skinGUID, ulong requestGUID)
	{
		UpdateCharacterList();
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(socialGroupGUID);
		StartCoroutine(CheckForSuccessChanceWheel(cardGUID, characterUsingCardGUID, socialGroupByGUID, targetGUID, new List<ulong>(), skinGUID, 0uL, requestGUID));
		Settings.Get<Audio>().LiveMode.AudioTogetherCardsTargetPicked.Play();
	}

	protected override void OnHide()
	{
		CloseTogetherResults();
		StopAllCoroutines();
	}

	public void CloseTogetherResults()
	{
		foreach (UIListItemBase currentItem in List.CurrentItems)
		{
			if (currentItem is UICharacterItem)
			{
				UICharacterItem obj = (UICharacterItem)currentItem;
				obj.TogetherCardResults.ResultsList.DeactivateAndPoolAllItems();
				obj.OfferedTogetherCards.TogetherCardsList.DeactivateAndPoolAllItems();
				obj.OfferedTogetherCards.CardsShown = false;
			}
			else if (currentItem is UICharacterNPCItem)
			{
				((UICharacterNPCItem)currentItem).TogetherCardResults.ResultsList.DeactivateAndPoolAllItems();
			}
		}
		StorytellerOfferedCards.CardsShown = false;
		IsTogetherCardsMode = false;
		_hoveringSuccessChanceCard = false;
		IsShowingOutcomes = false;
		base.UIManager.UnregisterWindowForBackButton(this);
	}

	public void ChangeHousehold()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetHousehold>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetHousehold assetHousehold = (AssetHousehold)assetsOfType.Item1[i];
			list.Add(new UIContextMenuItemData
			{
				ItemName = assetHousehold.Data.GetHouseholdName(),
				ClickAction = delegate
				{
					SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = assetHousehold.GUID;
					base.PlayerOwner.Player.SelectedCharactersGUID = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
				}
			});
		}
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(ButtonChangeHousehold.GetComponent<RectTransform>(), itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void MoveCameraTargetToCenterOfLot()
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
		if (!hybridPlayer.Player.IsInIntro && HouseholdManager.Instance.CurrentPlayerHouseholdLots.Count != 0)
		{
			hybridPlayer.Player.CameraCurrentCharacterFollowTarget = 0uL;
			hybridPlayer.HybridCamera.FreeCamera.LookTarget.position = LotManager.Instance.GetLotPosition(HouseholdManager.Instance.CurrentPlayerHouseholdLots[0].GUID);
		}
	}

	public void SetTutorialBuildModeOverlay(bool isVisible)
	{
		TutorialOverlayGoToBuildMode.IsVisible = isVisible;
	}
}
