using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class PresetManager : MonoBehaviour
{
	private List<PresetItem> _presetsToActivate = new List<PresetItem>();

	private List<ulong> _resetterFetchResult = new List<ulong>();

	private List<ulong> _equipmentTagsToUnequip = new List<ulong>();

	private List<ulong> _equipmentTagsToIgnore = new List<ulong>();

	private Dictionary<ulong, SliderValue> _previousSliderDictionnary = new Dictionary<ulong, SliderValue>();

	private Dictionary<ulong, SliderValue> _newSliderDictionnary = new Dictionary<ulong, SliderValue>();

	private Dictionary<ulong, EquipmentValue> _previousEquipmentDictionnary = new Dictionary<ulong, EquipmentValue>();

	private Dictionary<ulong, EquipmentValue> _newEquipmentDictionnary = new Dictionary<ulong, EquipmentValue>();

	private ApplyPresetAction _undoRedoAction;

	public static PresetManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	public void ApplyPresetItem(PresetItem presetItem, AssetCharacter assetCharacter, int playerOwnerIndex = -1)
	{
		_presetsToActivate.Clear();
		_resetterFetchResult.Clear();
		_equipmentTagsToUnequip.Clear();
		_equipmentTagsToIgnore.Clear();
		_previousEquipmentDictionnary.Clear();
		_newEquipmentDictionnary.Clear();
		_previousSliderDictionnary.Clear();
		_newSliderDictionnary.Clear();
		FetchPreset(presetItem);
		ApplyPresetLists(assetCharacter);
		int actionID = 0;
		if (playerOwnerIndex != -1)
		{
			actionID = UndoRedoManager.Instance.GenerateID(playerOwnerIndex);
		}
		if (presetItem.SwatchToApply != 0L)
		{
			Color[] globalOrOverridenColors = GlobalColorManager.Instance.GetGlobalOrOverridenColors(assetCharacter, presetItem.CharacterCreatorTag, BodySides.Unspecified);
			Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(presetItem.SwatchToApply);
			CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(presetItem.CharacterCreatorTag);
			GlobalColorManager.Instance.SetGlobalColor(assetCharacter, tagByGUID.GlobalColorReferenceOverride, swatchByGUID.GetColors(), BodySides.Unspecified, playerOwnerIndex, actionID, assetCharacter.Visual.GUID, globalOrOverridenColors);
			UICharacterCreatorGlobalSwatches uICharacterCreatorGlobalSwatches = UI.GetOrNull<UICharacterCreator>(playerOwnerIndex)?.UICharacterCreatorContextualList.ActiveCharacterCreatorGlobalSwatches;
			if (uICharacterCreatorGlobalSwatches != null)
			{
				uICharacterCreatorGlobalSwatches.SwatchList?.SwatchChange(swatchByGUID);
				uICharacterCreatorGlobalSwatches.UpdatePreviousColors(swatchByGUID);
			}
		}
		if (playerOwnerIndex != -1)
		{
			_undoRedoAction = new ApplyPresetAction
			{
				ActionID = actionID,
				AssetCharacterGUID = assetCharacter.GUID
			};
			UndoRedoManager.Instance.AddAction(_undoRedoAction, playerOwnerIndex);
			foreach (KeyValuePair<ulong, SliderValue> item in _previousSliderDictionnary)
			{
				_undoRedoAction.PreviousSliderValues.Add(item.Value);
			}
			foreach (KeyValuePair<ulong, SliderValue> item2 in _newSliderDictionnary)
			{
				_undoRedoAction.NewSliderValues.Add(item2.Value);
			}
			foreach (KeyValuePair<ulong, EquipmentValue> item3 in _previousEquipmentDictionnary)
			{
				_undoRedoAction.PreviousEquipmentValues.Add(item3.Value);
			}
			foreach (KeyValuePair<ulong, EquipmentValue> item4 in _newEquipmentDictionnary)
			{
				_undoRedoAction.NewEquipmentValues.Add(item4.Value);
			}
		}
		assetCharacter.Visual.IsSaveDirty = true;
		assetCharacter.Visual.Data.IsAutoEquipedDirty = true;
		assetCharacter.Visual.Data.IsMeshCompositionDirty = true;
		assetCharacter.Visual.Data.IsStandaloneItemsDirty = true;
		assetCharacter.Visual.Data.IsTextureDirty = true;
	}

	private void FetchPreset(PresetItem preset)
	{
		_presetsToActivate.Add(preset);
		FetchPresetReset(preset);
		if (preset.OtherPresetsToActivate == null || preset.OtherPresetsToActivate.Length == 0)
		{
			return;
		}
		foreach (PresetItem item in Settings.Get<Preset>().Presets.Where((PresetItem i) => !_presetsToActivate.Contains(i) && preset.OtherPresetsToActivate.Contains(i.GUID)))
		{
			FetchPreset(item);
		}
	}

	private void FetchPresetReset(PresetItem presetItem)
	{
		foreach (PresetResetter item in Settings.Get<Preset>().PresetResetters.Where((PresetResetter r) => r.CharacterModel == presetItem.CharacterModelGUID && presetItem.CharacterCreatorTag == r.CharacterCreatorTag))
		{
			UlongAndGuid[] slidersToReset;
			if (item.SlidersToReset != null)
			{
				slidersToReset = item.SlidersToReset;
				foreach (UlongAndGuid ulongAndGuid in slidersToReset)
				{
					if (!_resetterFetchResult.Contains(ulongAndGuid))
					{
						_resetterFetchResult.Add(ulongAndGuid);
					}
				}
			}
			if (item.TagsOfEquipmentsToUnequip != null)
			{
				slidersToReset = item.TagsOfEquipmentsToUnequip;
				foreach (UlongAndGuid ulongAndGuid2 in slidersToReset)
				{
					if (!_equipmentTagsToUnequip.Contains(ulongAndGuid2))
					{
						_equipmentTagsToUnequip.Add(ulongAndGuid2);
					}
				}
			}
			if (item.TagsToIgnore == null)
			{
				continue;
			}
			slidersToReset = item.TagsToIgnore;
			foreach (UlongAndGuid ulongAndGuid3 in slidersToReset)
			{
				if (!_equipmentTagsToIgnore.Contains(ulongAndGuid3))
				{
					_equipmentTagsToIgnore.Add(ulongAndGuid3);
				}
			}
		}
	}

	public void ApplyPresetResetter(AssetCharacter assetCharacter, PresetResetter presetResetter)
	{
		UlongAndGuid[] slidersToReset = presetResetter.SlidersToReset;
		foreach (UlongAndGuid ulongAndGuid in slidersToReset)
		{
			float sliderDefaultValue = CharacterDeformationSliderManager.Instance.GetSliderDefaultValue(ulongAndGuid);
			CharacterDeformationSliderManager.Instance.SetCharacterSlider(assetCharacter, ulongAndGuid, sliderDefaultValue);
		}
	}

	private void ApplyPresetLists(AssetCharacter character)
	{
		_ = character.Visual;
		Equipment equipment = Settings.Get<Equipment>();
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		foreach (ulong item in _resetterFetchResult)
		{
			_previousSliderDictionnary[item] = new SliderValue
			{
				SliderGUID = item,
				SetValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, item)
			};
			float sliderDefaultValue = CharacterDeformationSliderManager.Instance.GetSliderDefaultValue(item);
			CharacterDeformationSliderManager.Instance.SetCharacterSlider(character, item, sliderDefaultValue);
			_newSliderDictionnary[item] = new SliderValue
			{
				SliderGUID = item,
				SetValue = sliderDefaultValue
			};
		}
		EquipmentItem[] equipmentItems = equipment.EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if (equipmentItem.Tags != null && equipmentItem.Tags.GetEnumerable().Intersect(_equipmentTagsToUnequip).Any() && !equipmentItem.Tags.GetEnumerable().Intersect(_equipmentTagsToIgnore).Any())
			{
				SaveDataCharacterEquipment equippedEquipement = EquipmentManager.Instance.GetEquippedEquipement(character, equipmentItem.GUID);
				BodySides side = BodySides.Unspecified;
				if (equippedEquipement == null)
				{
					_previousEquipmentDictionnary[equipmentItem.GUID] = new EquipmentValue
					{
						EquipmentGUID = equipmentItem.GUID,
						SetValue = false,
						Side = BodySides.Unspecified
					};
				}
				else
				{
					_previousEquipmentDictionnary[equipmentItem.GUID] = new EquipmentValue
					{
						EquipmentGUID = equippedEquipement.EquipmentGUID,
						SetValue = true,
						Side = equippedEquipement.Side
					};
					side = equippedEquipement.Side;
				}
				EquipmentManager.Instance.EquipOrUnequipEquipment(character, equipmentItem.GUID, toEquip: false, side, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
				_newEquipmentDictionnary[equipmentItem.GUID] = new EquipmentValue
				{
					EquipmentGUID = equipmentItem.GUID,
					SetValue = false,
					Side = side
				};
			}
		}
		foreach (PresetItem preset in _presetsToActivate)
		{
			if (characterCreatorTags.GetTagByGUID(preset.CharacterCreatorTag).SavePresetActivation)
			{
				SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
				PresetActivation presetActivation = currentCharacterModel.SavedPresetActivation.FirstOrDefault((PresetActivation x) => x.CreatorTagGUID == preset.CharacterCreatorTag);
				if (presetActivation != null)
				{
					if (_undoRedoAction != null)
					{
						_undoRedoAction.PreviousSavePresetActivations.Add(new SavePresetActivation
						{
							CreatorTagGUID = preset.CharacterCreatorTag,
							PresetGUID = presetActivation.PresetGUID
						});
					}
					presetActivation.PresetGUID = preset.GUID;
				}
				else
				{
					if (_undoRedoAction != null)
					{
						_undoRedoAction.PreviousSavePresetActivations.Add(new SavePresetActivation
						{
							CreatorTagGUID = preset.CharacterCreatorTag
						});
					}
					currentCharacterModel.SavedPresetActivation.Add(new PresetActivation
					{
						CreatorTagGUID = preset.CharacterCreatorTag,
						PresetGUID = preset.GUID
					});
				}
				if (_undoRedoAction != null)
				{
					_undoRedoAction.NewSavePresetActivations.Add(new SavePresetActivation
					{
						CreatorTagGUID = preset.CharacterCreatorTag,
						PresetGUID = preset.GUID
					});
				}
			}
			if (preset.ChangesGender != 0L)
			{
				character.Data.Gender = preset.ChangesGender;
			}
			if (preset.Sliders != null)
			{
				Setting.SliderValue[] sliders = preset.Sliders;
				foreach (Setting.SliderValue sliderValue in sliders)
				{
					CharacterDeformationSliderManager.Instance.SetCharacterSlider(character, sliderValue.Slider, sliderValue.Value);
					_newSliderDictionnary[sliderValue.Slider] = new SliderValue
					{
						SliderGUID = sliderValue.Slider,
						SetValue = sliderValue.Value
					};
				}
			}
			if (preset.EquipmentsToEquip != null)
			{
				UlongAndGuid[] equipmentsToEquip = preset.EquipmentsToEquip;
				foreach (UlongAndGuid ulongAndGuid in equipmentsToEquip)
				{
					EquipmentManager.Instance.EquipOrUnequipEquipment(character, ulongAndGuid, toEquip: true, BodySides.Unspecified, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
					_newEquipmentDictionnary[ulongAndGuid] = new EquipmentValue
					{
						EquipmentGUID = ulongAndGuid,
						SetValue = true
					};
				}
			}
		}
	}

	public void CreateNewPresetFromResetter(PresetResetter presetResetter, AssetCharacter assetCharacter, string name)
	{
		int num = Settings.Get<Preset>().Presets.Length;
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.PresetSetterAPI.Presets_SetArraySize(num + 1);
		Settings.PresetSetterAPI.Presets_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.PresetSetterAPI.Presets_GetArrayElement(num, newGUID).SetCharacterCreatorTag(presetResetter.CharacterCreatorTag);
		Settings.PresetSetterAPI.Presets_GetArrayElement(num, newGUID).SetCharacterModelGUID(presetResetter.CharacterModel);
		Settings.PresetSetterAPI.Presets_GetArrayElement(num, newGUID).SetDisplayName(name);
		Settings.PresetSetterAPI.Presets_GetArrayElement(num, newGUID).Sliders_SetArraySize(presetResetter.SlidersToReset.Length);
		int num2 = 0;
		UlongAndGuid[] slidersToReset = presetResetter.SlidersToReset;
		foreach (UlongAndGuid ulongAndGuid in slidersToReset)
		{
			float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(assetCharacter, ulongAndGuid);
			if (characterSliderValue != CharacterDeformationSliderManager.Instance.GetSliderDefaultValue(ulongAndGuid))
			{
				Settings.PresetSetterAPI.Presets_GetArrayElement(num, newGUID).Sliders_SetArraySize(num2 + 1);
				Settings.PresetSetterAPI.Presets_GetArrayElement(num, newGUID).Sliders_GetArrayElement(num2, 0uL).SetSlider(ulongAndGuid);
				Settings.PresetSetterAPI.Presets_GetArrayElement(num, newGUID).Sliders_GetArrayElement(num2, 0uL).SetValue(characterSliderValue);
				num2++;
			}
		}
	}

	public void UpdatePreset(PresetItem presetItem, AssetCharacter assetCharacter)
	{
		_resetterFetchResult.Clear();
		FetchPresetReset(presetItem);
		Preset preset = Settings.Get<Preset>();
		int num = -1;
		for (int i = 0; i < preset.Presets.Length; i++)
		{
			if (preset.Presets[i].GUID == presetItem.GUID)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			Debug.LogError("Update preset was called with a missing preset item?!");
		}
		Settings.PresetSetterAPI.Presets_GetArrayElement(num, presetItem.GUID).Sliders_SetArraySize(0);
		int num2 = 0;
		foreach (ulong item in _resetterFetchResult)
		{
			float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(assetCharacter, item);
			if (characterSliderValue != CharacterDeformationSliderManager.Instance.GetSliderDefaultValue(item))
			{
				Settings.PresetSetterAPI.Presets_GetArrayElement(num, presetItem.GUID).Sliders_SetArraySize(num2 + 1);
				Settings.PresetSetterAPI.Presets_GetArrayElement(num, presetItem.GUID).Sliders_GetArrayElement(num2, 0uL).SetSlider(item);
				Settings.PresetSetterAPI.Presets_GetArrayElement(num, presetItem.GUID).Sliders_GetArrayElement(num2, 0uL).SetValue(characterSliderValue);
				num2++;
			}
		}
		CharacterThumbnailManager.Instance.CreateRequest(0uL, 0uL, presetItem.GUID, 0uL, null, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
	}
}
