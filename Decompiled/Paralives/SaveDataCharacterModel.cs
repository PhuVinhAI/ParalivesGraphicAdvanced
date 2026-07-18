using System;
using System.Collections.Generic;

[Serializable]
public class SaveDataCharacterModel
{
	public ulong CharacterModelGUID;

	public List<SaveDataCharacterSlider> SliderValues = new List<SaveDataCharacterSlider>();

	public List<SaveDataCharacterEquipment> CurrentlyEquiped = new List<SaveDataCharacterEquipment>();

	public List<PresetActivation> SavedPresetActivation = new List<PresetActivation>();

	public ulong CurrentOutfit;

	public SaveDataCharacterOutfit TemporaryOutfit = new SaveDataCharacterOutfit();

	public List<SaveDataCharacterEquipment> ToEquipForAllOutfits = new List<SaveDataCharacterEquipment>();

	public List<SaveDataCharacterOutfit> Outfits = new List<SaveDataCharacterOutfit>();

	private Dictionary<ulong, SaveDataCharacterSlider> _sliderDict;

	private Dictionary<ulong, SaveDataCharacterOutfit> _outfitDict;

	public Dictionary<ulong, SaveDataCharacterSlider> SliderDictionary
	{
		get
		{
			if (_sliderDict == null || _sliderDict.Count != SliderValues.Count)
			{
				_sliderDict = new Dictionary<ulong, SaveDataCharacterSlider>();
				foreach (SaveDataCharacterSlider sliderValue in SliderValues)
				{
					_sliderDict.Add(sliderValue.SliderGUID, sliderValue);
				}
			}
			return _sliderDict;
		}
		set
		{
			_sliderDict = value;
		}
	}

	public List<SaveDataCharacterEquipment> CurrentOutfitEquipment
	{
		get
		{
			if (_outfitDict == null || _outfitDict.Count != Outfits.Count)
			{
				_outfitDict = new Dictionary<ulong, SaveDataCharacterOutfit>();
				foreach (SaveDataCharacterOutfit outfit in Outfits)
				{
					_outfitDict.Add(outfit.GUID, outfit);
				}
			}
			return _outfitDict[CurrentOutfit].Equipments;
		}
	}

	public List<SaveDataCharacterEquipment> CurrentEquipment
	{
		get
		{
			List<SaveDataCharacterEquipment> list = new List<SaveDataCharacterEquipment>();
			list.AddRange(ToEquipForAllOutfits);
			list.AddRange(GetCurrentOutfitEquipment());
			return list;
		}
	}

	public List<SaveDataCharacterEquipment> GetCurrentOutfitEquipment()
	{
		if (CurrentOutfit == TemporaryOutfit.GUID)
		{
			return TemporaryOutfit.Equipments;
		}
		List<SaveDataCharacterEquipment> result = new List<SaveDataCharacterEquipment>();
		foreach (SaveDataCharacterOutfit outfit in Outfits)
		{
			if (outfit.GUID == CurrentOutfit)
			{
				result = outfit.Equipments;
			}
		}
		return result;
	}
}
