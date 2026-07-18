using System.Collections.Generic;
using Setting;
using UnityEngine;

public class InteractionMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.InteractionGUID == newMemory.InteractionGUID && oldMemory.OtherCharacterGUID == newMemory.OtherCharacterGUID)
		{
			return oldMemory.ItemInstanceID == newMemory.ItemInstanceID;
		}
		return false;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		Sprite item = null;
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(memory.Data.InteractionGUID);
		list.Add((interactionByGUID == null) ? GetUnknownSubject() : TranslationManager.Get(interactionByGUID.TranslationKey));
		if (interactionByGUID != null)
		{
			item = AssetManager.Instance.GetSprite(interactionByGUID.InteractionQueueIcon);
		}
		return ("UIMemories_Interaction", list, item);
	}
}
