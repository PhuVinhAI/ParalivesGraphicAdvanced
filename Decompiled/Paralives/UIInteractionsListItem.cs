using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIInteractionsListItem : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public TranslatedText LabelInteractionUnitName;

	public Image ImageIcon;

	public Image ImageHasChildInteractionsIndicator;

	public Image ImageTopSeperatorLine;

	public ParaToggle ButtonPinInteraction;

	public ParaButtonAnimationBase ParaButtonAnimationShowPinInteractionOnHover;

	[Header("Right side panels")]
	public UIInteractionSuccessRate UIInteractionSuccessRate;

	public TooltipOpenerSimple Tooltip;

	public GameObject CostPanel;

	public TextMeshProUGUI CostLabel;

	public GameObject CooldownPanel;

	public TextMeshProUGUI CooldownLabel;

	private ItemObjectRoot _rootObject;

	private UIInteractionsList _uiInteractionsList;

	private bool _isGreyedOut;

	private ulong _cooldownStatusEffectGUID;

	public InteractionGroupItem InteractionGroupItem { get; private set; }

	private UIInteractions _ui => _uiInteractionsList.UIInteractions;

	public bool IsPinned
	{
		get
		{
			if (InteractionGroupItem.Type == InteractionItemType.Interaction)
			{
				return InteractionGroupItem.Interaction == _ui.CurrentPinnedInteraction;
			}
			return false;
		}
	}

	public bool IsTheSame(InteractionGroupItem interactionItem, ItemObjectRoot rootObject, bool isGreyedOut)
	{
		if (interactionItem == InteractionGroupItem && rootObject == _rootObject)
		{
			return isGreyedOut == _isGreyedOut;
		}
		return false;
	}

	public void Init(UIInteractionsList uiInteractionsList, InteractionGroupItem interactionGroupItem, bool isFirstItemInList, ItemObjectRoot rootObject = null, bool isGreyedOut = false, string greyedOutTooltip = "")
	{
		base.IsOn = false;
		_isGreyedOut = isGreyedOut;
		_uiInteractionsList = uiInteractionsList;
		InteractionGroupItem = interactionGroupItem;
		_rootObject = rootObject;
		CooldownPanel.SetActive(value: false);
		CostPanel.SetActive(value: false);
		_cooldownStatusEffectGUID = 0uL;
		Interactions interactions = Settings.Get<Interactions>();
		InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(interactionGroupItem.Interaction);
		InteractionGroup interactionGroupByGUID = interactions.GetInteractionGroupByGUID(interactionGroupItem.Group);
		if (interactionGroupItem.Type == InteractionItemType.Interaction && interactionByGUID != null)
		{
			LabelInteractionUnitName.Key = (interactionGroupItem.IsNestedNameDifferentThanInteractionName ? interactionGroupItem.NestedNameTranslationKey : interactionByGUID.TranslationKey);
			ActionUnit actionReferencedByInteraction = ActionManager.Instance.GetActionReferencedByInteraction(interactionByGUID.GUID);
			UIInteractionSuccessRate.Hide();
			if (actionReferencedByInteraction != null && actionReferencedByInteraction.Type == ActionUnitType.PickFromSuccessRate)
			{
				ulong selectedCharacterGUID = _ui.PlayerOwner.Player.GetSelectedCharacterGUID();
				ulong num = _ui.ClickedCharacterGUID;
				if (selectedCharacterGUID != 0L)
				{
					if (num == selectedCharacterGUID)
					{
						num = 0uL;
					}
					UIInteractionSuccessRate.Show(actionReferencedByInteraction.SuccessRateBaseLevel, actionReferencedByInteraction.SuccessRateModifiers.ToUlongArray(), selectedCharacterGUID, num, 0uL);
				}
			}
			bool flag = interactionByGUID.InteractionMenuIcon != 0;
			ImageIcon.gameObject.SetActive(flag);
			if (flag)
			{
				ImageIcon.sprite = AssetManager.Instance.GetSprite(interactionByGUID.InteractionMenuIcon);
			}
			if (interactionByGUID.InteractionUsabilityRules != null)
			{
				bool flag2 = false;
				float elapsedMinutes = 0f;
				bool flag3 = false;
				string text = "";
				InteractionUsabilityRule[] interactionUsabilityRules = interactionByGUID.InteractionUsabilityRules;
				foreach (InteractionUsabilityRule interactionUsabilityRule in interactionUsabilityRules)
				{
					if (interactionUsabilityRule.Requirement == null)
					{
						continue;
					}
					if (interactionUsabilityRule.ShowCooldownFromRequirements && interactionUsabilityRule.Requirement.Type == ContextRequirementType.HasStatusEffect && !interactionUsabilityRule.Requirement.MustBeTrue)
					{
						_cooldownStatusEffectGUID = interactionUsabilityRule.Requirement.StatusEffect;
						AssetCharacterStatusEffectSaveData statusEffectOnCharacter = StatusEffectManager.Instance.GetStatusEffectOnCharacter(AssetManager.Instance.GetCharacter(_ui.PlayerOwner.Player.GetSelectedCharacterGUID()), _cooldownStatusEffectGUID, new AddStatusEffectData(), force: true);
						if (statusEffectOnCharacter != null)
						{
							flag2 = true;
							elapsedMinutes = statusEffectOnCharacter.RemainingTimeInMinutes;
						}
					}
					if (!interactionUsabilityRule.ShowCostFromRequirements)
					{
						continue;
					}
					if (interactionUsabilityRule.Requirement.Type == ContextRequirementType.NeedValue)
					{
						flag3 = true;
						text = string.Format("{0} {1}", interactionUsabilityRule.Requirement.Value, TranslationManager.Get("Need_" + Settings.Get<Needs>().GetNeedByGUID(interactionUsabilityRule.Requirement.Need).DisplayName));
					}
					if (interactionUsabilityRule.Requirement.Type == ContextRequirementType.MoneyBalance)
					{
						flag3 = true;
						text = FormatService.GetMoney(interactionUsabilityRule.Requirement.Value);
					}
					if (interactionUsabilityRule.Requirement.Type == ContextRequirementType.CanPayFastTravelCost)
					{
						FastTravelMethod fastTravelMethodByGUID = Settings.Get<FastTravelMethods>().GetFastTravelMethodByGUID(interactionUsabilityRule.Requirement.FastTravelMethod);
						if (fastTravelMethodByGUID != null)
						{
							flag3 = true;
							text = FormatService.GetMoney(PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID.Count * fastTravelMethodByGUID.Cost);
						}
					}
				}
				if (flag2)
				{
					CooldownPanel.SetActive(value: true);
					CooldownLabel.text = FormatService.GetElapsedTimeFromMinutes(elapsedMinutes) ?? "";
				}
				if (flag3)
				{
					CostPanel.SetActive(value: true);
					CostLabel.text = text;
				}
			}
		}
		else if (interactionGroupItem.Type == InteractionItemType.Group && interactionGroupByGUID != null)
		{
			LabelInteractionUnitName.Key = interactionGroupByGUID.TranslationKey;
			ImageIcon.gameObject.SetActive(value: false);
		}
		base.Interactable = !isGreyedOut;
		Tooltip.TextToShow = (isGreyedOut ? greyedOutTooltip : "");
		ImageHasChildInteractionsIndicator.gameObject.SetActive(InteractionGroupItem.Type == InteractionItemType.Group);
		ImageTopSeperatorLine.gameObject.SetActive(!isFirstItemInList);
	}

	private void Update()
	{
		ButtonPinInteraction.IsOn = IsPinned;
		ParaButtonAnimationShowPinInteractionOnHover.enabled = base.Interactable && !IsPinned && InteractionGroupItem.Type == InteractionItemType.Interaction;
		if (IsPinned)
		{
			ButtonPinInteraction.gameObject.SetActive(value: true);
		}
		else if (InteractionGroupItem.Type == InteractionItemType.Group)
		{
			ButtonPinInteraction.gameObject.SetActive(value: false);
		}
		if (_cooldownStatusEffectGUID != 0L && CooldownPanel.activeInHierarchy)
		{
			AssetCharacterStatusEffectSaveData statusEffectOnCharacter = StatusEffectManager.Instance.GetStatusEffectOnCharacter(AssetManager.Instance.GetCharacter(_ui.PlayerOwner.Player.GetSelectedCharacterGUID()), _cooldownStatusEffectGUID, new AddStatusEffectData(), force: true);
			if (statusEffectOnCharacter != null)
			{
				CooldownLabel.text = FormatService.GetElapsedTimeFromMinutes(statusEffectOnCharacter.RemainingTimeInMinutes) ?? "";
				return;
			}
			_cooldownStatusEffectGUID = 0uL;
			CooldownPanel.SetActive(value: false);
		}
	}

	protected override void OnHoverGained()
	{
		base.OnHoverGained();
		_uiInteractionsList.UIInteractions.CurrentlyHoveredUIInteractionsListItem = this;
	}

	protected override void OnHoverLost()
	{
		base.OnHoverLost();
		_uiInteractionsList.UIInteractions.CurrentlyHoveredUIInteractionsListItem = null;
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		if (InteractionGroupItem.Type == InteractionItemType.Group)
		{
			InteractionGroup interactionGroupByGUID = Settings.Get<Interactions>().GetInteractionGroupByGUID(InteractionGroupItem.Group);
			_ui.AddList(interactionGroupByGUID, _uiInteractionsList.ListDepth + 1, RectTransform, _rootObject, 0uL);
			base.IsOn = true;
			Settings.Get<Audio>().LiveMode.AudioInteractionMenuSubmenuOpen.Play();
			return;
		}
		int playerOwnerIndex = _ui.PlayerOwnerIndex;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerOwnerIndex);
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(InteractionGroupItem.Interaction);
		if (interactionByGUID.InteractionUsesItemFromInventory)
		{
			_ui.Hide();
			UI.Get<UIInventory>(playerOwnerIndex).Show();
			UI.Get<UIInventory>(playerOwnerIndex).InitGifting(ClickedInteraction);
			return;
		}
		if (interactionByGUID.SkinnedInteractionType == SkinnedInteractionTypes.ShowSkinMenu)
		{
			_ui.Hide();
			ulong lotGUID = ((_rootObject == null) ? 0 : _rootObject.LotPlacedOnGUID);
			UI.Get<UIGenericSkinChoices>(playerOwnerIndex).Show();
			UI.Get<UIGenericSkinChoices>(playerOwnerIndex).Init(interactionByGUID.ItemSkinType, ClickedInteraction, _ui.PlayerOwner.Player.SelectedCharactersGUID, lotGUID);
			return;
		}
		Skins skins = Settings.Get<Skins>();
		ulong skinGUID = 0uL;
		if (interactionByGUID.SkinnedInteractionType == SkinnedInteractionTypes.InjectSkin)
		{
			skinGUID = interactionByGUID.ItemSkinGUID;
		}
		else if (interactionByGUID.SkinnedInteractionType == SkinnedInteractionTypes.PickRandomSkinType)
		{
			skinGUID = skins.GetRandomSkinByType(interactionByGUID.ItemSkinType);
		}
		else if (interactionByGUID.SkinnedInteractionType == SkinnedInteractionTypes.PickRandomSkinTypeOfSkillAtHighestLevel)
		{
			skinGUID = skins.GetRandomHighestLevelSkinOfTypeBySkill(interactionByGUID.ItemSkinType, interactionByGUID.SkinSkillRequirementProperty, _ui.PlayerOwner.Player.GetSelectedCharacterGUID());
		}
		else if (interactionByGUID.SkinnedInteractionType == SkinnedInteractionTypes.PickRandomKnownSkinOfType)
		{
			skinGUID = skins.GetRandomKnownSkin(interactionByGUID.ItemSkinType, _ui.PlayerOwner.Player.GetSelectedCharacterGUID());
		}
		ClickedInteraction(skinGUID);
		if (hybridPlayer.IsUsingGamePad || !InputManager.Shift)
		{
			_ui.Hide();
		}
	}

	public void ClickedInteraction(ulong skinGUID)
	{
		int playerOwnerIndex = _ui.PlayerOwnerIndex;
		ulong num = ((_rootObject == null) ? 0 : _rootObject.LotPlacedOnGUID);
		if (StoryboardManager.Instance.IsCurrentlyEditingAStoryboard)
		{
			StoryboardManager.Instance.CreateInteractionStoryboardElement(InteractionGroupItem.Interaction, _ui.ClickedWorldPosition, _ui.ClickedItemInstanceID, _ui.ClickedCharacterGUID, num);
			return;
		}
		InteractionTarget target = new InteractionTarget
		{
			WorldPosition = _ui.ClickedWorldPosition,
			CharacterGUID = _ui.ClickedCharacterGUID,
			ItemInstanceID = _ui.ClickedItemInstanceID,
			ItemSlotsGUID = null
		};
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(target.ItemInstanceID);
		if (itemByInstanceID != null)
		{
			if (itemByInstanceID.PathfindingImpact == PathfindingImpact.CanBeWalkedOn && (_uiInteractionsList.InteractionGroup.GUID == Settings.Get<Interactions>().FloorInteractions || _ui.CurrentRootInteractionGroup.GUID == Settings.Get<Interactions>().FloorInteractions))
			{
				target.ItemInstanceID = -1;
			}
			if (itemByInstanceID.IsImpostorForLot != 0L)
			{
				num = itemByInstanceID.IsImpostorForLot;
				target.WorldPosition = PathfindingManager.Instance.FindRandomPositionInLot(LotManager.Instance.GetLotByGUID(num), PathfindingManager.FindRandomPositionValidPositions.NearFrontSegment).position;
			}
		}
		InteractionManager.Instance.AddToInteractionQueueOfSelectedCharactersFromPlayerInput(playerOwnerIndex, InteractionGroupItem.Interaction, target, num, skinGUID);
	}

	public void TogglePin()
	{
		if (IsPinned)
		{
			_ui.CurrentPinnedInteraction = 0uL;
		}
		else
		{
			_ui.CurrentPinnedInteraction = InteractionGroupItem.Interaction;
		}
		InteractionManager.Instance.SetPinnedInteraction(_ui.CurrentRootInteractionGroup.GUID, InteractionGroupItem.Interaction, IsPinned);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(InteractionGroupItem.Interaction, "Interaction");
	}
}
