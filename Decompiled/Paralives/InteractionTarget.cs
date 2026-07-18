using System.Collections.Generic;
using UnityEngine;

public struct InteractionTarget
{
	public Vector3 WorldPosition;

	public ulong CharacterGUID;

	public int ItemInstanceID;

	public List<ulong> ItemSlotsGUID;

	public override string ToString()
	{
		string text = $"World Position {WorldPosition}, ";
		if (CharacterGUID == 0L)
		{
			text += "No Character Target, ";
		}
		else
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(CharacterGUID);
			text = ((characterByGUID == null) ? (text + $"Character {CharacterGUID}, ") : (text + $"Character {characterByGUID.Data.FullName} ({CharacterGUID}), "));
		}
		if (ItemInstanceID == -1)
		{
			text += "No Item Target, ";
		}
		else
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(ItemInstanceID);
			text = ((!(itemByInstanceID != null)) ? (text + $"Item {ItemInstanceID}, ") : (text + $"Item {itemByInstanceID.name} ({ItemInstanceID}), "));
		}
		if (ItemSlotsGUID != null && ItemSlotsGUID.Count > 0)
		{
			return text + "Item Slots: " + string.Join(", ", ItemSlotsGUID);
		}
		return text + "No Item Slots";
	}
}
