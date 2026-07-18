using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class UIEquipmentItem : UIListItemBase
{
	[Header("References")]
	public Image ImageEquipmentIcon;

	public Image ImageBorder;

	public TextMeshProUGUI LabelName;

	public GameObject ButtonColor;

	public GameObject ButtonVariants;

	public GameObject ButtonLayers;

	public GameObject ButtonDecals;

	public UISwatchThumbnail UISwatchThumbnail;

	public TooltipOpenerSimple TooltipEquipmentName;

	public Button ButtonAlternateZOrder;

	public Image ButtonAlternateZOrderImage;

	public GameObject FromWorkshop;

	[Header("Tooltips")]
	public TooltipOpenerSimple AlternateZOrderTooltip;

	[Header("Colors")]
	public Color ColorIsEquipped;

	public Color ColorIsNotEquipped;

	private UICharacterCreatorContextualList _uiCharacterCreator;

	private Color[] _currentColors;

	private ulong _currentPattern;

	private ulong _overrideSecondaryLayerGUID;

	private Color[] _currentSecondaryColors;

	private ulong _currentSecondaryPatternGUID;

	private ulong _globalColorTag;

	private Color[] _currentGlobalColors;

	private bool _iconSet;

	private bool _forceRefresh;

	private ulong _hoveredFirstPatternGUID;

	private ulong _isEquippedAsASecondaryLayerOf;

	private ulong _initialEquipmentGUID;

	private ulong _currentDecalSectionGUID;

	private Color[] _hoveredFirstSwatchColors;

	private Swatch _previousSwatch;

	private bool _hasAlternateZOrder;

	private bool _canChangeAlternateZOrder;

	private bool _usesAlternateZOrder;

	private bool _hasGlobalSwatch;

	private Equipment _equipmentSetting;

	private Translations _translation;

	private AssetCharacter _character;

	public EquipmentItem Equipment { get; set; }

	public int PlayerOwnerIndex { get; set; }

	public UICharacterCreatorContextualListHeader UICharacterCreatorAsymmetricalEquipments { get; set; }

	public UICharacterCreatorDecalPositions UICharacterCreatorDecalPositions { get; set; }

	public UICharacterCreatorGlobalSwatches UICharacterCreatorGlobalSwatches { get; set; }

	public HybridPlayer PlayerOwner => PlayerManager.Instance.GetHybridPlayer(PlayerOwnerIndex);

	public bool IsAsymmetricalEquipment => UICharacterCreatorAsymmetricalEquipments != null;

	public bool IsSecondaryItem => EquipmentManager.Instance.GetIsEquipped(_character, Equipment.GUID, includeVariants: true, asSecondaryLayer: true);

	public event UserChangedSecondaryEquipment ActionUserChangedSecondaryEquipment;

	public bool Init(EquipmentItem equipment, int playerOwnerIndex, UICharacterCreatorContextualListHeader uiAsymmetricalEquipments, ulong isEquippedAsASecondaryLayerOf = 0uL, UserChangedSecondaryEquipment userChangedSecondaryEquipment = null, UICharacterCreatorGlobalSwatches uiGlobalSwatches = null, Color[] colorsForVariant = null, ulong patternForVariant = 0uL)
	{
		_character = AssetManager.Instance.GetCharacter(PlayerOwner.Player.GetSelectedCharacterGUID());
		_equipmentSetting = Settings.Get<Equipment>();
		_translation = Settings.Get<Translations>();
		if (_initialEquipmentGUID == 0L)
		{
			_initialEquipmentGUID = equipment.GUID;
		}
		Equipment = equipment;
		if (CheckIfVariantIsEquipped())
		{
			return true;
		}
		FromWorkshop.SetActive(equipment.CustomModGUID > 1 && SteamworksService.GetAssetWorkshopStatus(ModManager.Instance.GetAssetModByGUID(equipment.CustomModGUID)) == SteamworksService.ModWorkshopStatus.WorkshopSubscribed);
		_currentColors = null;
		_currentPattern = 0uL;
		_overrideSecondaryLayerGUID = 0uL;
		_currentSecondaryColors = null;
		_currentSecondaryPatternGUID = 0uL;
		_globalColorTag = 0uL;
		_currentGlobalColors = null;
		_iconSet = false;
		PlayerOwnerIndex = playerOwnerIndex;
		UICharacterCreatorAsymmetricalEquipments = uiAsymmetricalEquipments;
		_isEquippedAsASecondaryLayerOf = isEquippedAsASecondaryLayerOf;
		this.ActionUserChangedSecondaryEquipment = userChangedSecondaryEquipment;
		UICharacterCreatorGlobalSwatches = uiGlobalSwatches;
		_hasGlobalSwatch = UICharacterCreatorGlobalSwatches != null;
		LabelName.text = Equipment.DisplayName;
		TooltipEquipmentName.enabled = false;
		bool isEquipped = GetIsEquipped();
		if (!_hasGlobalSwatch)
		{
			Swatch swatch = null;
			if (Equipment.DefaultSwatch != 0L)
			{
				swatch = SwatchManager.SwatchSettings.GetSwatchByGUID(Equipment.DefaultSwatch);
			}
			if (Equipment.SwatchGroup != 0L && swatch == null)
			{
				swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(Equipment.SwatchGroup);
			}
			ulong hoveredFirstPatternGUID = 0uL;
			Color[] hoveredFirstSwatchColors = SwatchManager.Instance.GetNullColors();
			if (swatch != null)
			{
				hoveredFirstSwatchColors = swatch.GetColors();
				hoveredFirstPatternGUID = swatch.Pattern;
			}
			if (isEquipped)
			{
				hoveredFirstSwatchColors = GetEquippedEquipment().Colors;
				hoveredFirstPatternGUID = GetEquippedEquipment().PatternGUID;
			}
			if (colorsForVariant != null)
			{
				hoveredFirstSwatchColors = colorsForVariant;
			}
			if (patternForVariant != 0L)
			{
				hoveredFirstPatternGUID = patternForVariant;
			}
			_currentColors = (_hoveredFirstSwatchColors = hoveredFirstSwatchColors);
			_currentPattern = (_hoveredFirstPatternGUID = hoveredFirstPatternGUID);
		}
		else
		{
			BodySides side = BodySides.Unspecified;
			if (UICharacterCreatorAsymmetricalEquipments != null)
			{
				if (UICharacterCreatorAsymmetricalEquipments.IsLeftLimb)
				{
					side = BodySides.Left;
				}
				if (UICharacterCreatorAsymmetricalEquipments.IsRightLimb)
				{
					side = BodySides.Right;
				}
			}
			Color[] globalColorColors = GlobalColorManager.Instance.GetGlobalColorColors(_character, GetGlobalSwatch(), side);
			if (!SwatchManager.Instance.CompareColors(globalColorColors, _currentGlobalColors))
			{
				_currentColors = globalColorColors;
				_globalColorTag = GetGlobalSwatch();
				_currentGlobalColors = globalColorColors;
			}
		}
		if (isEquipped)
		{
			SaveDataCharacterEquipment secondaryLayerEquipment = EquipmentManager.Instance.GetSecondaryLayerEquipment(_character, Equipment.GUID);
			if (secondaryLayerEquipment != null)
			{
				_overrideSecondaryLayerGUID = secondaryLayerEquipment.EquipmentGUID;
				_currentSecondaryColors = secondaryLayerEquipment.Colors;
				_currentSecondaryPatternGUID = secondaryLayerEquipment.PatternGUID;
			}
		}
		InitAlternateZOrder(isEquipped);
		RefreshItemVisual();
		RefreshEquipmentThumbnail(init: true);
		return EquipmentManager.Instance.GetIsEquipped(_character, equipment.GUID, includeVariants: true);
	}

	private void InitAlternateZOrder(bool isEquipped)
	{
		_hasAlternateZOrder = false;
		_canChangeAlternateZOrder = false;
		_usesAlternateZOrder = false;
		ulong alternateZOrder = Equipment.GetAlternateZOrder();
		_hasAlternateZOrder = alternateZOrder != 0;
		if (_hasAlternateZOrder)
		{
			if (isEquipped)
			{
				_usesAlternateZOrder = GetEquippedEquipment().UsesAlternateZOrder;
			}
			_canChangeAlternateZOrder = EquipmentManager.Instance.CanChangeToAlternateZOrder(_character, alternateZOrder);
			AlternateZOrderTooltip.TranslationKeyOfTextToShow = (_canChangeAlternateZOrder ? "UIEquipment_TooltipAlternateZOrder" : "UIEquipment_TooltipAlternateZOrderDisabled");
			ButtonAlternateZOrder.interactable = _canChangeAlternateZOrder;
			SetZOrderSprite();
		}
	}

	private void SetZOrderSprite()
	{
		ButtonAlternateZOrderImage.sprite = _equipmentSetting.GetIconByZOrder(_usesAlternateZOrder ? Equipment.GetAlternateZOrder() : Equipment.GetCurrentZOrder());
	}

	private void Update()
	{
		_character = AssetManager.Instance.GetCharacter(PlayerOwner.Player.GetSelectedCharacterGUID());
		if (_character == null)
		{
			return;
		}
		CheckIfVariantIsEquipped();
		if (!_hasGlobalSwatch)
		{
			return;
		}
		BodySides side = BodySides.Unspecified;
		if (UICharacterCreatorAsymmetricalEquipments != null)
		{
			if (UICharacterCreatorAsymmetricalEquipments.IsLeftLimb)
			{
				side = BodySides.Left;
			}
			if (UICharacterCreatorAsymmetricalEquipments.IsRightLimb)
			{
				side = BodySides.Right;
			}
		}
		Color[] globalColorColors = GlobalColorManager.Instance.GetGlobalColorColors(_character, GetGlobalSwatch(), side);
		if (!SwatchManager.Instance.CompareColors(globalColorColors, _currentGlobalColors))
		{
			_currentColors = globalColorColors;
			_globalColorTag = GetGlobalSwatch();
			_currentGlobalColors = globalColorColors;
			RefreshEquipmentThumbnail();
		}
	}

	private bool CheckIfVariantIsEquipped()
	{
		ulong num = EquipmentManager.Instance.GetVariantGUID(_character, Equipment.GUID, GetSelectedDecalSection());
		if (num == 0L)
		{
			num = _initialEquipmentGUID;
		}
		if (num != Equipment.GUID)
		{
			Init(EquipmentManager.Instance.GetEquipmentPieceByGUID(num), PlayerOwnerIndex, UICharacterCreatorAsymmetricalEquipments, _isEquippedAsASecondaryLayerOf, null, null, _currentColors.Copy(), _currentPattern);
			return true;
		}
		return false;
	}

	private void LateUpdate()
	{
		if (_character != null)
		{
			RefreshItemVisual();
		}
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		if (Input.GetKey(KeyCode.LeftControl))
		{
			_forceRefresh = true;
			RefreshEquipmentThumbnail();
		}
		else
		{
			ToggleIsEquipped(Equipment.GUID, includeVariant: true, _isEquippedAsASecondaryLayerOf);
		}
	}

	private bool IsSecondaryLayerDefault()
	{
		if (_overrideSecondaryLayerGUID == 0L)
		{
			return true;
		}
		EquipmentItem equipmentByGUID = _equipmentSetting.GetEquipmentByGUID(Equipment.GUID);
		if (equipmentByGUID.SecondaryPiecesOfEquipment == null || equipmentByGUID.SecondaryPiecesOfEquipment.Length == 0)
		{
			return true;
		}
		if (equipmentByGUID.SecondaryPiecesOfEquipment[0] != _overrideSecondaryLayerGUID)
		{
			return false;
		}
		_equipmentSetting.GetEquipmentByGUID(_overrideSecondaryLayerGUID);
		if (_currentSecondaryPatternGUID != 0L)
		{
			return false;
		}
		Color[] colors = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(equipmentByGUID.SwatchGroup).GetColors();
		if (_currentSecondaryColors != null && colors != null && SwatchManager.Instance.CompareColors(_currentSecondaryColors, colors))
		{
			return false;
		}
		return true;
	}

	private void RegenerateThumbnail(bool writeOnDisk = true)
	{
		CharacterThumbnailManager.Instance.CreateRequest(0uL, Equipment.GUID, 0uL, 0uL, OnThumbnailCreated, _currentColors, _currentPattern, _overrideSecondaryLayerGUID, GetSelectedDecalSection(), writeOnDisk, _currentSecondaryColors, _currentSecondaryPatternGUID, _globalColorTag, _currentGlobalColors);
	}

	private void OnThumbnailCreated(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture)
	{
		_iconSet = false;
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.one * 0.5f);
		ClearThumbnail();
		ImageEquipmentIcon.sprite = sprite;
	}

	private void ToggleIsEquipped(ulong equipmentGUID, bool includeVariant, ulong isEquippedAsASecondaryLayerOf = 0uL)
	{
		bool flag = EquipmentManager.Instance.GetIsEquipped(_character, equipmentGUID, includeVariant);
		if (GetEquippedEquipment() == null || !flag)
		{
			UISwatchSelection uISwatchSelection = UI.Get<UISwatchSelection>(PlayerOwnerIndex);
			if (uISwatchSelection.IsVisible)
			{
				uISwatchSelection.Hide();
			}
		}
		ulong num = 0uL;
		if (Equipment.IsDecal)
		{
			num = GetSelectedDecalSection();
		}
		if (IsAsymmetricalEquipment && !UICharacterCreatorAsymmetricalEquipments.IsBoth)
		{
			if (UICharacterCreatorAsymmetricalEquipments.IsLeftLimb)
			{
				flag = EquipmentManager.Instance.GetIsEquippedOnSide(_character, equipmentGUID, BodySides.Left);
			}
			else if (UICharacterCreatorAsymmetricalEquipments.IsRightLimb)
			{
				flag = EquipmentManager.Instance.GetIsEquippedOnSide(_character, equipmentGUID, BodySides.Right);
			}
		}
		if (Equipment.IsDecal)
		{
			flag = EquipmentManager.Instance.GetIsEquippedInDecalSection(_character, equipmentGUID, num);
		}
		if (_isEquippedAsASecondaryLayerOf == 0L && EquipmentManager.Instance.GetIsEquipped(_character, Equipment.GUID, includeVariants: true, asSecondaryLayer: true))
		{
			flag = false;
		}
		bool flag2 = EquipmentManager.Instance.CanUnequip(equipmentGUID);
		if (flag && (!flag2 || isEquippedAsASecondaryLayerOf != 0L))
		{
			return;
		}
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		AudioEquipmentCategory audioEquipmentCategory = characterCreatorTags.DefaultAudioEquipmentCategory;
		bool flag3 = false;
		UlongAndGuid ulongAndGuid = Equipment.Tags.FirstOrDefault();
		while (!flag3 && ulongAndGuid != 0uL)
		{
			CharacterCreatorTag tagByGUID = characterCreatorTags.GetTagByGUID(ulongAndGuid);
			if (tagByGUID.AudioEquipmentCategory != AudioEquipmentCategory.Undefined)
			{
				flag3 = true;
				audioEquipmentCategory = tagByGUID.AudioEquipmentCategory;
			}
			if (!flag3)
			{
				ulongAndGuid = characterCreatorTags.GetParent(ulongAndGuid);
			}
		}
		List<BodySides> list = new List<BodySides>();
		if (IsAsymmetricalEquipment)
		{
			if (UICharacterCreatorAsymmetricalEquipments.IsBoth)
			{
				list.Add(BodySides.Left);
				list.Add(BodySides.Right);
			}
			else
			{
				if (UICharacterCreatorAsymmetricalEquipments.IsLeftLimb)
				{
					list.Add(BodySides.Left);
				}
				if (UICharacterCreatorAsymmetricalEquipments.IsRightLimb)
				{
					list.Add(BodySides.Right);
				}
			}
		}
		if (list.Count == 0)
		{
			list.Add(BodySides.Unspecified);
		}
		int actionID = UndoRedoManager.Instance.GenerateID(PlayerOwnerIndex);
		ulong selectedCharacterGUID = PlayerOwner.Player.GetSelectedCharacterGUID();
		if (flag)
		{
			switch (audioEquipmentCategory)
			{
			case AudioEquipmentCategory.Clothing:
				Settings.Get<Audio>().CharacterCreator.AudioUnequipClothing.Play();
				break;
			case AudioEquipmentCategory.Hair:
				Settings.Get<Audio>().CharacterCreator.AudioUnequipHair.Play();
				break;
			case AudioEquipmentCategory.Accessory:
				Settings.Get<Audio>().CharacterCreator.AudioUnequipAccessory.Play();
				break;
			case AudioEquipmentCategory.Makeup:
				Settings.Get<Audio>().CharacterCreator.AudioUnequipMakeup.Play();
				break;
			case AudioEquipmentCategory.General:
				Settings.Get<Audio>().CharacterCreator.AudioUnequipGeneralItem.Play();
				break;
			}
			SaveDataCharacterEquipment equippedEquipment = GetEquippedEquipment();
			foreach (BodySides item in list)
			{
				EquipmentManager.Instance.EquipOrUnequipEquipment(_character, equippedEquipment.EquipmentGUID, toEquip: false, item, num, null, 0uL, -1, 0uL, 0uL, null, 0uL);
				UndoRedoManager.Instance.AddAction(new SetEquipmentAction
				{
					ActionID = actionID,
					CharacterGUID = selectedCharacterGUID,
					EquipmentGUID = equippedEquipment.EquipmentGUID,
					SetValue = false,
					Colors = equippedEquipment.Colors,
					Opacity = equippedEquipment.Opacity,
					PatternGUID = _currentPattern,
					Side = item,
					SelectedDecalSection = num
				}, PlayerOwnerIndex);
			}
			CheckToUnequipDecalItem();
		}
		else
		{
			switch (audioEquipmentCategory)
			{
			case AudioEquipmentCategory.Clothing:
				Settings.Get<Audio>().CharacterCreator.AudioEquipClothing.Play();
				break;
			case AudioEquipmentCategory.Hair:
				Settings.Get<Audio>().CharacterCreator.AudioEquipHair.Play();
				break;
			case AudioEquipmentCategory.Accessory:
				Settings.Get<Audio>().CharacterCreator.AudioEquipAccessory.Play();
				break;
			case AudioEquipmentCategory.Makeup:
				Settings.Get<Audio>().CharacterCreator.AudioEquipMakeup.Play();
				break;
			case AudioEquipmentCategory.General:
				Settings.Get<Audio>().CharacterCreator.AudioEquipGeneralItem.Play();
				break;
			}
			Player player = PlayerManager.Instance.HybridPlayer1.Player;
			if (Time.unscaledTime - player.LastTimePlayedCharacterCreatorReactionAnimation >= 5f)
			{
				UlongAndGuid ulongAndGuid2 = Equipment.Tags.FirstOrDefault();
				while (ulongAndGuid2 != 0uL)
				{
					CharacterCreatorTag tagByGUID2 = characterCreatorTags.GetTagByGUID(ulongAndGuid2);
					if (tagByGUID2.AnimationsToPlayOnEquip != null && tagByGUID2.AnimationsToPlayOnEquip.Length != 0)
					{
						List<AnimationToPlayOnEquip> list2 = new List<AnimationToPlayOnEquip>();
						AnimationToPlayOnEquip[] animationsToPlayOnEquip = tagByGUID2.AnimationsToPlayOnEquip;
						foreach (AnimationToPlayOnEquip animationToPlayOnEquip in animationsToPlayOnEquip)
						{
							if (animationToPlayOnEquip.CharacterRequirements != 0L && !CharacterManager.Instance.CharacterHasCharacterRequirement(player.GetSelectedCharacterGUID(), animationToPlayOnEquip.CharacterRequirements))
							{
								continue;
							}
							bool flag4 = true;
							if (animationToPlayOnEquip.Requirements != null)
							{
								ContextData data = new ContextData
								{
									CharacterGUID = player.GetSelectedCharacterGUID()
								};
								for (int j = 0; j < animationToPlayOnEquip.Requirements.Length; j++)
								{
									if (!ContextEvaluationManager.Instance.Evaluate(animationToPlayOnEquip.Requirements[j], data))
									{
										flag4 = false;
										break;
									}
								}
							}
							if (flag4)
							{
								list2.Add(animationToPlayOnEquip);
							}
						}
						if (list2.Count > 0)
						{
							int index = UnityEngine.Random.Range(0, list2.Count);
							ulong animationToPlay = list2[index].AnimationToPlay;
							if (animationToPlay != player.LastPlayedCharacterCreatorReactionAnimation || (list2.Count == 1 && UnityEngine.Random.Range(0f, 1f) < 0.25f))
							{
								player.CharacterCreatorReactionAnimationToPlay = animationToPlay;
								player.LastTimePlayedCharacterCreatorReactionAnimation = Time.unscaledTime;
							}
						}
						break;
					}
					ulongAndGuid2 = characterCreatorTags.GetParent(ulongAndGuid2);
				}
			}
			foreach (BodySides item2 in list)
			{
				var (list3, list4) = EquipmentManager.Instance.EquipOrUnequipEquipment(_character, equipmentGUID, toEquip: true, item2, GetSelectedDecalSection(), _currentColors, _currentPattern, -1, isEquippedAsASecondaryLayerOf, _overrideSecondaryLayerGUID, overrideSecondaryEquipmentPatternGUID: _currentSecondaryPatternGUID, overrideSecondaryEquipmentColors: _currentSecondaryColors);
				foreach (SaveDataCharacterEquipment item3 in list3)
				{
					UndoRedoManager.Instance.AddAction(new SetEquipmentAction
					{
						ActionID = actionID,
						CharacterGUID = selectedCharacterGUID,
						EquipmentGUID = item3.EquipmentGUID,
						Colors = item3.Colors,
						Opacity = item3.Opacity,
						PatternGUID = item3.PatternGUID,
						SetValue = true,
						Side = item2,
						SelectedDecalSection = GetSelectedDecalSection(),
						IsEquippedAsASecondaryLayerOf = item3.IsEquippedAsASecondaryLayerOf
					}, PlayerOwnerIndex);
				}
				foreach (SaveDataCharacterEquipment item4 in list4)
				{
					UndoRedoManager.Instance.AddAction(new SetEquipmentAction
					{
						ActionID = actionID,
						CharacterGUID = selectedCharacterGUID,
						EquipmentGUID = item4.EquipmentGUID,
						Colors = item4.Colors,
						Opacity = item4.Opacity,
						PatternGUID = item4.PatternGUID,
						SetValue = false,
						Side = item2,
						SelectedDecalSection = GetSelectedDecalSection(),
						IsEquippedAsASecondaryLayerOf = item4.IsEquippedAsASecondaryLayerOf
					}, PlayerOwnerIndex);
				}
			}
			this.ActionUserChangedSecondaryEquipment?.Invoke(Equipment.GUID, _currentColors, _currentPattern);
			CheckToResetDecal();
		}
		CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID).Visual.IsSaveDirty = true;
		UICharacterOutfits uICharacterOutfits = UI.Get<UICharacterCreator>(PlayerOwnerIndex).UICharacterOutfits;
		if (uICharacterOutfits.IsVisible)
		{
			uICharacterOutfits.RefreshCurrentOutfitUI();
		}
	}

	private void CheckToResetDecal()
	{
		if (Equipment.IsDecal)
		{
			int2 defaultPosition = Equipment.GetDefaultPosition(GetSelectedDecalSection());
			GetEquippedEquipment().Position = new Vector2(defaultPosition.x, defaultPosition.y);
			EquipmentManager.Instance.SetEquipmentDirty(_character, Equipment.GUID);
		}
	}

	private bool GetIsEquipped()
	{
		bool flag = EquipmentManager.Instance.GetIsEquipped(_character, Equipment.GUID, includeVariants: true);
		if (_isEquippedAsASecondaryLayerOf == 0L && EquipmentManager.Instance.GetIsEquipped(_character, Equipment.GUID, includeVariants: true, asSecondaryLayer: true))
		{
			flag = false;
		}
		if (Equipment.IsDecal)
		{
			flag = GetSelectedDecalSection() != 0L && EquipmentManager.Instance.GetIsEquippedInDecalSection(_character, Equipment.GUID, GetSelectedDecalSection(), includeVariants: true);
		}
		if (IsAsymmetricalEquipment)
		{
			flag = EquipmentManager.Instance.GetIsEquippedAsymmetrical(_character, Equipment.GUID, flag, UICharacterCreatorAsymmetricalEquipments);
		}
		else if (flag)
		{
			EquipmentManager.Instance.UpdateEquipmentToBeNonAsymmetrical(_character, Equipment.GUID);
		}
		return flag;
	}

	private void RefreshItemVisual()
	{
		bool isEquipped = GetIsEquipped();
		SaveDataCharacterEquipment equippedEquipment = GetEquippedEquipment();
		ImageBorder.color = (isEquipped ? ColorIsEquipped : ColorIsNotEquipped);
		bool hasGlobalSwatch = _hasGlobalSwatch;
		ButtonColor.SetActive(Equipment.ShowSwatch && isEquipped && equippedEquipment.Colors != null && equippedEquipment.Colors.Length != 0 && !hasGlobalSwatch && Equipment.Textures != null && Equipment.Textures.Length != 0);
		if (ButtonColor.activeInHierarchy)
		{
			UISwatchThumbnail.ShowThumbnail(Equipment.SwatchThumbnailType, Equipment.SwatchGroup);
			UISwatchThumbnail.UpdateThumbnailColors(equippedEquipment.Colors, equippedEquipment.PatternGUID);
		}
		EquipmentItem equipmentPieceByGUID = EquipmentManager.Instance.GetEquipmentPieceByGUID(_initialEquipmentGUID);
		bool flag = false;
		if (equipmentPieceByGUID != null)
		{
			flag = equipmentPieceByGUID.EquipmentVariants != null && equipmentPieceByGUID.EquipmentVariants.Length != 0;
		}
		ButtonDecals.SetActive(isEquipped && Equipment.IsDecal);
		ButtonVariants.SetActive(isEquipped && flag);
		ButtonLayers.SetActive(isEquipped && Equipment.SecondaryPiecesOfEquipment != null && Equipment.SecondaryPiecesOfEquipment.Length != 0);
		ButtonAlternateZOrder.gameObject.SetActive(isEquipped && _hasAlternateZOrder);
		if (isEquipped && !SwatchManager.Instance.CompareColors(GetEquippedEquipment().Colors, _currentColors) && !UI.Get<UISwatchSelection>(PlayerOwnerIndex).IsVisible && !hasGlobalSwatch)
		{
			_currentColors = GetEquippedEquipment().Colors;
			_currentPattern = GetEquippedEquipment().PatternGUID;
			RefreshEquipmentThumbnail();
		}
		if (isEquipped && Equipment.IsDecal && GetSelectedDecalSection() != _currentDecalSectionGUID)
		{
			_currentColors = GetEquippedEquipment().Colors;
			_currentDecalSectionGUID = GetSelectedDecalSection();
			_iconSet = false;
		}
		ImageEquipmentIcon.gameObject.SetActive(ImageEquipmentIcon.sprite != null);
		LabelName.gameObject.SetActive(ImageEquipmentIcon.sprite == null);
		if (isEquipped && _hasAlternateZOrder && _canChangeAlternateZOrder && _usesAlternateZOrder != GetEquippedEquipment().UsesAlternateZOrder)
		{
			_usesAlternateZOrder = GetEquippedEquipment().UsesAlternateZOrder;
			SetZOrderSprite();
		}
	}

	private void RefreshEquipmentThumbnail(bool init = false)
	{
		if (_hasGlobalSwatch && !init && !_forceRefresh)
		{
			return;
		}
		_iconSet = true;
		if (Equipment.TextureIconGUID != 0L)
		{
			ImageEquipmentIcon.sprite = AssetManager.Instance.GetSprite(Equipment.TextureIconGUID);
		}
		else
		{
			Swatch swatch = SwatchManager.SwatchSettings.GetSwatchByGUID(Equipment.DefaultSwatch);
			if ((Equipment.DefaultSwatch == 0L || swatch == null) && Equipment.SwatchGroup != 0L)
			{
				swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(Equipment.SwatchGroup);
			}
			Color[] colorsB = ((swatch != null) ? swatch.GetColors() : SwatchManager.Instance.GetNullColors());
			if (_hasGlobalSwatch && _currentColors == null)
			{
				return;
			}
			string equipmentThumbnailPath = ThumbnailManager.GetEquipmentThumbnailPath(Equipment.GUID);
			Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(equipmentThumbnailPath);
			if (_forceRefresh)
			{
				ThumbnailManager.Instance.DeleteThumbnailAtPath(equipmentThumbnailPath);
			}
			bool flag = _currentColors == null || SwatchManager.Instance.CompareColors(_currentColors, colorsB);
			bool flag2 = flag && IsSecondaryLayerDefault();
			if (!_hasGlobalSwatch && !flag2)
			{
				RegenerateThumbnail(writeOnDisk: false);
			}
			else if (_forceRefresh || (flag && !init && thumbnailAtPath == null))
			{
				RegenerateThumbnail();
			}
			else
			{
				ClearThumbnail();
				ImageEquipmentIcon.sprite = thumbnailAtPath;
			}
		}
		_forceRefresh = false;
	}

	private ulong GetGlobalSwatch()
	{
		return UICharacterCreatorGlobalSwatches.Tag.GUID;
	}

	public SaveDataCharacterEquipment GetEquippedEquipment()
	{
		SaveDataCharacterEquipment result = EquipmentManager.Instance.GetEquippedEquipement(_character, Equipment.GUID);
		if (IsAsymmetricalEquipment)
		{
			if (UICharacterCreatorAsymmetricalEquipments.IsBoth)
			{
				result = EquipmentManager.Instance.GetEquippedEquipement(_character, Equipment.GUID, BodySides.Left);
			}
			else if (UICharacterCreatorAsymmetricalEquipments.IsLeftLimb)
			{
				result = EquipmentManager.Instance.GetEquippedEquipement(_character, Equipment.GUID, BodySides.Left);
			}
			else if (UICharacterCreatorAsymmetricalEquipments.IsRightLimb)
			{
				result = EquipmentManager.Instance.GetEquippedEquipement(_character, Equipment.GUID, BodySides.Right);
			}
		}
		if (Equipment.IsDecal)
		{
			result = EquipmentManager.Instance.GetEquippedInDecalSection(_character, Equipment.GUID, GetSelectedDecalSection());
		}
		return result;
	}

	public void OnButtonAlternateZOrderClicked()
	{
		SaveDataCharacterEquipment equippedEquipment = GetEquippedEquipment();
		bool newValue = (equippedEquipment.UsesAlternateZOrder = !equippedEquipment.UsesAlternateZOrder);
		EquipmentManager.Instance.SetEquipmentDirty(_character, Equipment.GUID);
		UndoRedoManager.Instance.AddAction(new AlternateZOrderAction
		{
			AssetCharacterGUID = _character.GUID,
			EquipmentGUID = Equipment.GUID,
			NewValue = newValue
		}, PlayerOwnerIndex);
	}

	public void OnButtonLayerClicked(RectTransform rectTransform)
	{
		UISwatchSelection uISwatchSelection = UI.Get<UISwatchSelection>(PlayerOwnerIndex);
		if (uISwatchSelection.IsVisible)
		{
			uISwatchSelection.Hide();
		}
		UISecondaryEquipmentSelection uISecondaryEquipmentSelection = UI.Get<UISecondaryEquipmentSelection>(PlayerOwnerIndex);
		if (uISecondaryEquipmentSelection.IsVisible)
		{
			uISecondaryEquipmentSelection.Hide();
		}
		else
		{
			uISecondaryEquipmentSelection.Show(Equipment.GUID, rectTransform, OnUserChangedSecondaryEquipment);
		}
	}

	public void OnButtonColorClicked(RectTransform rectTransform)
	{
		Settings.Get<Audio>().Swatches.AudioOpenSwatchSelection.Play();
		SaveDataCharacterEquipment equippedEquipment = GetEquippedEquipment();
		UISwatchSelection uISwatchSelection = UI.Get<UISwatchSelection>(PlayerOwnerIndex);
		uISwatchSelection.Show(supportsPatterns: GetIfPatternsAllowed(), selectedSwatchGUID: (_previousSwatch = SwatchManager.Instance.GetSwatchByColor(equippedEquipment.Colors, Equipment.SwatchGroup))?.GUID ?? 0, groupGUID: Equipment.SwatchGroup, colorCount: Equipment.SwatchColorZoneCount, swatchThumbnailType: Equipment.SwatchThumbnailType, colors: equippedEquipment.Colors, surfaceOverrides: null, defaultSwatch: Equipment.DefaultSwatch, defaultSurfaces: null, buttonPosition: rectTransform, userSelectedSwatchCallback: OnSwatchChanged, userCancelSwatchEditCallback: OnCancelSwatch, currentOpacity: Equipment.CanChangeOpacity ? equippedEquipment.Opacity : (-1f), userChangedOpacityCallback: OnOpacityChanged, userChangedPatternCallback: OnPatternChanged, currentPatternGUID: equippedEquipment.PatternGUID, allowAdd: true, allowEdit: true, userChangedSwatchGroupCallback: OnSwatchGroupChange, nameForNewSwathGroup: Equipment.DisplayName, colorZoneNames: Equipment.ColorZoneNames.ToUlongArray(), userChangeColorZoneName: OnColorZoneNameChange, userChangedSwatchThumbnailType: OnSwatchThumbnailTypeChange);
		uISwatchSelection.SwatchList.SetSwatchPreview(OnSwatchPreview);
		uISwatchSelection.SwatchList.OnSelectedCurrentSwatch(OnSwatchSelected);
	}

	private void OnSwatchSelected(Swatch swatch)
	{
		_hoveredFirstSwatchColors = (_currentColors = swatch.GetColors());
		_hoveredFirstPatternGUID = (_currentPattern = swatch.Pattern);
		RefreshEquipmentThumbnail();
	}

	public void OnSwatchChanged(Swatch swatch)
	{
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		if (Input.GetKey(KeyCode.LeftAlt) && flag)
		{
			if (Equipment.DefaultSwatch != swatch.GUID)
			{
				_currentColors = swatch.GetColors();
				_currentPattern = swatch.Pattern;
				Equipment.DefaultSwatch = swatch.GUID;
				(EquipmentItem, int) equipmentAndIndexByGUID = Settings.Get<Equipment>().GetEquipmentAndIndexByGUID(Equipment.GUID);
				Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(equipmentAndIndexByGUID.Item2, Equipment.GUID).SetDefaultSwatch(swatch.GUID);
				RegenerateThumbnail();
			}
			return;
		}
		List<SaveDataCharacterEquipment> list = new List<SaveDataCharacterEquipment>();
		if (IsAsymmetricalEquipment && UICharacterCreatorAsymmetricalEquipments.IsBoth)
		{
			list.Add(EquipmentManager.Instance.GetEquippedEquipement(_character, Equipment.GUID, BodySides.Left));
			list.Add(EquipmentManager.Instance.GetEquippedEquipement(_character, Equipment.GUID, BodySides.Right));
		}
		else
		{
			list.Add(GetEquippedEquipment());
		}
		foreach (SaveDataCharacterEquipment item in list)
		{
			if (item != null)
			{
				if (!SwatchManager.Instance.CompareColors(_currentColors, swatch.GetColors()) || _currentPattern != swatch.Pattern)
				{
					UndoRedoManager.Instance.AddAction(new SetSwatchAction
					{
						AssetCharacterGUID = _character.GUID,
						EquipmentGUID = Equipment.GUID,
						NewColors = swatch.GetColors(),
						PreviousColors = _currentColors,
						NewPatternGUID = swatch.Pattern,
						PreviousPatternGUID = _currentPattern,
						Side = item.Side
					}, PlayerOwnerIndex);
				}
				item.PatternGUID = swatch.Pattern;
			}
		}
		_hoveredFirstSwatchColors = swatch.GetColors();
		_currentColors = swatch.GetColors();
		_hoveredFirstPatternGUID = swatch.Pattern;
		_currentPattern = swatch.Pattern;
		RefreshEquipmentThumbnail();
		EquipmentManager.Instance.SetEquipmentDirty(_character, Equipment.GUID);
		this.ActionUserChangedSecondaryEquipment?.Invoke(Equipment.GUID, _currentColors, _currentPattern);
	}

	public void OnSwatchPreview(Swatch previewedSwatch, bool fromHover, bool fromDisable)
	{
		if (previewedSwatch == null && _hoveredFirstSwatchColors == null)
		{
			return;
		}
		Color[] array = ((previewedSwatch != null) ? previewedSwatch.GetColors() : _currentColors);
		ulong num = previewedSwatch?.Pattern ?? _currentPattern;
		if (previewedSwatch == null || !SwatchManager.Instance.CompareColors(array, _currentColors) || num != _currentPattern)
		{
			RefreshEquipmentThumbnail();
			SaveDataCharacterEquipment equippedEquipment = GetEquippedEquipment();
			if (equippedEquipment != null)
			{
				equippedEquipment.Colors = array;
				equippedEquipment.PatternGUID = num;
			}
			EquipmentManager.Instance.SetEquipmentDirty(_character, Equipment.GUID);
		}
	}

	private void OnCancelSwatch(Swatch swatch)
	{
		if (SwatchManager.SwatchSettings.GetSwatchByGUID(swatch.GUID) == null)
		{
			_currentColors = _previousSwatch.GetColors();
			_currentPattern = _previousSwatch.Pattern;
		}
		else
		{
			_currentColors = swatch.GetColors();
			_currentPattern = swatch.Pattern;
		}
		_hoveredFirstSwatchColors = _currentColors;
		_hoveredFirstPatternGUID = _currentPattern;
		List<SaveDataCharacterEquipment> list = new List<SaveDataCharacterEquipment>();
		if (IsAsymmetricalEquipment && UICharacterCreatorAsymmetricalEquipments.IsBoth)
		{
			list.Add(EquipmentManager.Instance.GetEquippedEquipement(_character, Equipment.GUID, BodySides.Left));
			list.Add(EquipmentManager.Instance.GetEquippedEquipement(_character, Equipment.GUID, BodySides.Right));
		}
		else
		{
			list.Add(GetEquippedEquipment());
		}
		foreach (SaveDataCharacterEquipment item in list)
		{
			item.Colors = _currentColors;
			item.PatternGUID = _currentPattern;
		}
		RefreshEquipmentThumbnail();
	}

	private void OnSwatchGroupChange(ulong groupGUID)
	{
		(EquipmentItem, int) equipmentAndIndexByGUID = Settings.Get<Equipment>().GetEquipmentAndIndexByGUID(Equipment.GUID);
		Equipment.SwatchGroup = groupGUID;
		Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(equipmentAndIndexByGUID.Item2, Equipment.GUID).SetSwatchGroup(groupGUID);
	}

	private void OnSwatchThumbnailTypeChange(SwatchThumbnailType thumbnailType)
	{
		(EquipmentItem, int) equipmentAndIndexByGUID = Settings.Get<Equipment>().GetEquipmentAndIndexByGUID(Equipment.GUID);
		equipmentAndIndexByGUID.Item1.SwatchThumbnailType = thumbnailType;
		Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(equipmentAndIndexByGUID.Item2, Equipment.GUID).SetSwatchThumbnailType(thumbnailType);
		Equipment.SwatchThumbnailType = thumbnailType;
		UISwatchThumbnail.ShowThumbnail(Equipment.SwatchThumbnailType, Equipment.SwatchGroup);
	}

	private void OnColorZoneNameChange(ulong newName, int index)
	{
		(EquipmentItem, int) equipmentAndIndexByGUID = Settings.Get<Equipment>().GetEquipmentAndIndexByGUID(Equipment.GUID);
		UlongAndGuid[] array = equipmentAndIndexByGUID.Item1.ColorZoneNames;
		int num = (int)(equipmentAndIndexByGUID.Item1.SwatchColorZoneCount + 1);
		if (equipmentAndIndexByGUID.Item1.ColorZoneNames == null || equipmentAndIndexByGUID.Item1.ColorZoneNames.Length != num)
		{
			array = new UlongAndGuid[num];
			if (equipmentAndIndexByGUID.Item1.ColorZoneNames != null)
			{
				for (int i = 0; i < equipmentAndIndexByGUID.Item1.ColorZoneNames.Length; i++)
				{
					array[i] = equipmentAndIndexByGUID.Item1.ColorZoneNames[i];
				}
			}
		}
		if (index < array.Length)
		{
			array[index] = newName;
			equipmentAndIndexByGUID.Item1.ColorZoneNames = array;
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(equipmentAndIndexByGUID.Item2, equipmentAndIndexByGUID.Item1.GUID).ColorZoneNames_SetArraySize(num);
			Settings.EquipmentSetterAPI.EquipmentItems_GetArrayElement(equipmentAndIndexByGUID.Item2, equipmentAndIndexByGUID.Item1.GUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
		}
	}

	private bool GetIfPatternsAllowed()
	{
		EquipmentTexture[] textures = Equipment.Textures;
		for (int i = 0; i < textures.Length; i++)
		{
			if (textures[i].AllowsPatterns)
			{
				return true;
			}
		}
		return false;
	}

	public void OnPatternChanged(ulong patternGUID, Swatch swatch)
	{
		if (SwatchManager.SwatchSettings.GetSwatchByGUID(swatch.GUID) == null)
		{
			swatch = _previousSwatch;
		}
		if (patternGUID != _currentPattern)
		{
			_currentPattern = patternGUID;
			int swatchIndex = SwatchManager.Instance.GetSwatchIndex(swatch.GUID);
			Settings.SwatchesSetterAPI.AllSwatches_GetArrayElement(swatchIndex, swatch.GUID).SetPattern(patternGUID);
			RefreshEquipmentThumbnail();
		}
		_currentColors = swatch.GetColors();
		PatternItem patternByGUID = Settings.Get<Patterns>().GetPatternByGUID(patternGUID);
		SaveDataCharacterEquipment equippedEquipment = GetEquippedEquipment();
		equippedEquipment.Colors = _currentColors;
		int actionID = UndoRedoManager.Instance.GenerateID(PlayerOwnerIndex);
		UndoRedoManager.Instance.AddAction(new SetPatternAction
		{
			ActionID = actionID,
			AssetCharacterGUID = _character.GUID,
			EquipmentGUID = Equipment.GUID,
			NewPatternGUID = patternGUID,
			PreviousPatternGUID = equippedEquipment.PatternGUID,
			Side = equippedEquipment.Side
		}, PlayerOwnerIndex);
		if (patternByGUID.OverrideColors)
		{
			ulong swatchGroup = patternByGUID.SwatchGroup;
			Swatch firstDefaultSwatchForGroup = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(swatchGroup);
			for (int i = 0; i < firstDefaultSwatchForGroup.SwatchColors.Length; i++)
			{
				UndoRedoManager.Instance.AddAction(new SetColorAction
				{
					ActionID = actionID,
					ColorID = i,
					EquipmentGUID = Equipment.GUID,
					AssetCharacterGUID = _character.GUID,
					NewColor = firstDefaultSwatchForGroup.SwatchColors[i].GetColor(),
					OldColor = equippedEquipment.Colors[i],
					Side = equippedEquipment.Side
				}, PlayerOwnerIndex);
			}
		}
		equippedEquipment.PatternGUID = patternGUID;
		EquipmentManager.Instance.SetEquipmentDirty(_character, Equipment.GUID);
		this.ActionUserChangedSecondaryEquipment?.Invoke(Equipment.GUID, _currentColors, _currentPattern);
	}

	public void OnOpacityChanged(float newOpacity, float previousValue = -1f, bool IsLastValue = false)
	{
		GetEquippedEquipment().Opacity = newOpacity;
		if (IsLastValue)
		{
			UndoRedoManager.Instance.AddAction(new SetOpacityAction
			{
				AssetCharacterGUID = _character.GUID,
				EquipmentGUID = Equipment.GUID,
				NewOpacity = newOpacity,
				PreviousOpacity = previousValue
			}, PlayerOwnerIndex);
		}
		EquipmentManager.Instance.SetEquipmentDirty(_character, Equipment.GUID);
	}

	public void OnButtonDecalsClicked()
	{
		UI.Get<UIDecalPlacement>(PlayerOwnerIndex).Show(Equipment, GetEquippedEquipment(), OnUserChangedDecalData, GetSelectedDecalSection());
	}

	public void OnButtonVariantsClicked(RectTransform rectTransform)
	{
		EquipmentItem equipmentPieceByGUID = EquipmentManager.Instance.GetEquipmentPieceByGUID(_initialEquipmentGUID);
		UIGenericImageSelection uIGenericImageSelection = UI.Get<UIGenericImageSelection>(PlayerOwnerIndex);
		int selectedImageIndex = -1;
		List<UIGenericImageSelectionItemData> list = new List<UIGenericImageSelectionItemData>();
		List<EquipmentItem> list2 = new List<EquipmentItem>();
		list2.Add(equipmentPieceByGUID);
		UlongAndGuid[] equipmentVariants = equipmentPieceByGUID.EquipmentVariants;
		foreach (UlongAndGuid ulongAndGuid in equipmentVariants)
		{
			EquipmentItem equipmentPieceByGUID2 = EquipmentManager.Instance.GetEquipmentPieceByGUID(ulongAndGuid);
			if (equipmentPieceByGUID2 != null)
			{
				list2.Add(equipmentPieceByGUID2);
			}
		}
		foreach (EquipmentItem item in list2)
		{
			UIGenericImageSelectionItemData uIGenericImageSelectionItemData = new UIGenericImageSelectionItemData
			{
				GUID = item.GUID
			};
			Sprite sprite = null;
			if (item.TextureIconGUID != 0L)
			{
				sprite = AssetManager.Instance.GetSprite(item.TextureIconGUID);
			}
			else
			{
				Swatch swatch = SwatchManager.SwatchSettings.GetSwatchByGUID(item.DefaultSwatch);
				if ((item.DefaultSwatch == 0L || swatch == null) && item.SwatchGroup != 0L)
				{
					swatch = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(item.SwatchGroup);
				}
				Color[] colorsB = ((swatch != null) ? swatch.GetColors() : SwatchManager.Instance.GetNullColors());
				string equipmentThumbnailPath = ThumbnailManager.GetEquipmentThumbnailPath(item.GUID);
				Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(equipmentThumbnailPath);
				bool flag = _currentColors == null || SwatchManager.Instance.CompareColors(_currentColors, colorsB);
				if (!flag)
				{
					RegenerateVariantThumbnail(item.GUID, uIGenericImageSelectionItemData, writeOnDisk: false);
				}
				else if (flag && thumbnailAtPath == null)
				{
					RegenerateVariantThumbnail(item.GUID, uIGenericImageSelectionItemData, writeOnDisk: true);
				}
				else
				{
					sprite = thumbnailAtPath;
				}
				if (thumbnailAtPath != null)
				{
					sprite = thumbnailAtPath;
				}
			}
			uIGenericImageSelectionItemData.Sprite = sprite;
			list.Add(uIGenericImageSelectionItemData);
			bool flag2 = EquipmentManager.Instance.GetIsEquipped(_character, item.GUID);
			if (Equipment.IsDecal)
			{
				flag2 = EquipmentManager.Instance.GetIsEquippedInDecalSection(_character, item.GUID, GetSelectedDecalSection());
			}
			if (flag2)
			{
				selectedImageIndex = list.Count - 1;
			}
		}
		Settings.Get<Audio>().CharacterCreator.AudioOpenVariantsItemMenu.Play();
		uIGenericImageSelection.Show("UIEquipment_TooltipVariant", list.ToArray(), rectTransform, OnUserSelectedVariant, hideOnSelect: false, selectedImageIndex, useAutoRectTransformPlacement: true, Settings.Get<Audio>().CharacterCreator.AudioCloseVariantsItemMenu, 0uL);
	}

	public void RegenerateVariantThumbnail(ulong itemVariantGUID, UIGenericImageSelectionItemData data, bool writeOnDisk)
	{
		CharacterThumbnailManager.Instance.CreateRequest(0uL, itemVariantGUID, 0uL, 0uL, delegate(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture)
		{
			FinishVariants(texture, data);
		}, _currentColors, _currentPattern, _overrideSecondaryLayerGUID, GetSelectedDecalSection(), writeOnDisk, _currentSecondaryColors, _currentSecondaryPatternGUID, _globalColorTag, _currentGlobalColors);
	}

	public void FinishVariants(Texture2D texture, UIGenericImageSelectionItemData data)
	{
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.one * 0.5f);
		if (data.Sprite != null)
		{
			if (data.Sprite.texture != null)
			{
				UnityEngine.Object.Destroy(data.Sprite.texture);
			}
			UnityEngine.Object.Destroy(data.Sprite);
		}
		data.Sprite = sprite;
		Image mainImage = UI.Get<UIGenericImageSelection>(PlayerOwnerIndex).GetItemByData(data).MainImage;
		if (mainImage.sprite != null)
		{
			if (mainImage.sprite.texture != null)
			{
				UnityEngine.Object.Destroy(mainImage.sprite.texture);
			}
			UnityEngine.Object.Destroy(mainImage.sprite);
		}
		UI.Get<UIGenericImageSelection>(PlayerOwnerIndex).GetItemByData(data).MainImage.sprite = sprite;
	}

	private void OnUserChangedDecalData(Vector2 newPosition, float newScale, float newRotation, bool2 newFlip, Vector2 startPosition, float startScale, float startRotation, bool2 startFlip, bool createUndoRedo)
	{
		SaveDataCharacterEquipment equippedEquipment = GetEquippedEquipment();
		equippedEquipment.Position = newPosition;
		equippedEquipment.RealScale = newScale;
		equippedEquipment.Rotation = newRotation;
		equippedEquipment.Flip = newFlip;
		EquipmentManager.Instance.SetEquipmentDirty(_character, Equipment.GUID);
		if (createUndoRedo)
		{
			UndoRedoManager.Instance.AddAction(new EditDecalAction
			{
				PreviousPosition = startPosition,
				NewPosition = newPosition,
				PreviousScale = startScale,
				NewScale = newScale,
				PreviousRotation = startRotation,
				NewRotation = newRotation,
				PreviousFlip = startFlip,
				NewFlip = newFlip,
				AssetCharacterGUID = _character.GUID,
				EquipmentGUID = Equipment.GUID
			}, PlayerOwnerIndex);
		}
		RefreshEquipmentThumbnail();
	}

	private void OnUserSelectedVariant(UIGenericImageSelectionItemData data)
	{
		UIDecalPlacementData uIDecalPlacementData = new UIDecalPlacementData();
		if (Equipment.IsDecal)
		{
			SaveDataCharacterEquipment equippedEquipment = GetEquippedEquipment();
			uIDecalPlacementData.Position = equippedEquipment.Position;
			uIDecalPlacementData.Rotation = equippedEquipment.Rotation;
			uIDecalPlacementData.Flip = equippedEquipment.Flip;
			uIDecalPlacementData.Scale = equippedEquipment.RealScale;
		}
		ToggleIsEquipped(Equipment.GUID, includeVariant: false, _isEquippedAsASecondaryLayerOf);
		Init(_equipmentSetting.GetEquipmentByGUID(data.GUID), PlayerOwnerIndex, UICharacterCreatorAsymmetricalEquipments, _isEquippedAsASecondaryLayerOf, null, null, _currentColors.Copy(), _currentPattern);
		ToggleIsEquipped(data.GUID, includeVariant: false, _isEquippedAsASecondaryLayerOf);
		if (Equipment.IsDecal)
		{
			SaveDataCharacterEquipment equippedEquipment2 = GetEquippedEquipment();
			equippedEquipment2.Position = uIDecalPlacementData.Position;
			equippedEquipment2.Rotation = uIDecalPlacementData.Rotation;
			equippedEquipment2.Flip = uIDecalPlacementData.Flip;
			equippedEquipment2.RealScale = uIDecalPlacementData.Scale;
			EquipmentManager.Instance.SetEquipmentDirty(_character, Equipment.GUID);
		}
		RefreshEquipmentThumbnail();
	}

	private void OnUserChangedSecondaryEquipment(ulong secondaryEquipmentGUID, Color[] secondaryEquipmentColors, ulong secondaryEquipmentPatternGUID)
	{
		_overrideSecondaryLayerGUID = secondaryEquipmentGUID;
		_currentSecondaryColors = secondaryEquipmentColors;
		_currentSecondaryPatternGUID = secondaryEquipmentPatternGUID;
		_iconSet = false;
		RefreshEquipmentThumbnail();
	}

	private void CheckToUnequipDecalItem()
	{
		if (Equipment.IsDecal)
		{
			UIDecalPlacement orNull = UI.GetOrNull<UIDecalPlacement>(PlayerOwnerIndex);
			if (orNull != null)
			{
				orNull.Hide();
			}
		}
	}

	public override void OnDeactivateForPool()
	{
		CheckToUnequipDecalItem();
		ClearThumbnail();
		_initialEquipmentGUID = 0uL;
		_hoveredFirstPatternGUID = 0uL;
		_hoveredFirstSwatchColors = null;
		base.OnDeactivateForPool();
	}

	private void ClearThumbnail()
	{
		if (ImageEquipmentIcon.sprite != null)
		{
			if (ImageEquipmentIcon.sprite.texture != null)
			{
				UnityEngine.Object.Destroy(ImageEquipmentIcon.sprite.texture);
			}
			UnityEngine.Object.Destroy(ImageEquipmentIcon.sprite);
		}
	}

	public ulong GetSelectedDecalSection()
	{
		if (UICharacterCreatorDecalPositions == null)
		{
			return 0uL;
		}
		return UICharacterCreatorDecalPositions.SelectedDecalSection;
	}

	public void RefreshThumbnailIfEquipped(ulong equipmentGUID, Color[] colors, ulong patternGUID)
	{
		if (Equipment.GUID == equipmentGUID && GetIsEquipped())
		{
			if (colors == null)
			{
				colors = GetEquippedEquipment().Colors;
			}
			if (patternGUID == 0L)
			{
				patternGUID = GetEquippedEquipment().PatternGUID;
			}
			_currentColors = colors;
			_hoveredFirstSwatchColors = colors;
			_currentPattern = patternGUID;
			_hoveredFirstPatternGUID = patternGUID;
			_iconSet = false;
			RefreshEquipmentThumbnail();
		}
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(Equipment.GUID, base.OnF12SearchCompleted);
	}
}
