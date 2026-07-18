using System;
using System.Collections.Generic;

[Serializable]
public class SaveDataCharacterOutfit
{
	public ulong GUID;

	public ulong OutfitLifeStage;

	public ulong OutfitType;

	public List<SaveDataCharacterEquipment> Equipments = new List<SaveDataCharacterEquipment>();
}
