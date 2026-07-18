using System.Collections.Generic;
using System.Linq;

public class ApplyPresetAction : UndoRedoAction
{
	public ulong AssetCharacterGUID;

	public List<EquipmentValue> PreviousEquipmentValues = new List<EquipmentValue>();

	public List<EquipmentValue> NewEquipmentValues = new List<EquipmentValue>();

	public List<SliderValue> PreviousSliderValues = new List<SliderValue>();

	public List<SliderValue> NewSliderValues = new List<SliderValue>();

	public List<SavePresetActivation> PreviousSavePresetActivations = new List<SavePresetActivation>();

	public List<SavePresetActivation> NewSavePresetActivations = new List<SavePresetActivation>();

	public override void Undo()
	{
		SetPresetData(PreviousSliderValues, PreviousEquipmentValues, PreviousSavePresetActivations);
	}

	public override void Redo()
	{
		SetPresetData(NewSliderValues, NewEquipmentValues, NewSavePresetActivations);
	}

	private void SetPresetData(List<SliderValue> sliderValues, List<EquipmentValue> equipmentValues, List<SavePresetActivation> savePresetActivations)
	{
		AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.GetAsset(AssetCharacterGUID);
		foreach (SliderValue sliderValue in sliderValues)
		{
			CharacterDeformationSliderManager.Instance.SetCharacterSlider(assetCharacter, sliderValue.SliderGUID, sliderValue.SetValue);
		}
		foreach (EquipmentValue equipmentValue in equipmentValues)
		{
			EquipmentManager.Instance.EquipOrUnequipEquipment(assetCharacter, equipmentValue.EquipmentGUID, equipmentValue.SetValue, equipmentValue.Side, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
		}
		List<PresetActivation> savedPresetActivation = assetCharacter.GetCurrentCharacterModel().SavedPresetActivation;
		foreach (SavePresetActivation savePresetActivation in savePresetActivations)
		{
			PresetActivation presetActivation = savedPresetActivation.FirstOrDefault((PresetActivation x) => x.CreatorTagGUID == savePresetActivation.CreatorTagGUID);
			if (presetActivation != null)
			{
				presetActivation.PresetGUID = savePresetActivation.PresetGUID;
				continue;
			}
			savedPresetActivation.Add(new PresetActivation
			{
				CreatorTagGUID = savePresetActivation.CreatorTagGUID,
				PresetGUID = savePresetActivation.PresetGUID
			});
		}
	}
}
