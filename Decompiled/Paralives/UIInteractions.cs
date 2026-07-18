using System;
using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIInteractions : UIWindow
{
	[Header("References")]
	public UIList UIInteractionLists;

	public Vector3 MouseCursorPositionOnOpen;

	private UIInteractionsListItem _previouslyHoveredUIInteractionsListItem;

	private ulong[] _charactersSelectedOnOpen = new ulong[0];

	private bool _IsOwnedByPlayer;

	public Vector3 ClickedWorldPosition { get; set; }

	public int ClickedItemInstanceID { get; set; }

	public ulong ClickedCharacterGUID { get; set; }

	public ulong ClickedLotGUID { get; set; }

	public InteractionGroup CurrentRootInteractionGroup { get; set; }

	public ulong CurrentPinnedInteraction { get; set; }

	public string CurrentSearchTerms { get; set; }

	public bool HasSearchTerms
	{
		get
		{
			if (CurrentSearchTerms != null)
			{
				return CurrentSearchTerms.Length >= 2;
			}
			return false;
		}
	}

	public UIInteractionsList RootInteractionList => UIInteractionLists.GetItemAtIndex<UIInteractionsList>(0);

	public bool IsCharacterInteraction => ClickedCharacterGUID != 0;

	public UIInteractionsListItem CurrentlyHoveredUIInteractionsListItem { get; internal set; }

	public void Show(InteractionGroup interactionGroup, Vector3 clickedWorldPosition, int clickedItemInstanceID, ulong clickedCharacterGUID, ItemObjectRoot itemRoot = null, ulong lotGUID = 0uL)
	{
		_charactersSelectedOnOpen = base.PlayerOwner.Player.SelectedCharactersGUID.ToArray();
		ClickedWorldPosition = clickedWorldPosition;
		ClickedItemInstanceID = clickedItemInstanceID;
		ClickedCharacterGUID = clickedCharacterGUID;
		ClickedLotGUID = lotGUID;
		CurrentRootInteractionGroup = interactionGroup;
		if (interactionGroup != null)
		{
			CurrentPinnedInteraction = InteractionManager.Instance.GetPinnedInteraction(interactionGroup.GUID);
		}
		MouseCursorPositionOnOpen = InputManager.Instance.GetCursorPosition(base.PlayerOwnerIndex);
		ClearSearchField();
		CurrentSearchTerms = "";
		AddList(CurrentRootInteractionGroup, 0, null, itemRoot, lotGUID);
		bool isCharacterInteraction = IsCharacterInteraction;
		RootInteractionList.HeaderForItem.SetActive(!isCharacterInteraction);
		RootInteractionList.HeaderForCharacter.SetActive(isCharacterInteraction);
		RootInteractionList.LabelLotVisitHours.gameObject.SetActive(value: false);
		if (isCharacterInteraction)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(clickedCharacterGUID);
			RootInteractionList.LabelCharacterName.text = character.Data.ShortName;
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
			RootInteractionList.LabelCharacterLifeStage.SetGenderGUID(PersonalityManager.Instance.GetGenderFromPronouns(character));
			RootInteractionList.LabelCharacterLifeStage.Key = "LifeStage_" + currentLifeStageOfCharacter.DisplayName;
			RootInteractionList.ImageCharacterIcon.sprite = character.ThumbnailSprite;
			RootInteractionList.PanelCharacterButtons.SetActive(clickedCharacterGUID == base.PlayerOwner.Player.GetSelectedCharacterGUID());
			RootInteractionList.PanelCharacterLifeStage.SetActive(clickedCharacterGUID != base.PlayerOwner.Player.GetSelectedCharacterGUID());
		}
		else
		{
			_IsOwnedByPlayer = false;
			if (itemRoot != null)
			{
				_IsOwnedByPlayer = itemRoot.IsItemOwnedByPlayer();
			}
			if (interactionGroup == null)
			{
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemRoot.CatalogueGUID);
				RootInteractionList.LabelParentInteractionUnitName.Key = TranslationManager.Get("Item_" + itemByGUID.DisplayName);
			}
			else if (interactionGroup.DisplayNameIsSkinnable && itemRoot.CurrentSkinGUID != 0L)
			{
				SkinProperty property = Settings.Get<Skins>().GetSkinByGUID(itemRoot.CurrentSkinGUID).GetProperty(interactionGroup.SkinTagGUID);
				if (property != null)
				{
					RootInteractionList.LabelParentInteractionUnitName.Key = property.StringValue;
				}
			}
			else if (interactionGroup.DisplayNameIsImpostorLotType)
			{
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(itemRoot.IsImpostorForLot);
				if (lotByGUID == null)
				{
					RootInteractionList.LabelParentInteractionUnitName.Key = interactionGroup.TranslationKey;
				}
				else
				{
					LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(lotByGUID.Data.LotTypeGUID);
					if (lotTypeByGUID == null)
					{
						RootInteractionList.LabelParentInteractionUnitName.Key = interactionGroup.TranslationKey;
					}
					else
					{
						RootInteractionList.LabelParentInteractionUnitName.Key = lotTypeByGUID.TranslationKey;
						if (lotTypeByGUID.OpeningHoursStart != 0f || lotTypeByGUID.OpeningHoursEnd != 1440f)
						{
							string timeOfDay = FormatService.GetTimeOfDay(lotTypeByGUID.OpeningHoursStart, Settings.Get<GeneralOptions>().Hour24Mode);
							string timeOfDay2 = FormatService.GetTimeOfDay(lotTypeByGUID.OpeningHoursEnd, Settings.Get<GeneralOptions>().Hour24Mode);
							RootInteractionList.LabelLotVisitHours.SetParameters(timeOfDay, timeOfDay2);
							if (!lotTypeByGUID.IsOpen())
							{
								RootInteractionList.LabelLotVisitHours.GetComponent<TextMeshProUGUI>().color = RootInteractionList.ColorOutsideOfVisitHours;
							}
							else
							{
								RootInteractionList.LabelLotVisitHours.GetComponent<TextMeshProUGUI>().color = Color.white;
							}
							RootInteractionList.LabelLotVisitHours.gameObject.SetActive(value: true);
						}
					}
				}
			}
			else
			{
				RootInteractionList.LabelParentInteractionUnitName.Key = interactionGroup.TranslationKey;
			}
		}
		if (!base.IsVisible)
		{
			Show();
		}
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		if (base.PlayerOwner.Player.State != GameStates.LiveMode || base.PlayerOwner.Player.SelectedCharactersGUID.Count <= 0)
		{
			Back();
			return;
		}
		if (CharacterSelectionChanged())
		{
			Interactions interactions = Settings.Get<Interactions>();
			ulong interactionGroupGUIDFor = InteractionManager.Instance.GetInteractionGroupGUIDFor(interactions, base.PlayerOwner.Player.SelectedCharactersGUID, ClickedCharacterGUID);
			InteractionGroup interactionGroupByGUID = interactions.GetInteractionGroupByGUID(interactionGroupGUIDFor);
			ulong lotFromPosition = LotManager.Instance.GetLotFromPosition(base.PlayerOwner.Player.CurrentCharacterRaycastWorldPosition);
			bool flag = false;
			foreach (ulong item in base.PlayerOwner.Player.SelectedCharactersGUID)
			{
				if (InteractionManager.Instance.CanShowInteractionGroupInInteractionList(interactionGroupByGUID, null, base.PlayerOwner.Player.PlayerIndex, item, ClickedCharacterGUID, lotFromPosition))
				{
					flag = true;
				}
			}
			CurrentRootInteractionGroup = interactionGroupByGUID;
			if (flag)
			{
				Show(CurrentRootInteractionGroup, ClickedWorldPosition, ClickedItemInstanceID, ClickedCharacterGUID, null, 0uL);
			}
			else
			{
				Back();
			}
			return;
		}
		TMP_InputField inputFieldSearch = RootInteractionList.InputFieldSearch;
		if (inputFieldSearch.text != CurrentSearchTerms)
		{
			CurrentSearchTerms = inputFieldSearch.text;
			AddList(CurrentRootInteractionGroup, 0, null, null, 0uL);
		}
		Player player = PlayerManager.Instance.Players[0];
		SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(player.SelectedCharactersGUID[0]);
		bool flag2 = false;
		if (CurrentlyHoveredUIInteractionsListItem != null)
		{
			_previouslyHoveredUIInteractionsListItem = CurrentlyHoveredUIInteractionsListItem;
		}
		if (!player.IsInIntro && _previouslyHoveredUIInteractionsListItem != null)
		{
			bool flag3 = player.SelectedCharactersGUID.Count != 1;
			if (characterCurrentSocialGroup != null)
			{
				flag3 = characterCurrentSocialGroup.CharactersInGroup.Count != 1 || characterCurrentSocialGroup.CharactersInGroup[0] != player.SelectedCharactersGUID[0];
			}
			if (ClickedCharacterGUID != 0L && ClickedCharacterGUID != player.SelectedCharactersGUID[0])
			{
				flag3 = true;
			}
			if (flag3)
			{
				Func<AssetCharacter, bool> showXOverlayOnCharacter = delegate(AssetCharacter character)
				{
					InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(_previouslyHoveredUIInteractionsListItem.InteractionGroupItem.Interaction);
					if (interactionByGUID == null)
					{
						return false;
					}
					InteractionRequirementsCheckData checkData = InteractionManager.Instance.CreateInteractionRequirementsCheckData(character.GUID, ClickedCharacterGUID, ClickedItemInstanceID, ClickedLotGUID);
					LogStringBuilder logStringBuilder = new LogStringBuilder();
					return !InteractionManager.Instance.CanCharacterDoInteraction(interactionByGUID, checkData, CanCharacterDoInteractionState.QueuingInteraction, logStringBuilder);
				};
				RootInteractionList.SocialGroupMoreInfoPanel.UpdateVisualForUIInteraction(characterCurrentSocialGroup, showXOverlayOnCharacter);
				flag2 = true;
			}
		}
		if (RootInteractionList.SocialGroupMoreInfoPanel.gameObject.activeSelf != flag2)
		{
			RootInteractionList.SocialGroupMoreInfoPanel.gameObject.SetActive(flag2);
		}
		RootInteractionList.PanelItemButtons.SetActive(!IsCharacterInteraction && !inputFieldSearch.gameObject.activeInHierarchy && _IsOwnedByPlayer);
	}

	private bool CharacterSelectionChanged()
	{
		List<ulong> selectedCharactersGUID = base.PlayerOwner.Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != _charactersSelectedOnOpen.Length)
		{
			return true;
		}
		for (int i = 0; i < selectedCharactersGUID.Count; i++)
		{
			if (selectedCharactersGUID[i] != _charactersSelectedOnOpen[i])
			{
				return true;
			}
		}
		return false;
	}

	public UIInteractionsList AddList(InteractionGroup interactionGroup, int listDepth, RectTransform rectTransformToPlaceBeside = null, ItemObjectRoot itemRoot = null, ulong lotGUID = 0uL)
	{
		bool flag = listDepth == 0;
		UIInteractionLists.DeactivateAndPoolAllItemsAtIndexAndAfter(Mathf.Max(listDepth, 1));
		UIInteractionsList uIInteractionsList = (flag ? UIInteractionLists.GetItemAtIndex<UIInteractionsList>(0) : UIInteractionLists.CreateItem<UIInteractionsList>());
		uIInteractionsList.Init(this, interactionGroup, listDepth, flag, itemRoot, (ClickedCharacterGUID == 0L) ? _charactersSelectedOnOpen : new ulong[2]
		{
			_charactersSelectedOnOpen[0],
			ClickedCharacterGUID
		}, lotGUID, ClickedCharacterGUID);
		if (flag)
		{
			RectTransform rectTransformOfLayoutToRebuildForContentSizeFitter = uIInteractionsList.RectTransformOfLayoutToRebuildForContentSizeFitter;
			rectTransformOfLayoutToRebuildForContentSizeFitter.anchoredPosition = Vector2.zero;
			Vector3 vector = base.PlayerOwner.HybridCamera.Camera.WorldToViewportPoint(ClickedWorldPosition);
			rectTransformOfLayoutToRebuildForContentSizeFitter.anchorMin = vector;
			rectTransformOfLayoutToRebuildForContentSizeFitter.anchorMax = vector;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(uIInteractionsList.RectTransformOfLayoutToRebuildForContentSizeFitter);
		uIInteractionsList.RectTransformPlacement.Place(rectTransformToPlaceBeside, 0f, 0f, flag ? 120f : 32f);
		return uIInteractionsList;
	}

	public void ShowSearchField()
	{
		TMP_InputField inputFieldSearch = RootInteractionList.InputFieldSearch;
		inputFieldSearch.gameObject.SetActive(value: true);
		inputFieldSearch.Select();
		inputFieldSearch.ActivateInputField();
		inputFieldSearch.caretPosition = inputFieldSearch.text.Length;
	}

	public void ClearSearchField()
	{
		RootInteractionList.InputFieldSearch.gameObject.SetActive(value: false);
		RootInteractionList.InputFieldSearch.text = "";
	}

	public override void Back()
	{
		Hide();
	}

	protected override void OnHide()
	{
		UIInteractionLists.DeactivateAndPoolAllItems();
	}

	public void OpenCharacterOutfit()
	{
		UICharacterOutfits uICharacterOutfits = UI.Get<UICharacterOutfits>(base.PlayerOwnerIndex);
		uICharacterOutfits.PlayerOwner = base.PlayerOwner;
		uICharacterOutfits.Show(base.PlayerOwner.Player.GetSelectedCharacterGUID());
		Hide();
	}
}
